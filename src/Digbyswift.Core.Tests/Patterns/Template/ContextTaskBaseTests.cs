using Digbyswift.Core.Patterns.Template;
using NUnit.Framework;

namespace Digbyswift.Core.Tests.Patterns.Template;

[TestFixture]
public class ContextTaskBaseTests
{
    [TestCase(false)]
    [TestCase(true)]
    public void Run_ExecutesExpectedHooks_WhenProcessingSucceedsOrFails(bool fails)
    {
        // Arrange
        var events = new List<string>();
        var task = new TestTask(fails);

        // Act
        task.Run(events);

        // Assert
        var expected = fails ? new[] { "setup", "process", "error" } : new[] { "setup", "process", "teardown" };
        Assert.That(events, Is.EqualTo(expected));
    }

    private sealed class TestTask(bool fails) : ContextTaskBase<List<string>>
    {
        protected override void Setup(List<string> context)
        {
            context.Add("setup");
        }

        protected override void Process(List<string> context)
        {
            context.Add("process");
            if (fails)
                throw new InvalidOperationException();
        }

        protected override void Teardown(List<string> context)
        {
            context.Add("teardown");
        }

        protected override void HandleError(List<string> context, Exception ex)
        {
            context.Add("error");
        }
    }
}

