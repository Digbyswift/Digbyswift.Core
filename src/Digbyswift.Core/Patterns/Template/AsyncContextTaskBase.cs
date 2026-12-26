namespace Digbyswift.Core.Patterns.Template;

/// <summary>
/// Defines the lifecycle of a task with overridable execution hooks.
/// </summary>
public abstract class AsyncContextTaskBase
{
    /// <summary>
    /// Runs the task lifecycle and reports failures once after teardown.
    /// </summary>
    protected Task RunAsync()
    {
        return RunAsync(CancellationToken.None);
    }

    /// <summary>
    /// Runs the task with cooperative cancellation and always runs teardown.
    /// </summary>
    /// <param name="cancellationToken">The token that cancels setup and processing.</param>
    protected async Task RunAsync(CancellationToken cancellationToken)
    {
        var failure = default(Exception);

        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            await SetupAsync(cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            await ProcessAsync(cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
        }
        catch (Exception ex)
        {
            failure = ex;
        }
        finally
        {
            try
            {
                await TeardownAsync();
            }
            catch (Exception ex)
            {
                failure = failure is null ? ex : new AggregateException(failure, ex);
            }
        }

        if (failure is not null)
        {
            await HandleFailureAsync(failure, cancellationToken);
        }
    }

    /// <summary>
    /// Performs setup before processing.
    /// </summary>
    protected virtual Task SetupAsync() => Task.CompletedTask;

    /// <summary>
    /// Performs setup with cooperative cancellation.
    /// </summary>
    /// <param name="cancellationToken">The token that cancels setup.</param>
    protected virtual Task SetupAsync(CancellationToken cancellationToken)
    {
        return SetupAsync();
    }

    /// <summary>
    /// Performs the main task processing.
    /// </summary>
    protected abstract Task ProcessAsync();

    /// <summary>
    /// Performs the main task processing with cooperative cancellation.
    /// </summary>
    /// <param name="cancellationToken">The token that cancels processing.</param>
    protected virtual Task ProcessAsync(CancellationToken cancellationToken)
    {
        return ProcessAsync();
    }

    /// <summary>
    /// Performs cleanup at the end of each run, including after incomplete setup or failed processing.
    /// </summary>
    protected virtual Task TeardownAsync() => Task.CompletedTask;

    /// <summary>
    /// Handles cancellation reported as a TaskCanceledException.
    /// </summary>
    protected virtual Task HandleTaskCancelledErrorAsync(TaskCanceledException ex) => Task.CompletedTask;

    /// <summary>
    /// Handles a failed run. Receives an aggregate when execution and teardown both fail.
    /// </summary>
    protected virtual Task HandleErrorAsync(Exception ex) => Task.CompletedTask;

    private Task HandleFailureAsync(Exception exception, CancellationToken cancellationToken)
    {
        if (exception is TaskCanceledException cancellation)
            return HandleTaskCancelledErrorAsync(cancellation);

        if (exception is OperationCanceledException && cancellationToken.IsCancellationRequested)
        {
#if NET48
            // On .NET Framework, the task constructor carries the cancellation token.
            return HandleTaskCancelledErrorAsync(new TaskCanceledException(Task.FromCanceled(cancellationToken)));
#else
            return HandleTaskCancelledErrorAsync(new TaskCanceledException(exception.Message, exception, cancellationToken));
#endif
        }

        return HandleErrorAsync(exception);
    }
}
