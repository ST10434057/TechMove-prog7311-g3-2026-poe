using Microsoft.EntityFrameworkCore;
using TechMove.Api.Data;
using TechMove.Api.Models;

namespace TechMove.Api.Repositories;

public class ClientRepository : IClientRepository
{
    private readonly AppDbContext _context;

    public ClientRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<Client>> GetAllAsync()
    {
        return _context.Clients
            .AsNoTracking()
            .OrderBy(client => client.Name)
            .ToListAsync();
    }

    public Task<Client?> GetByIdAsync(int id)
    {
        return _context.Clients
            .Include(client => client.Contracts)
            .FirstOrDefaultAsync(client => client.Id == id);
    }

    public Task AddAsync(Client client)
    {
        return _context.Clients.AddAsync(client).AsTask();
    }

    public Task DeleteAsync(Client client)
    {
        _context.Clients.Remove(client);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }
}