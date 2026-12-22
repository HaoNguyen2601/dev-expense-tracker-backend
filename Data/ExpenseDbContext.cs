using DevExpenseTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace DevExpenseTracker.Api.Data;

public class ExpenseDbContext : DbContext
{
    public ExpenseDbContext(DbContextOptions<ExpenseDbContext> options)
        : base(options)
    {
    }
    
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<AppSettings> AppSettings => Set<AppSettings>();
}