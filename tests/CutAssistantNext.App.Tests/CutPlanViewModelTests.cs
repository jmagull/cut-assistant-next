using CutAssistantNext.App.ViewModels;
using CutAssistantNext.Core.Editing;

namespace CutAssistantNext.App.Tests;

public sealed class CutPlanViewModelTests
{
    [Fact]
    public void Initialize_SetsMediaDurationAndStartsEmpty()
    {
        var viewModel = new CutPlanViewModel();

        viewModel.Initialize(
            TimeSpan.FromMinutes(60));

        Assert.Equal(
            TimeSpan.FromMinutes(60),
            viewModel.MediaDuration);

        Assert.Null(viewModel.PendingStart);
        Assert.Empty(viewModel.RemoveSegments);
    }

    [Fact]
    public void SetStart_StoresPendingStart()
    {
        var viewModel = new CutPlanViewModel();

        viewModel.Initialize(
            TimeSpan.FromMinutes(60));

        viewModel.SetStart(
            TimeSpan.FromMinutes(10));

        Assert.Equal(
            TimeSpan.FromMinutes(10),
            viewModel.PendingStart);
    }

    [Fact]
    public void SetStart_WhenPendingStartExists_ReplacesPendingStart()
    {
        var viewModel = new CutPlanViewModel();

        viewModel.Initialize(
            TimeSpan.FromMinutes(60));

        viewModel.SetStart(
            TimeSpan.Zero);

        viewModel.SetStart(
            TimeSpan.FromMinutes(10));

        Assert.Equal(
            TimeSpan.FromMinutes(10),
            viewModel.PendingStart);
    }

    [Fact]
    public void SetEnd_AfterStart_AddsSegmentAndClearsPendingStart()
    {
        var viewModel = new CutPlanViewModel();

        viewModel.Initialize(
            TimeSpan.FromMinutes(60));

        viewModel.SetStart(
            TimeSpan.FromMinutes(10));

        viewModel.SetEnd(
            TimeSpan.FromMinutes(20));

        var segment =
            Assert.Single(viewModel.RemoveSegments);

        Assert.Equal(
            TimeSpan.FromMinutes(10),
            segment.Start);

        Assert.Equal(
            TimeSpan.FromMinutes(20),
            segment.End);

        Assert.Null(viewModel.PendingStart);
    }

    [Fact]
    public void SetStartAtBeginningAndSetEndAtMediaEnd_UsesExactMediaBoundaries()
    {
        var viewModel = new CutPlanViewModel();

        var mediaDuration =
            TimeSpan.FromSeconds(5387.52);

        viewModel.Initialize(
            mediaDuration);

        viewModel.SetStart(
            TimeSpan.Zero);

        viewModel.SetEnd(
            mediaDuration);

        var segment =
            Assert.Single(viewModel.RemoveSegments);

        Assert.Equal(
            TimeSpan.Zero,
            segment.Start);

        Assert.Equal(
            mediaDuration,
            segment.End);
    }

    [Fact]
    public void SetEnd_WithoutStart_ThrowsInvalidOperationException()
    {
        var viewModel = new CutPlanViewModel();

        viewModel.Initialize(
            TimeSpan.FromMinutes(60));

        Assert.Throws<InvalidOperationException>(
            () => viewModel.SetEnd(
                TimeSpan.FromMinutes(20)));
    }

    [Fact]
    public void SetEnd_BeforeStart_KeepsPendingStart()
    {
        var viewModel = new CutPlanViewModel();

        viewModel.Initialize(
            TimeSpan.FromMinutes(60));

        viewModel.SetStart(
            TimeSpan.FromMinutes(20));

        Assert.Throws<ArgumentOutOfRangeException>(
            () => viewModel.SetEnd(
                TimeSpan.FromMinutes(10)));

        Assert.Equal(
            TimeSpan.FromMinutes(20),
            viewModel.PendingStart);

        Assert.Empty(viewModel.RemoveSegments);
    }

