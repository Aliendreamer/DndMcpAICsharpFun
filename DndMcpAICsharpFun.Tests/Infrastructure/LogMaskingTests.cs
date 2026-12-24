using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Infrastructure.Logging;

using Serilog;
using Serilog.Core;
using Serilog.Events;

namespace DndMcpAICsharpFun.Tests.Infrastructure;

public sealed class LogMaskingTests
{
    private sealed class CollectingSink : ILogEventSink
    {
        public List<LogEvent> Events { get; } = [];
        public void Emit(LogEvent logEvent) => Events.Add(logEvent);
    }

    private static (Serilog.Core.Logger Logger, CollectingSink Sink) Build(bool masked)
    {
        var sink = new CollectingSink();
        var cfg = new LoggerConfiguration();
        if (masked) cfg = cfg.Enrich.WithDndMasking();
        return (cfg.WriteTo.Sink(sink).CreateLogger(), sink);
    }

    private static LogEvent LogOne(Action<ILogger> log)
    {
        var (logger, sink) = Build(true);
        log(logger);
        return sink.Events.Single();
    }

    private static string Scalar(LogEvent e, string name) =>
        ((ScalarValue)e.Properties[name]).Value?.ToString() ?? "";

    [Fact]
    public void Keys_emails_and_passwords_are_masked_and_everything_else_is_left_alone()
    {
        PersonalKey_InMessage_IsMasked();
        PersonalKey_InsideText_IsMasked();
        Email_IsMasked();
        ConnectionStringPassword_IsMasked();
        ConnectionStringPassword_LastSegment_IsMasked();
        ConnectionStringPwdKey_WithSpaces_IsMasked();
        ConnectionStringPsw_IsMasked();
        PasswordInUrlQuery_StopsAtAmpersand();
        SensitivePropertyNames_AreMasked();
        SensitivePropertyName_IgnoresCase();
        NonStringTokenProperty_IsMasked();
        OrdinaryRequestEvent_IsUnchanged();
        HexHashCacheKey_IsUnchanged();
        Isbn_IsUnchanged("978-0-7869-6560-1");
        Isbn_IsUnchanged("9780786965601");
    }

    private void PersonalKey_InMessage_IsMasked()
    {
        var e = LogOne(l => l.Information("key {K}", "dndmcp_AbC123-x_y"));
        var rendered = e.RenderMessage();
        rendered.Should().Contain("***MASKED***").And.NotContain("dndmcp_AbC123");
    }

    private void PersonalKey_InsideText_IsMasked()
    {
        var e = LogOne(l => l.Information("{U}", "http://h/mcp?k=dndmcp_abc123&x=1"));
        var rendered = e.RenderMessage();
        rendered.Should().NotContain("dndmcp_abc123").And.Contain("&x=1");
    }

    private void Email_IsMasked()
    {
        var e = LogOne(l => l.Information("{E}", "player@example.com"));
        e.RenderMessage().Should().NotContain("player@example.com");
    }

    private void ConnectionStringPassword_IsMasked()
    {
        var e = LogOne(l => l.Information("{C}", "Host=db;Password=s3cret;Database=dnd"));
        e.RenderMessage().Should().Contain("Password=***MASKED***;Database=dnd").And.Contain("Host=db");
    }

    private void ConnectionStringPassword_LastSegment_IsMasked()
    {
        var e = LogOne(l => l.Information("{C}", "Host=db;Password=s3cret"));
        // RenderMessage quotes string values, so assert on the property value itself.
        Scalar(e, "C").Should().Be("Host=db;Password=***MASKED***");
    }

    private void SensitivePropertyNames_AreMasked()
    {
        using var _ = new AssertionScope();
        foreach (var name in new[] { "ApiKey", "AdminApiKey", "McpApiKey", "Password", "Token" })
        {
            var (logger, sink) = Build(true);
            logger.ForContext(name, "free-form-value").Information("hello");
            Scalar(sink.Events.Single(), name).Should().Be("***MASKED***", $"property {name}");
        }
    }

    private void SensitivePropertyName_IgnoresCase()
    {
        var e = LogOne(l => l.Information("{apiKey} {token}", "free-form-value", "other-value"));
        Scalar(e, "apiKey").Should().Be("***MASKED***");
        Scalar(e, "token").Should().Be("***MASKED***");
    }

    private void NonStringTokenProperty_IsMasked()
    {
        LogEvent? e = null;
        var act = () => e = LogOne(l => l.Information("{Token}", 42));
        act.Should().NotThrow();
        Scalar(e!, "Token").Should().Be("***MASKED***");
    }

    private void OrdinaryRequestEvent_IsUnchanged()
    {
        const string template = "HTTP {Method} {Path} responded {Status} for {ClientIp}";
        var (masked, maskedSink) = Build(true);
        var (plain, plainSink) = Build(false);

        masked.Information(template, "GET", "/retrieval/search", 200, "172.18.0.5");
        plain.Information(template, "GET", "/retrieval/search", 200, "172.18.0.5");

        var m = maskedSink.Events.Single();
        var p = plainSink.Events.Single();
        m.RenderMessage().Should().Be(p.RenderMessage());
        m.Properties.Should().HaveCount(p.Properties.Count);
        foreach (var (name, value) in p.Properties)
        {
            m.Properties.Should().ContainKey(name);
            m.Properties[name].ToString().Should().Be(value.ToString());
        }
    }

    private void ConnectionStringPwdKey_WithSpaces_IsMasked()
    {
        var e = LogOne(l => l.Information("{C}", "Pwd = s3cret;Host=db"));
        var v = Scalar(e, "C");
        v.Should().NotContain("s3cret").And.Contain("***MASKED***").And.Contain(";Host=db");
    }

    private void PasswordInUrlQuery_StopsAtAmpersand()
    {
        var e = LogOne(l => l.Information("{U}", "http://h/x?Password=abc&x=1"));
        var v = Scalar(e, "U");
        v.Should().NotContain("abc").And.Contain("&x=1");
    }

    private void HexHashCacheKey_IsUnchanged()
    {
        // Contains an IBAN-shaped run (ab12cdef3456789) that the package's default IBAN operator would mask.
        const string key = "emb:mxbai-embed-large:18cc82757ab12cdef34567892b7f31f265c7127208de7480";
        var e = LogOne(l => l.Information("{K}", key));
        Scalar(e, "K").Should().Be(key);
    }

    private void Isbn_IsUnchanged(string isbn)
    {
        var e = LogOne(l => l.Information("{Isbn}", isbn));
        Scalar(e, "Isbn").Should().Be(isbn);
    }

    private void ConnectionStringPsw_IsMasked()
    {
        var e = LogOne(l => l.Information("{C}", "Host=db;psw=s3cret"));
        Scalar(e, "C").Should().Be("Host=db;psw=***MASKED***");
    }
}