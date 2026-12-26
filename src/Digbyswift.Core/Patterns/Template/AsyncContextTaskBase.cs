namespace Digbyswift.Core.Patterns.Template;

/// <summary>Defines the lifecycle of a task with overridable execution hooks.</summary>
public abstract class AsyncContextTaskBase
{
    /// <summary>Runs the task lifecycle in order.</summary>
    protected async Task RunAsync()
    {
        try
        {
            await SetupAsync();
            await ProcessAsync();
            await TeardownAsync();
        }
        catch (TaskCanceledException ex)
        {
            await HandleTaskCancelledErrorAsync(ex);
        }
        catch (Exception ex)
        {
            await HandleErrorAsync(ex);
        }
    }

    /// <summary>Performs setup before processing.</summary>
    protected virtual Task SetupAsync() => Task.CompletedTask;

    /// <summary>Performs the main task processing.</summary>
    protected abstract Task ProcessAsync();

    /// <summary>Performs teardown following successful processing.</summary>
    protected virtual Task TeardownAsync() => Task.CompletedTask;

    /// <summary>Handles cancellation reported as a TaskCanceledException.</summary>
    protected virtual Task HandleTaskCancelledErrorAsync(TaskCanceledException ex) => Task.CompletedTask;

    /// <summary>Handles an error raised during task execution.</summary>
    protected virtual Task HandleErrorAsync(Exception ex) => Task.CompletedTask;
}