namespace Digbyswift.Core.Patterns.Template;

/// <summary>
/// Defines the lifecycle of a task with overridable execution hooks.
/// </summary>
/// <typeparam name="T">The type of context passed to each lifecycle hook.</typeparam>
public abstract class ContextTaskBase<T>
{
    /// <summary>
    /// Runs the task lifecycle and reports failures once after teardown.
    /// </summary>
    /// <param name="context">The task context.</param>
    public void Run(T context)
    {
        var failure = default(Exception);

        try
        {
            Setup(context);
            Process(context);
        }
        catch (Exception ex)
        {
            failure = ex;
        }
        finally
        {
            try
            {
                Teardown(context);
            }
            catch (Exception ex)
            {
                failure = failure is null ? ex : new AggregateException(failure, ex);
            }
        }

        if (failure is not null)
        {
            HandleError(context, failure);
        }
    }

    /// <summary>
    /// Performs setup before processing.
    /// </summary>
    protected virtual void Setup(T context)
    {
    }

    /// <summary>
    /// Performs the main task processing.
    /// </summary>
    protected abstract void Process(T context);

    /// <summary>
    /// Performs cleanup at the end of each run, including after incomplete setup or failed processing.
    /// </summary>
    protected virtual void Teardown(T context)
    {
    }

    /// <summary>
    /// Handles a failed run. Receives an aggregate when execution and teardown both fail.
    /// </summary>
    protected virtual void HandleError(T context, Exception ex)
    {
    }
}
