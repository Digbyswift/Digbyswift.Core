#if !NET48
using Microsoft.Extensions.Logging;
using FrameworkLoggerExtensions = Microsoft.Extensions.Logging.LoggerExtensions;

namespace Digbyswift.Core.Logging;

/// <summary>
/// Provides logging overloads that contain `logger.IsEnabled(level)` checks, wrapping the standard Microsoft message-template behaviour.
/// </summary>
public static class GuardedLoggerExtensions
{
    /// <summary>
    /// Writes a message when the corresponding log level is enabled.
    /// </summary>
    public static void LogTrace(this ILogger logger, string? message, params object?[] args)
        => Log(logger, LogLevel.Trace, default, null, message, args);

    /// <summary>
    /// Writes a message when the corresponding log level is enabled.
    /// </summary>
    public static void LogTrace(this ILogger logger, EventId eventId, string? message, params object?[] args)
        => Log(logger, LogLevel.Trace, eventId, null, message, args);

    /// <summary>
    /// Writes a message when the corresponding log level is enabled.
    /// </summary>
    public static void LogTrace(this ILogger logger, Exception? exception, string? message, params object?[] args)
        => Log(logger, LogLevel.Trace, default, exception, message, args);

    /// <summary>
    /// Writes a message when the corresponding log level is enabled.
    /// </summary>
    public static void LogTrace(this ILogger logger, EventId eventId, Exception? exception, string? message, params object?[] args)
        => Log(logger, LogLevel.Trace, eventId, exception, message, args);

    /// <summary>
    /// Writes a message when the corresponding log level is enabled.
    /// </summary>
    public static void LogDebug(this ILogger logger, string? message, params object?[] args)
        => Log(logger, LogLevel.Debug, default, null, message, args);

    /// <summary>
    /// Writes a message when the corresponding log level is enabled.
    /// </summary>
    public static void LogDebug(this ILogger logger, EventId eventId, string? message, params object?[] args)
        => Log(logger, LogLevel.Debug, eventId, null, message, args);

    /// <summary>
    /// Writes a message when the corresponding log level is enabled.
    /// </summary>
    public static void LogDebug(this ILogger logger, Exception? exception, string? message, params object?[] args)
        => Log(logger, LogLevel.Debug, default, exception, message, args);

    /// <summary>
    /// Writes a message when the corresponding log level is enabled.
    /// </summary>
    public static void LogDebug(this ILogger logger, EventId eventId, Exception? exception, string? message, params object?[] args)
        => Log(logger, LogLevel.Debug, eventId, exception, message, args);

    /// <summary>
    /// Writes a message when the corresponding log level is enabled.
    /// </summary>
    public static void LogInformation(this ILogger logger, string? message, params object?[] args)
        => Log(logger, LogLevel.Information, default, null, message, args);

    /// <summary>
    /// Writes a message when the corresponding log level is enabled.
    /// </summary>
    public static void LogInformation(this ILogger logger, EventId eventId, string? message, params object?[] args)
        => Log(logger, LogLevel.Information, eventId, null, message, args);

    /// <summary>
    /// Writes a message when the corresponding log level is enabled.
    /// </summary>
    public static void LogInformation(this ILogger logger, Exception? exception, string? message, params object?[] args)
        => Log(logger, LogLevel.Information, default, exception, message, args);

    /// <summary>
    /// Writes a message when the corresponding log level is enabled.
    /// </summary>
    public static void LogInformation(this ILogger logger, EventId eventId, Exception? exception, string? message, params object?[] args)
        => Log(logger, LogLevel.Information, eventId, exception, message, args);

    /// <summary>
    /// Writes a message when the corresponding log level is enabled.
    /// </summary>
    public static void LogWarning(this ILogger logger, string? message, params object?[] args)
        => Log(logger, LogLevel.Warning, default, null, message, args);

    /// <summary>
    /// Writes a message when the corresponding log level is enabled.
    /// </summary>
    public static void LogWarning(this ILogger logger, EventId eventId, string? message, params object?[] args)
        => Log(logger, LogLevel.Warning, eventId, null, message, args);

