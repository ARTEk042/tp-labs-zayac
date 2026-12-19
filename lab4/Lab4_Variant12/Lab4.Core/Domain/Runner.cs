namespace Lab4.Core.Domain;

public class Runner : Athlete
{
    private readonly double _runningTime;

    public Runner(string name, int age, double runningTime) : base(name, age)
    {
        if (!double.IsFinite(runningTime) || runningTime <= 0)
            throw new ArgumentOutOfRangeException(nameof(runningTime), "Время должно быть положительным.");
        _runningTime = runningTime;
    }

    public override double Result => _runningTime;
    public override string GetDiscipline() => "Бегун";
    public override string ToString() => $"{base.ToString()} (бег)";
}
