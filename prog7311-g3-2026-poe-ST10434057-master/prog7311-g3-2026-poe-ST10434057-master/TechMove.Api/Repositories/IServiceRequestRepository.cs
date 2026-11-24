using TechMove.Api.Models;

namespace TechMove.Api.Repositories;

public interface IServiceRequestRepository
{
    Task<List<ServiceRequest>> GetAllAsync();
    Task<ServiceRequest?> GetByIdAsync(int id);
    Task AddAsync(ServiceRequest request);
    Task SaveChangesAsync();
}