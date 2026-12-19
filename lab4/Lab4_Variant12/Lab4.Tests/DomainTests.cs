using Xunit;
using Lab4.Core.Domain;

namespace Lab4.Tests;

public class DomainTests
{
    [Fact]
    public void Runner_ValidData_StoresNameAgeAndResult()
    {
        // Arrange
        var runner = new Runner("Михаил", 22, 11.98);
        // Act
        // Assert
        Assert.Equal("Михаил", runner.Name);
        Assert.Equal(22, runner.Age);
        Assert.Equal(11.98, runner.Result, 2);
        Assert.Equal("Бегун", runner.GetDiscipline());
    }

    [Fact]
    public void Swimmer_ValidData_ReturnsSwimmingTime()
    {
        // Arrange
        var swimmer = new Swimmer("Анна", 19, 58.30);
        // Act
        double actual = swimmer.Result;
        // Assert
        Assert.Equal(58.30, actual, 2);
        Assert.Equal("Пловец", swimmer.GetDiscipline());
    }

    [Fact]
    public void Triathlete_ValidData_ReturnsSumOfThreeDisciplines()
    {
        // Arrange
        var athlete = new Triathlete("Дмитрий", 23, 65.20, 72.40, 47.80);
        // Act
        double actual = athlete.Result;
        // Assert
        Assert.Equal(185.40, actual, 2);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Athlete_EmptyName_Throws(string name)
    {
        // Arrange + Act + Assert
        Assert.Throws<ArgumentException>(() => new Runner(name, 20, 12.0));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(121)]
    public void Athlete_AgeOutsideRange_Throws(int age)
    {
        // Arrange + Act + Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => new Runner("Иван", age, 12.0));
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(-1.0)]
    public void Runner_NonPositiveTime_Throws(double time)
    {
        // Arrange + Act + Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => new Runner("Иван", 20, time));
    }

    [Fact]
    public void Swimmer_NonPositiveTime_Throws()
    {
        // Arrange
        // Act + Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => new Swimmer("Анна", 19, 0));
    }

    [Fact]
    public void Triathlete_OneInvalidDisciplineTime_Throws()
    {
        // Arrange
        // Act + Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => new Triathlete("Дмитрий", 23, 10, -1, 20));
    }

    [Fact]
    public void Competition_ValidName_CreatesEmptyCompetition()
    {
        // Arrange
        var competition = new Competition("Чемпионат");
        // Act
        // Assert
        Assert.Equal("Чемпионат", competition.Name);
        Assert.Empty(competition.Athletes);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Competition_EmptyName_Throws(string name)
    {
        // Arrange + Act + Assert
        Assert.Throws<ArgumentException>(() => new Competition(name));
    }

    [Fact]
    public void Competition_AddAthlete_ChangesAthleteCollection()
    {
        // Arrange
        var competition = new Competition("Чемпионат");
        var runner = new Runner("Михаил", 22, 11.98);
        // Act
        competition.AddAthlete(runner);
        // Assert
        Assert.Single(competition.Athletes);
        Assert.Same(runner, competition.Athletes[0]);
    }

    [Fact]
    public void Competition_AddNullAthlete_Throws()
    {
        // Arrange
        var competition = new Competition("Чемпионат");
        // Act + Assert
        Assert.Throws<ArgumentException>(() => competition.AddAthlete(null!));
    }

    [Fact]
    public void Competition_GetLeaderboard_SortsByAscendingResult()
    {
        // Arrange
        var competition = new Competition("Чемпионат");
        var slower = new Runner("Александр", 20, 12.45);
        var faster = new Runner("Михаил", 22, 11.98);
        var swimmer = new Swimmer("Анна", 19, 58.30);
        competition.AddAthlete(slower);
        competition.AddAthlete(swimmer);
        competition.AddAthlete(faster);
        // Act
        var leaderboard = competition.GetLeaderboard();
        // Assert
        Assert.Equal(new Athlete[] { faster, slower, swimmer }, leaderboard);
    }

    [Fact]
    public void Competition_GetWinner_WhenAthletesExist_ReturnsFastestAthlete()
    {
        // Arrange
        var competition = new Competition("Чемпионат");
        var slower = new Runner("Александр", 20, 12.45);
        var faster = new Runner("Михаил", 22, 11.98);
        competition.AddAthlete(slower);
        competition.AddAthlete(faster);
        // Act
        Athlete? winner = competition.GetWinner();
        // Assert
        Assert.Same(faster, winner);
    }

    [Fact]
    public void Competition_GetWinner_WhenEmpty_ReturnsNull()
    {
        // Arrange
        var competition = new Competition("Чемпионат");
        // Act
        Athlete? winner = competition.GetWinner();
        // Assert
        Assert.Null(winner);
    }

    [Fact]
    public void Competition_GetLeaderboard_DoesNotChangeOriginalCollectionOrder()
    {
        // Arrange
        var competition = new Competition("Чемпионат");
        var firstAdded = new Runner("Первый", 20, 15);
        var secondAdded = new Runner("Второй", 20, 10);
        competition.AddAthlete(firstAdded);
        competition.AddAthlete(secondAdded);
        // Act
        var leaderboard = competition.GetLeaderboard();
        // Assert
        Assert.Same(firstAdded, competition.Athletes[0]);
        Assert.Same(secondAdded, competition.Athletes[1]);
        Assert.Same(secondAdded, leaderboard[0]);
    }
}
