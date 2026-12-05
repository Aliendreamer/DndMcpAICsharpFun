namespace DndMcpAICsharpFun.Extensions;

internal static class BlazorExtensions
{
    internal static IServiceCollection AddDndBlazor(this IServiceCollection services)
    {
        services.AddRazorComponents()
            .AddInteractiveServerComponents();
        // Root-level Task<AuthenticationState> so interactive pages (their own render root) can take it as a [CascadingParameter].
        services.AddCascadingAuthenticationState();
        return services;
    }
}