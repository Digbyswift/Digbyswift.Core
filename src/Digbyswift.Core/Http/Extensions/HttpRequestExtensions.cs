using System.Net;
using Digbyswift.Core.Constants;
using Digbyswift.Core.Exceptions;
using Digbyswift.Core.Extensions;
using Digbyswift.Core.Extensions.Validation;
using Digbyswift.Core.Http.Constants;
using Microsoft.AspNetCore.Http;
using Microsoft.Net.Http.Headers;

namespace Digbyswift.Core.Http.Extensions;

public static class HttpRequestExtensions
{
    private static readonly string[] _jpegPngExtensions = [".png", ".jpg", ".jpeg"];
    private static readonly string[] _webImageExtensions = [".gif", ".webp", .. _jpegPngExtensions];

    #region Uri/Url

    /// <summary>
    /// Returns the absolute request URI, including the port, path base, path, and query.
    /// </summary>
    public static Uri GetAbsoluteUri(this HttpRequest request)
    {
        return new Uri(request.GetAbsoluteUrl(), UriKind.Absolute);
    }

    /// <summary>
    /// Returns the encoded absolute request URL, including the port, path base, path, and query.
    /// </summary>
    public static string GetAbsoluteUrl(this HttpRequest request)
    {
        var path = GetEncodedPath(request);
        return String.Concat(GetAbsoluteAuthority(request), path.Length == 0 ? "/" : path, request.QueryString.ToUriComponent());
    }

    /// <summary>
    /// Returns the request origin as a URI, including the port.
    /// </summary>
    public static Uri GetAbsoluteBaseUri(this HttpRequest request)
    {
        return new Uri(request.GetAbsoluteBaseUrl(), UriKind.Absolute);
    }

    /// <summary>
    /// Returns the request origin as an encoded URL, including the port.
    /// </summary>
    public static string GetAbsoluteBaseUrl(this HttpRequest request)
    {
        return String.Concat(GetAbsoluteAuthority(request), "/");
    }

    #endregion

    #region Referrer

    /// <summary>
    /// Returns true only if the Referrer header is present and there is a value.
    /// </summary>
    public static bool HasReferrer(this HttpRequest request)
    {
        return request.Headers.TryGetValue(HeaderNames.Referer, out var headerValue) && !String.IsNullOrWhiteSpace(headerValue);
    }

    /// <summary>
    /// Returns the Referrer header value as a Uri if present, valid and not whitespace, otherwise null.
    /// </summary>
    public static Uri? GetReferrer(this HttpRequest request)
    {
        if (!request.Headers.TryGetValue(HeaderNames.Referer, out var headerValue) || String.IsNullOrWhiteSpace(headerValue))
            return null;

        var referrerValue = headerValue.ToString();

        // On Unix, rooted paths can be parsed as absolute file URIs. Referrers should remain web URLs.
        if (referrerValue.StartsWith(CharConstants.ForwardSlash) && !referrerValue.StartsWith(StringConstants.DoubleForwardSlash))
            return null;

        if (!Uri.TryCreate(referrerValue, UriKind.Absolute, out var referringUri))
            return null;

        return referringUri;
    }

    /// <summary>
    /// Returns the Referrer header value if present and not whitespace, otherwise null.
    /// </summary>
    public static string? GetRawReferrer(this HttpRequest request)
    {
        if (!request.Headers.TryGetValue(HeaderNames.Referer, out var headerValue) || String.IsNullOrWhiteSpace(headerValue))
            return null;

        return headerValue;
    }

    /// <summary>
    /// Returns true if the Referrer header value is present and is a Uri, otherwise false.
    /// </summary>
    public static bool TryGetReferrer(this HttpRequest request, out Uri? referringUri)
    {
        if (!request.Headers.TryGetValue(HeaderNames.Referer, out var headerValue) || String.IsNullOrWhiteSpace(headerValue))
        {
            referringUri = null;
            return false;
        }

        return Uri.TryCreate(headerValue, UriKind.RelativeOrAbsolute, out referringUri);
    }

