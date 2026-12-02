using FluentAssertions;
using FluentAssertions.Execution;
using Messager.NET.Factories;
using Messager.NET.Microsoft.DependencyInjection.Extensions;
using Messager.NET.Receivers;
using Messager.NET.Requests;
using Messager.NET.Senders;
using Microsoft.Extensions.DependencyInjection;

namespace Messager.NET.Microsoft.DependencyInjection.Tests.ServiceCollections;

[TestFixture]
public sealed partial class ServiceCollection_Tests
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
        var services = new ServiceCollection();

        services.AddMessager();

        using var provider = services.BuildServiceProvider();
        using var assertions = new AssertionScope();

        provider.GetRequiredService(serviceType).Should().NotBeNull();
    }

    [Test]
    public void AddMessager_ShouldRegisterConfiguredOptions()
    {
        var services = new ServiceCollection();

        services.AddMessager(options => options.EnableLogging = false);

        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<MessagerOptions>();

        options.EnableLogging.Should().BeFalse();
    }

    [Test]
    public void AddMessager_ShouldRegisterRequestsFromConfiguredAssemblies()
    {
        var services = new ServiceCollection();

        services.AddMessager(options => options.RequestAssemblies.Add(typeof(TestServiceCollectionRequest).Assembly));

        using var provider = services.BuildServiceProvider();
        using var assertions = new AssertionScope();

        provider.GetRequiredService<IRequestFactory>().Should().NotBeNull();
        provider.GetRequiredService<IRequest<string>>().Should().NotBeNull();
        provider.GetRequiredService<IRequest<string>>().Invoke().Should().BeEquivalentTo("pong");
    }
}
