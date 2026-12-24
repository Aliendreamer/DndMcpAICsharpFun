using System.Runtime.CompilerServices;

namespace DndMcpAICsharpFun.Tests.Infrastructure;

/// <summary>
/// A test host never waits for a changed settings file. Without this every host puts a file watcher on each folder below
/// the one the tests were started in, which is slow and can use up Linux's limit of watchers.
/// </summary>
internal static class TestHostSettings
{
    [ModuleInitializer]
    internal static void StopWatchingSettingsFiles() =>
        Environment.SetEnvironmentVariable("DOTNET_HOSTBUILDER__RELOADCONFIGONCHANGE", "false");
}
