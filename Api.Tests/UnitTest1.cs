using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Api.Tests;

public class ApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Sumar_DosNumeros_RetornaResultadoCorrecto()
    {
        var response = await _client.GetAsync("/sumar/5/7");
        response.EnsureSuccessStatusCode();

        var data = await response.Content.ReadFromJsonAsync<SumaResponse>();
        Assert.Equal(12, data?.Resultado);
    }

    private record SumaResponse(int Resultado);
}