using Digbyswift.Core.Patterns.Template;
using NUnit.Framework;

namespace Digbyswift.Core.Tests.Patterns.Template;

[TestFixture]
public class AsyncContextTaskBaseTests
{
    [TestCase("", false, "setup,process,teardown")]
    [TestCase("setup", false, "setup,teardown,error")]
    [TestCase("process", false, "setup,process,teardown,error")]
    [TestCase("cancel", false, "setup,process,teardown,cancel")]
    [TestCase("", true, "setup,process,teardown,error")]
    [TestCase("process", true, "setup,process,teardown,error")]
    [TestCase("cancel", true, "setup,process,teardown,error")]
    public async Task RunAsync_ExecutesExpectedHooks_WhenLifecycleCompletesOrFails(string failure, bool teardownFails, string expected)
    {
        // Arrange
        var events = new List<string>();
        var task = new TestTask(events, failure, teardownFails);

        // Act
        await task.ExecuteAsync();

        // Assert
        Assert.That(events, Is.EqualTo(expected.Split(',')));
    }

    [Test]
    public async Task RunAsync_ReportsCallerToken_WhenCanceledBeforeSetup()
    {
        // Arrange
        var token = new CancellationToken(canceled: true);
        var events = new List<string>();
        var task = new TestTask(events, String.Empty, teardownFails: false);

        // Act
        await task.ExecuteAsync(token);

        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(task.ReportedCancellationToken, Is.EqualTo(token));
            Assert.That(events, Is.EqualTo(new[] { "teardown", "cancel" }));
        }
    }

    private sealed class TestTask(List<string> events, string failure, bool teardownFails) : AsyncContextTaskBase
    {
        public CancellationToken ReportedCancellationToken { get; private set; }

        private List<string> Events { get; } = events;

        public Task ExecuteAsync(CancellationToken cancellationToken = default) => RunAsync(cancellationToken);

        protected override Task SetupAsync()
        {
            Events.Add("setup");
            if (failure == "setup")
                throw new InvalidOperationException();
            return Task.CompletedTask;
        }

        protected override Task ProcessAsync()
        {
            Events.Add("process");
            if (failure == "cancel")
                throw new TaskCanceledException();

            if (failure == "process")
                throw new InvalidOperationException();
            return Task.CompletedTask;
        }

        protected override Task TeardownAsync()
        {
            Events.Add("teardown");
            if (teardownFails)
                throw new InvalidOperationException();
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
            ReportedCancellationToken = ex.CancellationToken;
            return Task.CompletedTask;
        }
    }
}

