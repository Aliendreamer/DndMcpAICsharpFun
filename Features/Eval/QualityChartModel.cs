using System.Globalization;

namespace DndMcpAICsharpFun.Features.Eval;

internal sealed record ChartPoint(double X, double Y, DateTimeOffset At, double Percent);

internal enum ChartMarker { Circle, Square, Diamond, Triangle }

/// <summary>An x-axis tick; Anchor is the SVG text-anchor so edge labels stay inside the viewBox.</summary>
internal sealed record XTick(double X, string Label, string Anchor);

internal sealed record ChartSeries(EvalSet Set, IReadOnlyList<ChartPoint> Points, string Polyline);

/// <summary>Maps eval series points to SVG coordinates; all chart arithmetic lives here. X is run order, not time.</summary>
internal sealed class QualityChartModel
{
    public const double GoalPercent = 90;
    private const int MaxXTicks = 5;
    private const double PadLeft = 40, PadRight = 16, PadTop = 16, PadBottom = 28;
    private static readonly double[] TickPercents = [0, 25, 50, 75, 100];

    private readonly double _plotHeight;
    private readonly double _plotWidth;
    private readonly int _count;

    private QualityChartModel(IReadOnlyList<EvalSeriesPoint> points, double width, double height)
    {
        Width = width;
        Height = height;
        _plotWidth = width - PadLeft - PadRight;
        _plotHeight = height - PadTop - PadBottom;

        var ordered = points.Select((p, i) => (p, i)).OrderBy(t => t.p.At).ThenBy(t => t.i).Select(t => t.p).ToList();
        _count = ordered.Count;

        Series = Enum.GetValues<EvalSet>()
            .Select(set => BuildSeries(set, ordered))
            .Where(s => s.Points.Count > 0)
            .ToList();

        YTicks = TickPercents.Select(p => (YFor(p), $"{p:0}%")).ToList();
        XTicks = BuildXTicks(ordered);
        Description = Describe();
    }

    public double Width { get; }
    public double Height { get; }
    public double PlotLeft => PadLeft;
    public double PlotRight => Width - PadRight;
    public double GoalY => YFor(GoalPercent);
    public IReadOnlyList<ChartSeries> Series { get; }
    public IReadOnlyList<(double Y, string Label)> YTicks { get; }
    public IReadOnlyList<XTick> XTicks { get; }
    public string Description { get; }

    /// <summary>Distinct marker per set so the chart never relies on hue alone.</summary>
    public static ChartMarker MarkerFor(EvalSet set) => set switch
    {
        EvalSet.Reference => ChartMarker.Circle,
        EvalSet.Crosscheck => ChartMarker.Square,
        EvalSet.Core => ChartMarker.Diamond,
        EvalSet.Cosmere => ChartMarker.Triangle,
        _ => throw new ArgumentOutOfRangeException(nameof(set)),
    };

    public static QualityChartModel Build(IReadOnlyList<EvalSeriesPoint> points, double width = 600, double height = 240)
        => new(points, width, height);

    public double YFor(double percent) => PadTop + _plotHeight * (1 - percent / 100);

    /// <summary>Equal spacing by run order across every plotted run; a lone run sits at the plot centre.</summary>
    public double XForIndex(int index)
        => _count <= 1 ? PadLeft + _plotWidth / 2 : PadLeft + _plotWidth * index / (_count - 1);

    private List<XTick> BuildXTicks(List<EvalSeriesPoint> ordered)
    {
        var ticks = new List<XTick>();
        if (_count == 0) return ticks;
        var m = Math.Min(MaxXTicks, _count);
        string? previous = null;
        for (var k = 0; k < m; k++)
        {
            var index = m == 1 ? 0 : (int)Math.Round((double)k * (_count - 1) / (m - 1));
            var label = Date(ordered[index].At);
            if (label == previous) continue;
            previous = label;
            var anchor = _count == 1 ? "middle" : index == 0 ? "start" : index == _count - 1 ? "end" : "middle";
            ticks.Add(new XTick(XForIndex(index), label, anchor));
        }

        return ticks;
    }

    private ChartSeries BuildSeries(EvalSet set, List<EvalSeriesPoint> ordered)
    {
        var pts = new List<ChartPoint>();
        for (var i = 0; i < ordered.Count; i++)
        {
            if (ordered[i].Set != set) continue;
            pts.Add(new ChartPoint(XForIndex(i), YFor(ordered[i].Percent), ordered[i].At, ordered[i].Percent));
        }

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

/// <summary>
/// Decides which runs count as full runs, without reading case files: an app run that completed is full by
/// construction; an imported run is full when it matches the largest imported total of its set.
/// </summary>
internal static class EvalFullRuns
{
    /// <summary>Largest Total among Imported runs, per set; sets without imported runs are absent.</summary>
    public static IReadOnlyDictionary<EvalSet, int> ImportedFullTotals(IEnumerable<EvalSeriesPoint> points)
        => points.Where(p => p.Source == EvalRunSource.Imported)
            .GroupBy(p => p.Set)
            .Select(g => (Set: g.Key, Max: g.Max(p => p.Total)))
            .Where(t => t.Max > 0)
            .ToDictionary(t => t.Set, t => t.Max);

    /// <summary>Completed full runs without infrastructure errors: what the chart and tiles show.</summary>
    public static List<EvalSeriesPoint> Plottable(IReadOnlyList<EvalSeriesPoint> series)
    {
        var importedFull = ImportedFullTotals(series);
        return series
            .Where(p => p.InfraErrors == 0
                && IsFull(p.Source, EvalRunStatus.Completed, p.Set, p.Total, importedFull))
            .ToList();
    }

    public static bool IsFull(
        EvalRunSource source, EvalRunStatus status, EvalSet set, int total, IReadOnlyDictionary<EvalSet, int> importedFull)
        => status == EvalRunStatus.Completed
            && (source == EvalRunSource.App
                || (importedFull.TryGetValue(set, out var n) && total == n));
}