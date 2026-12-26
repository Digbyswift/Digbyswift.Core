using Digbyswift.Core.Patterns.Template;
using NUnit.Framework;

namespace Digbyswift.Core.Tests.Patterns.Template;

[TestFixture]
public class AsyncContextTaskBaseTests
{
    [TestCase(false, false)]
    [TestCase(true, false)]
    [TestCase(false, true)]
    public async Task RunAsync_ExecutesExpectedHooks_WhenProcessingSucceedsOrFails(bool fails, bool cancels)
    {
        // Arrange
        var events = new List<string>();
        var task = new TestTask(events, fails, cancels);

        // Act
        await task.ExecuteAsync();

        // Assert
        var expected = fails ? new[] { "setup", "process", "error" } : new[] { "setup", "process", "teardown" };
        if (cancels)
            expected = new[] { "setup", "process", "cancel" };
        Assert.That(events, Is.EqualTo(expected));
    }

    private sealed class TestTask(List<string> events, bool fails, bool cancels) : AsyncContextTaskBase
    {
        private List<string> Events { get; } = events;
        public Task ExecuteAsync() => RunAsync();

        protected override Task SetupAsync()
        {
            Events.Add("setup");
            return Task.CompletedTask;
        }

        protected override Task ProcessAsync()
        {
            Events.Add("process");
            if (cancels)
                throw new TaskCanceledException();

            if (fails)
                throw new InvalidOperationException();
            return Task.CompletedTask;
        }

        protected override Task TeardownAsync()
        {
            Events.Add("teardown");
            return Task.CompletedTask;
        }

        protected override Task HandleErrorAsync(Exception ex)
        {
            Events.Add("error");
            return Task.CompletedTask;
        }

        protected override Task HandleTaskCancelledErrorAsync(TaskCanceledException ex)
        {
            Events.Add("cancel");
            return Task.CompletedTask;
        }
    }
}

