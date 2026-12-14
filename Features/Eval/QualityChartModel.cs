using System.Globalization;

namespace DndMcpAICsharpFun.Features.Eval;

internal sealed record ChartPoint(double X, double Y, DateTimeOffset At, double Percent);

internal sealed record ChartSeries(EvalSet Set, IReadOnlyList<ChartPoint> Points, string Polyline);

/// <summary>Maps eval series points to SVG coordinates; all chart arithmetic lives here.</summary>
internal sealed class QualityChartModel
{
    public const double GoalPercent = 90;
    private const double PadLeft = 40, PadRight = 16, PadTop = 16, PadBottom = 28;
    private static readonly double[] TickPercents = [0, 25, 50, 75, 100];

    private readonly double _plotHeight;
    private readonly double _plotWidth;
    private readonly DateTimeOffset _first;
    private readonly DateTimeOffset _last;

    private QualityChartModel(IReadOnlyList<EvalSeriesPoint> points, double width, double height)
    {
        Width = width;
        Height = height;
        _plotWidth = width - PadLeft - PadRight;
        _plotHeight = height - PadTop - PadBottom;
        if (points.Count > 0)
        {
            _first = points.Min(p => p.At);
            _last = points.Max(p => p.At);
        }

        Series = Enum.GetValues<EvalSet>()
            .Select(set => BuildSeries(set, points.Where(p => p.Set == set).OrderBy(p => p.At).ToList()))
            .Where(s => s.Points.Count > 0)
            .ToList();

        YTicks = TickPercents.Select(p => (YFor(p), $"{p:0}%")).ToList();
        XTicks = points.Count == 0
            ? []
            : _first == _last
                ? [(XFor(_first), Date(_first))]
                : [(XFor(_first), Date(_first)), (XFor(_last), Date(_last))];
        Description = Describe();
    }

    public double Width { get; }
    public double Height { get; }
    public double PlotLeft => PadLeft;
    public double PlotRight => Width - PadRight;
    public double GoalY => YFor(GoalPercent);
    public IReadOnlyList<ChartSeries> Series { get; }
    public IReadOnlyList<(double Y, string Label)> YTicks { get; }
    public IReadOnlyList<(double X, string Label)> XTicks { get; }
    public string Description { get; }

    public static QualityChartModel Build(IReadOnlyList<EvalSeriesPoint> points, double width = 600, double height = 240)
        => new(points, width, height);

    public double YFor(double percent) => PadTop + _plotHeight * (1 - percent / 100);

    public double XFor(DateTimeOffset at)
    {
        var span = (_last - _first).TotalSeconds;
        return span <= 0 ? PadLeft + _plotWidth / 2 : PadLeft + _plotWidth * (at - _first).TotalSeconds / span;
    }

    private ChartSeries BuildSeries(EvalSet set, List<EvalSeriesPoint> raw)
    {
        var pts = raw.Select(p => new ChartPoint(XFor(p.At), YFor(p.Percent), p.At, p.Percent)).ToList();
        var poly = pts.Count < 2
            ? ""
            : string.Join(' ', pts.Select(p => string.Create(CultureInfo.InvariantCulture, $"{p.X:0.00},{p.Y:0.00}")));
        return new ChartSeries(set, pts, poly);
    }

    private string Describe()
    {
        if (Series.Count == 0) return "No completed runs yet; goal 90%.";
        var latest = string.Join(", ", Series.Select(s =>
            string.Create(CultureInfo.InvariantCulture, $"{EvalSetInfo.Label(s.Set)} {s.Points[^1].Percent:0}%")));
        return $"Pass rate per set; latest {latest}; goal 90%.";
    }

    private static string Date(DateTimeOffset at) => at.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}
