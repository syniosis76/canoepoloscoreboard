namespace Scoreboard.Messaging
{
    public interface IMediator
    {
        void Publish<TNotification>(TNotification notification) where TNotification : class;
    }
}
