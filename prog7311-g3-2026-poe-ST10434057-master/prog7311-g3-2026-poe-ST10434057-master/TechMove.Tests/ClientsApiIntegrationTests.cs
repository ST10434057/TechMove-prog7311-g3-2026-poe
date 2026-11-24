using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using TechMove.Api.Data;
using TechMove.Api.DTOs;
using Xunit;

namespace TechMove.Tests;

public class ClientsApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public ClientsApiIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");

            builder.ConfigureServices(services =>
            {
                var descriptors = services
                    .Where(service =>
                        service.ServiceType == typeof(DbContextOptions<AppDbContext>)
                        || service.ServiceType == typeof(AppDbContext))
                    .ToList();

                foreach (var descriptor in descriptors)
                {
                    services.Remove(descriptor);
                }

                services.AddDbContext<AppDbContext>(options =>
                    options.UseInMemoryDatabase("ClientsApiIntegrationTestsDb"));

                using var scope = services.BuildServiceProvider().CreateScope();

                var context = scope.ServiceProvider
                    .GetRequiredService<AppDbContext>();

                context.Database.EnsureDeleted();
                context.Database.EnsureCreated();
            });
        });
    }

    [Fact]
    public async Task CreateThenReadClient_VerifiesDataIntegrity()
    {
        var client = CreateAuthenticatedClient();

        var createRequest = new CreateClientRequest
        {
            Name = "Integration Test Client",
            ContactDetails = "client.integration@test.co.za",
            Region = "Gauteng"
        };

        var createResponse = await client.PostAsJsonAsync(
            "/api/clients",
            createRequest);

        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var createdClient = await createResponse.Content
            .ReadFromJsonAsync<ClientDto>();

        createdClient.Should().NotBeNull();
        createdClient!.Name.Should().Be(createRequest.Name);
        createdClient.ContactDetails.Should().Be(createRequest.ContactDetails);
        createdClient.Region.Should().Be(createRequest.Region);

        var readResponse = await client.GetAsync("/api/clients");

        readResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var clients = await readResponse.Content
            .ReadFromJsonAsync<List<ClientDto>>();

        clients.Should().NotBeNull();

        clients.Should().ContainSingle(savedClient =>
            savedClient.Name == createRequest.Name &&
            savedClient.ContactDetails == createRequest.ContactDetails &&
            savedClient.Region == createRequest.Region);
    }

    private HttpClient CreateAuthenticatedClient()
    {
        var client = _factory.CreateClient();

        client.DefaultRequestHeaders.Add(
            "X-GLMS-API-KEY",
            "glms-dev-key");

        return client;
    }
}