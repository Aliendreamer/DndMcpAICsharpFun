using System.Globalization;

using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Eval;

namespace DndMcpAICsharpFun.Tests.Eval;

public sealed class QualityChartModelTests
{
    private static readonly DateTimeOffset T0 = DateTimeOffset.Parse("2026-01-01T00:00:00Z");

    private static EvalSeriesPoint P(EvalSet set, int days, double percent) => new(set, T0.AddDays(days), percent);

    [Fact]
    public void Goal_line_sits_at_y_35_point_6_for_the_default_size()
    {
        QualityChartModel.Build([]).GoalY.Should().BeApproximately(35.6, 1e-9);
    }

    [Fact]
    public void Y_maps_0_and_100_to_the_plot_bottom_and_top()
    {
        var m = QualityChartModel.Build([]);
        m.YFor(0).Should().BeApproximately(212, 1e-9);
        m.YFor(100).Should().BeApproximately(16, 1e-9);
    }

    [Fact]
    public void X_is_spaced_by_run_order_not_by_time()
    {
        var m = QualityChartModel.Build([
            P(EvalSet.Reference, 0, 50), P(EvalSet.Reference, 1, 55), P(EvalSet.Reference, 40, 60)]);
        var xs = m.Series[0].Points.Select(p => p.X).ToList();
        xs[0].Should().BeApproximately(40, 1e-9);
        xs[1].Should().BeApproximately(312, 1e-9);
        xs[2].Should().BeApproximately(584, 1e-9);
    }

    [Fact]
    public void Many_runs_get_at_most_five_ordered_non_duplicate_date_ticks()
    {
        var pts = Enumerable.Range(0, 30).Select(i => P(EvalSet.Reference, i, 50)).ToList();
        var m = QualityChartModel.Build(pts);
        m.XTicks.Should().HaveCount(5);
        m.XTicks.Select(t => t.X).Should().BeInAscendingOrder();
        m.XTicks.Select(t => t.Label).Distinct().Should().HaveCount(5);
        m.XTicks[0].X.Should().BeApproximately(40, 1e-9);
        m.XTicks[^1].X.Should().BeApproximately(584, 1e-9);
    }

    [Fact]
    public void Plottable_treats_app_runs_as_full_and_imported_runs_full_only_at_the_largest_imported_total()
    {
        var app = new EvalSeriesPoint(EvalSet.Reference, T0.AddDays(3), 90, 9, 10, EvalRunSource.App);
        var small = new EvalSeriesPoint(EvalSet.Reference, T0, 90, 14, 16, EvalRunSource.Imported);
        var big = new EvalSeriesPoint(EvalSet.Reference, T0.AddDays(1), 90, 64, 71, EvalRunSource.Imported);
        var otherSet = new EvalSeriesPoint(EvalSet.Crosscheck, T0, 90, 9, 10, EvalRunSource.Imported);

        var plotted = EvalFullRuns.Plottable([small, big, app, otherSet]);

        plotted.Should().BeEquivalentTo([big, app, otherSet]);
        EvalFullRuns.ImportedFullTotals([small, big, app, otherSet])[EvalSet.Reference].Should().Be(71);
    }

    [Fact]
    public void Plottable_does_not_depend_on_any_case_file_size()
    {
        // The same history yields the same plotted runs whatever the current case file holds.
        var pts = new[]
        {
            new EvalSeriesPoint(EvalSet.Reference, T0, 90, 64, 71, EvalRunSource.Imported),
            new EvalSeriesPoint(EvalSet.Reference, T0.AddDays(1), 90, 10, 11, EvalRunSource.App),
        };

        EvalFullRuns.Plottable(pts).Should().HaveCount(2);
    }

    [Fact]
    public void Plottable_excludes_runs_with_infra_errors()
    {
        var clean = new EvalSeriesPoint(EvalSet.Core, T0, 90, 9, 10, EvalRunSource.App, 0);
        var dirty = new EvalSeriesPoint(EvalSet.Core, T0.AddDays(1), 90, 9, 10, EvalRunSource.App, 2);

        EvalFullRuns.Plottable([clean, dirty]).Should().BeEquivalentTo([clean]);
    }

