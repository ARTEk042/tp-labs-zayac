namespace Lab4.Core.Domain;

public class Triathlete : Athlete
{
    private readonly double _runningTime;
    private readonly double _swimmingTime;
    private readonly double _cyclingTime;

    public Triathlete(string name, int age, double runningTime,
        double swimmingTime, double cyclingTime) : base(name, age)
    {
        if (!double.IsFinite(runningTime) || !double.IsFinite(swimmingTime)
            || !double.IsFinite(cyclingTime)
            || runningTime <= 0 || swimmingTime <= 0 || cyclingTime <= 0)
            throw new ArgumentOutOfRangeException(nameof(runningTime),
                "Время каждой дисциплины должно быть положительным.");

        _runningTime = runningTime;
        _swimmingTime = swimmingTime;
        _cyclingTime = cyclingTime;
    }

    public override double Result => _runningTime + _swimmingTime + _cyclingTime;
    public override string GetDiscipline() => "Многоборец";
    public override string ToString() => $"{base.ToString()} (три дисциплины)";
}
