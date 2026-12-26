using System.Collections.Specialized;
using Digbyswift.Core.Extensions;
using NUnit.Framework;

namespace Digbyswift.Core.Tests.Extensions.NameValueCollectionExtensionsTests;

[TestFixture]
public class CopyToTests
{
    [Test]
    public void CopyTo_AddsSeparateValues_WhenDestinationAlreadyContainsOtherKeys()
    {
        // Arrange
        var collection = new NameValueCollection { { "tag", "a,b" }, { "tag", "c" } };
        var destination = new Dictionary<string, string[]> { ["existing"] = ["value"] };

        // Act
        collection.CopyTo(destination);

        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(destination["tag"], Is.EqualTo(new[] { "a,b", "c" }));
            Assert.That(destination["existing"], Is.EqualTo(new[] { "value" }));
        }
    }
}
