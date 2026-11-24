using prog7311_g3_2026_part2_ST10434057.Models;

namespace prog7311_g3_2026_part2_ST10434057.Models.ViewModels;

public class ContractFilterViewModel
{
    public DateTime? StartDateFrom { get; set; }

    public DateTime? StartDateTo { get; set; }

    public ContractStatus? Status { get; set; }

    public List<Contract> Results { get; set; } = new();
}