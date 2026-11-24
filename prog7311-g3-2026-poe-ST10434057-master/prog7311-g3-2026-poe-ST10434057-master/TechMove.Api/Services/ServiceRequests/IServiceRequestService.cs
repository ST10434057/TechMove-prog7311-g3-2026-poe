using TechMove.Api.DTOs;

namespace TechMove.Api.Services.ServiceRequests;

public interface IServiceRequestService
{
    Task<List<ServiceRequestDto>> GetAllAsync();
    Task<ServiceRequestDto?> GetByIdAsync(int id);
    Task<ServiceRequestDto> CreateAsync(CreateServiceRequestRequest request);
}