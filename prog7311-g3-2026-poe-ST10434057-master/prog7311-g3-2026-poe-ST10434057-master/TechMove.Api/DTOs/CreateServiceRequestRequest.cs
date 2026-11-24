using System.ComponentModel.DataAnnotations;

namespace TechMove.Api.DTOs;

public class CreateServiceRequestRequest
{
    [Required]
    public int ContractId { get; set; }

    [Required]
    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, 1000000000)]
    public decimal CostUsd { get; set; }
}