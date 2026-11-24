using TechMove.Api.DTOs;
using TechMove.Api.Models;
using TechMove.Api.Repositories;
using TechMove.Api.Services.Contracts;
using TechMove.Api.Services.Currency;

namespace TechMove.Api.Services.ServiceRequests;

public class ServiceRequestService : IServiceRequestService
{
    private readonly IServiceRequestRepository _requestRepository;
    private readonly IContractRepository _contractRepository;
    private readonly IContractWorkflowService _workflowService;
    private readonly ICurrencyService _currencyService;

    public ServiceRequestService(
        IServiceRequestRepository requestRepository,
        IContractRepository contractRepository,
        IContractWorkflowService workflowService,
        ICurrencyService currencyService)
    {
        _requestRepository = requestRepository;
        _contractRepository = contractRepository;
        _workflowService = workflowService;
        _currencyService = currencyService;
    }

    public async Task<List<ServiceRequestDto>> GetAllAsync()
    {
        var requests = await _requestRepository.GetAllAsync();
        return requests.Select(Map).ToList();
    }

    public async Task<ServiceRequestDto?> GetByIdAsync(int id)
    {
        var request = await _requestRepository.GetByIdAsync(id);
        return request == null ? null : Map(request);
    }

    public async Task<ServiceRequestDto> CreateAsync(CreateServiceRequestRequest request)
    {
        var contract = await _contractRepository.GetByIdAsync(request.ContractId);

        if (contract == null)
            throw new KeyNotFoundException("The selected contract does not exist.");

        if (!_workflowService.CanCreateServiceRequest(contract))
            throw new InvalidOperationException(
                _workflowService.GetBlockedReason(contract) ?? "The service request cannot be created.");

        var rate = await _currencyService.GetUsdToZarRateAsync();

        var entity = new ServiceRequest
        {
            ContractId = request.ContractId,
            Description = request.Description.Trim(),
            CostUsd = request.CostUsd,
            ExchangeRate = rate,
            CostZar = _currencyService.ConvertUsdToZar(request.CostUsd, rate),
            Status = ServiceRequestStatus.Pending
        };

        await _requestRepository.AddAsync(entity);
        await _requestRepository.SaveChangesAsync();

        entity.Contract = contract;
        return Map(entity);
    }

    private static ServiceRequestDto Map(ServiceRequest request) => new()
    {
        Id = request.Id,
        ContractId = request.ContractId,
        ClientName = request.Contract?.Client?.Name ?? string.Empty,
        Description = request.Description,
        CostUsd = request.CostUsd,
        ExchangeRate = request.ExchangeRate,
        CostZar = request.CostZar,
        Status = request.Status
    };
}