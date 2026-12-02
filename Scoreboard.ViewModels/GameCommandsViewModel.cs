using System;
using System.Windows.Input;
using Scoreboard.Contracts;

namespace Scoreboard.ViewModels
{
    public sealed class GameCommandsViewModel
    {
        public GameCommandsViewModel(IGameCommands commands)
        {
            if (commands == null)
            {
                throw new ArgumentNullException(nameof(commands));
            }

            Team1GoalCommand = new RelayCommand(_ => commands.TeamGoal(true));
            Team2GoalCommand = new RelayCommand(_ => commands.TeamGoal(false));
            Team1NoGoalCommand = new RelayCommand(_ => commands.TeamNoGoal(true));
            Team2NoGoalCommand = new RelayCommand(_ => commands.TeamNoGoal(false));
            TogglePauseCommand = new RelayCommand(_ => commands.TogglePause());
            PauseResumeShotClockCommand = new RelayCommand(_ => commands.PauseResumeShotClock());
            ResetShotClockCommand = new RelayCommand(_ => commands.ResetShotClock());
            ResetResumeShotClockCommand = new RelayCommand(_ => commands.ResetResumeShotClock());
            IncrementShotTimeCommand = new RelayCommand(_ => commands.IncrementShotTime());
            DecrementShotTimeCommand = new RelayCommand(_ => commands.DecrementShotTime());
        }

        public ICommand Team1GoalCommand { get; }

        public ICommand Team2GoalCommand { get; }

        public ICommand Team1NoGoalCommand { get; }

        public ICommand Team2NoGoalCommand { get; }

        public ICommand TogglePauseCommand { get; }

        public ICommand PauseResumeShotClockCommand { get; }

        public ICommand ResetShotClockCommand { get; }

        public ICommand ResetResumeShotClockCommand { get; }

        public ICommand IncrementShotTimeCommand { get; }

        public ICommand DecrementShotTimeCommand { get; }
    }
}
