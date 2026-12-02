namespace Scoreboard.Contracts
{
    public interface IGameCommands
    {
        void TeamGoal(bool team1);

        void TeamNoGoal(bool team1);

        void TogglePause();

        void PauseResumeShotClock();

        void ResetShotClock();

        void ResetResumeShotClock();

        void IncrementShotTime();

        void DecrementShotTime();
    }
}
