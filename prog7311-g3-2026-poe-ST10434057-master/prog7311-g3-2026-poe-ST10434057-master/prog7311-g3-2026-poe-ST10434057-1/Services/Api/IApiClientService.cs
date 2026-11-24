using prog7311_g3_2026_part2_ST10434057.Models;
using prog7311_g3_2026_part2_ST10434057.Models.ViewModels;

namespace prog7311_g3_2026_part2_ST10434057.Services.Api;

public interface IApiClientService
{
    Task<List<Client>> GetClientsAsync();

    Task<Client?> CreateClientAsync(Client client);

    Task DeleteClientAsync(int id);

    Task<List<Contract>> GetContractsAsync(ContractFilterViewModel? filter = null);

    Task<Contract?> GetContractAsync(int id);

    Task<Contract?> CreateContractAsync(ContractCreateViewModel model);

    Task<Contract?> UpdateContractStatusAsync(int id, ContractStatus status);

    Task<Contract?> SignContractAsync(int id, string signedByName);

    Task<(byte[] content, string contentType, string fileName)?> DownloadAgreementAsync(int id);

    Task<List<ServiceRequest>> GetServiceRequestsAsync();

    Task<ServiceRequest?> CreateServiceRequestAsync(ServiceRequestCreateViewModel model);
}