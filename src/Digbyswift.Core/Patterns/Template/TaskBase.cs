namespace Digbyswift.Core.Patterns.Template;

/// <summary>Defines the lifecycle of a task with overridable execution hooks.</summary>
public abstract class TaskBase
{
    /// <summary>Runs the task lifecycle in order.</summary>
    public void Run()
    {
        try
        {
            Setup();
            Process();
            Teardown();
        }
        catch (Exception ex)
        {
            HandleError(ex);
        }
    }

    /// <summary>Performs setup before processing.</summary>
    protected virtual void Setup()
    {
    }

    /// <summary>Performs the main task processing.</summary>
    protected abstract void Process();

    /// <summary>Performs teardown following successful processing.</summary>
    protected virtual void Teardown()
    {
    }

    /// <summary>Handles an error raised during task execution.</summary>
    protected virtual void HandleError(Exception ex)
    {
    }
}