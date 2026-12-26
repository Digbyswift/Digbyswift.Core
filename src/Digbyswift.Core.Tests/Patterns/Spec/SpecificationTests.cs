using Digbyswift.Core.Patterns.Spec;
using NUnit.Framework;

namespace Digbyswift.Core.Tests.Patterns.Spec;

[TestFixture]
public class SpecificationTests
{
    [TestCase("", false)]
    [TestCase("value", true)]
    public void IsSatisfiedBy_ReturnsImplementationResult_WhenUsedContravariantly(string value, bool expected)
    {
        ISpecification<string> specification = new NonEmptySpecification();

        var result = specification.IsSatisfiedBy(value);

        Assert.That(result, Is.EqualTo(expected));
    }

    private sealed class NonEmptySpecification : ISpecification<object>
    {
        public bool IsSatisfiedBy(object obj) => obj is string value && value.Length > 0;
    }
}

