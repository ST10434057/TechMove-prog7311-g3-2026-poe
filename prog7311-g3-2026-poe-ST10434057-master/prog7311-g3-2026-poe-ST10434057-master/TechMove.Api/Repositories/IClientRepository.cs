using TechMove.Api.Models;

namespace TechMove.Api.Repositories;

public interface IClientRepository
{
    Task<List<Client>> GetAllAsync();

    Task<Client?> GetByIdAsync(int id);

    Task AddAsync(Client client);

    Task DeleteAsync(Client client);

    Task SaveChangesAsync();
}