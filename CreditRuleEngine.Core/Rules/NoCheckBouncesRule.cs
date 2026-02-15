using CreditRuleEngine.Core.Interfaces;
using CreditRuleEngine.Core.Models;

namespace CreditRuleEngine.Core.Rules;

/// <summary>
/// A rule that checks if the customer has any history of bounced checks.
/// </summary>
public class NoCheckBouncesRule : ICreditRule
{
    public bool Evaluate(Customer customer, out string rejectionReason)
    {
        if (customer.PastCheckBounces > 0)
        {
            rejectionReason = $"Applicant has a history of {customer.PastCheckBounces} bounced checks.";
            return false;
        }

        rejectionReason = string.Empty;
        return true;
    }
}
