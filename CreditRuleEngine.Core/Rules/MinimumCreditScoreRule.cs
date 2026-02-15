using CreditRuleEngine.Core.Interfaces;
using CreditRuleEngine.Core.Models;

namespace CreditRuleEngine.Core.Rules;

/// <summary>
/// A rule that checks if the customer's credit score meets a minimum threshold.
/// </summary>
public class MinimumCreditScoreRule : ICreditRule
{
    private const int MinScore = 650;

    public bool Evaluate(Customer customer, out string rejectionReason)
    {
        if (customer.CreditScore < MinScore)
        {
            rejectionReason = $"Credit score is {customer.CreditScore}, which is below the minimum of {MinScore}.";
            return false;
        }

        rejectionReason = string.Empty;
        return true;
    }
}
