using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using Access.Core.Windscribe;

namespace Access.Tests;

public class AuthSafetyTests
{
    sealed class CaptureHandler : HttpMessageHandler
    {
        public List<(Uri Uri, string? Body)> Requests { get; } = new();
        public HttpStatusCode Code { get; init; } = HttpStatusCode.OK;
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage req, CancellationToken ct)
        {
            Requests.Add((req.RequestUri!, req.Content == null ? null : await req.Content.ReadAsStringAsync(ct)));
            return new HttpResponseMessage(Code) {
                Content = new StringContent("{\"data\":{\"session_auth_hash\":\"fake-session\",\"token\":\"fake-token\"}}", Encoding.UTF8, "application/json"),
                Headers = { Location = new Uri("https://untrusted.invalid/") }
            };
        }
    }

    [Fact]
    public async Task Cached_untrusted_domain_never_receives_password()
    {
        var path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, "attacker.invalid");
            var handler = new CaptureHandler();
            using var api = new WindscribeApi(handler, domainCachePath: path);
            await api.RequestAuthTokenAsync("example", "fake-password");
            Assert.Equal("api.windscribe.com", Assert.Single(handler.Requests).Uri.Host);
        }
        finally { File.Delete(path); }
    }

    [Fact]
    public async Task Two_factor_is_sent_in_session_body_with_and_without_captcha()
    {
        var handler = new CaptureHandler();
        using var api = new WindscribeApi(handler);
        await api.CreateSessionAsync("example", "fake-password", "fake-token", twoFactorCode: "123456");
        await api.CreateSessionAsync("example", "fake-password", "fake-token", 5, new CaptchaTrail(new[] { 1 }, new[] { 2 }), "123456");
        Assert.All(handler.Requests, r => {
            Assert.Equal("api.windscribe.com", r.Uri.Host);
            Assert.Equal("123456", JsonNode.Parse(r.Body!)!["2fa_code"]!.GetValue<string>());
            Assert.DoesNotContain("123456", r.Uri.AbsoluteUri);
        });
    }

    [Fact]
    public async Task Redirect_is_rejected_without_retry()
    {
        var handler = new CaptureHandler { Code = HttpStatusCode.TemporaryRedirect };
        using var api = new WindscribeApi(handler);
        await Assert.ThrowsAsync<WindscribeApiException>(() => api.RequestAuthTokenAsync("example", "fake-password"));
        Assert.Single(handler.Requests);
    }

    [Theory]
    [InlineData("ca-001.totallyacdn.com", true)]
    [InlineData("example.windscribe.com", true)]
    [InlineData("evilwindscribe.com", false)]
    [InlineData("windscribe.com.attacker.invalid", false)]
    [InlineData("https://ca-001.totallyacdn.com", false)]
    [InlineData("127.0.0.1", false)]
    public void Proxy_hosts_are_allowlisted(string hostname, bool accepted) =>
        Assert.Equal(accepted, WindscribeApi.IsTrustedProxyHost(hostname));
}
