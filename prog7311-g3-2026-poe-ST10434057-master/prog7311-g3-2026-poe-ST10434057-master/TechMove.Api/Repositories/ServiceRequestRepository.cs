using Microsoft.EntityFrameworkCore;
using TechMove.Api.Data;
using TechMove.Api.Models;

namespace TechMove.Api.Repositories;

public class ServiceRequestRepository : IServiceRequestRepository
{
    private readonly AppDbContext _context;

    public ServiceRequestRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<ServiceRequest>> GetAllAsync()
    {
        return _context.ServiceRequests
            .Include(request => request.Contract)
            .ThenInclude(contract => contract!.Client)
            .AsNoTracking()
            .OrderByDescending(request => request.Id)
            .ToListAsync();
    }

    public Task<ServiceRequest?> GetByIdAsync(int id)
    {
        return _context.ServiceRequests
            .Include(request => request.Contract)
            .ThenInclude(contract => contract!.Client)
            .AsNoTracking()
            .FirstOrDefaultAsync(request => request.Id == id);
    }

    public Task AddAsync(ServiceRequest request)
    {
        return _context.ServiceRequests.AddAsync(request).AsTask();
    }

    public Task SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }
}
