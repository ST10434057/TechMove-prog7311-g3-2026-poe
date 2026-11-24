namespace prog7311_g3_2026_part2_ST10434057.Models;

public enum ServiceRequestStatus
{
    Pending = 0,
    InProgress = 1,
    Completed = 2,
    Cancelled = 3
}

public class ServiceRequest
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