using System.Net;
using System.Web;
using Digbyswift.Core.Constants;
using Digbyswift.Core.Exceptions;
using Digbyswift.Core.Extensions;
using Digbyswift.Core.Extensions.Validation;
using Digbyswift.Core.Http.Constants;
using Microsoft.AspNetCore.Http;
using Microsoft.Net.Http.Headers;
using Nager.PublicSuffix;
using Nager.PublicSuffix.RuleProviders;

namespace Digbyswift.Core.Http.Extensions;

public static class HttpRequestExtensions
{
    private static readonly string[] _jpegPngExtensions = [".png", ".jpg", ".jpeg"];
    private static readonly string[] _webImageExtensions = [".gif", ".webp", .. _jpegPngExtensions];

    #region Uri/Url

    public static Uri GetAbsoluteUri(this HttpRequest request)
    {
        return new UriBuilder
        {
            Scheme = request.Scheme,
            Host = request.Host.Host,
            Path = request.Path.ToString(),
            Query = request.QueryString.ToString()
        }.Uri;
    }

    public static string GetAbsoluteUrl(this HttpRequest request)
    {
        return request.GetAbsoluteUri().ToString();
    }

    public static Uri GetAbsoluteBaseUri(this HttpRequest request)
    {
        return new UriBuilder
        {
            Scheme = request.Scheme,
            Host = request.Host.Host
        }.Uri;
    }

