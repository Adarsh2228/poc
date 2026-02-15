namespace CreditRuleEngine.Core.Models;

/// <summary>
/// Represents the customer data required for credit evaluation.
/// This is a simple Plain Old CLR Object (POCO) with properties.
/// </summary>
public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int CreditScore { get; set; }
    public decimal AnnualIncome { get; set; }
    public decimal PassiveIncome { get; set; }
    public int PastCheckBounces { get; set; }
}
