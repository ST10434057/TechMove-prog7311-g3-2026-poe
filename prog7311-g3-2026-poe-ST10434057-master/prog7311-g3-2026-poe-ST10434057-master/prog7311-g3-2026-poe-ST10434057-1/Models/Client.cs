using System.ComponentModel.DataAnnotations;

namespace prog7311_g3_2026_part2_ST10434057.Models;

public class Client
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string ContactDetails { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Region { get; set; } = string.Empty;
}