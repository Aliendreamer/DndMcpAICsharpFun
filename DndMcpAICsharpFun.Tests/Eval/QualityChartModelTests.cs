using System.Globalization;

using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Eval;

namespace DndMcpAICsharpFun.Tests.Eval;

public sealed class QualityChartModelTests
{
    private static readonly DateTimeOffset T0 = DateTimeOffset.Parse("2026-01-01T00:00:00Z");

    private static EvalSeriesPoint P(EvalSet set, int days, double percent) => new(set, T0.AddDays(days), percent);

    [Fact]
    public void The_chart_spaces_runs_by_order_and_plots_only_whole_clean_ones()
    {
        X_is_spaced_by_run_order_not_by_time();
        Many_runs_get_at_most_five_ordered_non_duplicate_date_ticks();
        Plottable_treats_app_runs_as_full_and_imported_runs_full_only_at_the_largest_imported_total();
        Plottable_excludes_runs_with_infra_errors();
        IsFull_is_false_for_a_run_that_did_not_complete();
        Single_point_is_centred_and_has_no_polyline();
        One_series_per_set_in_enum_order_and_empty_sets_omitted();
        Polyline_uses_invariant_culture_with_two_decimals();
    }

    private static void X_is_spaced_by_run_order_not_by_time()
    {
        var m = QualityChartModel.Build([
            P(EvalSet.Reference, 0, 50), P(EvalSet.Reference, 1, 55), P(EvalSet.Reference, 40, 60)]);
        var xs = m.Series[0].Points.Select(p => p.X).ToList();
        xs[0].Should().BeApproximately(40, 1e-9);
        xs[1].Should().BeApproximately(312, 1e-9);
        xs[2].Should().BeApproximately(584, 1e-9);
    }

    private static void Many_runs_get_at_most_five_ordered_non_duplicate_date_ticks()
    {
        var pts = Enumerable.Range(0, 30).Select(i => P(EvalSet.Reference, i, 50)).ToList();
        var m = QualityChartModel.Build(pts);
        m.XTicks.Should().HaveCount(5);
        m.XTicks.Select(t => t.X).Should().BeInAscendingOrder();
        m.XTicks.Select(t => t.Label).Distinct().Should().HaveCount(5);
        m.XTicks[0].X.Should().BeApproximately(40, 1e-9);
        m.XTicks[^1].X.Should().BeApproximately(584, 1e-9);
    }

    private static void Plottable_treats_app_runs_as_full_and_imported_runs_full_only_at_the_largest_imported_total()
    {
        var app = new EvalSeriesPoint(EvalSet.Reference, T0.AddDays(3), 90, 9, 10, EvalRunSource.App);
        var small = new EvalSeriesPoint(EvalSet.Reference, T0, 90, 14, 16, EvalRunSource.Imported);
        var big = new EvalSeriesPoint(EvalSet.Reference, T0.AddDays(1), 90, 64, 71, EvalRunSource.Imported);
        var otherSet = new EvalSeriesPoint(EvalSet.Crosscheck, T0, 90, 9, 10, EvalRunSource.Imported);

        var plotted = EvalFullRuns.Plottable([small, big, app, otherSet]);

        plotted.Should().BeEquivalentTo([big, app, otherSet]);
        EvalFullRuns.ImportedFullTotals([small, big, app, otherSet])[EvalSet.Reference].Should().Be(71);
    }


    private static void Plottable_excludes_runs_with_infra_errors()
    {
        var clean = new EvalSeriesPoint(EvalSet.Core, T0, 90, 9, 10, EvalRunSource.App, 0);
        var dirty = new EvalSeriesPoint(EvalSet.Core, T0.AddDays(1), 90, 9, 10, EvalRunSource.App, 2);

        EvalFullRuns.Plottable([clean, dirty]).Should().BeEquivalentTo([clean]);
    }

    private static void IsFull_is_false_for_a_run_that_did_not_complete()
    {
        EvalFullRuns.IsFull(EvalRunSource.App, EvalRunStatus.Cancelled, EvalSet.Core, 5, new Dictionary<EvalSet, int>())
            .Should().BeFalse();
    }

    private static void Single_point_is_centred_and_has_no_polyline()
    {
        var m = QualityChartModel.Build([P(EvalSet.Core, 0, 70)]);
        var s = m.Series.Should().ContainSingle().Subject;
        s.Points[0].X.Should().BeApproximately(312, 1e-9);
        s.Polyline.Should().BeEmpty();
    }

    private static void One_series_per_set_in_enum_order_and_empty_sets_omitted()
    {
        var m = QualityChartModel.Build([P(EvalSet.Core, 0, 1), P(EvalSet.Reference, 1, 2), P(EvalSet.Core, 2, 3)]);
        m.Series.Select(s => s.Set).Should().Equal(EvalSet.Reference, EvalSet.Core);
        m.Series[1].Points.Should().HaveCount(2);
    }

    private static void Polyline_uses_invariant_culture_with_two_decimals()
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

}