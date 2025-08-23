using Agenda;
using Agenda.Data;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

public class ContatosControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ContatosControllerTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Database.EnsureCreated();
    }

    [Fact]
    public async Task GetContatos_UnauthorizedWithoutToken()
    {
        var response = await _client.GetAsync("/api/Contatos");
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetContatos_AuthorizedWithToken()
    {
        var loginResponse = await _client.PostAsJsonAsync("/api/Auth/login", new { Email = "admin@teste.com", Senha = "123456" });
        var json = await loginResponse.Content.ReadAsStringAsync();
        var token = JsonDocument.Parse(json).RootElement.GetProperty("token").GetString();

        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await _client.GetAsync("/api/Contatos");
        var body = await response.Content.ReadAsStringAsync();
        Console.WriteLine("Response body: " + body);

        response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
    }
}