    [Fact]
    public void Initialize_AfterExistingSegment_ResetsState()
    {
        var viewModel = new CutPlanViewModel();

        viewModel.Initialize(
            TimeSpan.FromMinutes(60));

        viewModel.SetStart(
            TimeSpan.FromMinutes(10));

        viewModel.SetEnd(
            TimeSpan.FromMinutes(20));

        viewModel.SetStart(
            TimeSpan.FromMinutes(30));

        viewModel.Initialize(
            TimeSpan.FromMinutes(90));

        Assert.Equal(
            TimeSpan.FromMinutes(90),
            viewModel.MediaDuration);

        Assert.Null(viewModel.PendingStart);
        Assert.Empty(viewModel.RemoveSegments);
    }
    [Fact]
    public void Remove_ExistingSegment_RemovesSegment()
    {
        var viewModel = new CutPlanViewModel();

        viewModel.Initialize(
            TimeSpan.FromMinutes(60));

        viewModel.SetStart(
            TimeSpan.FromMinutes(10));

        viewModel.SetEnd(
            TimeSpan.FromMinutes(20));

        var segment =
            Assert.Single(viewModel.RemoveSegments);

        var removed =
            viewModel.Remove(segment);

        Assert.True(removed);
        Assert.Empty(viewModel.RemoveSegments);
    }

    [Fact]
    public void Replace_ExistingSegment_ReplacesSegment()
    {
        var viewModel = new CutPlanViewModel();

        viewModel.Initialize(
            TimeSpan.FromMinutes(60));

        viewModel.SetStart(
            TimeSpan.FromMinutes(10));

        viewModel.SetEnd(
            TimeSpan.FromMinutes(20));

        var existingSegment =
            Assert.Single(viewModel.RemoveSegments);

        viewModel.Replace(
            existingSegment,
            TimeSpan.FromMinutes(25),
            TimeSpan.FromMinutes(35));

        var replacement =
            Assert.Single(viewModel.RemoveSegments);

        Assert.Equal(
            TimeSpan.FromMinutes(25),
            replacement.Start);

        Assert.Equal(
            TimeSpan.FromMinutes(35),
            replacement.End);
    }
    [Fact]
    public void Reset_ClearsInitializedPlan()
    {
        var viewModel = new CutPlanViewModel();

        viewModel.Initialize(
            TimeSpan.FromMinutes(60));

        viewModel.SetStart(
            TimeSpan.FromMinutes(10));

        viewModel.SetEnd(
            TimeSpan.FromMinutes(20));

        viewModel.SetStart(
            TimeSpan.FromMinutes(30));

        viewModel.Reset();

        Assert.Null(viewModel.MediaDuration);
        Assert.Null(viewModel.PendingStart);
        Assert.Empty(viewModel.RemoveSegments);
    }
    [Fact]
    public void MarkerState_ReflectsInitializationAndPendingStart()
    {
        var viewModel = new CutPlanViewModel();

        Assert.False(viewModel.CanSetStart);
        Assert.False(viewModel.CanSetEnd);
        Assert.Equal("–", viewModel.PendingStartText);

        viewModel.Initialize(
            TimeSpan.FromMinutes(60));

        Assert.True(viewModel.CanSetStart);
        Assert.False(viewModel.CanSetEnd);

        viewModel.SetStart(
            TimeSpan.FromSeconds(600.25));

        Assert.True(viewModel.CanSetStart);
        Assert.True(viewModel.CanSetEnd);
        Assert.Equal(
            "00:10:00.250",
            viewModel.PendingStartText);

        viewModel.Reset();

        Assert.False(viewModel.CanSetStart);
        Assert.False(viewModel.CanSetEnd);
        Assert.Equal("–", viewModel.PendingStartText);
    }

    [Fact]
    public void Selection_FollowsExplicitSelectionReplaceRemoveAndReset()
    {
        var viewModel = new CutPlanViewModel();

        viewModel.Initialize(
            TimeSpan.FromMinutes(60));

        Assert.Null(viewModel.SelectedRemoveSegment);

        viewModel.SetStart(
            TimeSpan.FromMinutes(10));

        viewModel.SetEnd(
            TimeSpan.FromMinutes(20));

        var originalSegment =
            Assert.Single(viewModel.RemoveSegments);

        Assert.Null(viewModel.SelectedRemoveSegment);
        Assert.True(viewModel.CanSetStart);
        Assert.False(viewModel.CanModifySelectedSegment);

        viewModel.SelectedRemoveSegment =
            originalSegment;

        Assert.Same(
            originalSegment,
            viewModel.SelectedRemoveSegment);
        Assert.True(viewModel.CanModifySelectedSegment);
        Assert.True(viewModel.CanSetStart);
        Assert.True(viewModel.CanSetEnd);

        viewModel.Replace(
            originalSegment,
            TimeSpan.FromMinutes(12),
            TimeSpan.FromMinutes(22));

        var replacementSegment =
            Assert.Single(viewModel.RemoveSegments);

        Assert.Same(
            replacementSegment,
            viewModel.SelectedRemoveSegment);

        Assert.True(
            viewModel.Remove(replacementSegment));

        Assert.Null(viewModel.SelectedRemoveSegment);
        Assert.True(viewModel.CanSetStart);

        viewModel.SetStart(
            TimeSpan.FromMinutes(30));

        viewModel.SetEnd(
            TimeSpan.FromMinutes(40));

        Assert.Null(viewModel.SelectedRemoveSegment);

        viewModel.Reset();

        Assert.Null(viewModel.SelectedRemoveSegment);
    }