    /// <summary>
    /// Returns the referrer when it belongs to the request origin.
    /// </summary>
    public static Uri? GetSameHostReferrer(this HttpRequest request)
    {
        var referrerValue = request.Headers[HeaderNames.Referer];
        if (referrerValue.Count == 0)
            return null;

        var referrer = referrerValue[0];
        if (!Uri.TryCreate(referrer, UriKind.RelativeOrAbsolute, out var referringUri))
            return null;

        return request.GetAbsoluteBaseUri().IsBaseOf(referringUri) ? referringUri : null;
    }

    public static bool TryGetSameHostReferrer(this HttpRequest request, out Uri? referringUri)
    {
        referringUri = GetSameHostReferrer(request);
        return (referringUri != null);
    }

    /// <summary>
    /// Returns the same-host referrer or a URI constructed from the default path.
    /// </summary>
    public static Uri? GetSameHostReferrerOrDefault(this HttpRequest request, string? defaultReferrer = null)
    {
        return request.GetSameHostReferrer() ?? (defaultReferrer != null ? new UriBuilder()
        {
            Path = defaultReferrer,
            Scheme = request.Scheme,
            Host = request.Host.Host
        }.Uri : null);
    }

    #endregion

    #region Request properties

    public static bool IsGetMethod(this HttpRequest request)
    {
        return request.Method.EqualsIgnoreCase(HttpMethods.Get);
    }

    public static bool IsHeadMethod(this HttpRequest request)
    {
        return request.Method.EqualsIgnoreCase(HttpMethods.Head);
    }

    public static bool IsPostMethod(this HttpRequest request)
    {
        return request.Method.EqualsIgnoreCase(HttpMethods.Post);
    }

    /// <summary>
    /// Returns true if the request has the non-standard X-Requested-With header and the value, XMLHttpRequest.
    /// </summary>
    public static bool IsAjaxRequest(this HttpRequest request)
    {
        const string xRequestedWithValue = "XMLHttpRequest";

        if (!request.Headers.TryGetValue(NonStandardHeaderNames.XRequestedWith, out var headerValue) || String.IsNullOrWhiteSpace(headerValue))
            return false;

        return headerValue.ToString().EqualsIgnoreCase(xRequestedWithValue);
    }

    /// <summary>
    /// See: https://learn.microsoft.com/en-us/azure/frontdoor/front-door-http-headers-protocol.
    /// </summary>
    public static IPAddress? GetClientIp(this HttpRequest request)
    {
        string? clientIp = null;

        var azureClientIpHeader = request.Headers[NonStandardHeaderNames.XAzureClientIp];
        if (azureClientIpHeader.Count > 0)
        {
            clientIp = azureClientIpHeader[0];
        }
        else
        {
            var forwardedIpHeader = request.Headers[NonStandardHeaderNames.XForwardedFor];
            if (forwardedIpHeader.Count > 0)
            {
                clientIp = forwardedIpHeader[0];
            }
        }

        if (IPAddress.TryParse(clientIp, out var ipAddress))
            return ipAddress;

        return request.HttpContext.Connection.RemoteIpAddress;
    }

    public static string? GetUserAgent(this HttpRequest request)
    {
        if (!request.HasUserAgent())
            return null;

        return request.Headers[HeaderNames.UserAgent];
    }

    /// <summary>
    /// Returns true if the useragent either has a non-whitespace useragent value or contains a specific useragent. When
    /// a specificUseragent parameter is supplied, a match is true if the specificUseragent parameter is contained within
    /// the useragent value.
    /// </summary>
    public static bool HasUserAgent(this HttpRequest request, string? specificUserAgent = null)
    {
        if (!request.Headers.TryGetValue(HeaderNames.UserAgent, out var userAgentValue) || String.IsNullOrWhiteSpace(userAgentValue))
            return false;

        if (!String.IsNullOrWhiteSpace(specificUserAgent))
            return userAgentValue.Contains(specificUserAgent, StringComparer.OrdinalIgnoreCase);

        return true;
    }

