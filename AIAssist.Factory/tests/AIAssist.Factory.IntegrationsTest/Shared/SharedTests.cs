using System.Net;

namespace AIAssist.Factory.IntegrationsTest.Shared;

/// <summary>
/// Shared integration tests for the AI Assist Factory API, covering common endpoints and functionality across all test classes.
/// </summary>
public class SharedTests(FactoryWebApplicationFactory factory) : IClassFixture<FactoryWebApplicationFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task HealthCheck_ReturnsHealthy()
    {
        // Arrange & Act
        var response = await _client.GetAsync("/health", TestContext.Current.CancellationToken);

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task SwaggerEndpoint_IsAccessible()
    {
        // Arrange & Act
        var response = await _client.GetAsync("/swagger/v1/swagger.json", TestContext.Current.CancellationToken);

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.Contains("AI Assist Factory API", content);
    }
}