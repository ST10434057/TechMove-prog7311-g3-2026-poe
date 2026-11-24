using System.ComponentModel.DataAnnotations;

namespace prog7311_g3_2026_part2_ST10434057.Models.ViewModels;

public class ClientSignContractViewModel
{
    public int ContractId { get; set; }

    [Required]
    [StringLength(150)]
    public string SignedByName { get; set; } = string.Empty;
}