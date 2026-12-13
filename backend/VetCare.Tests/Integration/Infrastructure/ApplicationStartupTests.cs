
using System.Net;
using VetCare.Tests.Integration.Infrastructure;

namespace VetCare.Tests.Integration;

public class ApplicationStartupTests
{
    [Fact]
    public async Task Application_ShouldStartSuccessfully()
    {
        // Arrange
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/Pets");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
