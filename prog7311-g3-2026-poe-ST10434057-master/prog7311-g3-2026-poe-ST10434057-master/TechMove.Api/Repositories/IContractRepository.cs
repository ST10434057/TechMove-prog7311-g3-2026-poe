using TechMove.Api.Models;

namespace TechMove.Api.Repositories;

public interface IContractRepository
{
    Task<List<Contract>> GetAllAsync(DateTime? startDateFrom, DateTime? startDateTo, ContractStatus? status);
    Task<Contract?> GetByIdAsync(int id, bool tracked = false);
    Task AddAsync(Contract contract);
    Task SaveChangesAsync();
}