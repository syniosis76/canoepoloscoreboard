using System.Reflection;
using FluentAssertions;
using Scoreboard.Tourney;
using TourneyType = Scoreboard.Tourney.Tourney;

namespace Scoreboard.Tests;

public class TourneyTests
{
    private sealed class FakeGamesImport : IGamesImport
    {
        public GameList Games { get; } = new GameList();

        public void AddGames(GameList newGames)
        {
        }
    }

    private sealed class FakeSettings : ITourneySettings
    {
        public string TourneyUrl { get; set; } = "https://tourney.example";

        public string GoogleJwt { get; set; } = string.Empty;

        public string NumberOfPeriods { get; set; } = "2";

        public string PeriodDuration { get; set; } = "10:00";

        public string IntervalDuration { get; set; } = "2:00";

        public void Save()
        {
        }
    }

    private sealed class FakeTourneyUi : ITourneyUi
    {
        public void ShowProcessing(string message)
        {
        }

        public void HideProcessing()
        {
        }

        public void ShowMessage(string message)
        {
        }

        public string Select(string title, IReadOnlyList<TourneySelectItem> items, bool showGameDefaults)
        {
            return null!;
        }
    }

    private static string GetBaseUrl(TourneyType tourney)
    {
        FieldInfo field = typeof(TourneyType).GetField("_baseUrl", BindingFlags.NonPublic | BindingFlags.Instance)!;
        return (string)field.GetValue(tourney)!;
    }

    [Fact]
    public void Constructor_UsesConfiguredTourneyUrl()
    {
        var settings = new FakeSettings { TourneyUrl = "https://tourney.example" };
        var tourney = new TourneyType(new FakeGamesImport(), settings, new FakeTourneyUi());

        GetBaseUrl(tourney).Should().Be("https://tourney.example");
    }

    [Fact]
    public void Constructor_WithBlankUrl_FallsBackToLocalhost()
    {
        var settings = new FakeSettings { TourneyUrl = string.Empty };
        var tourney = new TourneyType(new FakeGamesImport(), settings, new FakeTourneyUi());

        GetBaseUrl(tourney).Should().Be("http://localhost:8000");
    }
}
