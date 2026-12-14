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
    public void X_is_linear_between_first_and_last_time()
    {
        var m = QualityChartModel.Build([P(EvalSet.Reference, 0, 50), P(EvalSet.Reference, 10, 60)]);
        m.XFor(T0).Should().BeApproximately(40, 1e-9);
        m.XFor(T0.AddDays(10)).Should().BeApproximately(584, 1e-9);
        m.XFor(T0.AddDays(5)).Should().BeApproximately(312, 1e-9);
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
