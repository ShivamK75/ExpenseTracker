namespace ExpenseTracker.Models;

public class ExpenseItem
{
    public DateTime Date { get; set; }

    public string Category { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal Amount { get; set; }
}
 