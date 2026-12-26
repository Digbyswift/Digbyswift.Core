using Digbyswift.Core.Patterns.Template;
using NUnit.Framework;

namespace Digbyswift.Core.Tests.Patterns.Template;

[TestFixture]
public class AsyncTaskBaseTests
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
        var task = new TestTask(failure, teardownFails);

        // Act
        await task.RunAsync(events);

        // Assert
        Assert.That(events, Is.EqualTo(expected.Split(',')));
    }

    [TestCase("setup")]
    [TestCase("process")]
    [TestCase("cancel")]
    public async Task RunAsync_ReportsBothExceptionsOnce_WhenExecutionAndTeardownFail(string failure)
    {
        // Arrange
        var task = new TestTask(failure, teardownFails: true);

        // Act
        await task.RunAsync([]);

        // Assert
        var aggregate = task.ReportedErrors.FirstOrDefault() as AggregateException;
        using (Assert.EnterMultipleScope())
        {
            Assert.That(task.ReportedErrors, Has.Count.EqualTo(1));
            Assert.That(aggregate?.InnerExceptions, Is.EqualTo(new[] { task.ExecutionFailure, task.TeardownFailure }));
        }
    }

    [Test]
    public async Task RunAsync_ReportsOriginalException_WhenOnlyTeardownFails()
    {
        // Arrange
        var task = new TestTask(String.Empty, teardownFails: true);

        // Act
        await task.RunAsync([]);

        // Assert
        Assert.That(task.ReportedErrors, Is.EqualTo(new[] { task.TeardownFailure }));
    }

    [Test]
    public async Task RunAsync_PassesTokenAndReportsCancellationOnce_WhenProcessingIsCanceled()
    {
        // Arrange
        using var cancellation = new CancellationTokenSource();
        var task = new CancelableTask(cancellation);
        var events = new List<string>();

        // Act
        await task.RunAsync(events, cancellation.Token);

        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(task.ProcessToken, Is.EqualTo(cancellation.Token));
            Assert.That(task.ReportedToken, Is.EqualTo(cancellation.Token));
            Assert.That(events, Is.EqualTo(new[] { "process", "teardown", "cancel" }));
        }
    }

    private sealed class CancelableTask(CancellationTokenSource cancellation) : AsyncTaskBase<List<string>>
    {
        public CancellationToken ProcessToken { get; private set; }

        public CancellationToken ReportedToken { get; private set; }

        protected override Task ProcessAsync(List<string> context) => throw new InvalidOperationException();

        protected override Task ProcessAsync(List<string> context, CancellationToken cancellationToken)
        {
            context.Add("process");
            ProcessToken = cancellationToken;
            cancellation.Cancel();
            cancellationToken.ThrowIfCancellationRequested();
            return Task.CompletedTask;
        }

        protected override Task TeardownAsync(List<string> context)
        {
            context.Add("teardown");
            return Task.CompletedTask;
        }

        protected override Task HandleTaskCancelledErrorAsync(List<string> context, TaskCanceledException ex)
        {
            context.Add("cancel");
            ReportedToken = ex.CancellationToken;
            return Task.CompletedTask;
        }
    }

    private sealed class TestTask(string failure, bool teardownFails) : AsyncTaskBase<List<string>>
    {
        public Exception ExecutionFailure { get; } = failure == "cancel" ? new TaskCanceledException() : new InvalidOperationException();
        public Exception TeardownFailure { get; } = new InvalidOperationException();
        public List<Exception> ReportedErrors { get; } = [];

        protected override Task SetupAsync(List<string> context)
        {
            context.Add("setup");
            if (failure == "setup")
                throw ExecutionFailure;
            return Task.CompletedTask;
        }

        protected override Task ProcessAsync(List<string> context)
        {
            context.Add("process");
            if (failure is "cancel" or "process")
                throw ExecutionFailure;
            return Task.CompletedTask;
        }

        protected override Task TeardownAsync(List<string> context)
        {
            context.Add("teardown");
            if (teardownFails)
                throw TeardownFailure;
            return Task.CompletedTask;
        }

        protected override Task HandleErrorAsync(List<string> context, Exception ex)
        {
            context.Add("error");
            ReportedErrors.Add(ex);
            return Task.CompletedTask;
        }

        protected override Task HandleTaskCancelledErrorAsync(List<string> context, TaskCanceledException ex)
        {
            context.Add("cancel");
            return Task.CompletedTask;
        }
    }
}

