namespace Digbyswift.Core.Patterns.Pipelines;

/// <summary>
/// Defines a pipeline step that can observe cancellation during execution.
/// </summary>
/// <typeparam name="T">The type of context passed between pipeline steps.</typeparam>
public interface ICancelableStep<T> : IStep<T> where T : PipelineContextBase
{
    /// <summary>
    /// Executes the step with cooperative cancellation.
    /// </summary>
    /// <param name="context">The input context.</param>
    /// <param name="cancellationToken">The token that cancels this step.</param>
    /// <returns>The context to pass to the remaining pipeline steps.</returns>
    Task<T> ExecuteAsync(T context, CancellationToken cancellationToken);
}
