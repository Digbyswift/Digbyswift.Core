using Digbyswift.Core.Patterns.Template;
using NUnit.Framework;

namespace Digbyswift.Core.Tests.Patterns.Template;

[TestFixture]
public class TaskBaseTests
{
    [TestCase(false)]
    [TestCase(true)]
    public void Run_ExecutesExpectedHooks_WhenProcessingSucceedsOrFails(bool fails)
    {
        // Arrange
        var events = new List<string>();
        var task = new TestTask(events, fails);

        // Act
        task.Run();

        // Assert
        var expected = fails ? new[] { "setup", "process", "error" } : new[] { "setup", "process", "teardown" };
        Assert.That(events, Is.EqualTo(expected));
    }

    private sealed class TestTask(List<string> events, bool fails) : TaskBase
    {
        private List<string> Events { get; } = events;
        protected override void Setup()
        {
            Events.Add("setup");
        }

        protected override void Process()
        {
            Events.Add("process");
            if (fails)
                throw new InvalidOperationException();
        }

        protected override void Teardown()
        {
            Events.Add("teardown");
        }

        protected override void HandleError(Exception ex)
        {
            Events.Add("error");
        }
    }
}

