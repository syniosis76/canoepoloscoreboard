using System;

namespace Scoreboard
{
    public static class TimeParsing
    {
        public static DateTime ParseTime(string time)
        {
            int hours = 0;
            int minutes = 0;
            int seconds = 0;

            if (!String.IsNullOrEmpty(time))
            {
                string[] parts = time.Split(':');

                if (parts.Length > 0)
                {
                    hours = int.Parse(parts[0]);
                }

                if (parts.Length > 1)
                {
                    minutes = int.Parse(parts[1]);
                }

                if (parts.Length > 2)
                {
                    seconds = int.Parse(parts[2]);
                }
            }

            return DateTime.Today + new TimeSpan(hours, minutes, seconds);
        }

        public static TimeSpan ParseTimeSpan(string timeSpan)
        {
            int hours = 0;
            int minutes = 0;
            int seconds = 0;

            if (!String.IsNullOrEmpty(timeSpan))
            {
                string[] parts = timeSpan.Split(':');

                if (parts.Length == 1)
                {
                    minutes = int.Parse(parts[0]);
                }
                else if (parts.Length == 2)
                {
                    minutes = int.Parse(parts[0]);
                    seconds = int.Parse(parts[1]);
                }
                else if (parts.Length == 3)
                {
                    hours = int.Parse(parts[0]);
                    minutes = int.Parse(parts[1]);
                    seconds = int.Parse(parts[2]);
                }
            }

            return new TimeSpan(hours, minutes, seconds);
        }
    }
}
