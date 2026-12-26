namespace Digbyswift.Core.Patterns.Template;

/// <summary>
/// Defines the lifecycle of a task with overridable execution hooks.
/// </summary>
public abstract class TaskBase
{
    /// <summary>
    /// Runs the task lifecycle and reports failures once after teardown.
    /// </summary>
    public void Run()
    {
        var failure = default(Exception);

        try
        {
            Setup();
            Process();
        }
        catch (Exception ex)
        {
            failure = ex;
        }
        finally
        {
            try
            {
                Teardown();
            }
            catch (Exception ex)
            {
                failure = failure is null ? ex : new AggregateException(failure, ex);
            }
        }

        if (failure is not null)
        {
            HandleError(failure);
        }
    }

    /// <summary>
    /// Performs setup before processing.
    /// </summary>
    protected virtual void Setup()
    {
    }

    /// <summary>
    /// Performs the main task processing.
    /// </summary>
    protected abstract void Process();

    /// <summary>
    /// Performs cleanup at the end of each run, including after incomplete setup or failed processing.
    /// </summary>
    protected virtual void Teardown()
    {
    }

    /// <summary>
    /// Handles a failed run. Receives an aggregate when execution and teardown both fail.
    /// </summary>
    protected virtual void HandleError(Exception ex)
    {
    }
}
