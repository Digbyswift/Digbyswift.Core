using Digbyswift.Core.Patterns.Pipelines;
using NUnit.Framework;

namespace Digbyswift.Core.Tests.Patterns.Pipelines;

[TestFixture]
public class PipelineContextBaseTests
{
    [Test]
    public void PreventFurtherExecution_MarksContextComplete_WhenNoStatusSpecified()
    {
        var context = new TestContext();

        context.PreventFurtherExecution();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(context.IsFurtherExecutionPrevented, Is.True);
            Assert.That(context.PipelineStatus, Is.EqualTo(PipelineStatus.Complete));
        }
    }

    private sealed class TestContext : PipelineContextBase;
}

