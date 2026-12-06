using System.Text.RegularExpressions;

using Serilog;
using Serilog.Configuration;
using Serilog.Enrichers.Sensitive;

namespace DndMcpAICsharpFun.Infrastructure.Logging;

/// <summary>Serilog-native masking of secrets and personal data on every log event.</summary>
public static class LogMasking
{
    public const string MaskValue = "***MASKED***";

    public static readonly IReadOnlyList<string> MaskedPropertyNames =
        ["ApiKey", "AdminApiKey", "McpApiKey", "Password", "Token"];

    public static LoggerConfiguration WithDndMasking(this LoggerEnrichmentConfiguration enrich) =>
        enrich.WithSensitiveDataMasking(Configure);

    internal static void Configure(SensitiveDataEnricherOptions options)
    {
        options.Mode = MaskingMode.Globally;
        options.MaskValue = MaskValue;
        // The default IBAN regex has no word boundaries and masks fragments of hex hashes (e.g. cache keys);
        // this app never handles bank data.
        options.MaskingOperators.RemoveAll(o => o is IbanMaskingOperator);
        options.MaskingOperators.Add(new PersonalKeyMaskingOperator());
        options.MaskingOperators.Add(new ConnectionStringPasswordMaskingOperator());
        foreach (var name in MaskedPropertyNames)
            options.MaskProperties.Add(MaskProperty.WithDefaults(name));
    }

    private sealed class PersonalKeyMaskingOperator : RegexMaskingOperator
    {
        public PersonalKeyMaskingOperator() : base("dndmcp_[A-Za-z0-9_-]+") { }
    }

    private sealed class ConnectionStringPasswordMaskingOperator : RegexMaskingOperator
    {
        public ConnectionStringPasswordMaskingOperator()
            : base(@"(?<=\b(?:Password|Pwd|PSW)\s*=\s*)[^;&]*", RegexOptions.IgnoreCase) { }
    }
}
