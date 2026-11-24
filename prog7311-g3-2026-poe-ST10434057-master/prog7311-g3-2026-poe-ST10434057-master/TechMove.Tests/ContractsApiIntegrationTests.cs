using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using TechMove.Api.Data;
using TechMove.Api.DTOs;
using TechMove.Api.Models;
using Xunit;

namespace TechMove.Tests;

public class ContractsApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public ContractsApiIntegrationTests(WebApplicationFactory<Program> factory)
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
                    options.UseInMemoryDatabase("ContractsApiIntegrationTestsDb"));

                using var scope = services.BuildServiceProvider().CreateScope();

                var context = scope.ServiceProvider
                    .GetRequiredService<AppDbContext>();

                context.Database.EnsureDeleted();
                context.Database.EnsureCreated();

                context.Clients.Add(new Client
                {
                    Id = 1,
                    Name = "Integration Client",
                    ContactDetails = "integration@example.com",
                    Region = "Gauteng"
                });

                context.Contracts.Add(new Contract
                {
                    Id = 1,
                    ClientId = 1,
                    StartDate = DateTime.UtcNow.AddDays(-1),
                    EndDate = DateTime.UtcNow.AddMonths(3),
                    Status = ContractStatus.Draft,
                    ServiceLevel = "Premium",
                    IsSignedByClient = true,
                    SignedByName = "Integration Tester",
                    SignedAt = DateTime.UtcNow
                });

                context.SaveChanges();
            });
        });
    }

    [Fact]
    public async Task GetContracts_WithValidKey_ReturnsOkAndJson()
    {
        var client = CreateAuthenticatedClient();

        var response = await client.GetAsync("/api/contracts");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var contracts = await response.Content
            .ReadFromJsonAsync<List<ContractDto>>();

        contracts.Should().NotBeNull();

        contracts.Should().ContainSingle(contract =>
            contract.ServiceLevel == "Premium");
    }

    [Fact]
    public async Task GetContracts_WithoutKey_ReturnsUnauthorized()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/contracts");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task PatchStatus_ThenGet_VerifiesDataIntegrity()
    {
        var client = CreateAuthenticatedClient();

        var patch = await client.PatchAsJsonAsync(
            "/api/contracts/1/status",
            new UpdateContractStatusRequest
            {
                Status = ContractStatus.Active
            });

        patch.StatusCode.Should().Be(HttpStatusCode.OK);

        var get = await client.GetAsync("/api/contracts/1");

        get.StatusCode.Should().Be(HttpStatusCode.OK);

        var contract = await get.Content.ReadFromJsonAsync<ContractDto>();

        contract.Should().NotBeNull();

        contract!.Status.Should().Be(ContractStatus.Active);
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