    public static bool IsInternetExplorer11(this HttpRequest request)
    {
        if (!request.Headers.TryGetValue(HeaderNames.UserAgent, out var userAgent))
            return false;

        return userAgent.ToString().ContainsIgnoreCase("Trident/7.0");
    }

    public static bool AcceptsWebP(this HttpRequest request)
    {
        var acceptHeaderKey = request.Headers.ContainsKey(NonStandardHeaderNames.XForwardedAccept)
            ? NonStandardHeaderNames.XForwardedAccept
            : HeaderNames.Accept;

        var acceptValues = request.Headers[acceptHeaderKey];
        return acceptValues.Count > 0 && (acceptValues[0]?.Contains(MimeTypeConstants.WebP) ?? false);
    }

    #endregion

    /// <summary>
    /// Returns the passed request decorated with any forwarded properties, specifically
    /// Request.Host and Request.Headers["Host"]. If the request has not been forwarded, the
    /// request will remain identical to the passed request.
    /// </summary>
    public static HttpRequest AsForwarded(this HttpRequest request)
    {
        return new ForwardedHttpRequest(request);
    }

    #region Path

#pragma warning disable SA1202
    public static bool PathHasFileExtension(this HttpRequest request)
#pragma warning restore SA1202
    {
        if (String.IsNullOrWhiteSpace(request.Path))
            throw new ArgumentException("Request has no path");

        var lastSegment = request.Path.Segments().LastOrDefault();
        return lastSegment?.HasFileExtension() ?? false;
    }

    public static string? PathFileExtension(this HttpRequest request)
    {
        var lastSegment = request.Path.Segments().LastOrDefault();
        return lastSegment?.HasFileExtension() ?? false
            ? lastSegment[lastSegment.LastIndexOf(CharConstants.Period)..]
            : null;
    }

    public static bool IsPngOrJpeg(this HttpRequest request)
    {
        var path = request.Path.ToString();

        return _jpegPngExtensions.Any(path.EndsWithIgnoreCase);
    }

    /// <summary>
    /// Returns true if the path ends in .gif, .jpg, .jpeg, .png or .webp.
    /// </summary>
    public static bool IsWebImage(this HttpRequest request)
    {
        var path = request.Path.ToString();

        return _webImageExtensions.Any(path.EndsWithIgnoreCase);
    }

    public static bool IsSvg(this HttpRequest request)
    {
        return request.Path.ToString().EndsWithIgnoreCase(".svg");
    }

    /// <summary>
    /// Returns the encoded request path and query with the key added or replaced.
    /// </summary>
    public static string PathAndQueryWithKey(this HttpRequest request, string key, object value)
    {
#if NET8_0_OR_GREATER
        ArgumentNullException.ThrowIfNull(key);
#else
        if (key == null)
            throw new ArgumentNullException(nameof(key));
#endif
        if (String.IsNullOrWhiteSpace(key))
            throw new ArgumentEmptyException(nameof(key));

#if NET8_0_OR_GREATER
        ArgumentNullException.ThrowIfNull(request);
#else
        if (request == null)
            throw new ArgumentNullException(nameof(request));
#endif

#if NET8_0_OR_GREATER
        ArgumentNullException.ThrowIfNull(value);
#else
        if (value == null)
            throw new ArgumentNullException(nameof(value));
#endif

        return SetQueryValue(request, key, value, addIfMissing: true);
    }

    /// <summary>
    /// Returns the encoded request path and query with all values of an existing key replaced.
    /// </summary>
    public static string PathAndQueryReplaceValueOfKey(this HttpRequest request, string replaceKey, object value)
    {
        return SetQueryValue(request, replaceKey, value, addIfMissing: false);
    }

