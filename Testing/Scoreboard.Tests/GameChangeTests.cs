using FluentAssertions;

namespace Scoreboard.Tests;

public class GameChangeTests
{
    [Fact]
    public void LogEvent_RaisesSavedAndTourneyApplyRequested()
    {
        var game = new Game { Team1 = "Team A", Team2 = "Team B" };
        var saved = 0;
        var applied = 0;
        game.Saved += (_, _) => saved++;
        game.TourneyApplyRequested += (_, _) => applied++;

        game.LogEvent("Goal", "Team A", "7", "note");

        saved.Should().Be(1);
        applied.Should().Be(1);
    }

    [Fact]
    public void LogEvent_WhenApplyFalse_DoesNotRequestTourneyApply()
    {
        var game = new Game { Team1 = "Team A", Team2 = "Team B" };
        var saved = 0;
        var applied = 0;
        game.Saved += (_, _) => saved++;
        game.TourneyApplyRequested += (_, _) => applied++;

        game.LogEvent("Reset Shot Clock", "Team A", "7", "note", apply: false);

        saved.Should().Be(1);
        applied.Should().Be(0);
    }

    [Fact]
    public void GameList_ForwardsGameEvents()
    {
        var games = new GameList();
        var game = new Game { Team1 = "Team A", Team2 = "Team B" };
        games.Add(game);
        var saved = 0;
        var applied = 0;
        games.Saved += (_, _) => saved++;
        games.TourneyApplyRequested += (_, _) => applied++;

        game.LogEvent("Goal", "Team A", "7", "note");

        saved.Should().Be(1);
        applied.Should().Be(1);
    }

    [Fact]
    public void IsCurrentGame_ReflectsGameListCurrentGame()
    {
        var games = new GameList();
        var game = new Game { Team1 = "Team A", Team2 = "Team B" };
        games.Add(game);

        games.CurrentGame = game;

        game.IsCurrentGame.Should().BeTrue();
    }
}
