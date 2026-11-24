using TechMove.Api.DTOs;
using TechMove.Api.Models;
using TechMove.Api.Repositories;
using TechMove.Api.Services.Files;

namespace TechMove.Api.Services.Contracts;

public class ContractService : IContractService
{
    private readonly IContractRepository _contractRepository;
    private readonly IClientRepository _clientRepository;
    private readonly IContractWorkflowService _workflowService;
    private readonly IFileStorageService _fileStorageService;

    public ContractService(
        IContractRepository contractRepository,
        IClientRepository clientRepository,
        IContractWorkflowService workflowService,
        IFileStorageService fileStorageService)
    {
        _contractRepository = contractRepository;
        _clientRepository = clientRepository;
        _workflowService = workflowService;
        _fileStorageService = fileStorageService;
    }

    public async Task<List<ContractDto>> GetAllAsync(
        DateTime? startDateFrom,
        DateTime? startDateTo,
        ContractStatus? status)
    {
        var contracts = await _contractRepository.GetAllAsync(startDateFrom, startDateTo, status);
        return contracts.Select(Map).ToList();
    }

    public async Task<ContractDto?> GetByIdAsync(int id)
    {
        var contract = await _contractRepository.GetByIdAsync(id);
        return contract == null ? null : Map(contract);
    }

    public async Task<ContractDto> CreateAsync(CreateContractRequest request)
    {
        if (request.EndDate.Date < request.StartDate.Date)
            throw new InvalidOperationException("End date cannot be earlier than start date.");

        if (await _clientRepository.GetByIdAsync(request.ClientId) == null)
            throw new KeyNotFoundException("The selected client does not exist.");

        var savedFile = await _fileStorageService.SaveAgreementAsync(request.SignedAgreement);

        var contract = new Contract
        {
            ClientId = request.ClientId,
            StartDate = request.StartDate.Date,
            EndDate = request.EndDate.Date,
            Status = ContractStatus.Draft,
            ServiceLevel = request.ServiceLevel.Trim(),
            SignedAgreementStoredName = savedFile.storedName,
            SignedAgreementOriginalName = savedFile.originalName,
            IsSignedByClient = false
        };

        await _contractRepository.AddAsync(contract);
        await _contractRepository.SaveChangesAsync();

        var created = await _contractRepository.GetByIdAsync(contract.Id);
        return Map(created!);
    }

    public async Task<ContractDto?> UpdateStatusAsync(int id, ContractStatus status)
    {
        var contract = await _contractRepository.GetByIdAsync(id, tracked: true);
        if (contract == null)
            return null;

        if (status == ContractStatus.Active && !_workflowService.CanBeActivated(contract))
            throw new InvalidOperationException(
                _workflowService.GetActivationBlockedReason(contract) ?? "The contract cannot be activated.");

        contract.Status = status;
        await _contractRepository.SaveChangesAsync();

        return Map(contract);
    }

    public async Task<ContractDto?> SignAsync(int id, string signedByName)
    {
        var contract = await _contractRepository.GetByIdAsync(id, tracked: true);
        if (contract == null)
            return null;

        if (contract.IsSignedByClient)
            throw new InvalidOperationException("This contract has already been signed.");

        contract.IsSignedByClient = true;
        contract.SignedByName = signedByName.Trim();
        contract.SignedAt = DateTime.UtcNow;

        await _contractRepository.SaveChangesAsync();

        return Map(contract);
    }

    public async Task<(byte[] content, string contentType, string fileName)?> DownloadAgreementAsync(int id)
    {
        var contract = await _contractRepository.GetByIdAsync(id);

        if (contract == null
            || string.IsNullOrWhiteSpace(contract.SignedAgreementStoredName)
            || string.IsNullOrWhiteSpace(contract.SignedAgreementOriginalName))
        {
            return null;
        }

        return await _fileStorageService.GetAgreementAsync(
            contract.SignedAgreementStoredName,
            contract.SignedAgreementOriginalName);
    }

    private static ContractDto Map(Contract contract) => new()
    {
        Id = contract.Id,
        ClientId = contract.ClientId,
        Client = contract.Client == null
            ? null
            : new ClientDto
            {
                Id = contract.Client.Id,
                Name = contract.Client.Name,
                ContactDetails = contract.Client.ContactDetails,
                Region = contract.Client.Region
            },
        StartDate = contract.StartDate,
        EndDate = contract.EndDate,
        Status = contract.Status,
        ServiceLevel = contract.ServiceLevel,
        HasAgreement = !string.IsNullOrWhiteSpace(contract.SignedAgreementStoredName),
        SignedAgreementOriginalName = contract.SignedAgreementOriginalName,
        IsSignedByClient = contract.IsSignedByClient,
        SignedByName = contract.SignedByName,
        SignedAt = contract.SignedAt,
        ServiceRequests = contract.ServiceRequests.Select(request => new ServiceRequestDto
        {
            Id = request.Id,
            ContractId = request.ContractId,
            ClientName = contract.Client?.Name ?? string.Empty,
            Description = request.Description,
            CostUsd = request.CostUsd,
            ExchangeRate = request.ExchangeRate,
            CostZar = request.CostZar,
            Status = request.Status
        }).ToList()
    };
}