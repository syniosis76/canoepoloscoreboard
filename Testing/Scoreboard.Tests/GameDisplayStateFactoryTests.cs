using FluentAssertions;
using Scoreboard.Contracts;
using Scoreboard.Presentation;

namespace Scoreboard.Tests;

public class GameDisplayStateFactoryTests
{
    private sealed class FakeGameContext : IGameContext
    {
        public TimeSpan? TimeRemaining => TimeSpan.FromMinutes(1);

        public int ShotTime => 30;

        public int ShotDisplayTime => 27;

        public bool ShowShotClock => true;

        public bool StartPaused => false;

        public void Pause()
        {
        }
    }

    private static Game CreateActiveGame()
    {
        var game = new Game
        {
            Team1 = "Alpha",
            Team2 = "Beta",
            Team1Score = 2,
            Team2Score = 1
        };

        DateTime now = DateTime.Now;
        game.Periods.Add(new GamePeriod
        {
            Name = "Period 1",
            StartTime = now.AddMinutes(-1),
            EndTime = now.AddMinutes(1)
        });
        game.Periods.SetFirstPeriod();
        game.Periods.CurrentPeriod.UpdatePeriod(now);
        return game;
    }

    [Fact]
    public void Create_CopiesTeamsAndScores()
    {
        Game game = CreateActiveGame();

        GameDisplayState state = GameDisplayStateFactory.Create(game, new FakeGameContext());

        state.Team1.Should().Be("Alpha");
        state.Team2.Should().Be("Beta");
        state.Team1Score.Should().Be(2);
        state.Team2Score.Should().Be(1);
    }

    [Fact]
    public void Create_CopiesPeriodAndShotClockState()
    {
        Game game = CreateActiveGame();

        GameDisplayState state = GameDisplayStateFactory.Create(game, new FakeGameContext());

        state.Period.Should().Be(1);
        state.PeriodIsActive.Should().BeTrue();
        state.ShotClockDisplayTime.Should().Be(27);
        state.ShowShotClock.Should().BeTrue();
        state.MainTimeRemaining.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void Create_WithoutPeriod_LeavesPeriodIdle()
    {
        var game = new Game { Team1 = "Alpha", Team2 = "Beta" };

        GameDisplayState state = GameDisplayStateFactory.Create(game, new FakeGameContext());

        state.Period.Should().Be(0);
        state.PeriodIsActive.Should().BeFalse();
        state.MainTimeRemaining.Should().BeEmpty();
    }
}
