using System.ComponentModel.DataAnnotations;

namespace TechMove.Api.Models;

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

    [Required]
    public int ClientId { get; set; }

    public Client? Client { get; set; }

    [Required]
    public DateTime StartDate { get; set; }

    [Required]
    public DateTime EndDate { get; set; }

    [Required]
    public ContractStatus Status { get; set; } = ContractStatus.Draft;

    [Required, StringLength(100)]
    public string ServiceLevel { get; set; } = string.Empty;

    [StringLength(255)]
    public string? SignedAgreementStoredName { get; set; }

    [StringLength(255)]
    public string? SignedAgreementOriginalName { get; set; }

    public bool IsSignedByClient { get; set; }

    [StringLength(150)]
    public string? SignedByName { get; set; }

    public DateTime? SignedAt { get; set; }

    public ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();
}