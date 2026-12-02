using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using FluentAssertions;
using HeroService.API.Authentication;
using HeroService.API.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;

namespace HeroService.Testing.API.Integration;

public sealed class HeroServiceDevelopmentAuthenticationTests : IAsyncLifetime
{
    private IHost _host = null!;
    private HttpClient _client = null!;

    public async Task InitializeAsync()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Authentication:Development:Enabled"] = "true",
                ["Authentication:Development:DefaultIdentity"] = "operator",
                ["Authentication:OperatorRoleClaimType"] = "roles",
                ["Authorization:ReleaseManagementRole"] = "HeroCatalogue.ReleaseManagement"
            })
            .Build();

        var environment = new TestHostEnvironment
        {
            EnvironmentName = Environments.Development
        };

        _host = new HostBuilder()
            .ConfigureAppConfiguration((_, configurationBuilder) =>
                configurationBuilder.AddConfiguration(configuration))
            .ConfigureWebHost(webHost => webHost
                .UseTestServer()
                .ConfigureServices(services =>
                {
                    services.AddLogging();
                    services.AddRouting();
                    services.AddAuthentication();
                    services.AddHeroServiceAuthentication(environment, configuration);
                })
                .Configure(application =>
                {
                    application.UseRouting();
                    application.UseAuthentication();
                    application.UseAuthorization();
                    application.UseEndpoints(endpoints =>
                    {
                        endpoints.MapGet(
                                "/read",
                                context => context.Response.WriteAsync("read"))
                            .RequireAuthorization(HeroServiceAuthorizationPolicies.CatalogueRead);

                        endpoints.MapGet(
                                "/write",
                                context => context.Response.WriteAsync("write"))
                            .RequireAuthorization(HeroServiceAuthorizationPolicies.CatalogueWrite);

                        endpoints.MapGet(
                                "/release",
                                context => context.Response.WriteAsync("release"))
                            .RequireAuthorization(HeroServiceAuthorizationPolicies.ReleaseManagement);
                    });
                }))
            .Build();

        await _host.StartAsync();
        _client = _host.GetTestClient();
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task RequestWithoutIdentityHeader_UsesConfiguredDevelopmentOperator()
    {
        using var readResponse = await _client.GetAsync("/read");
        using var writeResponse = await _client.GetAsync("/write");
        using var releaseResponse = await _client.GetAsync("/release");

        readResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        writeResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        releaseResponse.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task ExplicitPlayerIdentity_OverridesDefaultOperator()
    {
        using var readRequest = CreateIdentityRequest("/read", "player");
        using var writeRequest = CreateIdentityRequest("/write", "player");
        using var releaseRequest = CreateIdentityRequest("/release", "player");

        using var readResponse = await _client.SendAsync(readRequest);
        using var writeResponse = await _client.SendAsync(writeRequest);
        using var releaseResponse = await _client.SendAsync(releaseRequest);

        readResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        writeResponse.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        releaseResponse.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task ExplicitOperatorWithReleaseRole_CanAccessReleaseManagement()
    {
        using var request = CreateIdentityRequest("/release", "operator");
        request.Headers.Add(
            DevelopmentAuthenticationHandler.RolesHeader,
            "HeroCatalogue.ReleaseManagement");

        using var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task UnknownExplicitIdentity_DoesNotFallBackToDefaultOperator()
    {
        using var request = CreateIdentityRequest("/read", "unknown");

        using var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    private static HttpRequestMessage CreateIdentityRequest(string path, string identity)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.Add(DevelopmentAuthenticationHandler.IdentityHeader, identity);
        return request;
    }

    public async Task DisposeAsync()
    {
        _client.Dispose();
        await _host.StopAsync();
        _host.Dispose();
    }

    private sealed class TestHostEnvironment : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = Environments.Development;

        public string ApplicationName { get; set; } =
            typeof(HeroServiceDevelopmentAuthenticationTests).Assembly.GetName().Name!;

        public string ContentRootPath { get; set; } = AppContext.BaseDirectory;

        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }
}