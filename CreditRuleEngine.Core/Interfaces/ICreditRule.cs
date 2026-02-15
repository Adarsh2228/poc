using CreditRuleEngine.Core.Models;

namespace CreditRuleEngine.Core.Interfaces;

/// <summary>
/// Defines the contract for a credit evaluation rule.
/// Any class that implements this interface can be processed by the CreditEngine.
/// </summary>
public interface ICreditRule
{
    /// <summary>
    /// Evaluates the rule against the customer's data.
    /// </summary>
    /// <param name="customer">The customer to evaluate.</param>
    /// <param name="rejectionReason">An output parameter that will contain the reason for rejection if the rule fails.</param>
    /// <returns>True if the rule passes, false otherwise.</returns>
    bool Evaluate(Customer customer, out string rejectionReason);
}
