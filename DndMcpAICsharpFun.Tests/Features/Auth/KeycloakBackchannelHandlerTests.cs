using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Auth;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Features.Auth;

public sealed class KeycloakBackchannelHandlerTests
{
    private static readonly Uri Public = new("http://localhost:8180");
    private static readonly Uri Back = new("http://keycloak.pcc.localhost");

    private sealed class Capture : HttpMessageHandler
    {
        public HttpRequestMessage? Seen { get; private set; }
        public Uri? SeenUri { get; private set; }
        public string? SeenHost { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Seen = request;
            SeenUri = request.RequestUri;
            SeenHost = request.Headers.Host;
            return Task.FromResult(new HttpResponseMessage(System.Net.HttpStatusCode.OK));
        }
    }

    private static async Task<Capture> SendAsync(string url)
    {
        var inner = new Capture();
        using var invoker = new HttpMessageInvoker(new KeycloakBackchannelHandler(Public, Back) { InnerHandler = inner });
        using var req = new HttpRequestMessage(HttpMethod.Get, url);
        using var _ = await invoker.SendAsync(req, TestContext.Current.CancellationToken);
        return inner;
    }

    [Fact]
    public async Task Rewrites_SameOrigin_KeepsPathAndQuery()
    {
        var seen = await SendAsync("http://localhost:8180/realms/Dnd/protocol/openid-connect/certs?x=1");

        seen.SeenUri!.ToString().Should().Be("http://keycloak.pcc.localhost/realms/Dnd/protocol/openid-connect/certs?x=1");
        seen.SeenHost.Should().Be("keycloak.pcc.localhost");
    }

    [Theory]
    [InlineData("http://localhost:5101/x")]
    [InlineData("http://localhost:8181/realms/Dnd")]
    public async Task PassesThrough_OtherOrigin(string url)
    {
        var seen = await SendAsync(url);

        seen.SeenUri!.ToString().Should().Be(url);
        seen.SeenHost.Should().BeNull();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void CreateOrNull_ReturnsNull_WhenBackchannelBlank(string? value) =>
        KeycloakBackchannelHandler.CreateOrNull(new KeycloakOptions { BackchannelUrl = value }).Should().BeNull();

    [Theory]
    [InlineData("keycloak.pcc.localhost")]
    [InlineData("ftp://keycloak.pcc.localhost")]
    [InlineData("http://keycloak.pcc.localhost/auth")]
    public void CreateOrNull_Throws_WhenBackchannelNotBareHttpOrigin(string value) =>
        FluentActions.Invoking(() => KeycloakBackchannelHandler.CreateOrNull(new KeycloakOptions { BackchannelUrl = value }))
            .Should().Throw<InvalidOperationException>().WithMessage("*BackchannelUrl*");

    [Fact]
    public void CreateOrNull_ReturnsHandler_WhenBackchannelSet()
    {
        var handler = KeycloakBackchannelHandler.CreateOrNull(new KeycloakOptions { BackchannelUrl = "http://keycloak.pcc.localhost" });

        handler.Should().BeOfType<KeycloakBackchannelHandler>()
            .Which.InnerHandler.Should().BeOfType<HttpClientHandler>()
            .Which.AllowAutoRedirect.Should().BeFalse();
    }
}