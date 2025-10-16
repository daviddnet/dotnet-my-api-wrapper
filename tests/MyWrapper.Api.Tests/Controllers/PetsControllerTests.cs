using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

public class PetsControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public PetsControllerTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Get_ReturnsOkOrNotFound()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/pets/1");
        Assert.True(response.StatusCode == HttpStatusCode.OK || response.StatusCode == HttpStatusCode.NotFound);
    }
}
