using System.Net.Http.Json;

namespace TechMove.Api.Services.Currency;

public class CurrencyService : ICurrencyService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<CurrencyService> _logger;

    public CurrencyService(HttpClient httpClient, ILogger<CurrencyService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<decimal> GetUsdToZarRateAsync()
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<CurrencyResponseDto>("latest?from=USD&to=ZAR");

            if (response == null || !response.Rates.TryGetValue("ZAR", out var rate))
                throw new InvalidOperationException("Could not retrieve the USD to ZAR exchange rate.");

            return rate;
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "The currency API request failed.");
            throw new InvalidOperationException("The currency service is temporarily unavailable.", exception);
        }
    }

    public decimal ConvertUsdToZar(decimal usdAmount, decimal exchangeRate)
    {
        if (usdAmount < 0)
            throw new ArgumentOutOfRangeException(nameof(usdAmount), "USD amount cannot be negative.");

        if (exchangeRate <= 0)
            throw new ArgumentOutOfRangeException(nameof(exchangeRate), "Exchange rate must be greater than zero.");

        return Math.Round(usdAmount * exchangeRate, 2, MidpointRounding.AwayFromZero);
    }
}