using DevExpenseTracker.Api.Data;
using DevExpenseTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<ExpenseDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
    {
        options.AddPolicy("AngularDev", policy =>
        {
            policy
                .WithOrigins("http://localhost:4200")
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
    }
);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Dev Expense Tracking API v1");
    });
    app.UseCors("AngularDev");
}

app.UseHttpsRedirection();

app.MapGet("/api/expenses", async (ExpenseDbContext db) =>
    await db.Expenses.ToListAsync());

app.MapGet("/api/expenses/{id:int}", async (int id, ExpenseDbContext db) =>
{
    var expense = await db.Expenses.FindAsync(id);
    
    if (expense is null)
        return Results.NotFound();
    
    return Results.Ok(expense);
});

app.MapPost("/api/expenses", async (ExpenseDbContext db, Expense expense) =>
{
    var errors = expense.Validate().ToArray();
    if (errors.Length > 0)
        return Results.BadRequest(new { errors });
    db.Expenses.Add(expense);
    await db.SaveChangesAsync();

    return Results.Created($"/api/expenses/{expense.Id}", expense);
});

app.MapPut("/api/expenses/{id:int}", async (int id, ExpenseDbContext db, Expense expense) =>
{
    var existingExpense = await db.Expenses.FindAsync(id);
    if (existingExpense is null)
        return Results.NotFound();
    
    var errors = expense.Validate().ToArray();
    if (errors.Length > 0)
        return Results.BadRequest(new { errors });
    
    expense.Id = id;
    db.Entry(existingExpense).CurrentValues.SetValues(expense);
    await db.SaveChangesAsync();
    
    return Results.NoContent();
});

app.MapDelete("/api/expenses/{id:int}", async (int id, ExpenseDbContext db) =>
{
    var deletingExpense = await db.Expenses.FindAsync(id);
    
    if (deletingExpense is null)
        return Results.NotFound();
    
    db.Expenses.Remove(deletingExpense);
    await db.SaveChangesAsync();
    
    return Results.NoContent();
});

app.MapGet("/api/appSettings", async (ExpenseDbContext db) =>
{
    var appSettings = await db.AppSettings.FindAsync(1);
    if (appSettings is null)
        return Results.NotFound();
    return Results.Ok(appSettings);
});

app.MapPut("/api/appSettings", async (ExpenseDbContext db, AppSettings appSettings) =>
{
    var currentAppSettings = await db.AppSettings.FindAsync(1);
    if (currentAppSettings is null)
        return Results.NotFound();
    
    var errors = appSettings.Validate().ToArray();
    if (errors.Length > 0)
        return Results.BadRequest(new { errors });
    
    currentAppSettings.MonthlyBudget = appSettings.MonthlyBudget;
    currentAppSettings.Currency = appSettings.Currency.Trim().ToUpperInvariant();

    await db.SaveChangesAsync();
    return Results.NoContent();
});

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ExpenseDbContext>();
    await db.Database.MigrateAsync();
    if (!await db.AppSettings.AnyAsync())
    {
        db.AppSettings.Add(new AppSettings
        {
            Id = 1,
            MonthlyBudget = 0,
            Currency = "VND"
        });
        await db.SaveChangesAsync();
    }
}
    
app.Run();
