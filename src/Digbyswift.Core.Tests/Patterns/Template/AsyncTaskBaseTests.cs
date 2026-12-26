using Digbyswift.Core.Patterns.Template;
using NUnit.Framework;

namespace Digbyswift.Core.Tests.Patterns.Template;

[TestFixture]
public class AsyncTaskBaseTests
{
    [TestCase(false, false)]
    [TestCase(true, false)]
    [TestCase(false, true)]
    public async Task RunAsync_ExecutesExpectedHooks_WhenProcessingSucceedsOrFails(bool fails, bool cancels)
    {
        // Arrange
        var events = new List<string>();
        var task = new TestTask(fails, cancels);

        // Act
        await task.RunAsync(events);

        // Assert
        var expected = fails ? new[] { "setup", "process", "error" } : new[] { "setup", "process", "teardown" };
        if (cancels)
            expected = new[] { "setup", "process", "cancel" };
        Assert.That(events, Is.EqualTo(expected));
    }

    private sealed class TestTask(bool fails, bool cancels) : AsyncTaskBase<List<string>>
    {
        protected override Task SetupAsync(List<string> context)
        {
            context.Add("setup");
            return Task.CompletedTask;
        }

        protected override Task ProcessAsync(List<string> context)
        {
            context.Add("process");
            if (cancels)
                throw new TaskCanceledException();

            if (fails)
                throw new InvalidOperationException();
            return Task.CompletedTask;
        }

        protected override Task TeardownAsync(List<string> context)
        {
            context.Add("teardown");
            return Task.CompletedTask;
        }

        protected override Task HandleErrorAsync(List<string> context, Exception ex)
        {
            context.Add("error");
            return Task.CompletedTask;
        }

        protected override Task HandleTaskCancelledErrorAsync(List<string> context, TaskCanceledException ex)
        {
            context.Add("cancel");
            return Task.CompletedTask;
        }
    }
}