    /// <summary>
    /// Writes a message when the corresponding log level is enabled.
    /// </summary>
    public static void LogWarning(this ILogger logger, Exception? exception, string? message, params object?[] args)
        => Log(logger, LogLevel.Warning, default, exception, message, args);

    /// <summary>
    /// Writes a message when the corresponding log level is enabled.
    /// </summary>
    public static void LogWarning(this ILogger logger, EventId eventId, Exception? exception, string? message, params object?[] args)
        => Log(logger, LogLevel.Warning, eventId, exception, message, args);

    /// <summary>
    /// Writes a message when the corresponding log level is enabled.
    /// </summary>
    public static void LogError(this ILogger logger, string? message, params object?[] args)
        => Log(logger, LogLevel.Error, default, null, message, args);

    /// <summary>
    /// Writes a message when the corresponding log level is enabled.
    /// </summary>
    public static void LogError(this ILogger logger, EventId eventId, string? message, params object?[] args)
        => Log(logger, LogLevel.Error, eventId, null, message, args);

    /// <summary>
    /// Writes a message when the corresponding log level is enabled.
    /// </summary>
    public static void LogError(this ILogger logger, Exception? exception, string? message, params object?[] args)
        => Log(logger, LogLevel.Error, default, exception, message, args);

    /// <summary>
    /// Writes a message when the corresponding log level is enabled.
    /// </summary>
    public static void LogError(this ILogger logger, EventId eventId, Exception? exception, string? message, params object?[] args)
        => Log(logger, LogLevel.Error, eventId, exception, message, args);

    /// <summary>
    /// Writes a message when the corresponding log level is enabled.
    /// </summary>
    public static void LogCritical(this ILogger logger, string? message, params object?[] args)
        => Log(logger, LogLevel.Critical, default, null, message, args);

    /// <summary>
    /// Writes a message when the corresponding log level is enabled.
    /// </summary>
    public static void LogCritical(this ILogger logger, EventId eventId, string? message, params object?[] args)
        => Log(logger, LogLevel.Critical, eventId, null, message, args);

    /// <summary>
    /// Writes a message when the corresponding log level is enabled.
    /// </summary>
    public static void LogCritical(this ILogger logger, Exception? exception, string? message, params object?[] args)
        => Log(logger, LogLevel.Critical, default, exception, message, args);

    /// <summary>
    /// Writes a message when the corresponding log level is enabled.
    /// </summary>
    public static void LogCritical(this ILogger logger, EventId eventId, Exception? exception, string? message, params object?[] args)
        => Log(logger, LogLevel.Critical, eventId, exception, message, args);

    /// <summary>
    /// Writes a message when the corresponding log level is enabled.
    /// </summary>
    public static void Log(this ILogger logger, LogLevel logLevel, string? message, params object?[] args)
        => Log(logger, logLevel, default, null, message, args);

    /// <summary>
    /// Writes a message when the corresponding log level is enabled.
    /// </summary>
    public static void Log(this ILogger logger, LogLevel logLevel, EventId eventId, string? message, params object?[] args)
        => Log(logger, logLevel, eventId, null, message, args);

    /// <summary>
    /// Writes a message when the corresponding log level is enabled.
    /// </summary>
    public static void Log(this ILogger logger, LogLevel logLevel, Exception? exception, string? message, params object?[] args)
        => Log(logger, logLevel, default, exception, message, args);

    /// <summary>
    /// Writes a message when the corresponding log level is enabled.
    /// </summary>
    public static void Log(this ILogger logger, LogLevel logLevel, EventId eventId, Exception? exception, string? message, params object?[] args)
    {
#if NET8_0_OR_GREATER
        ArgumentNullException.ThrowIfNull(logger);
#else
        if (logger == null)
            throw new ArgumentNullException(nameof(logger));
#endif

        if (logger.IsEnabled(logLevel))
            FrameworkLoggerExtensions.Log(logger, logLevel, eventId, exception, message, args);
    }

    /// <summary>
    /// Begins a standard structured logging scope.
    /// </summary>
    public static IDisposable? BeginScope(this ILogger logger, string messageFormat, params object?[] args)
        => FrameworkLoggerExtensions.BeginScope(logger, messageFormat, args);
}
#endif