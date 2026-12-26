using System.Collections.Specialized;
using System.Net;
using System.Text;
using Digbyswift.Core.Constants;

namespace Digbyswift.Core.Extensions;

public static class NameValueCollectionExtensions
{
    /// <summary>
    /// Creates a dictionary containing all values for each named key.
    /// </summary>
    public static IDictionary<string, string[]> ToDictionary(this NameValueCollection source)
    {
        var dictionary = new Dictionary<string, string[]>();
        source.CopyTo(dictionary);
        return dictionary;
    }

    /// <summary>
    /// Adds each named key and its individual values to the destination dictionary.
    /// </summary>
    public static void CopyTo(this NameValueCollection source, IDictionary<string, string[]> dict)
    {
#if NET48
        if (source == null)
            throw new ArgumentNullException(nameof(source));
#endif

        foreach (var key in source.AllKeys.OfType<string>())
        {
            dict.Add(key, source.GetValues(key) ?? []);
        }
    }

    /// <summary>
    /// Builds a URL-encoded query string with one pair per value.
    /// </summary>
    /// <param name="source">The collection to encode. Null keys and missing values are encoded as empty strings.</param>
    /// <returns>The encoded query string without a leading question mark, or null if the collection is empty.</returns>
#if NET48
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is null.</exception>
    public static string ToQueryString(this NameValueCollection source)
#else
    public static string? ToQueryString(this NameValueCollection source)
#endif
    {
#if NET48
        if (source == null)
            throw new ArgumentNullException(nameof(source));
#endif
        if (source.Count == 0)
            return null;

        var query = new StringBuilder();
        foreach (var key in source.AllKeys)
        {
            var encodedKey = EncodeQueryComponent(key ?? String.Empty);
            var values = source.GetValues(key) ?? [String.Empty];
            foreach (var value in values)
            {
                if (query.Length > 0)
                    query.Append(CharConstants.Ampersand);

                query.Append(encodedKey).Append('=').Append(EncodeQueryComponent(value ?? String.Empty));
            }
        }

        return query.ToString();
    }

    private static string EncodeQueryComponent(string value)
    {
        return WebUtility.UrlEncode(value).Replace("+", "%20");
    }
}