    [Fact]
    public void SetStart_WhenSegmentIsSelected_ReplacesStartAndKeepsSelection()
    {
        var viewModel = new CutPlanViewModel();

        viewModel.Initialize(
            TimeSpan.FromMinutes(60));

        viewModel.SetStart(
            TimeSpan.FromMinutes(10));

        viewModel.SetEnd(
            TimeSpan.FromMinutes(20));

        var originalSegment =
            Assert.Single(viewModel.RemoveSegments);

        viewModel.SelectedRemoveSegment =
            originalSegment;

        viewModel.SetStart(
            TimeSpan.FromMinutes(12));

        var replacementSegment =
            Assert.Single(viewModel.RemoveSegments);

        Assert.Equal(
            TimeSpan.FromMinutes(12),
            replacementSegment.Start);

        Assert.Equal(
            TimeSpan.FromMinutes(20),
            replacementSegment.End);

        Assert.Same(
            replacementSegment,
            viewModel.SelectedRemoveSegment);
    }

    [Theory]
    [InlineData(CutEditingMode.Remove)]
    [InlineData(CutEditingMode.Keep)]
    public void CorrectingSelectedEndKeepsShuffleAndAllowsNewCutAfterDeselect(CutEditingMode mode)
    {
        var viewModel = new CutPlanViewModel();
        viewModel.Initialize(TimeSpan.FromMinutes(60), mode);

        viewModel.SetStart(
            TimeSpan.FromMinutes(10));

        viewModel.SetEnd(
            TimeSpan.FromMinutes(20));

        var originalSegment =
            Assert.Single(viewModel.RemoveSegments);

        viewModel.SelectEdge(originalSegment, CutEdgeSide.End);
        viewModel.SetEnd(TimeSpan.FromMinutes(22));

        var replacementSegment =
            Assert.Single(viewModel.RemoveSegments);

        Assert.Equal(
            TimeSpan.FromMinutes(10),
            replacementSegment.Start);

        Assert.Equal(
            TimeSpan.FromMinutes(22),
            replacementSegment.End);

        Assert.Same(replacementSegment, viewModel.SelectedRemoveSegment);
        Assert.True(viewModel.CanShuffleSelectedSegment);
        Assert.Equal(CutEdgeSide.End, viewModel.SelectedEdgeSide);

        viewModel.SetStart(TimeSpan.FromMinutes(11));
        Assert.Equal(TimeSpan.FromMinutes(11), viewModel.SelectedRemoveSegment!.Start);
        Assert.True(viewModel.CanShuffleSelectedSegment);
        Assert.Null(viewModel.PendingStart);
        Assert.Throws<ArgumentOutOfRangeException>(() => viewModel.SetEnd(TimeSpan.FromMinutes(8)));
        Assert.Equal(TimeSpan.FromMinutes(22), viewModel.SelectedEdgePosition);

        viewModel.ToggleSegmentSelection(viewModel.SelectedRemoveSegment!);
        Assert.False(viewModel.CanShuffleSelectedSegment);
        viewModel.SetStart(TimeSpan.FromMinutes(30));
        viewModel.SetEnd(TimeSpan.FromMinutes(35));
        Assert.Equal(2, viewModel.RemoveSegments.Count);
        Assert.Null(viewModel.SelectedRemoveSegment);
        Assert.Null(viewModel.PendingStart);
    }

    [Fact]
    public void CanModifySelectedSegment_FollowsSelection()
    {
        var viewModel = new CutPlanViewModel();

        viewModel.Initialize(
            TimeSpan.FromMinutes(60));

        Assert.False(viewModel.CanModifySelectedSegment);

        viewModel.SetStart(
            TimeSpan.FromMinutes(10));

        viewModel.SetEnd(
            TimeSpan.FromMinutes(20));

        var segment =
            Assert.Single(viewModel.RemoveSegments);

        Assert.False(viewModel.CanModifySelectedSegment);

        viewModel.SelectedRemoveSegment = segment;

        Assert.True(viewModel.CanModifySelectedSegment);

        Assert.True(viewModel.Remove(segment));

        Assert.False(viewModel.CanModifySelectedSegment);
    }

