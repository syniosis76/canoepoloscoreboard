using System;

namespace Scoreboard.Gameplay
{
    public class ShotClock
    {
        public ShotClock(int timeLimit)
        {
            TimeLimit = timeLimit;
        }

        public int TimeLimit { get; set; }

        public int Time { get; private set; }

        public bool IsRunning { get; private set; }

        public int LastResetTime { get; private set; }

        public bool CanUndo { get; private set; }

        public void SetTime(int seconds)
        {
            Time = Math.Max(0, seconds);
        }

        public void SetRunning(bool running)
        {
            IsRunning = running;
        }

        public void Reset(int seconds)
        {
            if (Time != 0 && Time != TimeLimit)
            {
                LastResetTime = Time;
                CanUndo = true;
            }

            IsRunning = false;
            Time = Math.Max(0, seconds);
        }

        public void Undo()
        {
            IsRunning = false;
            Time = LastResetTime;
            CanUndo = false;
        }

        public void Stop()
        {
            IsRunning = false;
            Time = 0;
        }

        public void Increment(int maximum)
        {
            if (Time < maximum)
            {
                Time++;
            }
        }

        public void Decrement()
        {
            if (Time > 0)
            {
                Time--;
            }
        }
    }
}
