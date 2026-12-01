using System.Net;
using UTRIQ.SiteCheck.Core.Contracts;
using UTRIQ.SiteCheck.Core.Security;

namespace UTRIQ.SiteCheck.UnitTests;

public sealed class PublicUrlGuardTests
{
    [Theory]
    [InlineData("127.0.0.1")]
    [InlineData("10.0.0.2")]
    [InlineData("192.168.8.1")]
    [InlineData("172.16.0.1")]
    [InlineData("169.254.169.254")]
    [InlineData("100.100.100.200")]
    [InlineData("198.18.0.5")]
    [InlineData("203.0.113.5")]
    [InlineData("::1")]
    [InlineData("fe80::1")]
    [InlineData("2001:db8::1")]
    public void Rejects_private_special_and_linklocal_ips(string address) =>
        Assert.False(PublicUrlGuard.IsPublicAddress(IPAddress.Parse(address)));

    [Theory]
    [InlineData("8.8.8.8")]
    [InlineData("1.1.1.1")]
    [InlineData("2001:4860:4860::8888")]
    public void Allows_globally_routable_ips(string address) =>
        Assert.True(PublicUrlGuard.IsPublicAddress(IPAddress.Parse(address)));

    [Theory]
    [InlineData("file:///etc/passwd")]
    [InlineData("http://localhost/private")]
    [InlineData("http://127.0.0.1/")]
    [InlineData("http://192.168.0.1/")]
    [InlineData("http://example.com:8080/")]
    [InlineData("https://user:pass@example.com/")]
    [InlineData("https://example.com/#fragment")]
    public void Rejects_unsafe_urls(string url) => Assert.Throws<ScanException>(() => PublicUrlGuard.Parse(url));

    [Fact]
    public void Accepts_normal_https_url_without_network_requests() =>
        Assert.Equal("example.com", PublicUrlGuard.Parse("https://example.com/a").Host);
}
