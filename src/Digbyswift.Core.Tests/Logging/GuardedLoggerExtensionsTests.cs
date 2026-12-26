#if !NET48
using Digbyswift.Core.Logging;
using Microsoft.Extensions.Logging;
using NUnit.Framework;

namespace Digbyswift.Core.Tests.Logging;

[TestFixture]
public class GuardedLoggerExtensionsTests
{
    [TestCase(LogLevel.Trace)]
    [TestCase(LogLevel.Debug)]
    [TestCase(LogLevel.Information)]
    [TestCase(LogLevel.Warning)]
    [TestCase(LogLevel.Error)]
    [TestCase(LogLevel.Critical)]
    public void Log_ForwardsMessageAndMetadata_WhenLevelIsEnabled(LogLevel level)
    {
        var logger = new TestLogger(true);
        var exception = new InvalidOperationException();
        var eventId = new EventId(12, "test");

        GuardedLoggerExtensions.Log(logger, level, eventId, exception, "Value {Value}", 42);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(logger.Level, Is.EqualTo(level));
            Assert.That(logger.EventId, Is.EqualTo(eventId));
            Assert.That(logger.Exception, Is.SameAs(exception));
            Assert.That(logger.Message, Is.EqualTo("Value 42"));
            Assert.That(logger.CallCount, Is.EqualTo(1));
        }
    }

    [Test]
    public void Log_DoesNotForwardMessage_WhenLevelIsDisabled()
    {
        var logger = new TestLogger(false);

        GuardedLoggerExtensions.LogInformation(logger, "Value {Value}", 42);

        Assert.That(logger.CallCount, Is.Zero);
    }

    [Test]
    public void Log_ThrowsArgumentNullException_WhenLoggerIsNull()
    {
        Assert.That(() => GuardedLoggerExtensions.LogInformation(null!, "Message"), Throws.ArgumentNullException);
    }

    private sealed class TestLogger(bool enabled) : ILogger
    {
        public int CallCount { get; private set; }
        public LogLevel Level { get; private set; }
        public EventId EventId { get; private set; }
        public Exception? Exception { get; private set; }
        public string? Message { get; private set; }

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => enabled;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            CallCount++;
            Level = logLevel;
            EventId = eventId;
            Exception = exception;
            Message = formatter(state, exception);
        }
    }
}
#endif
