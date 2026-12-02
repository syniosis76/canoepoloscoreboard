namespace Scoreboard.Messaging
{
    public interface INotificationHandler<in TNotification>
    {
        void Handle(TNotification notification);
    }
}
