using Microsoft.AspNetCore.Mvc;
using prog7311_g3_2026_part2_ST10434057.Models;
using prog7311_g3_2026_part2_ST10434057.Services.Api;

namespace prog7311_g3_2026_part2_ST10434057.Controllers;

public class ClientsController : Controller
{
    private readonly IApiClientService _apiClient;

    public ClientsController(IApiClientService apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            return View(await _apiClient.GetClientsAsync());
        }
        catch (HttpRequestException exception)
        {
            TempData["ErrorMessage"] = exception.Message;
            return View(new List<Client>());
        }
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Client client)
    {
        if (!ModelState.IsValid)
        {
            return View(client);
        }

        try
        {
            await _apiClient.CreateClientAsync(client);

            TempData["SuccessMessage"] =
                "Client created successfully through the Web API.";

            return RedirectToAction(nameof(Index));
        }
        catch (HttpRequestException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View(client);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _apiClient.DeleteClientAsync(id);

            TempData["SuccessMessage"] =
                "Client deleted successfully.";
        }
        catch (HttpRequestException exception)
        {
            TempData["ErrorMessage"] =
                $"Client could not be deleted. {exception.Message}";
        }

        return RedirectToAction(nameof(Index));
    }
}