    /// <summary>
    /// Returns the encoded request path and query with all values of the specified key removed.
    /// </summary>
    public static string PathAndQueryWithoutKey(this HttpRequest request, string excludeKey)
    {
#if NET8_0_OR_GREATER
        ArgumentNullException.ThrowIfNull(excludeKey);
#else
        if (excludeKey == null)
            throw new ArgumentNullException(nameof(excludeKey));
#endif
        if (String.IsNullOrWhiteSpace(excludeKey))
            throw new ArgumentEmptyException(nameof(excludeKey));

        var query = RemoveQueryParameters(request.QueryString, name => String.Equals(name, excludeKey, StringComparison.OrdinalIgnoreCase), out _);
        return String.Concat(GetEncodedPath(request), query.ToUriComponent());
    }

    /// <summary>
    /// Returns the encoded request path and query with all values of the specified keys removed.
    /// </summary>
    public static string PathAndQueryWithoutKeys(this HttpRequest request, params string[] excludeKeys)
    {
        var query = request.QueryString;
        if (excludeKeys.Length > 0)
        {
            var keys = new HashSet<string>(excludeKeys, StringComparer.OrdinalIgnoreCase);
            query = RemoveQueryParameters(query, keys.Contains, out _);
        }

        return String.Concat(GetEncodedPath(request), query.ToUriComponent());
    }

    /// <summary>
    /// Returns only the named query parameter, using the default value when the key is missing.
    /// </summary>
    public static string PathAndQueryWithOnlyKey(this HttpRequest request, string key, string? defaultValue)
    {
#if NET8_0_OR_GREATER
        ArgumentNullException.ThrowIfNull(key);
#else
        if (key == null)
            throw new ArgumentNullException(nameof(key));
#endif
        if (String.IsNullOrWhiteSpace(key))
            throw new ArgumentEmptyException(nameof(key));

        return GetEncodedQueryForKey(request, key, defaultValue);
    }

    /// <summary>
    /// Returns only the named query parameter, using the default value when the key is missing.
    /// </summary>
    public static string PathAndQueryKeyOnly(this HttpRequest request, string key, string? defaultValue)
    {
        return GetEncodedQueryForKey(request, key, defaultValue);
    }

    private static string GetEncodedQueryForKey(HttpRequest request, string key, string? defaultValue)
    {
        if (request.Query.TryGetValue(key, out var value))
            return QueryString.Create(value.Select(item => new KeyValuePair<string, string>(key, item ?? String.Empty))).ToUriComponent();

        return !String.IsNullOrWhiteSpace(defaultValue)
            ? QueryString.Create(key, defaultValue).ToUriComponent()
            : String.Empty;
    }

    private static string SetQueryValue(HttpRequest request, string key, object? value, bool addIfMissing)
    {
        var query = RemoveQueryParameters(request.QueryString, name => String.Equals(name, key, StringComparison.OrdinalIgnoreCase), out var removed);
        if (removed || addIfMissing)
        {
            var replacement = QueryString.Create(key, value?.ToString() ?? String.Empty);
            query = removed ? replacement.Add(query) : query.Add(replacement);
        }

        return String.Concat(GetEncodedPath(request), query.ToUriComponent());
    }

    private static QueryString RemoveQueryParameters(QueryString query, Predicate<string> matchesKey, out bool removed)
    {
        var encoded = query.ToUriComponent();
        removed = false;
        if (encoded.Length <= 1)
            return query;

        // Decode only names for comparison so untouched parameters keep their original order and encoding.
        var parameters = new List<string>(encoded[1..].Split('&'));
        removed = parameters.RemoveAll(parameter =>
        {
            if (parameter.Length == 0)
                return false;

            var separator = parameter.IndexOf('=');
            var name = separator < 0 ? parameter : parameter[..separator];
            return matchesKey(WebUtility.UrlDecode(name));
        }) > 0;

        if (!removed)
            return query;

        return parameters.Count == 0
            ? QueryString.Empty
            : new QueryString(String.Concat("?", String.Join('&', parameters)));
    }

    #endregion

    private static string GetAbsoluteAuthority(HttpRequest request)
    {
        return String.Concat(request.Scheme, Uri.SchemeDelimiter, request.Host.ToUriComponent());
    }

    private static string GetEncodedPath(HttpRequest request)
    {
        return request.PathBase.Add(request.Path).ToUriComponent();
    }
}
