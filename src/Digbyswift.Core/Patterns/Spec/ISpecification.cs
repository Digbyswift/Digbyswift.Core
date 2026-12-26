namespace Digbyswift.Core.Patterns.Spec;

/// <summary>
/// An interface for defining a specification test.
/// </summary>
/// <example>
/// <code>
/// public class IsHomepageSpecification : ISpecification&lt;ICollection&gt;
/// {
///     public bool IsSatisfiedBy(ICollection coll) => coll.Count > 0;
/// }
/// </code>
/// <code>
/// public class IsInFutureSpecification(TimeZoneInfo currentTimeZone) : ISpecification&lt;DateTimeOffset&gt;
/// {
///     public bool IsSatisfiedBy(DateTimeOffset dateTimeToCheck)
///     {
///         var now = TimeZoneInfo.ConvertTime(DateTime.UtcNow, currentTimeZone);
///
///         return dateTimeToCheck > now;
///     }
/// }
/// </code>
/// </example>
/// <typeparam name="T">The type upon which to base the test.</typeparam>
public interface ISpecification<in T>
{
    /// <summary>
    /// Determines whether the supplied object satisfies the specification.
    /// </summary>
    bool IsSatisfiedBy(T obj);
}
