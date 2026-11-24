using TechMove.Api.Models;

namespace TechMove.Api.Services.Contracts;

public interface IContractWorkflowService
{
    bool CanCreateServiceRequest(Contract contract);
    string? GetBlockedReason(Contract contract);
    bool CanBeActivated(Contract contract);
    string? GetActivationBlockedReason(Contract contract);
}
