using FluentAssertions;
using Scoreboard.Gameplay;

namespace Scoreboard.Tests;

public class ShotClockTests
{
    [Fact]
    public void Reset_SetsTimeAndPauses()
    {
        var clock = new ShotClock(60);
        clock.SetTime(27);
        clock.SetRunning(true);

        clock.Reset(60);

        clock.Time.Should().Be(60);
        clock.IsRunning.Should().BeFalse();
    }

    [Fact]
    public void Reset_StoresPreviousTimeForUndo()
    {
        var clock = new ShotClock(60);
        clock.SetTime(27);

        clock.Reset(40);

        clock.LastResetTime.Should().Be(27);
        clock.CanUndo.Should().BeTrue();
    }

    [Fact]
    public void Reset_AtFullTimeOrZero_DoesNotStoreUndo()
    {
        var atFull = new ShotClock(60);
        atFull.SetTime(60);
        atFull.Reset(40);
        atFull.CanUndo.Should().BeFalse();

        var atZero = new ShotClock(60);
        atZero.SetTime(0);
        atZero.Reset(40);
        atZero.CanUndo.Should().BeFalse();
    }

    [Fact]
    public void Undo_RestoresPreviousTimeAndPauses()
    {
        var clock = new ShotClock(60);
        clock.SetTime(27);
        clock.Reset(60);
        clock.SetRunning(true);

        clock.Undo();

        clock.Time.Should().Be(27);
        clock.IsRunning.Should().BeFalse();
        clock.CanUndo.Should().BeFalse();
    }

    [Fact]
    public void Increment_IncreasesButCaps()
    {
        var clock = new ShotClock(60);
        clock.SetTime(10);
        clock.Increment(60);
        clock.Time.Should().Be(11);

        clock.SetTime(60);
        clock.Increment(60);
        clock.Time.Should().Be(60);
    }

    [Fact]
    public void Decrement_DoesNotGoBelowZero()
    {
        var clock = new ShotClock(60);
        clock.SetTime(1);

        clock.Decrement();
        clock.Time.Should().Be(0);

        clock.Decrement();
        clock.Time.Should().Be(0);
    }

    [Fact]
    public void Stop_ClearsTimeAndStops()
    {
        var clock = new ShotClock(60);
        clock.SetTime(30);
        clock.SetRunning(true);

        clock.Stop();

        clock.Time.Should().Be(0);
        clock.IsRunning.Should().BeFalse();
    }
}
