using System.IO;
using System.Xml.Serialization;
using FluentAssertions;
using Scoreboard.Contracts;

namespace Scoreboard.Tests;

public class GameSerializationTests
{
    private sealed class FakeGameContext : IGameContext
    {
        public TimeSpan? TimeRemaining { get; set; }

        public int ShotTime { get; set; }

        public int ShotDisplayTime { get; set; }

        public bool ShowShotClock { get; set; }

        public bool StartPaused { get; set; }

        public void Pause()
        {
        }
    }

    [Fact]
    public void GameList_SerializesAndDeserializes_WhenGamesHaveContext()
    {
        var games = new GameList();
        var game = new Game { Team1 = "Team A", Team2 = "Team B" };
        game.Periods.Add(new GamePeriod
        {
            Name = "Period 1",
            StartTime = new DateTime(2026, 1, 1, 9, 0, 0),
            EndTime = new DateTime(2026, 1, 1, 9, 10, 0)
        });
        games.Add(game);
        game.Context = new FakeGameContext { TimeRemaining = TimeSpan.FromSeconds(30) };

        var serializer = new XmlSerializer(typeof(GameList));

        string xml;
        using (var writer = new StringWriter())
        {
            serializer.Serialize(writer, games);
            xml = writer.ToString();
        }

        xml.Should().Contain("<Team1>Team A</Team1>");
        xml.Should().NotContain("Context");

        GameList restored;
        using (var reader = new StringReader(xml))
        {
            restored = (GameList)serializer.Deserialize(reader)!;
        }

        restored.Should().HaveCount(1);
        restored[0].Team1.Should().Be("Team A");
        restored[0].Team2.Should().Be("Team B");
    }
}
