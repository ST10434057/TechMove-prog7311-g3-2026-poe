using TechMove.Api.DTOs;
using TechMove.Api.Models;
using TechMove.Api.Repositories;

namespace TechMove.Api.Services.Clients;

public class ClientService : IClientService
{
    private readonly IClientRepository _repository;

    public ClientService(IClientRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<ClientDto>> GetAllAsync()
    {
        var clients = await _repository.GetAllAsync();

        return clients
            .Select(Map)
            .ToList();
    }

    public async Task<ClientDto?> GetByIdAsync(int id)
    {
        var client = await _repository.GetByIdAsync(id);

        return client == null ? null : Map(client);
    }

    public async Task<ClientDto> CreateAsync(CreateClientRequest request)
    {
        var client = new Client
        {
            Name = request.Name.Trim(),
            ContactDetails = request.ContactDetails.Trim(),
            Region = request.Region.Trim()
        };

        await _repository.AddAsync(client);
        await _repository.SaveChangesAsync();

        return Map(client);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var client = await _repository.GetByIdAsync(id);

        if (client == null)
        {
            return false;
        }

        if (client.Contracts.Any())
        {
            throw new InvalidOperationException(
                "This client cannot be deleted because they already have contracts. Contract history must be protected.");
        }

        await _repository.DeleteAsync(client);
        await _repository.SaveChangesAsync();

        return true;
    }

    private static ClientDto Map(Client client) => new()
    {
        Id = client.Id,
        Name = client.Name,
        ContactDetails = client.ContactDetails,
        Region = client.Region
    };
}