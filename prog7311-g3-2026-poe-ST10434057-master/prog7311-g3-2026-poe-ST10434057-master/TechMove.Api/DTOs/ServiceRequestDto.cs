using TechMove.Api.Models;

namespace TechMove.Api.DTOs;

public class ServiceRequestDto
{
    public int Id { get; set; }
    public int ContractId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal CostUsd { get; set; }
    public decimal ExchangeRate { get; set; }
    public decimal CostZar { get; set; }
    public ServiceRequestStatus Status { get; set; }
}