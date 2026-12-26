using Digbyswift.Core.Exceptions;
using Digbyswift.Core.Http.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using NSubstitute;
using NUnit.Framework;

namespace Digbyswift.Core.Tests.Http.Extensions.HttpRequests.PathExtensions;

[TestFixture]
public class PathAndQueryWithOnlyKeyTests
{
    [TestCase(false)]
    [TestCase(true)]
    public void PathAndQueryWithOnlyKey_EncodesRepeatedValues_WhenKeyExists(bool useLegacyMethod)
    {
        var request = Substitute.For<HttpRequest>();
        var query = Substitute.For<IQueryCollection>();
        query.TryGetValue("key", out Arg.Any<StringValues>()).Returns(call =>
        {
            call[1] = new StringValues(new[] { "a&b", "x=y" });
            return true;
        });
        request.Query = query;

        var result = useLegacyMethod
            ? request.PathAndQueryKeyOnly("key", "fallback")
            : request.PathAndQueryWithOnlyKey("key", "fallback");

        Assert.That(result, Is.EqualTo("?key=a%26b&key=x%3Dy"));
    }

    [TestCase("a&b", "?key=a%26b")]
    [TestCase(null, "")]
    [TestCase(" ", "")]
    public void PathAndQueryWithOnlyKey_ReturnsEncodedDefault_WhenKeyIsMissing(string? fallback, string expected)
    {
        var request = Substitute.For<HttpRequest>();
        request.Query = Substitute.For<IQueryCollection>();

        var result = request.PathAndQueryWithOnlyKey("key", fallback);

        Assert.That(result, Is.EqualTo(expected));
    }

    [TestCase("")]
    [TestCase(" ")]
    public void PathAndQueryWithOnlyKey_ThrowsArgumentEmptyException_WhenKeyIsBlank(string key)
    {
        var request = Substitute.For<HttpRequest>();

        Assert.That(() => request.PathAndQueryWithOnlyKey(key, null), Throws.TypeOf<ArgumentEmptyException>());
    }
}
