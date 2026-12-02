using System.Collections.Generic;
using FluentAssertions;
using Scoreboard.Gameplay;

namespace Scoreboard.Tests;

public class GameRuntimeTests
{
    private static DateTime Now => DateTime.Now;

    private static Game CreateGame(DateTime start, DateTime end)
    {
        var game = new Game();
        game.Periods.Add(new GamePeriod { Name = "Period 1", StartTime = start, EndTime = end });
        game.Periods.SetFirstPeriod();
        return game;
    }

    private static Card CreateCard(int time)
    {
        return new Card(time, new GameEvent(Now, "Green Card", "Alpha", "Sam", null));
    }

    [Fact]
    public void Tick_WithNoCurrentPeriod_ReturnsNone()
    {
        var game = new Game();
        var runtime = new GameRuntime(new ShotClock(60));

        GameTickResult result = runtime.Tick(game, Now, new List<Card>(), new List<Card>());

        result.Outcome.Should().Be(GameTickOutcome.None);
        result.ShotClockChanged.Should().BeFalse();
    }

    [Fact]
    public void Tick_WhileActive_CountsDownRunningShotClock()
    {
        Game game = CreateGame(Now.AddMinutes(-1), Now.AddMinutes(1));
        var clock = new ShotClock(60);
        clock.SetTime(10);
        clock.SetRunning(true);
        var runtime = new GameRuntime(clock);

        GameTickResult result = runtime.Tick(game, Now, new List<Card>(), new List<Card>());

        clock.Time.Should().Be(9);
        result.ShotClockChanged.Should().BeTrue();
        result.Outcome.Should().Be(GameTickOutcome.None);
    }

    [Fact]
    public void Tick_WhileShotClockStopped_DoesNotChangeShotClock()
    {
        Game game = CreateGame(Now.AddMinutes(-1), Now.AddMinutes(1));
        var clock = new ShotClock(60);
        clock.SetTime(10);
        var runtime = new GameRuntime(clock);

        GameTickResult result = runtime.Tick(game, Now, new List<Card>(), new List<Card>());

        clock.Time.Should().Be(10);
        result.ShotClockChanged.Should().BeFalse();
    }

    [Fact]
    public void Tick_WhileActive_CountsDownCards()
    {
        Game game = CreateGame(Now.AddMinutes(-1), Now.AddMinutes(1));
        var runtime = new GameRuntime(new ShotClock(60));
        var cards = new List<Card> { CreateCard(2) };

        runtime.Tick(game, Now, cards, new List<Card>());

        cards[0].Time.Should().Be(1);
    }

    [Fact]
    public void Tick_WhilePending_DoesNotCountDownCards()
    {
        Game game = CreateGame(Now.AddMinutes(1), Now.AddMinutes(2));
        var runtime = new GameRuntime(new ShotClock(60));
        var cards = new List<Card> { CreateCard(2) };

        runtime.Tick(game, Now, cards, new List<Card>());

        cards[0].Time.Should().Be(2);
    }

    [Fact]
    public void Tick_AtPeriodEnd_ReturnsPeriodEnded()
    {
        var game = new Game();
        game.Periods.Add(new GamePeriod { Name = "Period 1", StartTime = Now.AddMinutes(-2), EndTime = Now.AddMinutes(-1) });
        game.Periods.Add(new GamePeriod { Name = "Period 2", StartTime = Now.AddMinutes(1), EndTime = Now.AddMinutes(2) });
        game.Periods.SetFirstPeriod();
        var runtime = new GameRuntime(new ShotClock(60));

        GameTickResult result = runtime.Tick(game, Now, new List<Card>(), new List<Card>());

        result.Outcome.Should().Be(GameTickOutcome.PeriodEnded);
    }

    [Fact]
    public void Tick_AtFinalPeriodEnd_ReturnsGameEnded()
    {
        Game game = CreateGame(Now.AddMinutes(-2), Now.AddMinutes(-1));
        var runtime = new GameRuntime(new ShotClock(60));

        GameTickResult result = runtime.Tick(game, Now, new List<Card>(), new List<Card>());

        result.Outcome.Should().Be(GameTickOutcome.GameEnded);
    }

    [Fact]
    public void Tick_WhenShotClockReachesZero_StopsAndReportsExpiry()
    {
        Game game = CreateGame(Now.AddMinutes(-1), Now.AddMinutes(1));
        var clock = new ShotClock(60);
        clock.SetTime(1);
        clock.SetRunning(true);
        var runtime = new GameRuntime(clock);

        GameTickResult result = runtime.Tick(game, Now, new List<Card>(), new List<Card>());

        clock.Time.Should().Be(0);
        clock.IsRunning.Should().BeFalse();
        result.ShotClockExpired.Should().BeTrue();
    }

    [Fact]
    public void Tick_InFinalSeconds_ReportsBeep()
    {
        Game game = CreateGame(Now.AddMinutes(-1), Now.AddSeconds(3));
        var runtime = new GameRuntime(new ShotClock(60));

        GameTickResult result = runtime.Tick(game, Now, new List<Card>(), new List<Card>());

        result.Beep.Should().BeTrue();
        result.LongBeep.Should().BeFalse();
    }

    [Fact]
    public void Tick_OnFinalSecond_ReportsLongBeep()
    {
        Game game = CreateGame(Now.AddMinutes(-1), Now.AddMilliseconds(500));
        var runtime = new GameRuntime(new ShotClock(60));

        GameTickResult result = runtime.Tick(game, Now, new List<Card>(), new List<Card>());

        result.Beep.Should().BeTrue();
        result.LongBeep.Should().BeTrue();
    }
}
