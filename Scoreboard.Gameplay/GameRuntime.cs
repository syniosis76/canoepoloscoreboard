using System;
using System.Collections.Generic;
using Scoreboard;

namespace Scoreboard.Gameplay
{
    public enum GameTickOutcome
    {
        None,
        PeriodEnded,
        GameEnded
    }

    public readonly struct GameTickResult
    {
        public GameTickResult(GameTickOutcome outcome, bool beep, bool longBeep, bool shotClockExpired, bool shotClockChanged)
        {
            Outcome = outcome;
            Beep = beep;
            LongBeep = longBeep;
            ShotClockExpired = shotClockExpired;
            ShotClockChanged = shotClockChanged;
        }

        public GameTickOutcome Outcome { get; }

        public bool Beep { get; }

        public bool LongBeep { get; }

        public bool ShotClockExpired { get; }

        public bool ShotClockChanged { get; }

        public static GameTickResult None { get; } = new GameTickResult(GameTickOutcome.None, false, false, false, false);
    }

    public sealed class GameRuntime
    {
        public GameRuntime(ShotClock shotClock)
        {
            ShotClock = shotClock;
        }

        public ShotClock ShotClock { get; }

        public GameTickResult Tick(Game game, DateTime now, IList<Card> team1Cards, IList<Card> team2Cards)
        {
            GamePeriod period = game.Periods.CurrentPeriod;
            if (period == null)
            {
                return GameTickResult.None;
            }

            period.UpdatePeriod(now);
            TimeSpan remaining = period.TimeRemaining;

            int oldShotTime = ShotClock.Time;
            if (ShotClock.IsRunning)
            {
                ShotClock.Decrement();
            }
            bool shotClockChanged = ShotClock.Time != oldShotTime;

            if (period.Status == GamePeriodStatus.Active)
            {
                CardTimer.Tick(team1Cards);
                CardTimer.Tick(team2Cards);
            }

            if (remaining.TotalMilliseconds <= 0)
            {
                GameTickOutcome outcome = game.HasEnded ? GameTickOutcome.GameEnded : GameTickOutcome.PeriodEnded;
                return new GameTickResult(outcome, false, false, false, shotClockChanged);
            }

            bool beep = remaining.Minutes == 0 && remaining.Seconds >= 0 && remaining.Seconds <= 4;
            bool longBeep = beep && remaining.Seconds == 0;

            bool shotClockExpired = false;
            if (!beep && shotClockChanged && oldShotTime == 1 && ShotClock.Time == 0)
            {
                ShotClock.SetRunning(false);
                shotClockExpired = true;
            }

            return new GameTickResult(GameTickOutcome.None, beep, longBeep, shotClockExpired, shotClockChanged);
        }
    }
}
