using Autofac;
using FluentAssertions;
using FluentAssertions.Execution;
using Messager.NET.Autofac.Extensions;
using Messager.NET.Factories;
using Messager.NET.Receivers;
using Messager.NET.Requests;
using Messager.NET.Senders;

namespace Messager.NET.Autofac.Tests.ContainerBuilders;

[TestFixture]
public sealed partial class ContainerBuilder_Tests
{
    [TestCase(typeof(ISender<string>))]
    [TestCase(typeof(IReceiver<string>))]
    [TestCase(typeof(IAsyncSender<string>))]
    [TestCase(typeof(IAsyncReceiver<string>))]
    [TestCase(typeof(ISender<string, int>))]
    [TestCase(typeof(IReceiver<string, int>))]
    [TestCase(typeof(IAsyncSender<string, int>))]
    [TestCase(typeof(IAsyncReceiver<string, int>))]
    public void AddMessager_ShouldResolveService(Type serviceType)
    {
        var builder = new ContainerBuilder();

        builder.AddMessager();

        using var container = builder.Build();
        using var scope = container.BeginLifetimeScope();

        scope.ResolveOptional(serviceType).Should().NotBeNull();
    }

    [Test]
    public void AddMessager_ShouldRegisterConfiguredOptions()
    {
        var builder = new ContainerBuilder();

        builder.AddMessager(options => options.EnableLogging = false);

        using var container = builder.Build();
        using var scope = container.BeginLifetimeScope();

        var options = scope.Resolve<MessagerOptions>();

        options.EnableLogging.Should().BeFalse();
    }

    [Test]
    public void AddMessager_ShouldRegisterRequestsFromConfiguredAssemblies()
    {
        var builder = new ContainerBuilder();

        builder.AddMessager(options => options.RequestAssemblies.Add(typeof(TestAutofacRequest).Assembly));

        using var container = builder.Build();
        using var scope = container.BeginLifetimeScope();

        using var assertions = new AssertionScope();

        scope.ResolveOptional<IRequestFactory>().Should().NotBeNull();
        scope.ResolveOptional<IRequest<string>>().Should().NotBeNull();
        scope.Resolve<IRequest<string>>().Invoke().Should().BeEquivalentTo("pong");
    }
}
