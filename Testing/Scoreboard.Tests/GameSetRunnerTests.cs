using FluentAssertions;
using Scoreboard.Scheduling;

namespace Scoreboard.Tests;

public class GameSetRunnerTests
{
    private static Game CreateGame(DateTime endTime)
    {
        var game = new Game();
        game.Periods.Add(new GamePeriod
        {
            Name = "Period 1",
            StartTime = endTime.AddMinutes(-10),
            EndTime = endTime
        });
        return game;
    }

    private static GameList CreateGames(params DateTime[] endTimes)
    {
        var games = new GameList();
        foreach (DateTime endTime in endTimes)
        {
            games.Add(CreateGame(endTime));
        }
        return games;
    }

    [Fact]
    public void Next_ReturnsFollowingGame()
    {
        GameList games = CreateGames(DateTime.Now, DateTime.Now.AddHours(1));
        var runner = new GameSetRunner();

        runner.Next(games, 0).Should().BeSameAs(games[1]);
    }

    [Fact]
    public void Next_AtLastGame_ReturnsNull()
    {
        GameList games = CreateGames(DateTime.Now);
        var runner = new GameSetRunner();

        runner.Next(games, 0).Should().BeNull();
    }

    [Fact]
    public void SelectIndex_SkipsGamesThatHaveAlreadyEnded()
    {
        DateTime now = new DateTime(2026, 1, 2, 10, 0, 0);
        GameList games = CreateGames(now.AddMinutes(-1), now.AddMinutes(-1), now.AddMinutes(5));
        var runner = new GameSetRunner();

        runner.SelectIndex(games, 0, now).Should().Be(2);
    }

    [Fact]
    public void SelectIndex_StartsAtRequestedIndex()
    {
        DateTime now = new DateTime(2026, 1, 2, 10, 0, 0);
        GameList games = CreateGames(now.AddMinutes(5), now.AddMinutes(6));
        var runner = new GameSetRunner();

        runner.SelectIndex(games, 1, now).Should().Be(1);
    }

    [Fact]
    public void SelectIndex_WhenAllGamesEnded_ReturnsCount()
    {
        DateTime now = new DateTime(2026, 1, 2, 10, 0, 0);
        GameList games = CreateGames(now.AddMinutes(-1), now.AddMinutes(-2));
        var runner = new GameSetRunner();

        runner.SelectIndex(games, 0, now).Should().Be(games.Count);
    }
}
