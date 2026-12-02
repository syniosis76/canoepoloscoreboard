using System.Collections.Generic;

namespace Scoreboard.Web
{
    public interface IScoreboardServerContext
    {
        IGameDisplay CurrentOrEndedGame { get; }

        IGameDisplay SecondaryCurrentOrEndedGame { get; }

        GameList Games { get; }

        int ShotTime { get; }

        void Team1Goal(string player);

        void Team1NoGoal();

        void Team2Goal(string player);

        void Team2NoGoal();

        void PauseResume();

        void ResetShotTime();

        void ResetResumeShotTime();

        void PauseResumeShotTime();

        void DecrementShotTime();

        void IncrementShotTime();

        void ReplaceTeamNames(Dictionary<string, string> teamNames);
    }
}
