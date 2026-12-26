namespace Digbyswift.Core.Patterns.Pipelines;

/// <summary>
/// Executes registered processing steps in order.
/// </summary>
/// <typeparam name="TContext">The type of context passed between pipeline steps.</typeparam>
public abstract class PipelineBase<TContext> where TContext : PipelineContextBase
{
    /// <summary>
    /// List of filters in the pipeline.
    /// </summary>
    private readonly List<IStep<TContext>> _steps = [];

    /// <summary>
    /// Register a filter (a unique step) in the pipeline.
    /// </summary>
    /// <param name="step">A step implementing the IStep interface.</param>
    public PipelineBase<TContext> Register(IStep<TContext> step)
    {
#if NET8_0_OR_GREATER
        ArgumentNullException.ThrowIfNull(step);
#else
        if (step == null)
            throw new ArgumentNullException(nameof(step));
#endif

        _steps.Add(step);
        return this;
    }

    /// <summary>
    /// Start processing/executing the filters using the context provided.
    /// </summary>
    /// <param name="context">The context/input the filters will process as part of the pipeline.</param>
    public virtual Task<TContext> ProcessAsync(TContext context)
    {
        return ProcessAsync(context, CancellationToken.None);
    }

    /// <summary>
    /// Executes the pipeline with cooperative cancellation.
    /// </summary>
    /// <param name="context">The context passed to the pipeline steps.</param>
    /// <param name="cancellationToken">The token that cancels pipeline execution.</param>
    /// <returns>The context returned by the last executed step.</returns>
    /// <exception cref="OperationCanceledException">The cancellation token was canceled.</exception>
    public virtual async Task<TContext> ProcessAsync(TContext context, CancellationToken cancellationToken)
    {
#if NET8_0_OR_GREATER
        ArgumentNullException.ThrowIfNull(context);
#else
        if (context == null)
            throw new ArgumentNullException(nameof(context));
#endif

        cancellationToken.ThrowIfCancellationRequested();

        try
        {
            ProcessStart(context);
            cancellationToken.ThrowIfCancellationRequested();

            if (!context.IsFurtherExecutionPrevented)
                context.PipelineStatus = PipelineStatus.Running;

            foreach (var filter in _steps)
            {
                if (context.IsFurtherExecutionPrevented)
                    break;

                ProcessStepStart(context);
                cancellationToken.ThrowIfCancellationRequested();
                if (context.IsFurtherExecutionPrevented)
                    break;

                context = filter is ICancelableStep<TContext> cancelableStep
                    ? await cancelableStep.ExecuteAsync(context, cancellationToken)
                    : await filter.ExecuteAsync(context);
                cancellationToken.ThrowIfCancellationRequested();
                if (!context.IsFurtherExecutionPrevented)
                    context.PipelineStatus = PipelineStatus.Running;

                ProcessStepFinish(context);
                cancellationToken.ThrowIfCancellationRequested();

                if (context.IsFurtherExecutionPrevented)
                    break;
            }

            if (context.PipelineStatus == PipelineStatus.Running)
            {
                context.PipelineStatus = PipelineStatus.Complete;
            }

            ProcessFinish(context);
            return context;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            context.PipelineStatus = PipelineStatus.Aborted;
            throw;
        }
    }

    /// <summary>
    /// Called before the pipeline starts.
    /// </summary>
    public virtual void ProcessStart(TContext pipelineContextBase)
    {
    }

    /// <summary>
    /// Called before a registered step executes.
    /// </summary>
    public virtual void ProcessStepStart(TContext pipelineContextBase)
    {
    }

    /// <summary>
    /// Called after a registered step executes.
    /// </summary>
    public virtual void ProcessStepFinish(TContext pipelineContextBase)
    {
    }

    /// <summary>
    /// Called after the pipeline completes or stops.
    /// </summary>
    public virtual void ProcessFinish(TContext pipelineContextBase)
    {
    }
}
