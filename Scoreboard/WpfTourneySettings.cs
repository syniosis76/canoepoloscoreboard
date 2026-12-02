using Scoreboard.Tourney;

namespace Scoreboard
{
    public class WpfTourneySettings : ITourneySettings
    {
        public string TourneyUrl => Properties.Settings.Default.TourneyUrl;

        public string GoogleJwt
        {
            get => Properties.Settings.Default.GoogleJwt;
            set => Properties.Settings.Default.GoogleJwt = value;
        }

        public string NumberOfPeriods => Properties.Settings.Default.NumberOfPeriods;

        public string PeriodDuration => Properties.Settings.Default.PeriodDuration;

        public string IntervalDuration => Properties.Settings.Default.IntervalDuration;

        public void Save()
        {
            Properties.Settings.Default.Save();
        }
    }
}
