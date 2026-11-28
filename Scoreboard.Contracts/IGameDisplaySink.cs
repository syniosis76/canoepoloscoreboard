namespace Scoreboard.Contracts
{
    public interface IGameDisplaySink
    {
        void Publish(GameDisplayState state);
    }
}
