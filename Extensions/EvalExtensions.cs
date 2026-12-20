using DndMcpAICsharpFun.Features.Eval;
using DndMcpAICsharpFun.Features.Eval.Runner;

namespace DndMcpAICsharpFun.Extensions;

internal static class EvalExtensions
{
    /// <summary>Eval runs (Admin ▸ Eval): options and the old-report importer. The run repository is added with the database.</summary>
    public static IServiceCollection AddEvalRuns(this IServiceCollection services)
    {
        services.AddOptions<EvalOptions>().BindConfiguration(EvalOptions.Section);
        services.AddSingleton<EvalReportImporter>();
        services.AddScoped<IEvalTurnClient, InProcessEvalTurnClient>();
        services.AddSingleton<EvalRunService>();
        services.AddSingleton<Features.Eval.LangfuseEvalSink>();
        services.AddHostedService(sp => ActivatorUtilities.CreateInstance<EvalRunWorker>(sp));
        return services;
    }
}