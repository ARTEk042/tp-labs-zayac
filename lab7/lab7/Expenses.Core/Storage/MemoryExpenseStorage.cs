
using Expenses.Core.Models;

namespace Expenses.Core.Storage;

public class MemoryExpenseStorage : IExpenseStorage
{
    private List<Expense> _expenses = new();

    public List<Expense> Load()
    {
        return _expenses.ToList();
    }

    public void Save(List<Expense> expenses)
    {
        _expenses = expenses.ToList();
    }
}
