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
- `ShortGuid` (Based upon the work of https://github.com/damon-e-drake/short-guid)
- `IsoCountry`
- `IsoCountryCollection.Items` exposes an immutable catalog of ISO countries.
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
- AlphaNumeric
- Numeric
- Decimal
- WholeNumber
- Url
- Guid
- Markup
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
- `NaturalStringComparer` orders digit runs by numeric value without an integer size limit on .NET 8 and .NET Standard 2.1.

## Enums

- `DateTimeComparePrecision`
- `NumericMatchType`
- `TimePrecision`

## Serialization

- `NumericBooleanConverter` writes booleans as JSON integers (`1` or `0`) and reads both integer `1` and the string `"1"` as `true`.

## IO

- `Utf8StringWriter`

## Exceptions

- `ArgumentEmptyException`

## Patterns

- `ISpecification<T>` — a contravariant interface for predicate-style rules.
- `PipelineBase<TContext>`, `IStep<TContext>`, `PipelineContextBase` and `PipelineStatus` — sequential asynchronous steps with lifecycle hooks. Steps can return a replacement context or stop further execution with `PreventFurtherExecution`. Pass a token to `ProcessAsync(context, cancellationToken)` to cancel between steps. Implement `ICancelableStep<TContext>` to receive that token during a step. Cancellation after the pipeline starts sets the current context status to `Aborted` and propagates to the caller. Step failures and cancellation skip the finish hook.
- `TaskBase`, `ContextTaskBase<T>`, `AsyncTaskBase<T>` and `AsyncContextTaskBase` — overridable setup, process, teardown and error handling. Teardown always runs and must handle partial setup. A failed run invokes one handler after teardown. If execution and teardown both fail, the error handler receives both exceptions in an `AggregateException`. The asynchronous templates route a lone cancellation to the cancellation handler. When an `OperationCanceledException` is converted after the run token is canceled, the handler can read that token from `TaskCanceledException.CancellationToken` on all targets. Override the token-aware setup and process hooks to observe cancellation during those operations. The default handlers return without rethrowing.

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
- `MaxOrDefault<T>()` and `MinOrDefault<T>()` enumerate the source once and return `default(T)` when it is empty.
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

- `CopyTo(IDictionary<string, string[]> dict)` and `ToDictionary()` preserve every value in an array for each named key. Keys without values map to an empty array. Null keys are skipped.
- `ToQueryString()` URL-encodes each key and value and emits one pair per value. The result has no leading `?` and is `null` for an empty collection.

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
- `ContainsMarkup()`
- `ContainsUrl()`
- `HasFileExtension()`
- `HasFileExtension(int minLength, int maxLength = Int32.MaxValue)`
- `IsAlphaNumeric()`
- `IsEmail()`
- `IsHexColor()`
- `IsIsoRegionalLanguage()`
- `IsJson()`
- `IsMarkup()`
- `IsNumeric(NumericMatchType matchType = NumericMatchType.Any)`
- `IsUrl()`
- `IsWholeNumber()`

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
- `ToUnixTimeSeconds()` rounds down to whole Unix seconds. Local values are converted to UTC, and unspecified values are interpreted as UTC.
- `TruncateTime(TimePrecision precision)`

`Age()`, `AgeNextBirthday()`, and `DaysUntil()` use the current local date. For code migrating from `SystemTime`, use the built-in `DateTime` clock or inject `TimeProvider` where a controllable clock is needed.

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

- `RSAEncrypt(string publicKeyXml)`
- `RSADecrypt(string privateKeyXml)`

Both overloads use OAEP-SHA256 padding and XML keys.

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

### HttpContent migration

Use `ReadFromJsonAsync<T>()` from `System.Net.Http.Json` in .NET 8 applications. .NET Standard 2.1 libraries can reference a compatible version of the `System.Net.Http.Json` package. Applications that need Newtonsoft.Json settings or converters can deserialize with Newtonsoft.Json directly.

### HttpContext (.NET Standard 2.1 & .NET 8 only)

- `IsAuthenticated()`

### HttpRequest (.NET Standard 2.1 & .NET 8 only)

- `AcceptsWebP()`
- `AsForwarded()`
- `GetAbsoluteBaseUri()` and `GetAbsoluteBaseUrl()` return the request origin, including the port.
- `GetAbsoluteUri()` and `GetAbsoluteUrl()` include the port, `PathBase`, path, and query. The URL string is encoded.
- `GetClientIp()`
- `GetRawReferrer()`
- `GetReferrer()`
- `GetSameHostReferrer()`
- `GetSameHostReferrerOrDefault(string? defaultReferrer = null)`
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
- `PathAndQueryReplaceValueOfKey(string replaceKey, object value)` replaces all values for an existing key.
- `PathAndQueryWithKey(string key, object value)` adds a missing key or replaces all values for an existing key.
- `PathAndQueryWithoutKey(string excludeKey)` and `PathAndQueryWithoutKeys(params string[] excludeKeys)` remove all values for the specified keys.
- `PathAndQueryKeyOnly(string key, string? defaultValue)` and `PathAndQueryWithOnlyKey(string key, string? defaultValue)` return only the named query parameter, with repeated values encoded separately. They use the default when the key is absent.
- `PathFileExtension()`
- `PathHasFileExtension()`
- `TryGetReferrer(out Uri? referringUri)`
- `TryGetSameHostReferrer(out Uri? referringUri)`

The add, replace, and remove helpers include `PathBase` in the encoded path. They match decoded query keys case-insensitively and preserve the order and encoding of untouched query parameters.

### HttpResponse (.NET Standard 2.1 & .NET 8 only)

- `SetNoCacheHeaders()`

### HttpResponseMessage (.NET Standard 2.1 & .NET 8 only)

- `IsStatusCodeSuitableForRetry()` checks the read-only `StatusCodesRequiringRetries` list.

### PathString (.NET Standard 2.1 & .NET 8 only)

- `SegmentAt(int index)`
- `SegmentAtOrDefault(int index, string? defaultSegment = null)`
- `Segments()`

### Uri (.NET Standard 2.1 & .NET 8 only)

- `ToBareUri()`
- `ToBareUrl()`
- `ToBaseUri()`

For registrable-domain lookup or referrer matching across subdomains, add [Nager.PublicSuffix](https://www.nuget.org/packages/Nager.PublicSuffix/) directly to your application. When migrating from `GetDomainInfo()` or `allowSubDomains: true`, configure a `DomainParser` in the application and compare the parsed registrable domains. See the [Nager.PublicSuffix usage guide](https://github.com/nager/Nager.PublicSuffix).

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
