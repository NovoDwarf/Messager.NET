using FluentAssertions;
using Messager.NET.Entities;

namespace Messager.NET.Tests.Entities.WeakActions;

public sealed partial class WeakAction_Tests
{
    [Test]
    public void Matches_ShouldReturnTrue_ForSameStaticAction()
    {
        var action1 = StaticMethod;
        var action2 = StaticMethod;
        var weakAction = new WeakAction<string>(action1);

        var result = weakAction.Matches(action2);

        result.Should().BeTrue();
    }

    [Test]
    public void Matches_ShouldReturnTrue_ForSameInstanceAction()
    {
        var instance = new WeakActionTestTarget();
        var action1 = instance.InstanceMethod;
        var action2 = instance.InstanceMethod;
        var weakAction = new WeakAction<string>(action1);

        var result = weakAction.Matches(action2);

        result.Should().BeTrue();
    }

    [Test]
    public void Matches_ShouldReturnFalse_ForDifferentMethods()
    {
        var instance = new WeakActionTestTarget();
        var action1 = instance.InstanceMethod;
        var action2 = instance.AnotherMethod;
        var weakAction = new WeakAction<string>(action1);

        var result = weakAction.Matches(action2);

        result.Should().BeFalse();
    }

    [Test]
    public void Matches_ShouldReturnFalse_ForDifferentInstances()
    {
        var instance1 = new WeakActionTestTarget();
        var instance2 = new WeakActionTestTarget();

        var action1 = instance1.InstanceMethod;
        var action2 = instance2.InstanceMethod;

        var weakAction = new WeakAction<string>(action1);

        var result = weakAction.Matches(action2);

        result.Should().BeFalse();
    }

    [Test]
    public void Matches_ShouldReturnFalse_ForDifferentDelegateTypes()
    {
        var instance = new WeakActionTestTarget();
        var action1 = instance.InstanceMethod;
        var action2 = SomeOtherStaticMethod;
        var weakAction = new WeakAction<string>(action1);

        var result = weakAction.Matches(action2);

        result.Should().BeFalse();
    }

    [Test]
    public void Matches_ShouldHandleNullArgument()
    {
        var weakAction = new WeakAction<string>(Action);

        Assert.That(() => weakAction.Matches(null!), Throws.Exception);

        return;

        void Action(string value)
        {
        }
    }
}