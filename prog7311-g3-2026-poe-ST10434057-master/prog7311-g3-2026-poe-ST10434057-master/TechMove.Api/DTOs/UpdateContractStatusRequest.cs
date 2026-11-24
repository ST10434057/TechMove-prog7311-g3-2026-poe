using System.ComponentModel.DataAnnotations;
using TechMove.Api.Models;

namespace TechMove.Api.DTOs;

public class UpdateContractStatusRequest
{
    [Required]
    public ContractStatus Status { get; set; }
}
