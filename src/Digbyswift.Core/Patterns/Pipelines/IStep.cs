namespace Digbyswift.Core.Patterns.Pipelines;

/// <summary>
/// Defines an asynchronous processing step in a pipeline.
/// </summary>
/// <typeparam name="T">The type of context passed to the step.</typeparam>
public interface IStep<T> where T : PipelineContextBase
{
    /// <summary>
    /// Filter implementing this method would perform processing on the input type T.
    /// </summary>
    /// <param name="context">The input to be executed by the filter.</param>
    Task<T> ExecuteAsync(T context);
}
