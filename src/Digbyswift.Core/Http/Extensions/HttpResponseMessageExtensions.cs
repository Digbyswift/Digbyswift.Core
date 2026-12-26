using System.Collections;
using System.Net;

namespace Digbyswift.Core.Http.Extensions;

public static class HttpResponseMessageExtensions
{
    /// <summary>
    /// Contains the HTTP status codes considered for retry.
    /// </summary>
    public static readonly IReadOnlyList<HttpStatusCode> StatusCodesRequiringRetries = new RetryStatusList(
    [
        HttpStatusCode.Unauthorized, // 401
        HttpStatusCode.Forbidden, // 403
        HttpStatusCode.RequestTimeout, // 408
#if NETSTANDARD2_1
        (HttpStatusCode)429, // 429
#else
        HttpStatusCode.TooManyRequests, // 429
#endif
        HttpStatusCode.InternalServerError, // 500
        HttpStatusCode.BadGateway, // 502
        HttpStatusCode.ServiceUnavailable, // 503
        HttpStatusCode.GatewayTimeout, // 504
    ]);

    /// <summary>
    /// Returns whether the response status appears in the retry status codes.
    /// </summary>
    public static bool IsStatusCodeSuitableForRetry(this HttpResponseMessage message)
    {
        return StatusCodesRequiringRetries.Contains(message.StatusCode);
    }

    private sealed class RetryStatusList(HttpStatusCode[] codes) : IReadOnlyList<HttpStatusCode>
    {
        public int Count => codes.Length;

        public HttpStatusCode this[int index] => codes[index];

        public IEnumerator<HttpStatusCode> GetEnumerator() => ((IEnumerable<HttpStatusCode>)codes).GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
