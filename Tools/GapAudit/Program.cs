using DndMcpAICsharpFun.Tools.GapAudit.Sources;

namespace DndMcpAICsharpFun.Tools.GapAudit;

internal static class Program
{
    private static Task<int> Main(string[] args) => RunAsync(args, Console.Error, CancellationToken.None);

    /// <summary>Reads the book files and the sources and writes the one file <c>--out</c>.</summary>
    internal static async Task<int> RunAsync(string[] args, TextWriter error, CancellationToken ct)
    {
        try
        {
            var options = AuditArgs.Parse(args);
            var sources = new List<(SourceId Source, SourceRead Read)>();
            foreach (var (source, directory) in options.Sources)
            {
                var read = Directory.Exists(directory)
                    ? Read(source, directory)
                    : throw new ArgumentException($"no folder for {source}: {directory}");
                if (read.Entries.Count == 0)
                    throw new ArgumentException($"no {source} entry in {directory}: is it the right folder?");
                sources.Add((source, read));
            }

            var corpus = await OurCorpus.LoadAsync(options.Canonical, ct);
            if (corpus.Count == 0)
                throw new ArgumentException($"no entity in {options.Canonical}");

            await File.WriteAllTextAsync(options.Out, ReportWriter.Write(corpus, sources, options), ct);
            return 0;
        }
        catch (ArgumentException wrong)
        {
            await error.WriteLineAsync(wrong.Message);
            return 1;
        }
    }

    private static SourceRead Read(SourceId source, string directory) => source switch
    {
        SourceId.Foundry => FoundrySource.Read(directory),
        SourceId.Aurora => AuroraSource.Read(directory),
        SourceId.MpmbImports => MpmbSource.ReadImports(directory),
        SourceId.MpmbSheet => MpmbSource.ReadSheet(directory),
        _ => throw new ArgumentOutOfRangeException(nameof(source)),
    };
}