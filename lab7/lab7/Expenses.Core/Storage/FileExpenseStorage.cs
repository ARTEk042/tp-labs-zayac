using CsvHelper;
using Expenses.Core.Models;

namespace Expenses.Core.Storage;

public class FileExpenseStorage : IExpenseStorage
{
    private readonly string _filePath;

    public FileExpenseStorage(string filePath)
    {
        _filePath = filePath;
    }

    public List<Expense> Load()
    {
        if (!File.Exists(_filePath))
            return new List<Expense>();

        using var reader = new StreamReader(_filePath);
        using var csv = CsvReader.Create(reader);

        return csv.GetRecords<Expense>().ToList();
    }

    public void Save(List<Expense> expenses)
    {
        using var writer = new StreamWriter(_filePath);
        using var csv = CsvWriter.Create(writer);

        csv.WriteRecords(expenses);
    }
}