namespace Scoreboard.Contracts
{
    public sealed class GameDisplayState
    {
        public string Team1 { get; init; } = string.Empty;

        public string Team2 { get; init; } = string.Empty;

        public int Team1Score { get; init; }

        public int Team2Score { get; init; }

        public string MainTimeRemaining { get; init; } = string.Empty;

        public int Period { get; init; }

        public bool PeriodIsActive { get; init; }

        public int ShotClockDisplayTime { get; init; }

        public bool ShowShotClock { get; init; }
    }
}
