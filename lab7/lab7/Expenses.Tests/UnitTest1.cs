
using Expenses.Core.Models;
using Expenses.Core.Services;
using Expenses.Core.Storage;

namespace Expenses.Tests;

public class ExpenseManagerTests
{
    [Fact]
    public void AddExpense_ShouldSaveExpense()
    {
        var storage = new MemoryExpenseStorage();
        var manager = new ExpenseManager(storage);

        manager.Add(new Expense
        {
            Category = "Еда",
            Description = "Продукты",
            Amount = 500,
            Date = new DateTime(2026, 12, 1)
        });

        Assert.Single(manager.GetAll());
    }

    [Fact]
    public void AddExpense_ShouldAssignId()
    {
        var manager = new ExpenseManager(new MemoryExpenseStorage());

        manager.Add(new Expense
        {
            Category = "Транспорт",
            Amount = 200,
            Date = DateTime.Today
        });

        Assert.Equal(1, manager.GetAll()[0].Id);
    }

    [Fact]
    public void AddExpense_ShouldRejectNegativeAmount()
    {
        var manager = new ExpenseManager(new MemoryExpenseStorage());

        Assert.Throws<ArgumentException>(() =>
            manager.Add(new Expense
            {
                Category = "Еда",
                Amount = -100,
                Date = DateTime.Today
            }));
    }

    [Fact]
    public void AddExpense_ShouldRejectEmptyCategory()
    {
        var manager = new ExpenseManager(new MemoryExpenseStorage());

        Assert.Throws<ArgumentException>(() =>
            manager.Add(new Expense
            {
                Category = "",
                Amount = 100,
                Date = DateTime.Today
            }));
    }

    [Fact]
    public void GetTotal_ShouldCalculateExpensesForPeriod()
    {
        var manager = new ExpenseManager(new MemoryExpenseStorage());

        manager.Add(new Expense
        {
            Category = "Еда",
            Amount = 500,
            Date = new DateTime(2026, 12, 5)
        });

        manager.Add(new Expense
        {
            Category = "Транспорт",
            Amount = 200,
            Date = new DateTime(2026, 12, 10)
        });

        decimal total = manager.GetTotal(
            new DateTime(2026, 12, 1),
            new DateTime(2026, 12, 7));

        Assert.Equal(500, total);
    }

    [Fact]
    public void GetByPeriod_ShouldReturnOnlyMatchingExpenses()
    {
        var manager = new ExpenseManager(new MemoryExpenseStorage());

        manager.Add(new Expense
        {
            Category = "Еда",
            Amount = 300,
            Date = new DateTime(2026, 12, 5)
        });

        manager.Add(new Expense
        {
            Category = "Транспорт",
            Amount = 150,
            Date = new DateTime(2026, 12, 15)
        });

        var result = manager.GetByPeriod(
            new DateTime(2026, 12, 1),
            new DateTime(2026, 12, 10));

        Assert.Single(result);
        Assert.Equal("Еда", result[0].Category);
    }

    [Fact]
    public void GetTopCategories_ShouldSortByTotal()
    {
        var manager = new ExpenseManager(new MemoryExpenseStorage());

        manager.Add(new Expense
        {
            Category = "Еда",
            Amount = 500,
            Date = DateTime.Today
        });

        manager.Add(new Expense
        {
            Category = "Транспорт",
            Amount = 200,
            Date = DateTime.Today
        });

        manager.Add(new Expense
        {
            Category = "Еда",
            Amount = 300,
            Date = DateTime.Today
        });

        var result = manager.GetTopCategories();

        Assert.Equal(800, result["Еда"]);
        Assert.Equal(200, result["Транспорт"]);
        Assert.Equal("Еда", result.First().Key);
    }

    [Fact]
    public void GetAll_ShouldReturnAllExpenses()
    {
        var manager = new ExpenseManager(new MemoryExpenseStorage());

        manager.Add(new Expense
        {
            Category = "Еда",
            Amount = 400,
            Date = DateTime.Today
        });

        manager.Add(new Expense
        {
            Category = "Развлечения",
            Amount = 600,
            Date = DateTime.Today
        });

        Assert.Equal(2, manager.GetAll().Count);
    }
}
