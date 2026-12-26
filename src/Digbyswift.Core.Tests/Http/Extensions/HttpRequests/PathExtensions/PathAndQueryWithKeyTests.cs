using Digbyswift.Core.Exceptions;
using Digbyswift.Core.Http.Extensions;
using Microsoft.AspNetCore.Http;
using NSubstitute;
using NUnit.Framework;

namespace Digbyswift.Core.Tests.Http.Extensions.HttpRequests.PathExtensions;

[TestFixture]
public class PathAndQueryWithKeyTests
{
    [TestCase("", "/base/my%20path?key=a%26b")]
    [TestCase("?other=a+b", "/base/my%20path?other=a+b&key=a%26b")]
    [TestCase("?KEY=old&other=a%20b&%6Bey=again", "/base/my%20path?key=a%26b&other=a%20b")]
    [TestCase("?key&other=x&other=y", "/base/my%20path?key=a%26b&other=x&other=y")]
    public void PathAndQueryWithKey_AddsOrReplacesKey_WhilePreservingOtherParameters(string query, string expected)
    {
        // Arrange
        var request = Substitute.For<HttpRequest>();
        request.PathBase = new PathString("/base");
        request.Path = new PathString("/my path");
        request.QueryString = new QueryString(query);

        // Act
        var result = request.PathAndQueryWithKey("key", "a&b");

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [TestCase("")]
    [TestCase(" ")]
    public void PathAndQueryWithKey_ThrowsArgumentEmptyException_WhenKeyIsBlank(string key)
    {
        var request = Substitute.For<HttpRequest>();

        Assert.That(() => request.PathAndQueryWithKey(key, "value"), Throws.TypeOf<ArgumentEmptyException>());
    }

    [Test]
    public void PathAndQueryWithKey_ThrowsArgumentNullException_WhenValueIsNull()
    {
        var request = Substitute.For<HttpRequest>();

        Assert.That(() => request.PathAndQueryWithKey("key", null!), Throws.ArgumentNullException);
    }

    [TestCase("")]
    [TestCase(" ")]
    public void PathAndQueryWithoutKey_ThrowsArgumentEmptyException_WhenKeyIsBlank(string key)
    {
        var request = Substitute.For<HttpRequest>();

        Assert.That(() => request.PathAndQueryWithoutKey(key), Throws.TypeOf<ArgumentEmptyException>());
    }
}

