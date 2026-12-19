
using Expenses.Core.Models;
using Expenses.Core.Storage;

namespace Expenses.Core.Services;

public class ExpenseManager
{
    private readonly IExpenseStorage _storage;
    private readonly List<Expense> _expenses;

    public ExpenseManager(IExpenseStorage storage)
    {
        _storage = storage;
        _expenses = storage.Load();
    }

    public void Add(Expense expense)
    {
        if (expense.Amount <= 0)
            throw new ArgumentException("Сумма должна быть больше нуля.");

        if (string.IsNullOrWhiteSpace(expense.Category))
            throw new ArgumentException("Категория не может быть пустой.");

        expense.Id = _expenses.Count == 0
            ? 1
            : _expenses.Max(e => e.Id) + 1;

        _expenses.Add(expense);
        _storage.Save(_expenses);
    }

    public List<Expense> GetAll()
    {
        return _expenses.ToList();
    }

    public decimal GetTotal(DateTime start, DateTime end)
    {
        return _expenses
            .Where(e => e.Date.Date >= start.Date &&
                        e.Date.Date <= end.Date)
            .Sum(e => e.Amount);
    }

    public Dictionary<string, decimal> GetTopCategories()
    {
        return _expenses
            .GroupBy(e => e.Category)
            .Select(g => new
            {
                Category = g.Key,
                Total = g.Sum(e => e.Amount)
            })
            .OrderByDescending(g => g.Total)
            .ToDictionary(g => g.Category, g => g.Total);
    }

    public List<Expense> GetByPeriod(DateTime start, DateTime end)
    {
        return _expenses
            .Where(e => e.Date.Date >= start.Date &&
                        e.Date.Date <= end.Date)
            .OrderBy(e => e.Date)
            .ToList();
    }
}
