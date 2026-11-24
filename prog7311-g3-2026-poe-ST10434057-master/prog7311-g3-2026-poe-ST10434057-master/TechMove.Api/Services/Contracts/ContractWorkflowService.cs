using TechMove.Api.Models;

namespace TechMove.Api.Services.Contracts;

public class ContractWorkflowService : IContractWorkflowService
{
    public bool CanCreateServiceRequest(Contract contract)
    {
        var today = DateTime.UtcNow.Date;

        return contract.Status == ContractStatus.Active
               && contract.IsSignedByClient
               && contract.StartDate.Date <= today
               && contract.EndDate.Date >= today;
    }

    public string? GetBlockedReason(Contract contract)
    {
        if (!contract.IsSignedByClient)
            return "The client must sign the contract before a service request can be created.";

        if (contract.Status == ContractStatus.Draft)
            return "The contract must be activated before a service request can be created.";

        if (contract.Status == ContractStatus.Expired || contract.EndDate.Date < DateTime.UtcNow.Date)
            return "A service request cannot be created because the contract is expired.";

        if (contract.Status == ContractStatus.OnHold)
            return "A service request cannot be created because the contract is on hold.";

        if (contract.StartDate.Date > DateTime.UtcNow.Date)
            return "A service request cannot be created before the contract start date.";

        return null;
    }

    public bool CanBeActivated(Contract contract)
    {
        return contract.IsSignedByClient
               && contract.Status == ContractStatus.Draft
               && contract.EndDate.Date >= DateTime.UtcNow.Date;
    }

    public string? GetActivationBlockedReason(Contract contract)
    {
        if (!contract.IsSignedByClient)
            return "The contract cannot be activated until the client signs it.";

        if (contract.Status != ContractStatus.Draft)
            return "Only draft contracts can be activated.";

        if (contract.EndDate.Date < DateTime.UtcNow.Date)
            return "An expired contract cannot be activated.";

        return null;
    }
}