    public static string GetAbsoluteBaseUrl(this HttpRequest request)
    {
        return request.GetAbsoluteBaseUri().ToString();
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
    /// Returns null if the referrer is different to the host.
    /// </summary>
    public static Uri? GetSameHostReferrer(this HttpRequest request, bool allowSubDomains = false)
    {
        var referrerValue = request.Headers[HeaderNames.Referer];
        if (referrerValue.Count == 0)
            return null;

        var referrer = referrerValue[0];
        if (referrer == null || !Uri.TryCreate(referrer, UriKind.RelativeOrAbsolute, out var referringUri))
            return null;

        if (request.GetAbsoluteBaseUri().IsBaseOf(referringUri))
            return referringUri;

        if (!allowSubDomains)
            return null;

        var currentDomainInfo = request.GetDomainInfo();
        var refererDomainInfo = referringUri.GetDomainInfo();
        if (currentDomainInfo?.RegistrableDomain == null || refererDomainInfo?.RegistrableDomain == null)
            return null;

        return currentDomainInfo.RegistrableDomain.EqualsIgnoreCase(refererDomainInfo.RegistrableDomain)
            ? referringUri
            : null;
    }

    public static bool TryGetSameHostReferrer(this HttpRequest request, out Uri? referringUri)
    {
        referringUri = GetSameHostReferrer(request);
        return (referringUri != null);
    }

    /// <summary>
    /// Returns default if the referrer is different to the host.
    /// </summary>
    public static Uri? GetSameHostReferrerOrDefault(this HttpRequest request, bool allowSubDomains = false, string? defaultReferrer = null)
    {
        return request.GetSameHostReferrer(allowSubDomains) ?? (defaultReferrer != null ? new UriBuilder()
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

        if (clientIp != null && IPAddress.TryParse(clientIp, out var ipAddress))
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

    /// <summary>
    /// Request-caches Nager.PublicPrefix.DomainParser.
    /// </summary>
    public static DomainInfo? GetDomainInfo(this HttpRequest request)
    {
        const string domainInfoKey = "Digbyswift.Core.Http.DomainInfo";

        if (request.HttpContext == null)
            return GetDomainInfoImpl(request);

        if (request.HttpContext.Items[domainInfoKey] is DomainInfo cachedDomainInfo)
            return cachedDomainInfo;

        var domainInfo = GetDomainInfoImpl(request);
        request.HttpContext.Items[domainInfoKey] = domainInfo;

        return domainInfo;
    }

    private static DomainInfo? GetDomainInfoImpl(HttpRequest request)
    {
        using var ruleProvider = new SimpleHttpRuleProvider();
        var domainParser = new DomainParser(ruleProvider);
        return domainParser.Parse(request.GetAbsoluteBaseUri());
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

        var path = request.PathBase.Add(request.Path).ToUriComponent();
        var queryString = request.QueryString;
        var query = queryString.ToUriComponent();
        var replacement = QueryString.Create(key, value.ToString() ?? String.Empty);
        if (query.Length <= 1)
            return String.Concat(path, replacement.Value);

        // Keep the original encoding of parameters that do not match.
        var parameters = new List<string>(query[1..].Split('&'));
        var removed = parameters.RemoveAll(parameter =>
        {
            var separator = parameter.IndexOf('=');
            var name = separator < 0 ? parameter : parameter[..separator];
            return parameter.Length > 0 && String.Equals(WebUtility.UrlDecode(name), key, StringComparison.OrdinalIgnoreCase);
        });

        if (removed == 0)
            return String.Concat(path, queryString.Add(replacement).ToUriComponent());

        return parameters.Count == 0
            ? String.Concat(path, replacement.Value)
            : String.Concat(path, replacement.Value, "&", String.Join('&', parameters));
    }

    public static string PathAndQueryReplaceValueOfKey(this HttpRequest request, string replaceKey, object value)
    {
        if (!request.QueryString.HasValue)
            return request.Path;

        var newQueryString = HttpUtility.ParseQueryString(request.QueryString.ToString());

#if NETSTANDARD2_1
        if (newQueryString.AllKeys.WhereNotNull().ContainsIgnoreCase(replaceKey))
#else
        if (newQueryString.AllKeys.WhereNotNull().Cast<string>().ContainsIgnoreCase(replaceKey))
#endif
        {
            // Removes the key if exists
            newQueryString.Remove(replaceKey);

            return newQueryString.Count > 0
                ? $"{request.Path}?{replaceKey}={value}&{newQueryString}"
                : $"{request.Path}?{replaceKey}={value}";
        }

        return newQueryString.Count > 0
            ? $"{request.Path}?{newQueryString}"
            : request.Path;
    }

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

        if (!request.Query.ContainsKey(excludeKey))
        {
            return request.QueryString.HasValue
                ? $"{request.Path}{request.QueryString}"
                : request.Path;
        }

        // this gets all the query string key value pairs as a collection
        var newQueryString = HttpUtility.ParseQueryString(request.QueryString.ToString());
#if NETSTANDARD2_1
        if (!newQueryString.AllKeys.WhereNotNull().ContainsIgnoreCase(excludeKey))
#else
        if (!newQueryString.AllKeys.WhereNotNull().Cast<string>().ContainsIgnoreCase(excludeKey))
#endif
            return request.Path;

        // this removes the key if exists
        newQueryString.Remove(excludeKey);

        return newQueryString.Count > 0
            ? $"{request.Path}?{newQueryString}"
            : request.Path;
    }

    public static string PathAndQueryWithoutKeys(this HttpRequest request, params string[] excludeKeys)
    {
        if (excludeKeys.Length == 0)
        {
            return request.QueryString.HasValue
                ? $"{request.Path}{request.QueryString}"
                : request.Path;
        }

        // this gets all the query string key value pairs as a collection
        var newQueryString = HttpUtility.ParseQueryString(request.QueryString.ToString());
        foreach (var key in excludeKeys)
        {
            newQueryString.Remove(key);
        }

        return newQueryString.Count > 0
            ? $"{request.Path}?{newQueryString}"
            : request.Path;
    }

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

        if (request.Query.TryGetValue(key, out var value))
            return QueryString.Create(value.Select(item => new KeyValuePair<string, string>(key, item ?? String.Empty))).ToUriComponent();

        return !String.IsNullOrWhiteSpace(defaultValue)
            ? QueryString.Create(key, defaultValue).ToUriComponent()
            : String.Empty;
    }

    public static string PathAndQueryKeyOnly(this HttpRequest request, string key, string? defaultValue)
    {
        if (request.Query.TryGetValue(key, out var value))
            return $"?{key}={value}";

        return !String.IsNullOrWhiteSpace(defaultValue)
            ? $"?{key}={defaultValue}"
            : String.Empty;
    }

    #endregion
}
