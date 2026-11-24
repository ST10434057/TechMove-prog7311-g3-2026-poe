using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using prog7311_g3_2026_part2_ST10434057.Models;
using prog7311_g3_2026_part2_ST10434057.Models.ViewModels;
using prog7311_g3_2026_part2_ST10434057.Services.Api;

namespace prog7311_g3_2026_part2_ST10434057.Controllers;

public class ContractsController : Controller
{
    private readonly IApiClientService _apiClient;

    public ContractsController(IApiClientService apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IActionResult> Index(ContractFilterViewModel filter)
    {
        try
        {
            filter.Results = await _apiClient.GetContractsAsync(filter);
        }
        catch (HttpRequestException exception)
        {
            TempData["ErrorMessage"] = exception.Message;
            filter.Results = new List<Contract>();
        }

        return View(filter);
    }

    public async Task<IActionResult> Create()
    {
        await LoadClientsAsync();

        return View(new ContractCreateViewModel
        {
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddMonths(1)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ContractCreateViewModel model)
    {
        await LoadClientsAsync();

        if (model.EndDate < model.StartDate)
            ModelState.AddModelError(nameof(model.EndDate), "End date cannot be earlier than start date.");

        if (!ModelState.IsValid)
            return View(model);

        try
        {
            await _apiClient.CreateContractAsync(model);
            TempData["SuccessMessage"] = "Contract created through the Web API.";
            return RedirectToAction(nameof(Index));
        }
        catch (HttpRequestException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View(model);
        }
    }

    public async Task<IActionResult> Details(int id)
    {
        try
        {
            var contract = await _apiClient.GetContractAsync(id);
            return contract == null ? NotFound() : View(contract);
        }
        catch (HttpRequestException exception)
        {
            TempData["ErrorMessage"] = exception.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpGet]
    public async Task<IActionResult> Sign(int id)
    {
        var contract = await _apiClient.GetContractAsync(id);

        if (contract == null)
            return NotFound();

        if (contract.IsSignedByClient)
        {
            TempData["ErrorMessage"] = "This contract has already been signed.";
            return RedirectToAction(nameof(Details), new { id });
        }

        ViewBag.Contract = contract;

        return View(new ClientSignContractViewModel
        {
            ContractId = id
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sign(ClientSignContractViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Contract = await _apiClient.GetContractAsync(model.ContractId);
            return View(model);
        }

        try
        {
            await _apiClient.SignContractAsync(model.ContractId, model.SignedByName);
            TempData["SuccessMessage"] = "Contract signed through the Web API.";
            return RedirectToAction(nameof(Details), new { id = model.ContractId });
        }
        catch (HttpRequestException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            ViewBag.Contract = await _apiClient.GetContractAsync(model.ContractId);
            return View(model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Activate(int id)
    {
        return await ChangeStatus(id, ContractStatus.Active);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(int id, ContractStatus status)
    {
        try
        {
            await _apiClient.UpdateContractStatusAsync(id, status);
            TempData["SuccessMessage"] = $"Contract status updated to {status} through the Web API.";
        }
        catch (HttpRequestException exception)
        {
            TempData["ErrorMessage"] = exception.Message;
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    public async Task<IActionResult> DownloadAgreement(int id)
    {
        var agreement = await _apiClient.DownloadAgreementAsync(id);

        return agreement == null
            ? NotFound()
            : File(agreement.Value.content, agreement.Value.contentType, agreement.Value.fileName);
    }

    private async Task LoadClientsAsync()
    {
        var clients = await _apiClient.GetClientsAsync();
        ViewBag.ClientId = new SelectList(clients, "Id", "Name");
    }
}