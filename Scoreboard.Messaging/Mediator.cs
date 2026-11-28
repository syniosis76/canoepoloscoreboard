using System;
using Microsoft.Extensions.DependencyInjection;

namespace Scoreboard.Messaging
{
    public sealed class Mediator : IMediator
    {
        private readonly IServiceProvider _services;

        public Mediator(IServiceProvider services)
        {
            _services = services;
        }

        public void Publish<TNotification>(TNotification notification) where TNotification : class
        {
            foreach (INotificationHandler<TNotification> handler in _services.GetServices<INotificationHandler<TNotification>>())
            {
                handler.Handle(notification);
            }
        }
    }
}
