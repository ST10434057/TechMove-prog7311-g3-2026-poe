using System.ComponentModel.DataAnnotations;

namespace TechMove.Api.DTOs;

public class CreateContractRequest
{
    [Required]
    public int ClientId { get; set; }

    [Required]
    public DateTime StartDate { get; set; }

    [Required]
    public DateTime EndDate { get; set; }

    [Required, StringLength(100)]
    public string ServiceLevel { get; set; } = string.Empty;

    [Required]
    public IFormFile SignedAgreement { get; set; } = default!;
}