    [Fact]
    public void IsFull_is_false_for_a_run_that_did_not_complete()
    {
        EvalFullRuns.IsFull(EvalRunSource.App, EvalRunStatus.Cancelled, EvalSet.Core, 5, new Dictionary<EvalSet, int>())
            .Should().BeFalse();
    }

    [Fact]
    public void Single_point_is_centred_and_has_no_polyline()
    {
        var m = QualityChartModel.Build([P(EvalSet.Core, 0, 70)]);
        var s = m.Series.Should().ContainSingle().Subject;
        s.Points[0].X.Should().BeApproximately(312, 1e-9);
        s.Polyline.Should().BeEmpty();
    }

    [Fact]
    public void One_series_per_set_in_enum_order_and_empty_sets_omitted()
    {
        var m = QualityChartModel.Build([P(EvalSet.Core, 0, 1), P(EvalSet.Reference, 1, 2), P(EvalSet.Core, 2, 3)]);
        m.Series.Select(s => s.Set).Should().Equal(EvalSet.Reference, EvalSet.Core);
        m.Series[1].Points.Should().HaveCount(2);
    }

    [Fact]
    public void Polyline_uses_invariant_culture_with_two_decimals()
    {
        var old = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("de-DE");
        try
        {
            var m = QualityChartModel.Build([P(EvalSet.Reference, 0, 100), P(EvalSet.Reference, 10, 0)]);
            m.Series[0].Polyline.Should().Be("40.00,16.00 584.00,212.00");
        }
        finally
        {
            CultureInfo.CurrentCulture = old;
        }
    }

    [Fact]
    public void Ticks_cover_0_to_100_and_first_last_dates()
    {
        var m = QualityChartModel.Build([P(EvalSet.Reference, 0, 50), P(EvalSet.Reference, 10, 60)]);
        m.YTicks.Select(t => t.Label).Should().Equal("0%", "25%", "50%", "75%", "100%");
        m.YTicks[0].Y.Should().BeApproximately(212, 1e-9);
        m.XTicks.Select(t => t.Label).Should().Equal("2026-01-01", "2026-01-11");
        m.XTicks[1].X.Should().BeApproximately(584, 1e-9);
    }

    [Fact]
    public void First_tick_anchors_start_and_last_anchors_end()
    {
        var m = QualityChartModel.Build([P(EvalSet.Reference, 0, 50), P(EvalSet.Reference, 10, 60)]);
        m.XTicks.Select(t => t.Anchor).Should().Equal("start", "end");
    }

    [Fact]
    public void Same_day_points_give_a_single_x_tick()
    {
        var m = QualityChartModel.Build([
            new EvalSeriesPoint(EvalSet.Reference, T0, 50), new EvalSeriesPoint(EvalSet.Reference, T0.AddHours(3), 60)]);
        m.XTicks.Should().ContainSingle().Which.Label.Should().Be("2026-01-01");
    }

    [Fact]
    public void Each_set_has_a_distinct_marker()
    {
        Enum.GetValues<EvalSet>().Select(QualityChartModel.MarkerFor).Distinct().Should().HaveCount(3);
    }

    [Fact]
    public void Description_names_latest_percent_per_set()
    {
        var m = QualityChartModel.Build([
            P(EvalSet.Reference, 0, 50), P(EvalSet.Reference, 5, 86.2), P(EvalSet.Crosscheck, 1, 94)]);
        m.Description.Should().Be("Pass rate per set; latest Reference 86%, Cross-check 94%; goal 90%.");
    }

    [Fact]
    public void Empty_series_has_description_without_sets()
    {
        QualityChartModel.Build([]).Description.Should().Be("No completed runs yet; goal 90%.");
    }
}