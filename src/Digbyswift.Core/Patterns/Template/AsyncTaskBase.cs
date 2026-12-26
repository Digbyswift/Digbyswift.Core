namespace Digbyswift.Core.Patterns.Template;

/// <summary>Defines the lifecycle of a task with overridable execution hooks.</summary>
public abstract class AsyncTaskBase<T>
{
    /// <summary>Runs the task lifecycle in order.</summary>
    public async Task RunAsync(T context)
    {
        try
        {
            await SetupAsync(context);
            await ProcessAsync(context);
            await TeardownAsync(context);
        }
        catch (TaskCanceledException ex)
        {
            await HandleTaskCancelledErrorAsync(context, ex);
        }
        catch (Exception ex)
        {
            await HandleErrorAsync(context, ex);
        }
    }

    /// <summary>Performs setup before processing.</summary>
    protected virtual Task SetupAsync(T context) => Task.CompletedTask;

    /// <summary>Performs the main task processing.</summary>
    protected abstract Task ProcessAsync(T context);

    /// <summary>Performs teardown following successful processing.</summary>
    protected virtual Task TeardownAsync(T context) => Task.CompletedTask;

    /// <summary>Handles cancellation reported as a TaskCanceledException.</summary>
    protected virtual Task HandleTaskCancelledErrorAsync(T context, TaskCanceledException ex) => Task.CompletedTask;

    /// <summary>Handles an error raised during task execution.</summary>
    protected virtual Task HandleErrorAsync(T context, Exception ex) => Task.CompletedTask;
}