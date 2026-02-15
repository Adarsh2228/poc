using CreditRuleEngine.Core.Interfaces;
using CreditRuleEngine.Core.Models;
using CreditRuleEngine.Core.Rules;
using System.Collections.Generic;

namespace CreditRuleEngine.Core;

/// <summary>
/// The main engine that processes credit evaluation rules.
/// </summary>
public class CreditEngine
{
    private readonly IEnumerable<ICreditRule> _rules;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreditEngine"/> class.
    /// In a real-world application using Dependency Injection, you would inject
    /// IEnumerable<ICreditRule> into this constructor.
    /// For this example, we manually create the rules.
    /// </summary>
    public CreditEngine()
    {
        _rules = new List<ICreditRule>
        {
            new MinimumCreditScoreRule(),
            new MinimumIncomeRule(),
            new NoCheckBouncesRule()
            // To add a new rule, you would just instantiate it here.
        };
    }

    /// <summary>
    /// Evaluates a customer against all the rules in the engine.
    /// </summary>
    /// <param name="customer">The customer to evaluate.</param>
    /// <returns>A CreditResult object with the outcome.</returns>
    public CreditResult Evaluate(Customer customer)
    {
        var result = new CreditResult();

        foreach (var rule in _rules)
        {
            if (!rule.Evaluate(customer, out var reason))
            {
                result.IsApproved = false;
                result.RejectionReasons.Add(reason);
            }
        }

        return result;
    }
}
