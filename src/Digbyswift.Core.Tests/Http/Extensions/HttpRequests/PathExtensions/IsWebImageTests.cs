using Digbyswift.Core.Http.Extensions;
using Microsoft.AspNetCore.Http;
using NSubstitute;
using NUnit.Framework;

namespace Digbyswift.Core.Tests.Http.Extensions.HttpRequests.PathExtensions;

[TestFixture]
public class IsWebImageTests
{
    [TestCase("/photo.GIF", true)]
    [TestCase("/photo.webp", true)]
    [TestCase("/photo.jpg", true)]
    [TestCase("/photo.JPEG", true)]
    [TestCase("/photo.png", true)]
    [TestCase("/photo.svg", false)]
    [TestCase("/photo.png.txt", false)]
    [TestCase("", false)]
    public void IsWebImage_ReturnsExpectedResult_ForPath(string path, bool expected)
    {
        var request = Substitute.For<HttpRequest>();
        request.Path = new PathString(path);

        var result = request.IsWebImage();

        Assert.That(result, Is.EqualTo(expected));
    }

    [TestCase("/photo.SVG", true)]
    [TestCase("/photo.png", false)]
    [TestCase("", false)]
    public void IsSvg_ReturnsExpectedResult_ForPath(string path, bool expected)
    {
        var request = Substitute.For<HttpRequest>();
        request.Path = new PathString(path);

        var result = request.IsSvg();

        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void IsSvg_ReturnsFalse_WhenPathIsDefault()
    {
        var request = Substitute.For<HttpRequest>();
        request.Path = default;

        Assert.That(request.IsSvg(), Is.False);
    }
}

