using CreditRuleEngine.Core;
using CreditRuleEngine.Core.Models;
using System;

// This is the consumer application that demonstrates how to use the CreditRuleEngine.Core package.
var engine = new CreditEngine();
var customer = new Customer();

Console.WriteLine("--- Credit Evaluation Application ---");
Console.WriteLine("Please enter the applicant's details.");

// --- Data Input ---
Console.Write("Name: ");
customer.Name = Console.ReadLine() ?? string.Empty;

customer.CreditScore = GetInt("Credit Score (e.g., 600): ");
customer.AnnualIncome = GetDecimal("Annual Salary (e.g., 50000): ");
customer.PassiveIncome = GetDecimal("Other Monthly Passive Income (e.g., 500): ");
customer.PastCheckBounces = GetInt("Number of bounced checks in the past year: ");

// --- Evaluation ---
Console.WriteLine("\nEvaluating application...");
CreditResult result = engine.Evaluate(customer);

// --- Output ---
if (result.IsApproved)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("\n--- RESULT: APPROVED ---");
    Console.WriteLine($"Congratulations {customer.Name}, your application has been approved.");
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("\n--- RESULT: REJECTED ---");
    Console.WriteLine($"Sorry {customer.Name}, your application could not be approved for the following reasons:");
    foreach (var reason in result.RejectionReasons)
    {
        Console.WriteLine($"- {reason}");
    }
}

Console.ResetColor();
Console.WriteLine("\nPress any key to exit.");
Console.ReadKey();


// --- Helper functions for safe input ---

static int GetInt(string prompt)
{
    int value;
    Console.Write(prompt);
    while (!int.TryParse(Console.ReadLine(), out value))
    {
        Console.Write("Invalid input. Please enter a whole number: ");
    }
    return value;
}

static decimal GetDecimal(string prompt)
{
    decimal value;
    Console.Write(prompt);
    while (!decimal.TryParse(Console.ReadLine(), out value))
    {
        Console.Write("Invalid input. Please enter a number: ");
    }
    return value;
}

