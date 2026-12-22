namespace DevExpenseTracker.Api.Models;

public class AppSettings
{
    public int Id { get; set; }
    public decimal MonthlyBudget { get; set; }
    public string Currency { get; set; } = "VND";

    public static readonly string[] SupportedCurrencies = ["VND", "USD", "CAD"];

    public IEnumerable<string> Validate()
    {
        if (MonthlyBudget < 0)
            yield return "Monthly budget cannot be negative";
        if (string.IsNullOrWhiteSpace(Currency) || !SupportedCurrencies.Contains(Currency.Trim().ToUpperInvariant()))
        {
            yield return $"Currency must be one of: {string.Join(", ", SupportedCurrencies)}.";
        }
    }
}