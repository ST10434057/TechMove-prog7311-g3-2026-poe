using System.ComponentModel.DataAnnotations;

namespace TechMove.Api.DTOs;

public class SignContractRequest
{
    [Required, StringLength(150)]
    public string SignedByName { get; set; } = string.Empty;
}