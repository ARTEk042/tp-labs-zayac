namespace Lab4.Core.Domain;

public abstract class Athlete
{
    public string Name { get; }
    public int Age { get; }
    public abstract double Result { get; }

    protected Athlete(string name, int age)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Имя не может быть пустым.", nameof(name));

        if (age <= 0 || age > 120)
            throw new ArgumentOutOfRangeException(nameof(age), "Возраст должен быть от 1 до 120.");

        Name = name;
        Age = age;
    }

    public abstract string GetDiscipline();

    public override string ToString()
        => $"{GetDiscipline()}: {Name}, {Age} лет, результат: {Result:F2} сек.";
}
