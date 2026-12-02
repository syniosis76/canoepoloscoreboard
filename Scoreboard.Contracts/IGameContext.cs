using System;

namespace Scoreboard.Contracts
{
    public interface IGameContext
    {
        TimeSpan? TimeRemaining { get; }

        int ShotTime { get; }

        int ShotDisplayTime { get; }

        bool ShowShotClock { get; }

        bool StartPaused { get; }

        void Pause();
    }
}
