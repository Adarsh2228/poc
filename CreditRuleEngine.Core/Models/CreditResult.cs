namespace CreditRuleEngine.Core.Models;

/// <summary>
/// Represents the outcome of a credit rule evaluation.
/// </summary>
public class CreditResult
{
    /// <summary>
    /// Gets or sets a value indicating whether the credit application is approved.
    /// Defaults to true and is set to false if any rule fails.
    /// </summary>
    public bool IsApproved { get; set; } = true;

    /// <summary>
    /// A list of reasons why the application was rejected.
    /// This list will be populated with messages from any rules that fail.
    /// </summary>
    public List<string> RejectionReasons { get; set; } = new List<string>();
}