    [Fact]
    public void SelectingExistingSegment_ClearsPendingStartAndEnablesEditingButtons()
    {
        var viewModel = new CutPlanViewModel();

        viewModel.Initialize(
            TimeSpan.FromMinutes(60));

        viewModel.SetStart(
            TimeSpan.FromMinutes(10));

        viewModel.SetEnd(
            TimeSpan.FromMinutes(20));

        var segment =
            Assert.Single(viewModel.RemoveSegments);

        viewModel.SetStart(
            TimeSpan.FromMinutes(30));

        Assert.True(viewModel.PendingStart.HasValue);
        Assert.True(viewModel.CanSetEnd);

        viewModel.SelectedRemoveSegment = segment;

        Assert.Null(viewModel.PendingStart);
        Assert.Equal("–", viewModel.PendingStartText);
        Assert.True(viewModel.CanSetStart);
        Assert.True(viewModel.CanSetEnd);
        Assert.True(viewModel.CanModifySelectedSegment);
    }

    [Fact]
    public void CreateCutPlanSnapshot_ReturnsIndependentPlanWithCurrentSegments()
    {
        var viewModel = new CutPlanViewModel();

        viewModel.Initialize(
            TimeSpan.FromMinutes(60));

        viewModel.SetStart(
            TimeSpan.FromMinutes(10));

        viewModel.SetEnd(
            TimeSpan.FromMinutes(20));

        var snapshot =
            viewModel.CreateCutPlanSnapshot();

        Assert.Equal(
            TimeSpan.FromMinutes(60),
            snapshot.MediaDuration);

        var snapshotSegment =
            Assert.Single(snapshot.RemoveSegments);

        Assert.Equal(
            TimeSpan.FromMinutes(10),
            snapshotSegment.Start);

        Assert.Equal(
            TimeSpan.FromMinutes(20),
            snapshotSegment.End);

        var originalSegment =
            Assert.Single(viewModel.RemoveSegments);

        Assert.True(
            viewModel.Remove(originalSegment));

        Assert.Empty(viewModel.RemoveSegments);
        Assert.Single(snapshot.RemoveSegments);
    }

    [Fact]
    public void CreateCutPlanSnapshot_WithoutInitialization_ThrowsInvalidOperationException()
    {
        var viewModel = new CutPlanViewModel();

        var exception =
            Assert.Throws<InvalidOperationException>(
                () => viewModel.CreateCutPlanSnapshot());

        Assert.Equal(
            "Es wurde noch keine Mediendatei für den Schnittplan initialisiert.",
            exception.Message);
    }

    [Fact]
    public void EstimatedOutputDuration_AfterSegments_ReturnsRemainingDuration()
    {
        var viewModel =
            new CutPlanViewModel();

        viewModel.Initialize(
            TimeSpan.FromSeconds(100));

        viewModel.SetStart(
            TimeSpan.FromSeconds(10));

        viewModel.SetEnd(
            TimeSpan.FromSeconds(30));

        viewModel.SetStart(
            TimeSpan.FromSeconds(50));

        viewModel.SetEnd(
            TimeSpan.FromSeconds(60));

        Assert.Equal(
            TimeSpan.FromSeconds(70),
            viewModel.EstimatedOutputDuration);

        Assert.Equal(
            "00:01:10.000",
            viewModel.EstimatedOutputDurationText);
    }

