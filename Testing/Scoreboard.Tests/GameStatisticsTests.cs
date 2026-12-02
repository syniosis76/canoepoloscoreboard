using FluentAssertions;
using Scoreboard.Presentation;

namespace Scoreboard.Tests;

public class GameStatisticsTests
{
    private static Game CreateGame(string team1, string team2, string pool = "")
    {
        return new Game { Team1 = team1, Team2 = team2, Pool = pool };
    }

    private static void SetStartTime(Game game, DateTime startTime)
    {
        game.Periods.Add(new GamePeriod
        {
            Name = "Period 1",
            StartTime = startTime,
            EndTime = startTime.AddMinutes(10)
        });
    }

    [Fact]
    public void VersesTeamName_JoinsWithSeparator()
    {
        GameStatistics.VersesTeamName("A", "B").Should().Be("A - B");
    }

    [Fact]
    public void CalculateTopGoalScorers_CountsGoalsPerPlayerAndTeam()
    {
        var game = CreateGame("Alpha", "Beta");
        game.LogEvent("Goal", "Alpha", "Sam", apply: false);
        game.LogEvent("Goal", "Alpha", "Sam", apply: false);
        game.LogEvent("Goal", "Beta", "Kim", apply: false);
        game.LogEvent("No Goal", "Alpha", null, apply: false);

        string result = GameStatistics.CalculateTopGoalScorers(new[] { game });

        result.Should().Contain("Top Players");
        result.Should().Contain("Sam\t2");
        result.Should().Contain("Kim\t0");
        result.Should().Contain("Alpha\t2");
        result.Should().Contain("Beta\t0");
    }

    [Fact]
    public void CalculateTopGoalScorers_WithNoGoals_ReportsNone()
    {
        string result = GameStatistics.CalculateTopGoalScorers(new[] { CreateGame("Alpha", "Beta") });

        result.Should().Contain("No goals have been recorded against players.");
    }

    [Fact]
    public void CalculateStatistics_WithNoCompletedGames_ReportsNone()
    {
        string result = GameStatistics.CalculateStatistics(new[] { CreateGame("Alpha", "Beta") }, 3, 1, 0);

        result.Should().Contain("No games have completed.");
    }

    [Fact]
    public void CalculateStatistics_CompletedGame_ShowsPoolAndPoints()
    {
        var game = CreateGame("Alpha", "Beta", "Group A");
        game.Team1Score = 5;
        game.Team2Score = 2;
        game.Result = GameResult.Team1;

        string result = GameStatistics.CalculateStatistics(new[] { game }, 3, 1, 0);

        result.Should().Contain("<b>Pool: Group A");
        result.Should().Contain("Alpha\t3");
        result.Should().Contain("Beta\t0");
        result.Should().Contain("P: Competition Points");
    }

    [Fact]
    public void ResultsText_ListsEachGame()
    {
        var game = CreateGame("Alpha", "Beta", "Group A");
        SetStartTime(game, new DateTime(2026, 1, 2, 9, 30, 0));
        game.Team1Score = 4;
        game.Team2Score = 1;

        string result = GameStatistics.ResultsText(new[] { game });

        result.Should().Contain("Time\tTeam 1\tScore\tTeam 2\tScore\tGroup");
        result.Should().Contain("09:30\tAlpha\t4\tBeta\t1\tGroup A");
    }

    [Fact]
    public void LogText_IncludesGameHeaderAndEvents()
    {
        var game = CreateGame("Alpha", "Beta", "Group A");
        SetStartTime(game, new DateTime(2026, 1, 2, 9, 30, 0));
        game.LogEvent("Goal", "Alpha", "Sam", apply: false);

        string result = GameStatistics.LogText(new[] { game });

        result.Should().Contain("09:30\tStart Game");
        result.Should().Contain("Alpha vs Beta (Group A)");
        result.Should().Contain("Goal");
    }
}
