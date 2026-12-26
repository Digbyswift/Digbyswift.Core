using System.Collections.Specialized;
using Digbyswift.Core.Extensions;
using NUnit.Framework;

namespace Digbyswift.Core.Tests.Extensions.NameValueCollectionExtensionsTests;

[TestFixture]
public class ToDictionaryTests
{
    [Test]
    public void ToDictionary_PreservesIndividualValues_WhenKeyOccursMoreThanOnce()
    {
        // Arrange
        var collection = new NameValueCollection
        {
            { "tag", "red,blue" },
            { "tag", "green" },
            { "missing", null },
            { null, "unnamed" }
        };

        // Act
        var result = collection.ToDictionary();

        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.Keys, Is.EquivalentTo(new[] { "tag", "missing" }));
            Assert.That(result["tag"], Is.EqualTo(new[] { "red,blue", "green" }));
            Assert.That(result["missing"], Is.Empty);
        }
    }
}
