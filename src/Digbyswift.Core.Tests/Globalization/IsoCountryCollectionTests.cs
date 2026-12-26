using System.Collections;
using System.Collections.Generic;
using Digbyswift.Core.Globalization;
using NUnit.Framework;

namespace Digbyswift.Core.Tests.Globalization;

[TestFixture]
public class IsoCountryCollectionTests
{
    [Test]
    public void Items_HasConstantCountValue()
    {
        // Arrange
        const int expectedCountryCount = 249;

        // Act
        var countryCount = IsoCountryCollection.Items.Count;

        // Assert
        Assert.That(countryCount, Is.EqualTo(expectedCountryCount));
    }

    [Test]
    public void Items_RejectsMutableCollectionCasts_WhenAccessedByCaller()
    {
        // Arrange
        var items = IsoCountryCollection.Items;

        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(items, Is.Not.InstanceOf<ICollection<IsoCountry>>());
            Assert.That(items, Is.Not.InstanceOf<IList>());
        }
    }
}
