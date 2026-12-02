using FluentAssertions;
using Scoreboard.Contracts;
using Scoreboard.ViewModels;

namespace Scoreboard.Tests;

public class GameCommandsViewModelTests
{
    private sealed class RecordingCommands : IGameCommands
    {
        public List<string> Calls { get; } = new();

        public void TeamGoal(bool team1) => Calls.Add(team1 ? "Team1Goal" : "Team2Goal");

        public void TeamNoGoal(bool team1) => Calls.Add(team1 ? "Team1NoGoal" : "Team2NoGoal");

        public void TogglePause() => Calls.Add("TogglePause");

        public void PauseResumeShotClock() => Calls.Add("PauseResumeShotClock");

        public void ResetShotClock() => Calls.Add("ResetShotClock");

        public void ResetResumeShotClock() => Calls.Add("ResetResumeShotClock");

        public void IncrementShotTime() => Calls.Add("IncrementShotTime");

        public void DecrementShotTime() => Calls.Add("DecrementShotTime");
    }

    [Fact]
    public void GoalCommands_CallThroughWithCorrectTeam()
    {
        var commands = new RecordingCommands();
        var viewModel = new GameCommandsViewModel(commands);

        viewModel.Team1GoalCommand.Execute(null);
        viewModel.Team2GoalCommand.Execute(null);
        viewModel.Team1NoGoalCommand.Execute(null);
        viewModel.Team2NoGoalCommand.Execute(null);

        commands.Calls.Should().Equal("Team1Goal", "Team2Goal", "Team1NoGoal", "Team2NoGoal");
    }

    [Fact]
    public void ClockCommands_CallThrough()
    {
        var commands = new RecordingCommands();
        var viewModel = new GameCommandsViewModel(commands);

        viewModel.TogglePauseCommand.Execute(null);
        viewModel.PauseResumeShotClockCommand.Execute(null);
        viewModel.ResetShotClockCommand.Execute(null);
        viewModel.ResetResumeShotClockCommand.Execute(null);
        viewModel.IncrementShotTimeCommand.Execute(null);
        viewModel.DecrementShotTimeCommand.Execute(null);

        commands.Calls.Should().Equal(
            "TogglePause",
            "PauseResumeShotClock",
            "ResetShotClock",
            "ResetResumeShotClock",
            "IncrementShotTime",
            "DecrementShotTime");
    }

    [Fact]
    public void Constructor_NullCommands_Throws()
    {
        Action act = () => new GameCommandsViewModel(null!);

        act.Should().Throw<ArgumentNullException>();
    }
}
