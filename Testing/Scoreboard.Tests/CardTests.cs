using FluentAssertions;

namespace Scoreboard.Tests;

public class CardTests
{
    private static GameEvent MakeEvent(string eventType, string player, string team, string notes)
        => new(DateTime.Now, eventType, team, player, notes);

    [Fact]
    public void Constructor_SetsTime()
    {
        var card = new Card(120, MakeEvent("Green Card", "Player 1", "Team A", "Infringement"));

        card.Time.Should().Be(120);
    }

    [Fact]
    public void Time_WhenDecremented_NotifiesPropertyChanged()
    {
        var card = new Card(60, MakeEvent("Yellow Card", "Player 2", "Team B", "Late tackle"));
        var changedProperties = new List<string>();
        card.PropertyChanged += (_, e) => changedProperties.Add(e.PropertyName!);

        card.Time = 59;

        changedProperties.Should().Contain("Time");
        card.Time.Should().Be(59);
    }

    [Fact]
    public void GameEvent_ReturnsEventPassedToConstructor()
    {
        var gameEvent = MakeEvent("Red Card", "Player 3", "Team A", "Violent conduct");
        var card = new Card(300, gameEvent);

        card.GameEvent.Should().BeSameAs(gameEvent);
    }

    [Fact]
    public void DisplayColor_ForGreenCard_ReturnsGreen()
    {
        var card = new Card(60, MakeEvent("Green Card", "Player", "Team", "Good play"));

        card.DisplayColor.Should().Be(CardColor.Green);
    }

    [Fact]
    public void DisplayColor_ForYellowCard_ReturnsYellow()
    {
        var card = new Card(60, MakeEvent("Yellow Card", "Player", "Team", "Warning"));

        card.DisplayColor.Should().Be(CardColor.Yellow);
    }

    [Fact]
    public void DisplayColor_ForRedCard_ReturnsRed()
    {
        var card = new Card(60, MakeEvent("Red Card", "Player", "Team", "Sent off"));

        card.DisplayColor.Should().Be(CardColor.Red);
    }

    [Fact]
    public void DisplayColor_ForBlackCard_ReturnsBlack()
    {
        var card = new Card(60, MakeEvent("Black Card", "Player", "Team", "Black"));

        card.DisplayColor.Should().Be(CardColor.Black);
    }

    [Fact]
    public void DisplayColor_ForUnknownEvent_ReturnsNone()
    {
        var card = new Card(60, MakeEvent("Unknown Event", "Player", "Team", "Something"));

        card.DisplayColor.Should().Be(CardColor.None);
    }
}
