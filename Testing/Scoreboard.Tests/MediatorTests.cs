using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Scoreboard.Messaging;

namespace Scoreboard.Tests;

public class MediatorTests
{
    public sealed class TestNotification
    {
        public TestNotification(string value)
        {
            Value = value;
        }

        public string Value { get; }
    }

    private sealed class FirstHandler : INotificationHandler<TestNotification>
    {
        public List<string> Received { get; } = new();

        public void Handle(TestNotification notification) => Received.Add(notification.Value);
    }

    private sealed class SecondHandler : INotificationHandler<TestNotification>
    {
        public List<string> Received { get; } = new();

        public void Handle(TestNotification notification) => Received.Add(notification.Value);
    }

    [Fact]
    public void Publish_InvokesRegisteredHandler()
    {
        var services = new ServiceCollection();
        services.AddSingleton<FirstHandler>();
        services.AddSingleton<INotificationHandler<TestNotification>>(sp => sp.GetRequiredService<FirstHandler>());
        services.AddScoreboardMediator();
        using var provider = services.BuildServiceProvider();
        var handler = provider.GetRequiredService<FirstHandler>();
        var mediator = provider.GetRequiredService<IMediator>();

        mediator.Publish(new TestNotification("x"));

        handler.Received.Should().ContainSingle().Which.Should().Be("x");
    }

    [Fact]
    public void Publish_WithNoHandlers_DoesNotThrow()
    {
        var services = new ServiceCollection();
        services.AddScoreboardMediator();
        using var provider = services.BuildServiceProvider();
        var mediator = provider.GetRequiredService<IMediator>();

        var act = () => mediator.Publish(new TestNotification("y"));

        act.Should().NotThrow();
    }

    [Fact]
    public void Publish_InvokesAllHandlers()
    {
        var services = new ServiceCollection();
        services.AddSingleton<INotificationHandler<TestNotification>, FirstHandler>();
        services.AddSingleton<INotificationHandler<TestNotification>, SecondHandler>();
        services.AddScoreboardMediator();
        using var provider = services.BuildServiceProvider();
        var mediator = provider.GetRequiredService<IMediator>();
        var handlers = provider.GetServices<INotificationHandler<TestNotification>>().ToList();
        var first = handlers.OfType<FirstHandler>().Single();
        var second = handlers.OfType<SecondHandler>().Single();

        mediator.Publish(new TestNotification("z"));

        first.Received.Should().ContainSingle().Which.Should().Be("z");
        second.Received.Should().ContainSingle().Which.Should().Be("z");
    }
}
