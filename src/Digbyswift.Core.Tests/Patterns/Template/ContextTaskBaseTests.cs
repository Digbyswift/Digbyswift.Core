using Digbyswift.Core.Patterns.Template;
using NUnit.Framework;

namespace Digbyswift.Core.Tests.Patterns.Template;

[TestFixture]
public class ContextTaskBaseTests
{
    [TestCase("", false, "setup,process,teardown")]
    [TestCase("setup", false, "setup,teardown,error")]
    [TestCase("process", false, "setup,process,teardown,error")]
    [TestCase("", true, "setup,process,teardown,error")]
    [TestCase("process", true, "setup,process,teardown,error")]
    public void Run_ExecutesExpectedHooks_WhenLifecycleCompletesOrFails(string failure, bool teardownFails, string expected)
    {
        // Arrange
        var events = new List<string>();
        var task = new TestTask(failure, teardownFails);

        // Act
        task.Run(events);

        // Assert
        Assert.That(events, Is.EqualTo(expected.Split(',')));
    }

    private sealed class TestTask(string failure, bool teardownFails) : ContextTaskBase<List<string>>
    {
        protected override void Setup(List<string> context)
        {
            context.Add("setup");
            if (failure == "setup")
                throw new InvalidOperationException();
        }

        protected override void Process(List<string> context)
        {
            context.Add("process");
            if (failure == "process")
                throw new InvalidOperationException();
        }

        protected override void Teardown(List<string> context)
        {
            context.Add("teardown");
            if (teardownFails)
                throw new InvalidOperationException();
        }

        protected override void HandleError(List<string> context, Exception ex)
        {
            context.Add("error");
        }
    }
}

