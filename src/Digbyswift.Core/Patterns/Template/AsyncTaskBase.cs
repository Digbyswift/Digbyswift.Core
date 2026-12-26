namespace Digbyswift.Core.Patterns.Template;

/// <summary>
/// Defines the lifecycle of a task with overridable execution hooks.
/// </summary>
/// <typeparam name="T">The type of context passed to each lifecycle hook.</typeparam>
public abstract class AsyncTaskBase<T>
{
    /// <summary>
    /// Runs the task lifecycle and reports failures once after teardown.
    /// </summary>
    public Task RunAsync(T context)
    {
        return RunAsync(context, CancellationToken.None);
    }

    /// <summary>
    /// Runs the task with cooperative cancellation and always runs teardown.
    /// </summary>
    /// <param name="context">The task context.</param>
    /// <param name="cancellationToken">The token that cancels setup and processing.</param>
    public async Task RunAsync(T context, CancellationToken cancellationToken)
    {
        var failure = default(Exception);

        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            await SetupAsync(context, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            await ProcessAsync(context, cancellationToken);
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
                await TeardownAsync(context);
            }
            catch (Exception ex)
            {
                failure = failure is null ? ex : new AggregateException(failure, ex);
            }
        }

        if (failure is not null)
        {
            await HandleFailureAsync(context, failure, cancellationToken);
        }
    }

    /// <summary>
    /// Performs setup before processing.
    /// </summary>
    protected virtual Task SetupAsync(T context) => Task.CompletedTask;

    /// <summary>
    /// Performs setup with cooperative cancellation.
    /// </summary>
    /// <param name="context">The task context.</param>
    /// <param name="cancellationToken">The token that cancels setup.</param>
    protected virtual Task SetupAsync(T context, CancellationToken cancellationToken)
    {
        return SetupAsync(context);
    }

    /// <summary>
    /// Performs the main task processing.
    /// </summary>
    protected abstract Task ProcessAsync(T context);

    /// <summary>
    /// Performs the main task processing with cooperative cancellation.
    /// </summary>
    /// <param name="context">The task context.</param>
    /// <param name="cancellationToken">The token that cancels processing.</param>
    protected virtual Task ProcessAsync(T context, CancellationToken cancellationToken)
    {
        return ProcessAsync(context);
    }

    /// <summary>
    /// Performs cleanup at the end of each run, including after incomplete setup or failed processing.
    /// </summary>
    protected virtual Task TeardownAsync(T context) => Task.CompletedTask;

    /// <summary>
    /// Handles cancellation reported as a TaskCanceledException.
    /// </summary>
    protected virtual Task HandleTaskCancelledErrorAsync(T context, TaskCanceledException ex) => Task.CompletedTask;

    /// <summary>
    /// Handles a failed run. Receives an aggregate when execution and teardown both fail.
    /// </summary>
    protected virtual Task HandleErrorAsync(T context, Exception ex) => Task.CompletedTask;

    private Task HandleFailureAsync(T context, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is TaskCanceledException cancellation)
            return HandleTaskCancelledErrorAsync(context, cancellation);

        if (exception is OperationCanceledException && cancellationToken.IsCancellationRequested)
        {
#if NET48
            // On .NET Framework, the task constructor carries the cancellation token.
            return HandleTaskCancelledErrorAsync(context, new TaskCanceledException(Task.FromCanceled(cancellationToken)));
#else
            return HandleTaskCancelledErrorAsync(context, new TaskCanceledException(exception.Message, exception, cancellationToken));
#endif
        }

        return HandleErrorAsync(context, exception);
    }
}
