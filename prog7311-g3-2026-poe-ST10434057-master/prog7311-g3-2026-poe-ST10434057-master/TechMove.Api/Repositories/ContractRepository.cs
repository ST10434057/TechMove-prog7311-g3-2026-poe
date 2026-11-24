using Microsoft.EntityFrameworkCore;
using TechMove.Api.Data;
using TechMove.Api.Models;

namespace TechMove.Api.Repositories;

public class ContractRepository : IContractRepository
{
    private readonly AppDbContext _context;

    public ContractRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<Contract>> GetAllAsync(DateTime? startDateFrom, DateTime? startDateTo, ContractStatus? status)
    {
        var query = _context.Contracts
            .Include(contract => contract.Client)
            .AsNoTracking()
            .AsQueryable();

        if (startDateFrom.HasValue)
            query = query.Where(contract => contract.StartDate >= startDateFrom.Value);

        if (startDateTo.HasValue)
            query = query.Where(contract => contract.StartDate <= startDateTo.Value);

        if (status.HasValue)
            query = query.Where(contract => contract.Status == status.Value);

        return query.OrderByDescending(contract => contract.Id).ToListAsync();
    }

    public Task<Contract?> GetByIdAsync(int id, bool tracked = false)
    {
        var query = _context.Contracts
            .Include(contract => contract.Client)
            .Include(contract => contract.ServiceRequests)
            .AsQueryable();

        if (!tracked)
            query = query.AsNoTracking();

        return query.FirstOrDefaultAsync(contract => contract.Id == id);
    }

    public Task AddAsync(Contract contract)
    {
        return _context.Contracts.AddAsync(contract).AsTask();
    }

    public Task SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }
}