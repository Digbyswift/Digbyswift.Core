using Digbyswift.Core.Patterns.Template;
using NUnit.Framework;

namespace Digbyswift.Core.Tests.Patterns.Template;

[TestFixture]
public class TaskBaseTests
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
        var task = new TestTask(events, failure, teardownFails);

        // Act
        task.Run();

        // Assert
        Assert.That(events, Is.EqualTo(expected.Split(',')));
    }

    private sealed class TestTask(List<string> events, string failure, bool teardownFails) : TaskBase
    {
        private List<string> Events { get; } = events;
        protected override void Setup()
        {
            Events.Add("setup");
            if (failure == "setup")
                throw new InvalidOperationException();
        }

        protected override void Process()
        {
            Events.Add("process");
            if (failure == "process")
                throw new InvalidOperationException();
        }

        protected override void Teardown()
        {
            Events.Add("teardown");
            if (teardownFails)
                throw new InvalidOperationException();
        }

        protected override void HandleError(Exception ex)
        {
            Events.Add("error");
        }
    }
}

