using TechMove.Api.DTOs;
using TechMove.Api.Models;

namespace TechMove.Api.Services.Contracts;

public interface IContractService
{
    Task<List<ContractDto>> GetAllAsync(DateTime? startDateFrom, DateTime? startDateTo, ContractStatus? status);
    Task<ContractDto?> GetByIdAsync(int id);
    Task<ContractDto> CreateAsync(CreateContractRequest request);
    Task<ContractDto?> UpdateStatusAsync(int id, ContractStatus status);
    Task<ContractDto?> SignAsync(int id, string signedByName);
    Task<(byte[] content, string contentType, string fileName)?> DownloadAgreementAsync(int id);
}