using Digbyswift.Core.Http.Extensions;
using Digbyswift.Extensions.Http.Tests.MockObjects;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using Microsoft.Net.Http.Headers;
using NSubstitute;
using NUnit.Framework;

namespace Digbyswift.Core.Tests.Http.Extensions.HttpRequests;

[TestFixture]
public class RequestExtensionTests
{
    private HttpRequest _sut = null!;

    [SetUp]
    public void Setup()
    {
        var context = Substitute.For<HttpContext>();

        _sut = context.Request;
        _sut.Method = HttpMethod.Get.Method;
        _sut.Scheme = "http";
        _sut.Host = new HostString("localhost");
        _sut.Headers.Returns(new MockHeaderCollection());
    }

    [Test]
    public void GetAbsoluteUrl_PreservesPortAndEncoding_WhenRequestHasPathBase()
    {
        // Arrange
        _sut.Scheme = "https";
        _sut.Host = new HostString("[::1]", 8443);
        _sut.PathBase = new PathString("/my app");
        _sut.Path = new PathString("/item #1");
        _sut.QueryString = new QueryString("?q=a%2Bb");
        const string expected = "https://[::1]:8443/my%20app/item%20%231?q=a%2Bb";

        // Act
        var url = _sut.GetAbsoluteUrl();
        var uri = _sut.GetAbsoluteUri();

        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(url, Is.EqualTo(expected));
            Assert.That(uri.AbsoluteUri, Is.EqualTo(expected));
        }
    }

    [Test]
    public void GetAbsoluteBaseUrl_ReturnsOriginWithPort_WhenRequestHasPathBase()
    {
        // Arrange
        _sut.Host = new HostString("example.com", 8080);
        _sut.PathBase = new PathString("/app");
        _sut.Path = new PathString("/page");
        _sut.QueryString = new QueryString("?key=value");
        const string expected = "http://example.com:8080/";

        // Act
        var url = _sut.GetAbsoluteBaseUrl();
        var uri = _sut.GetAbsoluteBaseUri();

        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(url, Is.EqualTo(expected));
            Assert.That(uri.AbsoluteUri, Is.EqualTo(expected));
        }
    }

    #region PathHasExtension

    [TestCase("/.x")]
    [TestCase("/.X")]
    [TestCase("/.txt")]
    [TestCase("/.TXT")]
    [TestCase("/0.jpg")]
    [TestCase("/0.JPEG")]
    [TestCase("/a/a.x")]
    [TestCase("/a/a.X")]
    [TestCase("/a/a.jpeg")]
    [TestCase("/a/a.JPEG")]
    public void PathHasExtension_ReturnsTrue_WhenPathHasAnExtension(string path)
    {
        // Arrange
        _sut.Path = new PathString(path);

        // Act
        var result = _sut.PathHasFileExtension();

        // Assert
        Assert.That(result, Is.True);
    }

    [TestCase("/")]
    [TestCase("/0")]
    [TestCase("/0/")]
    [TestCase("/a")]
    [TestCase("/a/")]
    [TestCase("/A")]
    [TestCase("/A/")]
    [TestCase("/a/b")]
    [TestCase("/a/b/")]
    [TestCase("/A/B")]
    [TestCase("/A/B/")]
    public void PathHasExtension_ReturnsFalse_WhenPathHasNoExtension(string path)
    {
        // Arrange
        _sut.Path = new PathString(path);

        // Act
        var result = _sut.PathHasFileExtension();

        // Assert
        Assert.That(result, Is.False);
    }

    #endregion

    #region GetRawReferrer

    [Test]
    public void GetRawReferrer_ReturnsNull_WhenNoReferrerHeaderExists()
    {
        // Act
        var referrer = _sut.GetRawReferrer();

        // Assert
        Assert.That(referrer, Is.Null);
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void GetRawReferrer_ReturnsNull_WhenReferrerValueIsNullOrWhitespace(string? value)
    {
        // Arrange
        _sut.Headers.Add(HeaderNames.Referer, new StringValues(value));

        // Act
        var referrer = _sut.GetRawReferrer();

        // Assert
        Assert.That(referrer, Is.Null);
    }

    [TestCase("1")]
    [TestCase("#")]
    [TestCase(" # ")]
    [TestCase("/")]
    [TestCase("https://www.digbyswift.com")]
    public void GetRawReferrer_ReturnsValue_WhenReferrerValueIsNotNullOrWhitespace(string value)
    {
        // Arrange
        _sut.Headers.Add(HeaderNames.Referer, new StringValues(value));

        // Act
        var referrer = _sut.GetRawReferrer();

        // Assert
        Assert.That(referrer, Is.EqualTo(value));
    }

    #endregion

    #region GetReferrer

    [Test]
    public void GetReferrer_ReturnsNull_WhenNoReferrerHeaderExists()
    {
        // Act
        var referrer = _sut.GetReferrer();

        // Assert
        Assert.That(referrer, Is.Null);
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
#pragma warning disable S4144
    public void GetReferrer_ReturnsNull_WhenReferrerValueIsNullOrWhitespace(string? value)
    {
        // Arrange
        _sut.Headers.Add(HeaderNames.Referer, new StringValues(value));

        // Act
        var referrer = _sut.GetReferrer();

        // Assert
        Assert.That(referrer, Is.Null);
    }

    [TestCase("1")]
    [TestCase("1,2")]
    [TestCase("#")]
    [TestCase(" # ")]
    [TestCase("/")]
    [TestCase("/index.html")]
    [TestCase("/index.html,/default.html")]
    public void GetReferrer_ReturnsNull_WhenReferrerValueIsNotAbsolute(string? value)
#pragma warning restore S4144
    {
        // Arrange
        _sut.Headers.Add(HeaderNames.Referer, new StringValues(value));

        // Act
        var referrer = _sut.GetReferrer();

        // Assert
        Assert.That(referrer, Is.Null);
    }

    [TestCase("//www.digbyswift.com")]
    [TestCase("http://www.digbyswift.com")]
    [TestCase("https://www.digbyswift.com")]
    public void GetReferrer_ReturnsValue_WhenReferrerValueIsValidUrl(string value)
    {
        // Arrange
        _sut.Headers.Add(HeaderNames.Referer, new StringValues(value));
        var expectedResult = new Uri(value, UriKind.Absolute);

        // Act
        var referrer = _sut.GetReferrer();

        // Assert
        Assert.That(referrer, Is.EqualTo(expectedResult));
    }

    #endregion

    [TestCase("http://example.com/page", true)]
    [TestCase("http://shop.example.com/page", false)]
    [TestCase("http://example.com:8080/page", false)]
    public void GetSameHostReferrer_ReturnsUriOnlyForRequestOrigin_WhenReferrerIsAbsolute(string value, bool matches)
    {
        // Arrange
        _sut.Host = new HostString("example.com");
        _sut.Headers.Add(HeaderNames.Referer, new StringValues(value));
        var expected = matches ? new Uri(value) : null;

        // Act
        var referrer = _sut.GetSameHostReferrer();

        // Assert
        Assert.That(referrer, Is.EqualTo(expected));
    }

    [Test]
    public void GetSameHostReferrerOrDefault_ReturnsFallback_WhenReferrerIsFromSubdomain()
    {
        // Arrange
        _sut.Host = new HostString("example.com");
        _sut.Headers.Add(HeaderNames.Referer, new StringValues("http://shop.example.com/page"));

        // Act
        var referrer = _sut.GetSameHostReferrerOrDefault("/fallback");

        // Assert
        Assert.That(referrer, Is.EqualTo(new Uri("http://example.com/fallback")));
    }
}
