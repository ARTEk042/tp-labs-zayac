namespace Lab4.Core.Domain;

public class Competition
{
    private readonly List<Athlete> _athletes = new();

    public string Name { get; }
    public IReadOnlyList<Athlete> Athletes => _athletes.AsReadOnly();

    public Competition(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Название соревнования не может быть пустым.", nameof(name));
        Name = name;
    }

    public void AddAthlete(Athlete athlete)
    {
        if (athlete is null)
            throw new ArgumentException("Спортсмен не может быть null.", nameof(athlete));
        _athletes.Add(athlete);
    }

    // Меньшее время означает лучший результат.
    public List<Athlete> GetLeaderboard()
        => _athletes.OrderBy(athlete => athlete.Result).ToList();

    public Athlete? GetWinner()
        => _athletes.OrderBy(athlete => athlete.Result).FirstOrDefault();
}
