using CsvHelper;

namespace Expenses.Core.Models;

[CsvRecord]
public partial class Expense
{
    public int Id { get; set; }
    public string Category { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
}