using Digbyswift.Core.Extensions;
using NUnit.Framework;

namespace Digbyswift.Core.Tests.Extensions;

[TestFixture]
public class EnumerableExtensionsTests
{
    [Test]
    public void MinOrDefault_EnumeratesSourceOnce_WhenSourceIsAnIterator()
    {
        var enumerationCount = 0;
        var source = GetValues();

        var result = source.MinOrDefault();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result, Is.EqualTo(2));
            Assert.That(enumerationCount, Is.EqualTo(1));
        }

        IEnumerable<int> GetValues()
        {
            enumerationCount++;
            yield return 5;
            yield return 2;
            yield return 8;
        }
    }

    [Test]
    public void MaxOrDefault_EnumeratesSourceOnce_WhenSourceIsAnIterator()
    {
        var enumerationCount = 0;
        var source = GetValues();

        var result = source.MaxOrDefault();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result, Is.EqualTo(8));
            Assert.That(enumerationCount, Is.EqualTo(1));
        }

        IEnumerable<int> GetValues()
        {
            enumerationCount++;
            yield return 5;
            yield return 8;
            yield return 2;
        }
    }
}
