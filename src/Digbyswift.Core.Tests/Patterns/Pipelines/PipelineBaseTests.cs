using Digbyswift.Core.Patterns.Pipelines;
using NSubstitute;
using NUnit.Framework;

namespace Digbyswift.Core.Tests.Patterns.Pipelines;

[TestFixture]
public class PipelineBaseTests
{
    [Test]
    public async Task ProcessAsync_ExecutesStepsAndHooksInOrder_WhenStepsComplete()
    {
        // Arrange
        var context = new TestContext();
        var pipeline = new TestPipeline();
        var first = Substitute.For<IStep<TestContext>>();
        var second = Substitute.For<IStep<TestContext>>();
        first.ExecuteAsync(context).Returns(_ =>
        {
            pipeline.Events.Add("first");
            return Task.FromResult(context);
        });
        second.ExecuteAsync(context).Returns(_ =>
        {
            pipeline.Events.Add("second");
            return Task.FromResult(context);
        });
        pipeline.Register(first).Register(second);

        // Act
        var result = await pipeline.ProcessAsync(context);

        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result, Is.SameAs(context));
            Assert.That(result.PipelineStatus, Is.EqualTo(PipelineStatus.Complete));
            Assert.That(pipeline.Events, Is.EqualTo(new[] { "start", "step-start", "first", "step-finish", "step-start", "second", "step-finish", "finish" }));
        }
    }

    [Test]
    public async Task ProcessAsync_SkipsRemainingSteps_WhenExecutionIsPrevented()
    {
        var context = new TestContext();
        var pipeline = new TestPipeline();
        var first = Substitute.For<IStep<TestContext>>();
        var second = Substitute.For<IStep<TestContext>>();
        first.ExecuteAsync(context).Returns(_ =>
        {
            context.PreventFurtherExecution(PipelineStatus.Aborted);
            return Task.FromResult(context);
        });
        pipeline.Register(first).Register(second);

        var result = await pipeline.ProcessAsync(context);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.PipelineStatus, Is.EqualTo(PipelineStatus.Aborted));
            Assert.That(result.IsFurtherExecutionPrevented, Is.True);
            Assert.That(pipeline.Events, Is.EqualTo(new[] { "start", "step-start", "step-finish", "finish" }));
        }

        await second.DidNotReceive().ExecuteAsync(Arg.Any<TestContext>());
    }

    [Test]
    public async Task ProcessAsync_Completes_WhenNoStepsAreRegistered()
    {
        var pipeline = new TestPipeline();
        var context = new TestContext();

        var result = await pipeline.ProcessAsync(context);

        Assert.That(result.PipelineStatus, Is.EqualTo(PipelineStatus.Complete));
    }

    [Test]
    public async Task ProcessAsync_PassesReplacementContext_ToNextStep()
    {
        var pipeline = new TestPipeline();
        var context = new TestContext();
        var replacement = new TestContext();
        var first = Substitute.For<IStep<TestContext>>();
        var second = Substitute.For<IStep<TestContext>>();
        first.ExecuteAsync(context).Returns(Task.FromResult(replacement));
        second.ExecuteAsync(replacement).Returns(Task.FromResult(replacement));
        pipeline.Register(first).Register(second);

        var result = await pipeline.ProcessAsync(context);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result, Is.SameAs(replacement));
            Assert.That(result.PipelineStatus, Is.EqualTo(PipelineStatus.Complete));
        }

        await second.Received(1).ExecuteAsync(replacement);
    }

    [Test]
    public void Register_ThrowsArgumentNullException_WhenStepIsNull()
    {
        var pipeline = new TestPipeline();

#if NET48
        Assert.That(() => pipeline.Register(null), Throws.ArgumentNullException);
#else
        Assert.That(() => pipeline.Register(null!), Throws.ArgumentNullException);
#endif
    }

    [Test]
    public async Task ProcessAsync_PreservesStatusAndSkipsSteps_WhenContextWasStopped()
    {
        var pipeline = new TestPipeline();
        var context = new TestContext();
        context.PreventFurtherExecution(PipelineStatus.Aborted);
        var step = Substitute.For<IStep<TestContext>>();
        pipeline.Register(step);

        var result = await pipeline.ProcessAsync(context);

        Assert.That(result.PipelineStatus, Is.EqualTo(PipelineStatus.Aborted));
        await step.DidNotReceive().ExecuteAsync(Arg.Any<TestContext>());
    }

    [Test]
    public void ProcessAsync_ThrowsArgumentNullException_WhenContextIsNull()
    {
        var pipeline = new TestPipeline();

#if NET48
        Assert.That(async () => await pipeline.ProcessAsync(null), Throws.ArgumentNullException);
#else
        Assert.That(async () => await pipeline.ProcessAsync(null!), Throws.ArgumentNullException);
#endif
    }

    public sealed class TestContext : PipelineContextBase;

    private sealed class TestPipeline : PipelineBase<TestContext>
    {
        public List<string> Events { get; } = [];

        public override void ProcessStart(TestContext pipelineContextBase) => Events.Add("start");

        public override void ProcessStepStart(TestContext pipelineContextBase) => Events.Add("step-start");

        public override void ProcessStepFinish(TestContext pipelineContextBase) => Events.Add("step-finish");

        public override void ProcessFinish(TestContext pipelineContextBase) => Events.Add("finish");
    }
}

