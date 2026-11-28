using Microsoft.Extensions.DependencyInjection;

namespace Scoreboard.Messaging
{
    public static class MessagingServiceCollectionExtensions
    {
        public static IServiceCollection AddScoreboardMediator(this IServiceCollection services)
        {
            services.AddSingleton<IMediator, Mediator>();
            return services;
        }
    }
}
