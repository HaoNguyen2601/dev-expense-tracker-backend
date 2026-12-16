using DevExpenseTracker.Api.Enums;

namespace DevExpenseTracker.Api.Models;

public class Expense
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Provider  { get; set; }
    public ExpenseCategory Category  { get; set; }
    public decimal Amount { get; set; }
    public BillingCycle BillingCycle { get; set; }
    public DateTime? NextBillingDate { get; set; }
    public DateTime? PurchaseDate { get; set; }
    public string? Notes { get; set; }
    public bool? Active { get; set; }

    public IEnumerable<string> Validate()
    {
        if (string.IsNullOrWhiteSpace(Name))
            yield return "Name is required";
        
        if (Amount <= 0)
            yield return "Amount must be greater than zero";

        if (BillingCycle == BillingCycle.OneTime)
        {
            if (PurchaseDate is null)
                yield return "Purchase date is required for one time payment";
            
            if (NextBillingDate is not null)
                yield return "A one-time payment cannot have a next billing date";

            if (Active is not null)
                yield return "Active status only applies to recurring expenses";
        }
        else
        {
            if (NextBillingDate is null)
                yield return "Next billing date is required for recurring payment";
            
            if (PurchaseDate is not null)
                yield return "A recurring payment cannot have a purchase date";
            
            if (Active is null)
                yield return "Active status is required for recurring payment";
        }

        if (BillingCycle is not BillingCycle.OneTime and not BillingCycle.Monthly and not BillingCycle.Yearly)
            yield return "Billing cycle is invalid";
        
        if (!Enum.IsDefined(Category) || Category == ExpenseCategory.Unspecified)
            yield return "Category is invalid";
    }
}