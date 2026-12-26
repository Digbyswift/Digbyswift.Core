namespace Digbyswift.Core.Patterns.Pipelines;

/// <summary>
/// Describes the current state of a pipeline.
/// </summary>
public enum PipelineStatus
{
    /// <summary>
    /// The pipeline has not started.
    /// </summary>
    None,

    /// <summary>
    /// The pipeline is running.
    /// </summary>
    Running,

    /// <summary>
    /// The pipeline is complete.
    /// </summary>
    Complete,

    /// <summary>
    /// The pipeline has been aborted.
    /// </summary>
    Aborted = 10,

    /// <summary>
    /// The pipeline has errored.
    /// </summary>
    Errored = 11
}