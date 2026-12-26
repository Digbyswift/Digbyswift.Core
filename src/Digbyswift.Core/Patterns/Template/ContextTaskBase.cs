namespace Digbyswift.Core.Patterns.Template;

/// <summary>Defines the lifecycle of a task with overridable execution hooks.</summary>
public abstract class ContextTaskBase<T>
{
    /// <summary>Runs the task lifecycle in order.</summary>
    public void Run(T context)
    {
        try
        {
            Setup(context);
            Process(context);
            Teardown(context);
        }
        catch (Exception ex)
        {
            HandleError(context, ex);
        }
    }

    /// <summary>Performs setup before processing.</summary>
    protected virtual void Setup(T context)
    {
    }

    /// <summary>Performs the main task processing.</summary>
    protected abstract void Process(T context);

    /// <summary>Performs teardown following successful processing.</summary>
    protected virtual void Teardown(T context)
    {
    }

    /// <summary>Handles an error raised during task execution.</summary>
    protected virtual void HandleError(T context, Exception ex)
    {
    }
}