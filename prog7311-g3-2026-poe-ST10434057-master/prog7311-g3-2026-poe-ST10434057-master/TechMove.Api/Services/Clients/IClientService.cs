using TechMove.Api.DTOs;

namespace TechMove.Api.Services.Clients;

public interface IClientService
{
    Task<List<ClientDto>> GetAllAsync();

    Task<ClientDto?> GetByIdAsync(int id);

    Task<ClientDto> CreateAsync(CreateClientRequest request);

    Task<bool> DeleteAsync(int id);
}