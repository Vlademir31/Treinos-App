
using System.Net;
using System.Text.Json;

namespace TreinosApp.Api.Tests;

public class OpenApiTests
{
    [Fact]
    public async Task GetOpenApiDocument_ShouldReturnValidDocument()
    {
        // Arrange
        await using var factory = new TreinosAppApiFactory();
        using var client = factory.CreateClient();

        // Act
        using var response = await client.GetAsync("/openapi/v1.json");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        Assert.Contains(
            "application/json",
            response.Content.Headers.ContentType?.MediaType);

        var content = await response.Content.ReadAsStringAsync();

        using var document = JsonDocument.Parse(content);

        var root = document.RootElement;

        Assert.Equal(
            "3.1.1",
            root.GetProperty("openapi").GetString());

        Assert.Equal(
            "TreinosApp.Api | v1",
            root.GetProperty("info").GetProperty("title").GetString());

        Assert.True(root.TryGetProperty("paths", out _));
    }
}
