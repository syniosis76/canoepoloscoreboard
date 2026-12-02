using Scoreboard;
using Scoreboard.Contracts;

namespace Scoreboard.Presentation
{
    public static class GameDisplayStateFactory
    {
        public static GameDisplayState Create(IGameDisplay game)
        {
            return Create(game, game.Context);
        }

        public static GameDisplayState Create(IGameDisplay game, IGameContext context)
        {
            GamePeriod period = game.Periods.CurrentPeriod;

            return new GameDisplayState
            {
                Team1 = game.Team1,
                Team2 = game.Team2,
                Team1Score = game.Team1Score,
                Team2Score = game.Team2Score,
                MainTimeRemaining = period == null ? string.Empty : TimeParsing.ToString(period.TimeRemaining),
                Period = period == null ? 0 : (game.Periods.CurrentIndex ?? 0) + 1,
                PeriodIsActive = period != null && period.Status == GamePeriodStatus.Active,
                ShotClockDisplayTime = context?.ShotDisplayTime ?? 0,
                ShowShotClock = context?.ShowShotClock ?? false
            };
        }
    }
}
