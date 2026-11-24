using TechMove.Api.Models;

namespace TechMove.Api.DTOs;

public class ContractDto
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public ClientDto? Client { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public ContractStatus Status { get; set; }
    public string ServiceLevel { get; set; } = string.Empty;
    public bool HasAgreement { get; set; }
    public string? SignedAgreementOriginalName { get; set; }
    public bool IsSignedByClient { get; set; }
    public string? SignedByName { get; set; }
    public DateTime? SignedAt { get; set; }
    public List<ServiceRequestDto> ServiceRequests { get; set; } = new();
}