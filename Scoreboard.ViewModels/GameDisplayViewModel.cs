using System.ComponentModel;
using Scoreboard.Contracts;

namespace Scoreboard.ViewModels
{
    public sealed class GameDisplayViewModel : INotifyPropertyChanged
    {
        private GameDisplayState _state;

        public GameDisplayViewModel(GameDisplayState state)
        {
            _state = state;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public string Team1 => _state.Team1;

        public string Team2 => _state.Team2;

        public int Team1Score => _state.Team1Score;

        public int Team2Score => _state.Team2Score;

        public string TimeRemaining => _state.MainTimeRemaining;

        public int Period => _state.Period;

        public bool PeriodIsActive => _state.PeriodIsActive;

        public int ShotClockDisplayTime => _state.ShotClockDisplayTime;

        public bool ShowShotClock => _state.ShowShotClock;

        public void Update(GameDisplayState state)
        {
            _state = state;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string.Empty));
        }
    }
}
