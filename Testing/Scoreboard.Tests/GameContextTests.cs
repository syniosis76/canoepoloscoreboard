using FluentAssertions;
using Scoreboard.Contracts;

namespace Scoreboard.Tests;

public class GameContextTests
{
    private sealed class FakeGameContext : IGameContext
    {
        public TimeSpan? TimeRemaining { get; set; }

        public int ShotTime { get; set; }

        public int ShotDisplayTime { get; set; }

        public bool ShowShotClock { get; set; }

        public bool StartPaused { get; set; }

        public bool Paused { get; private set; }

        public void Pause() => Paused = true;
    }

    [Fact]
    public void MainTimeRemaining_UsesContext()
    {
        var game = new Game { Team1 = "Team A", Team2 = "Team B" };
        game.Context = new FakeGameContext { TimeRemaining = TimeSpan.FromSeconds(90) };

        game.MainTimeRemaining.Should().Be(TimeSpan.FromSeconds(90));
    }

    [Fact]
    public void MainTimeRemaining_WithoutContext_IsNull()
    {
        var game = new Game { Team1 = "Team A", Team2 = "Team B" };

        game.MainTimeRemaining.Should().BeNull();
    }

    [Fact]
    public void ToJson_UsesContextShotClock()
    {
        var game = new Game { Team1 = "Team A", Team2 = "Team B" };
        game.Context = new FakeGameContext { ShotTime = 45, ShotDisplayTime = 45, ShowShotClock = true };

        var json = game.ToJson();

        json.Should().Contain("\"shotClockTime\": \"45\"");
        json.Should().Contain("\"shotClockDisplayTime\": \"45\"");
        json.Should().Contain("\"showShotClock\": \"1\"");
    }
}
