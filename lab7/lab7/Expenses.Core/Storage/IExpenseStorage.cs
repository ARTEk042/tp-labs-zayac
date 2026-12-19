
using Expenses.Core.Models;

namespace Expenses.Core.Storage;

public interface IExpenseStorage
{
    List<Expense> Load();
    void Save(List<Expense> expenses);
}
