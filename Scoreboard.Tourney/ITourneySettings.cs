namespace Scoreboard.Tourney
{
    public interface ITourneySettings
    {
        string TourneyUrl { get; }

        string GoogleJwt { get; set; }

        string NumberOfPeriods { get; }

        string PeriodDuration { get; }

        string IntervalDuration { get; }

        void Save();
    }
}
