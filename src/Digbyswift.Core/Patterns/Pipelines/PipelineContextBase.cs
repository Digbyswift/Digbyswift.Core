namespace Digbyswift.Core.Patterns.Pipelines;

/// <summary>
/// Stores the status and execution state of a pipeline.
/// </summary>
public abstract class PipelineContextBase
{
    /// <summary>
    /// Gets the current status of the pipeline.
    /// </summary>
    public PipelineStatus PipelineStatus { get; internal set; } = PipelineStatus.None;

    /// <summary>
    /// Gets a value indicating whether gets whether remaining steps should be skipped.
    /// </summary>
    public bool IsFurtherExecutionPrevented { get; private set; }

    /// <summary>
    /// Stops further pipeline execution with the specified status.
    /// </summary>
    public void PreventFurtherExecution(PipelineStatus status = PipelineStatus.Complete)
    {
        PipelineStatus = status;
        IsFurtherExecutionPrevented = true;
    }
}