using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using prog7311_g3_2026_part2_ST10434057.Models;
using prog7311_g3_2026_part2_ST10434057.Models.ViewModels;
using prog7311_g3_2026_part2_ST10434057.Services.Api;

namespace prog7311_g3_2026_part2_ST10434057.Controllers;

public class ServiceRequestsController : Controller
{
    private readonly IApiClientService _apiClient;

    public ServiceRequestsController(IApiClientService apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            return View(await _apiClient.GetServiceRequestsAsync());
        }
        catch (HttpRequestException exception)
        {
            TempData["ErrorMessage"] = exception.Message;
            return View(new List<ServiceRequest>());
        }
    }

    public async Task<IActionResult> Create()
    {
        await LoadContractsAsync();
        return View(new ServiceRequestCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ServiceRequestCreateViewModel model)
    {
        await LoadContractsAsync();

        if (!ModelState.IsValid)
            return View(model);

        try
        {
            var request = await _apiClient.CreateServiceRequestAsync(model);
            TempData["SuccessMessage"] = $"Service request created. Cost in ZAR: R {request?.CostZar:F2}";
            return RedirectToAction(nameof(Index));
        }
        catch (HttpRequestException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View(model);
        }
    }

    private async Task LoadContractsAsync()
    {
        var contracts = await _apiClient.GetContractsAsync();

        var options = contracts
            .OrderByDescending(contract => contract.Id)
            .Select(contract => new
            {
                contract.Id,
                Display = $"Contract #{contract.Id} - {contract.Client?.Name} | {contract.Status} | Signed: {(contract.IsSignedByClient ? "Yes" : "No")}"
            });

        ViewBag.ContractId = new SelectList(options, "Id", "Display");
    }
}