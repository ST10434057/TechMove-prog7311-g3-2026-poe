using Microsoft.AspNetCore.Mvc;
using prog7311_g3_2026_part2_ST10434057.Models;
using prog7311_g3_2026_part2_ST10434057.Models.ViewModels;
using prog7311_g3_2026_part2_ST10434057.Services.Api;

namespace prog7311_g3_2026_part2_ST10434057.Controllers;

public class HomeController : Controller
{
    private readonly IApiClientService _apiClient;

    public HomeController(IApiClientService apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            var clients = await _apiClient.GetClientsAsync();
            var contracts = await _apiClient.GetContractsAsync();
            var serviceRequests = await _apiClient.GetServiceRequestsAsync();

            var model = new HomeDashboardViewModel
            {
                TotalClients = clients.Count,
                TotalContracts = contracts.Count,
                ActiveContracts = contracts.Count(contract => contract.Status == ContractStatus.Active),
                DraftContracts = contracts.Count(contract => contract.Status == ContractStatus.Draft),
                ServiceRequests = serviceRequests.Count,
                TotalZarValue = serviceRequests.Sum(request => request.CostZar)
            };

            return View(model);
        }
        catch (HttpRequestException exception)
        {
            TempData["ErrorMessage"] =
                $"Dashboard could not load because the API could not be reached. {exception.Message}";

            return View(new HomeDashboardViewModel());
        }
    }
}