# Digbyswift.Core

[![NuGet version (Digbyswift.Core)](https://img.shields.io/nuget/v/Digbyswift.Core.svg)](https://www.nuget.org/packages/Digbyswift.Core/)
[![Build and publish package](https://github.com/Digbyswift/Digbyswift.Core/actions/workflows/dotnet-build-publish.yml/badge.svg)](https://github.com/Digbyswift/Digbyswift.Core/actions/workflows/dotnet-build-publish.yml)

A library of general-use classes and extensions for everyday .NET coding. Supports .NET Framework 4.8, .NET 8.0 and .NET Standard 2.1.

This includes:

## Models

- `Pair<TKey, TValue>`
- `Option`
- `Option<T>`
- `Result<T>`
- `Result<T, TEnum>`
- `SystemTime`
- `ShortGuid` (Based upon the work of https://github.com/damon-e-drake/short-guid)
- `IsoCountry`
- `IsoCountryCollection`
- `ForwardedHttpRequest`

## Constants

- `CharConstants`, e.g. `'@'`, `'.'`
- `StringConstants`, e.g. `"@"`, `"."`
- `NumericConstants`
- `MimeTypeConstants`
- `FileExtensions`
- `AppEnvironment`
- `NonStandardHeaderNames`

## Regular expressions

- Email
- UkPhoneNumber
- AlphaNumeric
- Numeric
- Decimal
- WholeNumber
- Url
- Guid
- Markup
- IPv4
- IPv6
- FileExtension
- IsoRegionalLanguage
- HexColour
- Dates
    - Universal format
    - UK format
- Time
    - 12 hour
    - 12 hour with meridiem (am/pm)
    - 24 hour
    - 24 hour with seconds

## Comparers

- `DateTimeComparer`
- `NaturalStringComparer`

## Enums

- `DateTimeComparePrecision`
- `NumericMatchType`
- `TimePrecision`

## Serialization

- `NumericBooleanConverter`

## IO

- `Utf8StringWriter`

## Exceptions

- `ArgumentEmptyException`

## Patterns

- `ISpecification<T>` — a contravariant interface for predicate-style rules.
- `PipelineBase<TContext>`, `IStep<TContext>`, `PipelineContextBase` and `PipelineStatus` — sequential asynchronous pipeline steps and lifecycle hooks. Steps can return a replacement context or stop further execution using `PreventFurtherExecution`. Step exceptions propagate to the caller; the finish hook is not called on failure.
- `TaskBase`, `ContextTaskBase<T>`, `AsyncTaskBase<T>` and `AsyncContextTaskBase` — overridable setup, process, teardown and error handling. Teardown runs only on success. By default errors are handled without rethrowing; override the handlers to report or propagate them. The asynchronous templates handle `TaskCanceledException` separately.

Example:

```csharp
using Digbyswift.Core.Patterns.Spec;

public sealed class PositiveNumberSpecification : ISpecification<int>
{
    public bool IsSatisfiedBy(int value) => value > 0;
}
```

## Logging (.NET Standard 2.1 & .NET 8 only)

`GuardedLoggerExtensions` checks `ILogger.IsEnabled` before forwarding structured log messages. Call the methods explicitly when Microsoft logging extensions are also imported to avoid ambiguous extension resolution. Arguments are still evaluated by the caller before the check.

```csharp
using Digbyswift.Core.Logging;
using Microsoft.Extensions.Logging;

public static class Example
{
    public static void LogCount(ILogger logger, int count)
    {
        GuardedLoggerExtensions.LogInformation(logger, "Count: {Count}", count);
    }
}
```

## Extensions

### Enumerable

- `CountIs<T>(int count)`
- `CountIs<T>(int count, Func<T, bool> predicate)`
- `CountIsLe<T>(int count)`
- `CountIsLe<T>(int count, Func<T, bool> predicate)`
- `CountIsLt<T>(int count)`
- `CountIsLt<T>(int count, Func<T, bool> predicate)`
- `CountIsGt<T>(int count)`
- `CountIsGt<T>(int count, Func<T, bool> predicate)`
- `FindFirstIndex<T>(Func<T, bool> predicate)`
- `FindIndexes<T>(Func<T, bool> predicate)`
- `FindLastIndex<T>(Func<T, bool> predicate)`
- `IsEmpty<T>()`
- `MaxOrDefault<T>()`
- `MinOrDefault<T>()`
- `None<T>(Func<T, bool> func)`
- `NotContains<T>(T item)`
- `SkipLast<T>()`
- `ToCsv(bool includeSpaceAfterDelimiter = false)`
- `WhereNotNull<T>()`

### List

- `Any<T>()`
- `Crop<T>(int toSize)`

### Dictionary

- `ContainsKeyAndValue<TKey, TValue>(TKey key, TValue value)`
- `ContainsKeyAndValue<TKey>(TKey key, string value, StringComparison stringComparison = StringComparison.CurrentCulture)`
- `GetValueOrDefault<TKey, TValue>(TKey key, TValue defaultValue)` (.NET 4.8 only)
- `GetValueOrNull<TKey, TValue>(TKey key)` (.NET 4.8 only)
- `Set<TKey, TValue>(TKey key, TValue value)`

### NameValueCollection

- `CopyTo(IDictionary<string, string?> dict)`
- `Dictionary<string, string?> ToDictionary()`
- `ToQueryString()`

### String

- `Base64Encode()`
- `Base64Decode()`
- `CapitalizeWords()`
- `Coalesce(string fallback)`
- `Coalesce(string? optionalFallback, string requiredFallback)`
- `Contains(string toCheck, StringComparison comp)` (.NET 4.8 only)
- `ContainsIgnoreCase(string toCheck)`
- `ContainsIgnoreCase(IEnumerable<string> value, string toCheck)`
- `ContainsUppercaseAscii()`
- `CollapseSlashes()`
- `EndsWithIgnoreCase(string withValue)`
- `EqualsIgnoreCase(string toCheck)`
- `MaskRight(int numberOfVisibleCharacter, char maskingCharacter = CharConstants.Asterisk)`
- `MaskLeft(int numberOfVisibleCharacter, char maskingCharacter = CharConstants.Asterisk)`
- `RemoveNonWordCharacters()`
- `RemoveWhitespace()`
- `ReplaceExcess(char characterToReplace, char characterToReplaceWith, int minimumOccurrences = 2)`
- `SplitAndTrim(params char[] separator)`
- `StartsWithIgnoreCase(string withValue)`
- `StripMarkup()`
- `ToBool(bool? defaultValue)`
- `ToEnum<TEnum>()`
- `ToUrlFriendly()`
- `ToUrlFriendly(Encoding outputEncoding)`
- `TrimToDefault(string? defaultValue = null)`
- `TrimToNull()`
- `TrimWithin()`
- `Truncate(int length)`
- `Truncate(int length, string suffix)`
- `TruncateAtWord(int length)`
- `TruncateAtWord(int length, string suffix)`

### String validation

- `ContainsEmail()`
- `ContainsIPv4()`
- `ContainsIPv6()`
- `ContainsMarkup()`
- `ContainsUkTelephone()`
- `ContainsUrl()`
- `HasFileExtension()`
- `HasFileExtension(int minLength, int maxLength = Int32.MaxValue)`
- `HasUkMobileNumberPrefix()`
- `IsAlphaNumeric()`
- `IsEmail()`
- `IsHexColor()`
- `IsIsoRegionalLanguage()`
- `IsIPv4()`
- `IsIPv6()`
- `IsJson()`
- `IsMarkup()`
- `IsNumeric(NumericMatchType matchType = NumericMatchType.Any)`
- `IsUrl()`
- `IsWholeNumber()`
- `IsUkTelephone()`

### String compression

- `Compress()`
- `Decompress()`

### Boolean

- `AsYesNo()`
- `AsYesNo(string valueWhenNull)`

### DateTime

- `Age()`
- `AgeNextBirthday()`
- `AsKind(DateTimeKind kind)`
- `DaysUntil()`
- `IsAfter(DateTime otherDate)`
- `IsBefore(DateTime otherDate)`
- `SubtractDays(int days)`
- `SubtractMonths(int months)`
- `SubtractYears(int years)`
- `ToInvariantString()`
- `ToSortableString()`
- `ToUnixTimeSeconds()`
- `TruncateTime(TimePrecision precision)`

### Guid

- `Segments()`
- `FirstSegment()`

### Numeric

The inclusive `Bound(min, max)` extension is available for `short`, `ushort`, `int`, `uint`, `long`, `ulong`, `double` and `decimal`. Reversed bounds throw `ArgumentException`.

#### Int

- `AsPercentageOf(int total)`
- `IsEven()`
- `ToInvariantString()`

#### Decimal

- `AsPercentageOf(decimal total)`
- `ToInvariantString()`

#### Double

- `AsPercentageOf(double total)`
- `Equals(double compareTo, double decimalPlaces)` (existing overload)
- `Equals(double compareTo, ushort decimalPrecision)` (absolute difference within 10 to the power of negative precision)
- `IsZero()`
- `Truncate(int decimalPlaces)` (existing overload)
- `Truncate(ushort decimalPrecision)` (towards zero)
- `ToInvariantString()`

#### Short

- `ToInvariantString()`

#### UShort

- `ToInvariantString()`

#### UInt

- `ToInvariantString()`

#### Long

- `ToInvariantString()`

#### ULong

- `ToInvariantString()`

### Encryption

#### RSA

- `RSAEncrypt()`
- `RSAEncrypt(string publicKeyXml)`
- `RSADecrypt()`
- `RSADecrypt(string privateKeyXml)`

#### SHA

- `ToSHA1Hash()`
- `ToSHA256Hash()`
- `ToSHA384Hash()`
- `ToSHA512Hash()`

### StringBuilder

- `EnsureTrailingCharacter(char character)`
- `TrimEnd(char? character = null)`
- `Truncate(int maxLength)`

### Assembly

- `GetTypesAssignableFrom<T>()`
- `GetTypesAssignableFrom(Type compareType)`

### Enum

- `Parse<T>(string value, T defaultValue = default)` (.NET 4.8 only)

### HttpContent (.NET Standard 2.1 & .NET 8 only)

- `ReadAsJsonAsync<T>(JsonSerializerSettings? options = null)`

### HttpContext (.NET Standard 2.1 & .NET 8 only)

- `IsAuthenticated()`

### HttpRequest (.NET Standard 2.1 & .NET 8 only)

- `AcceptsWebP()`
- `AsForwarded()`
- `GetAbsoluteBaseUri()`
- `GetAbsoluteBaseUrl()`
- `GetAbsoluteUri()`
- `GetAbsoluteUrl()`
- `GetClientIp()`
- `GetDomainInfo()`
- `GetRawReferrer()`
- `GetReferrer()`
- `GetSameHostReferrer(bool allowSubDomains = false)`
- `GetSameHostReferrerOrDefault(bool allowSubDomains = false, string? defaultReferrer = null)`
- `GetUserAgent()`
- `HasReferrer()`
- `HasUserAgent(string? specificUserAgent = null)`
- `IsAjaxRequest()`
- `IsGetMethod()`
- `IsHeadMethod()`
- `IsInternetExplorer11()`
- `IsPngOrJpeg()`
- `IsPostMethod()`
- `IsSvg()`
- `IsWebImage()` (GIF, JPEG, PNG and WebP)
- `PathAndQueryKeyOnly(string key, string? defaultValue)`
- `PathAndQueryReplaceValueOfKey(string replaceKey, object value)` (existing replacement-only method)
- `PathAndQueryWithKey(string key, object value)` (adds or replaces a key in the encoded path and query, including PathBase)
- `PathAndQueryWithOnlyKey(string key, string? defaultValue)` (returns only the encoded query parameter, using the default when absent)
- `PathAndQueryWithoutKey(string excludeKey)` (rejects null, empty or whitespace keys)
- `PathAndQueryWithoutKeys(params string[] excludeKeys)`
- `PathFileExtension()`
- `PathHasFileExtension()`
- `TryGetReferrer(out Uri? referringUri)`
- `TryGetSameHostReferrer(out Uri? referringUri)`

### HttpResponse (.NET Standard 2.1 & .NET 8 only)

- `SetNoCacheHeaders()`

### HttpResponseMessage (.NET Standard 2.1 & .NET 8 only)

- `IsStatusCodeSuitableForRetry()`

### PathString (.NET Standard 2.1 & .NET 8 only)

- `SegmentAt(int index)`
- `SegmentAtOrDefault(int index, string? defaultSegment = null)`
- `Segments()`

### Uri (.NET Standard 2.1 & .NET 8 only)

- `GetDomainInfo()`
- `ToBareUri()`
- `ToBareUrl()`
- `ToBaseUri()`

### Third-party

#### Loqate

- `IsLoqateAddressId()`
- `IsLoqateContainerId()`

#### Youtube

- `IsYouTubeUrl()`
- `ExtractYouTubeVideoId()`
- `ToYouTubeThumbnailUrl()`
- `ToYouTubeEmbedUrl()`

#### Vimeo

- `IsVimeoUrl()`
- `IsVimeoEventUrl()`
- `ExtractVimeoVideoId()`
- `ToVimeoEmbedUrl()`

#### Twitter

- `IsTweetUrl()`
- `ExtractIdFromTweetUrl()`
