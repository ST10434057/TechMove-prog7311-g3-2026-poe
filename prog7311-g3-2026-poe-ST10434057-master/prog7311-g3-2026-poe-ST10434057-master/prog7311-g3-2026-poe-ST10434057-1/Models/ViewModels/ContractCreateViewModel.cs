using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace prog7311_g3_2026_part2_ST10434057.Models.ViewModels;

public class ContractCreateViewModel
{
    [Required]
    public int ClientId { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateTime StartDate { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateTime EndDate { get; set; }

    [Required(ErrorMessage = "Please select a service level agreement.")]
    [StringLength(100)]
    public string ServiceLevel { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please upload the signed agreement PDF.")]
    public IFormFile SignedAgreement { get; set; } = default!;
}