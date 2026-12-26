#if !NET48
using Digbyswift.Core.Comparisons;
using NUnit.Framework;

namespace Digbyswift.Core.Tests.Comparisons;

[TestFixture]
public class NaturalStringComparerTests
{
    [TestCase("item9223372036854775808", "item10000000000000000000")]
    [TestCase("item9223372036854775808", "item9223372036854775809")]
    [TestCase("item0009223372036854775808", "item9223372036854775809")]
    [TestCase("item٢", "item١٠")]
    public void Compare_OrdersDigitRunsByValue_WhenTheyCannotBeParsedAsInt64(string smaller, string larger)
    {
        var comparer = NaturalStringComparer.Ordinal;

        using (Assert.EnterMultipleScope())
        {
            Assert.That(comparer.Compare(smaller, larger), Is.LessThan(0));
            Assert.That(comparer.Compare(larger, smaller), Is.GreaterThan(0));
        }
    }
}
#endif
