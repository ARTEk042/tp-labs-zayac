
using Expenses.Core.Models;
using Expenses.Core.Services;
using Expenses.Core.Storage;

IExpenseStorage storage = new FileExpenseStorage("expenses.csv");
ExpenseManager manager = new ExpenseManager(storage);

while (true)
{
    Console.WriteLine("\n=== УЧЁТ РАСХОДОВ ===");
    Console.WriteLine("1. Добавить расход");
    Console.WriteLine("2. Показать все расходы");
    Console.WriteLine("3. Итог за период");
    Console.WriteLine("4. Топ категорий");
    Console.WriteLine("5. Расходы за период");
    Console.WriteLine("0. Выход");
    Console.Write("Выберите действие: ");

    string? choice = Console.ReadLine();

    try
    {
        switch (choice)
        {
            case "1":
                Console.Write("Категория: ");
                string category = Console.ReadLine() ?? "";

                Console.Write("Описание: ");
                string description = Console.ReadLine() ?? "";

                Console.Write("Сумма: ");
                decimal amount = decimal.Parse(Console.ReadLine()!);

                Console.Write("Дата (дд.мм.гггг): ");
                DateTime date = DateTime.Parse(Console.ReadLine()!);

                manager.Add(new Expense
                {
                    Category = category,
                    Description = description,
                    Amount = amount,
                    Date = date
                });

                Console.WriteLine("Расход добавлен!");
                break;

            case "2":
                foreach (var expense in manager.GetAll())
                {
                    Console.WriteLine(
                        $"{expense.Id} | {expense.Date:dd.MM.yyyy} | " +
                        $"{expense.Category} | {expense.Description} | " +
                        $"{expense.Amount:F2}");
                }
                break;

            case "3":
                Console.Write("Начальная дата: ");
                DateTime start = DateTime.Parse(Console.ReadLine()!);

                Console.Write("Конечная дата: ");
                DateTime end = DateTime.Parse(Console.ReadLine()!);

                Console.WriteLine($"Итого: {manager.GetTotal(start, end):F2}");
                break;

            case "4":
                foreach (var item in manager.GetTopCategories())
                    Console.WriteLine($"{item.Key}: {item.Value:F2}");
                break;

            case "5":
                Console.Write("Начальная дата: ");
                DateTime from = DateTime.Parse(Console.ReadLine()!);

                Console.Write("Конечная дата: ");
                DateTime to = DateTime.Parse(Console.ReadLine()!);

                foreach (var expense in manager.GetByPeriod(from, to))
                    Console.WriteLine(
                        $"{expense.Date:dd.MM.yyyy} | {expense.Category} | " +
                        $"{expense.Description} | {expense.Amount:F2}");
                break;

            case "0":
                return;

            default:
                Console.WriteLine("Неверный пункт меню.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Ошибка: {ex.Message}");
    }
}
