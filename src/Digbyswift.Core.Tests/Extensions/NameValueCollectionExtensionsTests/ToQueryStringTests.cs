using System.Collections.Specialized;
using Digbyswift.Core.Extensions;
using NUnit.Framework;

namespace Digbyswift.Core.Tests.Extensions.NameValueCollectionExtensionsTests;

[TestFixture]
public class ToQueryStringTests
{
    [Test]
    public void ToQueryString_EncodesEachPair_WhenKeysHaveRepeatedValues()
    {
        // Arrange
        var source = new NameValueCollection
        {
            { "tag &", "red,blue" },
            { "tag &", "grün+green" },
            { "filter", "x=y#z" }
        };

        // Act
        var result = source.ToQueryString();

        // Assert
        Assert.That(result, Is.EqualTo("tag%20%26=red%2Cblue&tag%20%26=gr%C3%BCn%2Bgreen&filter=x%3Dy%23z"));
    }

    [Test]
    public void ToQueryString_EmitsEmptyComponents_WhenKeyOrValueIsMissing()
    {
        // Arrange
        var source = new NameValueCollection
        {
            { null, "a&b" },
            { "null", null },
            { "empty", String.Empty }
        };

        // Act
        var result = source.ToQueryString();

        // Assert
        Assert.That(result, Is.EqualTo("=a%26b&null=&empty="));
    }

    [Test]
    public void ToQueryString_ReturnsNull_WhenCollectionIsEmpty()
    {
        // Arrange
        var source = new NameValueCollection();

        // Act
        var result = source.ToQueryString();

        // Assert
        Assert.That(result, Is.Null);
    }

#if NET48
    [Test]
    public void ToQueryString_ThrowsArgumentNullException_WhenSourceIsNull()
    {
        // Arrange
        NameValueCollection source = null;

        // Act and assert
        Assert.That(() => NameValueCollectionExtensions.ToQueryString(source), Throws.ArgumentNullException.With.Property("ParamName").EqualTo("source"));
    }
#endif
}
