namespace Lab4.Core.Domain;

public class Swimmer : Athlete
{
    private readonly double _swimmingTime;

    public Swimmer(string name, int age, double swimmingTime) : base(name, age)
    {
        if (!double.IsFinite(swimmingTime) || swimmingTime <= 0)
            throw new ArgumentOutOfRangeException(nameof(swimmingTime), "Время должно быть положительным.");
        _swimmingTime = swimmingTime;
    }

    public override double Result => _swimmingTime;
    public override string GetDiscipline() => "Пловец";
    public override string ToString() => $"{base.ToString()} (плавание)";
}
