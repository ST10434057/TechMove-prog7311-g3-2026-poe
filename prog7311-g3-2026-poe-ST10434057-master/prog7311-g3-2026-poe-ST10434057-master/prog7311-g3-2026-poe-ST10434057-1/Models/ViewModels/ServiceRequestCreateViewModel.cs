using System.ComponentModel.DataAnnotations;

namespace prog7311_g3_2026_part2_ST10434057.Models.ViewModels;

public class ServiceRequestCreateViewModel
{
    [Required]
    public int ContractId { get; set; }

    [Required]
    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, 1000000000)]
    public decimal CostUsd { get; set; }
}