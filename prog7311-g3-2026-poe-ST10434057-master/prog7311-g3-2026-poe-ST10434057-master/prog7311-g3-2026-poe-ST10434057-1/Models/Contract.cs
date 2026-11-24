namespace prog7311_g3_2026_part2_ST10434057.Models;

public enum ContractStatus
{
    Draft = 0,
    Active = 1,
    Expired = 2,
    OnHold = 3
}

public class Contract
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public Client? Client { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public ContractStatus Status { get; set; }
    public string ServiceLevel { get; set; } = string.Empty;
    public bool HasAgreement { get; set; }
    public string? SignedAgreementOriginalName { get; set; }
    public bool IsSignedByClient { get; set; }
    public string? SignedByName { get; set; }
    public DateTime? SignedAt { get; set; }
    public List<ServiceRequest> ServiceRequests { get; set; } = new();
}
