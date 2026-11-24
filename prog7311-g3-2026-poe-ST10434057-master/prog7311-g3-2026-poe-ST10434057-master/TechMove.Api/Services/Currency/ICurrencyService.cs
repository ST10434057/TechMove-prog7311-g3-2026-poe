namespace TechMove.Api.Services.Currency;

public interface ICurrencyService
{
    Task<decimal> GetUsdToZarRateAsync();
    decimal ConvertUsdToZar(decimal usdAmount, decimal exchangeRate);
}