    [Theory]
    [InlineData(CutEditingMode.Remove, 1500, 1000)]
    [InlineData(CutEditingMode.Remove, 7000, 3000)]
    [InlineData(CutEditingMode.Remove, 12000, 5500)]
    [InlineData(CutEditingMode.Keep, 1500, 500)]
    [InlineData(CutEditingMode.Keep, 7000, 4000)]
    [InlineData(CutEditingMode.Keep, 12000, 4500)]
    [InlineData(CutEditingMode.Keep, -1, 0)]
    public void ProjectedPositionUsesOnlyCompletedRanges(CutEditingMode mode, int position, int expected)
    {
        var plan = new CutPlanViewModel();
        Assert.Null(plan.GetEstimatedOutputPosition(TimeSpan.Zero));
        plan.Initialize(TimeSpan.FromSeconds(10), mode);
        plan.SetStart(TimeSpan.FromSeconds(1));
        plan.SetEnd(TimeSpan.FromSeconds(4));
        plan.SetStart(TimeSpan.FromSeconds(6));
        plan.SetEnd(TimeSpan.FromMilliseconds(7500));
        plan.SetStart(TimeSpan.FromSeconds(8));

        Assert.Equal(TimeSpan.FromMilliseconds(expected),
            plan.GetEstimatedOutputPosition(TimeSpan.FromMilliseconds(position)));
        Assert.Equal(plan.EstimatedOutputDuration, plan.GetEstimatedOutputPosition(TimeSpan.FromSeconds(10)));
    }

    [Fact]
    public void ProjectedPositionTracksEquivalentModesAndChangesAtTheMediaEdges()
    {
        static TimeSpan T(int milliseconds) => TimeSpan.FromMilliseconds(milliseconds);
        var plan = new CutPlanViewModel();
        plan.Initialize(T(10001));
        Assert.Equal(T(10001), plan.GetEstimatedOutputPosition(T(10001)));
        plan.SetStart(T(0));
        plan.SetEnd(T(2501));
        plan.SetStart(T(2501));
        plan.SetEnd(T(3001));
        plan.SetStart(T(8002));
        plan.SetEnd(T(10001));
        var positions = new[] { T(0), T(3000), T(3002), T(4500), T(8002), T(10001) };
        var expected = new TimeSpan?[] { T(0), T(0), T(1), T(1499), T(5001), T(5001) };
        Assert.Equal(expected, positions.Select(plan.GetEstimatedOutputPosition).ToArray());
        var saved = plan.CreateCutPlanSnapshot();
        plan.Initialize(T(10001), CutEditingMode.Keep);
        Assert.Equal(T(0), plan.GetEstimatedOutputPosition(T(10001)));
        plan.SetStart(T(3001));
        plan.SetEnd(T(8002));
        Assert.Equal(expected, positions.Select(plan.GetEstimatedOutputPosition).ToArray());
        plan.LoadCutPlan(saved);
        Assert.Equal(expected, positions.Select(plan.GetEstimatedOutputPosition).ToArray());
        var kept = Assert.Single(plan.MarkedSegments);
        plan.Replace(kept, T(3002), T(7500));
        Assert.Equal(T(4498), plan.GetEstimatedOutputPosition(T(10001)));
        Assert.True(plan.Remove(Assert.Single(plan.MarkedSegments)));
        Assert.Equal(T(0), plan.GetEstimatedOutputPosition(T(10001)));
    }

    [Fact]
    public void LoadCutPlan_CopiesPlanAndResetsEditingState()
    {
        var importedPlan =
            new CutPlan(
                TimeSpan.FromMinutes(60));

        importedPlan.Add(
            new RemoveSegment(
                TimeSpan.FromMinutes(10),
                TimeSpan.FromMinutes(20)));

        importedPlan.Add(
            new RemoveSegment(
                TimeSpan.FromMinutes(30),
                TimeSpan.FromMinutes(40)));

        var viewModel =
            new CutPlanViewModel();

        viewModel.Initialize(
            TimeSpan.FromMinutes(90));

        viewModel.SetStart(
            TimeSpan.FromMinutes(5));

        viewModel.LoadCutPlan(
            importedPlan);

        Assert.Equal(
            TimeSpan.FromMinutes(60),
            viewModel.MediaDuration);

        Assert.Null(
            viewModel.PendingStart);

        Assert.Null(
            viewModel.SelectedRemoveSegment);

        Assert.Equal(
            2,
            viewModel.RemoveSegments.Count);

        Assert.Equal(
            TimeSpan.FromMinutes(10),
            viewModel.RemoveSegments[0].Start);

        Assert.Equal(
            TimeSpan.FromMinutes(20),
            viewModel.RemoveSegments[0].End);

        Assert.Equal(
            TimeSpan.FromMinutes(30),
            viewModel.RemoveSegments[1].Start);

        Assert.Equal(
            TimeSpan.FromMinutes(40),
            viewModel.RemoveSegments[1].End);

        importedPlan.Add(
            new RemoveSegment(
                TimeSpan.FromMinutes(50),
                TimeSpan.FromMinutes(55)));

        Assert.Equal(
            2,
            viewModel.RemoveSegments.Count);
    }
}
