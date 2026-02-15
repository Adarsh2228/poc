using CreditRuleEngine.Core.Interfaces;
using CreditRuleEngine.Core.Models;

namespace CreditRuleEngine.Core.Rules;

/// <summary>
/// A rule that checks if the customer's annual income meets a minimum threshold.
/// </summary>
public class MinimumIncomeRule : ICreditRule
{
    private const decimal MinIncome = 30000;

    public bool Evaluate(Customer customer, out string rejectionReason)
    {
        if (customer.AnnualIncome < MinIncome)
        {
            rejectionReason = $"Annual income is {customer.AnnualIncome:C}, which is below the minimum of {MinIncome:C}.";
            return false;
        }

        rejectionReason = string.Empty;
        return true;
    }
}
