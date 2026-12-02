using FluentAssertions;
using Scoreboard.Contracts;
using Scoreboard.ViewModels;

namespace Scoreboard.Tests;

public class GameDisplayViewModelTests
{
    private static GameDisplayState CreateState(string team1, int team1Score)
    {
        return new GameDisplayState
        {
            Team1 = team1,
            Team2 = "Beta",
            Team1Score = team1Score,
            Team2Score = 1,
            MainTimeRemaining = "1:00",
            Period = 1,
            PeriodIsActive = true,
            ShotClockDisplayTime = 27,
            ShowShotClock = true
        };
    }

    [Fact]
    public void Properties_ExposeInjectedState()
    {
        var viewModel = new GameDisplayViewModel(CreateState("Alpha", 2));

        viewModel.Team1.Should().Be("Alpha");
        viewModel.Team2.Should().Be("Beta");
        viewModel.Team1Score.Should().Be(2);
        viewModel.Team2Score.Should().Be(1);
        viewModel.TimeRemaining.Should().Be("1:00");
        viewModel.Period.Should().Be(1);
        viewModel.PeriodIsActive.Should().BeTrue();
        viewModel.ShotClockDisplayTime.Should().Be(27);
        viewModel.ShowShotClock.Should().BeTrue();
    }

    [Fact]
    public void Update_ReplacesStateAndNotifiesAllProperties()
    {
        var viewModel = new GameDisplayViewModel(CreateState("Alpha", 2));
        var changed = new List<string>();
        viewModel.PropertyChanged += (_, e) => changed.Add(e.PropertyName!);

        viewModel.Update(CreateState("Gamma", 5));

        viewModel.Team1.Should().Be("Gamma");
        viewModel.Team1Score.Should().Be(5);
        changed.Should().Contain(string.Empty);
    }
}
