using Digbyswift.Core.Extensions;
using NUnit.Framework;

namespace Digbyswift.Core.Tests.Extensions.DateExtensions;

[TestFixture]
public class ToUnixTimeSecondsTests
{
    [TestCase(-15_000_000L, -2L)]
    [TestCase(-1L, -1L)]
    [TestCase(0L, 0L)]
    [TestCase(15_000_000L, 1L)]
    public void ToUnixTimeSeconds_RoundsDown_WhenValueIsUtc(long ticksFromEpoch, long expected)
    {
        // Arrange
        var value = DateTimeOffset.FromUnixTimeSeconds(0).UtcDateTime.AddTicks(ticksFromEpoch);

        // Act
        var seconds = value.ToUnixTimeSeconds();

        // Assert
        Assert.That(seconds, Is.EqualTo(expected));
    }

    [Test]
    public void ToUnixTimeSeconds_TreatsValueAsUtc_WhenKindIsUnspecified()
    {
        // Arrange
        var value = new DateTime(1970, 1, 2, 0, 0, 0, DateTimeKind.Unspecified);

        // Act
        var seconds = value.ToUnixTimeSeconds();

        // Assert
        Assert.That(seconds, Is.EqualTo(86_400L));
    }

    [Test]
    public void ToUnixTimeSeconds_UsesUtcInstant_WhenKindIsLocal()
    {
        // Arrange
        var value = new DateTime(2000, 1, 1, 12, 0, 0, DateTimeKind.Utc).ToLocalTime();

        // Act
        var seconds = value.ToUnixTimeSeconds();

        // Assert
        Assert.That(seconds, Is.EqualTo(946_728_000L));
    }
}
