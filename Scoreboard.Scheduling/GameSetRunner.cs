using System;
using System.Collections.Generic;
using Scoreboard;

namespace Scoreboard.Scheduling
{
    public sealed class GameSetRunner
    {
        public Game Next(IList<Game> games, int currentIndex)
        {
            int nextIndex = currentIndex + 1;
            if (nextIndex >= 0 && nextIndex < games.Count)
            {
                return games[nextIndex];
            }

            return null;
        }

        public int SelectIndex(IList<Game> games, int startIndex, DateTime now)
        {
            int index = Math.Max(0, startIndex);
            while (index < games.Count)
            {
                if (now < games[index].Periods.EndTime)
                {
                    break;
                }

                index++;
            }

            return index;
        }
    }
}
