using System.Collections.Generic;
using FluentAssertions;
using Scoreboard.Gameplay;

namespace Scoreboard.Tests;

public class CardTimerTests
{
    private static Card CreateCard(int time)
    {
        return new Card(time, new GameEvent(DateTime.Now, "Green Card", "Alpha", "Sam", null));
    }

    [Fact]
    public void Tick_DecrementsEachCardTime()
    {
        var cards = new List<Card> { CreateCard(2), CreateCard(1) };

        CardTimer.Tick(cards);

        cards.Should().HaveCount(2);
        cards[0].Time.Should().Be(1);
        cards[1].Time.Should().Be(0);
    }

    [Fact]
    public void Tick_RemovesCardsAtZero()
    {
        var cards = new List<Card> { CreateCard(0) };

        CardTimer.Tick(cards);

        cards.Should().BeEmpty();
    }

    [Fact]
    public void Tick_KeepsCardsAboveZero()
    {
        var cards = new List<Card> { CreateCard(3), CreateCard(0), CreateCard(1) };

        CardTimer.Tick(cards);

        cards.Should().HaveCount(2);
        cards.Select(card => card.Time).Should().Equal(2, 0);
    }
}
