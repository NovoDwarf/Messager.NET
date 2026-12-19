using FluentAssertions;
using Messager.NET.Entities;
using Messager.NET.Factories;
using Messager.NET.Receivers;
using Messager.NET.Senders;

namespace Messager.NET.Tests.Entities.Exchanges;

[TestFixture]
public sealed partial class Exchange_Tests
{
    [Test]
    public void Constructor_WithoutLoggerFactory_ShouldCreateInstance()
    {
        var exchange = new Exchange();

        exchange.Should().NotBeNull();
        exchange.Should().BeAssignableTo<IBrokerFactory>();
        exchange.Should().BeAssignableTo<IKeyedBrokerFactory>();
    }

    [Test]
    public void GetSender_ShouldReturnNotNull()
    {
        var exchange = new Exchange();
        var sender = exchange.GetSender<string>();

        sender.Should().NotBeNull();
        sender.Should().BeAssignableTo<ISender<string>>();
    }

    [Test]
    public void GetReceiver_ShouldReturnNotNull()
    {
        var exchange = new Exchange();
        var receiver = exchange.GetReceiver<string>();

        receiver.Should().NotBeNull();
        receiver.Should().BeAssignableTo<IReceiver<string>>();
    }

    [Test]
    public void GetSender_And_GetReceiver_ShouldReturnSameBroker()
    {
        var exchange = new Exchange();
        var sender = exchange.GetSender<int>();
        var receiver = exchange.GetReceiver<int>();

        sender.Should().BeSameAs(receiver);
    }

    [Test]
    public void GetSender_ForDifferentTypes_ShouldReturnDifferentBrokers()
    {
        var exchange = new Exchange();
        var sender1 = exchange.GetSender<string>();
        var sender2 = exchange.GetSender<int>();

        sender1.Should().NotBeSameAs(sender2);
    }

    [Test]
    public void GetSender_ForSameType_ShouldReturnSameInstance()
    {
        var exchange = new Exchange();
        var sender1 = exchange.GetSender<string>();
        var sender2 = exchange.GetSender<string>();

        sender1.Should().BeSameAs(sender2);
    }

    [Test]
    public void Send_And_Receive_ShouldWork()
    {
        var exchange = new Exchange();
        var sender = exchange.GetSender<string>();
        var receiver = exchange.GetReceiver<string>();

        var receivedValue = string.Empty;
        using (receiver.Subscribe(msg => receivedValue = msg))
            sender.Send("Test Message");

        receivedValue.Should().Be("Test Message");
    }
}
