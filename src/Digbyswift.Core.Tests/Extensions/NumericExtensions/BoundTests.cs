using Digbyswift.Core.Extensions;
using NUnit.Framework;

namespace Digbyswift.Core.Tests.Extensions.NumericExtensions;

[TestFixture]
public class BoundTests
{
    [TestCase(1, 2)]
    [TestCase(2, 2)]
    [TestCase(3, 3)]
    [TestCase(4, 4)]
    [TestCase(5, 4)]
    public void Bound_ReturnsClampedValue_ForAllNumericOverloads(int value, int expected)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(((ushort)value).Bound(2, 4), Is.EqualTo(expected));
            Assert.That(((short)value).Bound(2, 4), Is.EqualTo(expected));
            Assert.That(((uint)value).Bound(2, 4), Is.EqualTo(expected));
            Assert.That(value.Bound(2, 4), Is.EqualTo(expected));
            Assert.That(((ulong)value).Bound(2, 4), Is.EqualTo(expected));
            Assert.That(((long)value).Bound(2, 4), Is.EqualTo(expected));
            Assert.That(((double)value).Bound(2, 4), Is.EqualTo(expected));
            Assert.That(((decimal)value).Bound(2, 4), Is.EqualTo(expected));
        }
    }

    [Test]
    public void Bound_ThrowsArgumentException_WhenBoundsAreReversed()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(() => ((ushort)3).Bound(4, 2), Throws.ArgumentException);
            Assert.That(() => ((short)3).Bound(4, 2), Throws.ArgumentException);
            Assert.That(() => 3u.Bound(4, 2), Throws.ArgumentException);
            Assert.That(() => 3.Bound(4, 2), Throws.ArgumentException);
            Assert.That(() => 3ul.Bound(4, 2), Throws.ArgumentException);
            Assert.That(() => 3L.Bound(4, 2), Throws.ArgumentException);
            Assert.That(() => 3d.Bound(4, 2), Throws.ArgumentException);
            Assert.That(() => 3m.Bound(4, 2), Throws.ArgumentException);
        }
    }

    [Test]
    public void Bound_ReturnsNaN_WhenValueIsNaN()
    {
        Assert.That(Double.NaN.Bound(0, 1), Is.NaN);
    }
}

