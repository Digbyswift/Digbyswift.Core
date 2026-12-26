using System.Collections;
using System.Net;
using Digbyswift.Core.Http.Extensions;
using NUnit.Framework;

namespace Digbyswift.Core.Tests.Http.Extensions;

[TestFixture]
public class HttpResponseMessageExtensionsTests
{
    [Test]
    public void StatusCodesRequiringRetries_HidesBackingArray_WhenAccessedByCaller()
    {
        var codes = HttpResponseMessageExtensions.StatusCodesRequiringRetries;

        using (Assert.EnterMultipleScope())
        {
            Assert.That(codes, Is.Not.InstanceOf<ICollection<HttpStatusCode>>());
            Assert.That((codes as ICollection)?.SyncRoot, Is.Not.InstanceOf<HttpStatusCode[]>());
        }
    }

    [TestCase(HttpStatusCode.RequestTimeout, true)]
    [TestCase(HttpStatusCode.OK, false)]
    public void IsStatusCodeSuitableForRetry_UsesConfiguredCodes_ForResponse(HttpStatusCode statusCode, bool expected)
    {
        using var response = new HttpResponseMessage(statusCode);

        Assert.That(response.IsStatusCodeSuitableForRetry(), Is.EqualTo(expected));
    }
}
