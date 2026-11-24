using FluentAssertions;
using TechMove.Api.Models;
using TechMove.Api.Services.Contracts;
using Xunit;

namespace TechMove.Tests;

public class ContractWorkflowServiceTests
{
    private readonly ContractWorkflowService _service = new();

    [Fact]
    public void SignedActiveCurrentContract_ShouldAllowServiceRequest()
    {
        var contract = new Contract
        {
            Status = ContractStatus.Active,
            IsSignedByClient = true,
            StartDate = DateTime.UtcNow.AddDays(-1),
            EndDate = DateTime.UtcNow.AddDays(30)
        };

        _service.CanCreateServiceRequest(contract).Should().BeTrue();
    }

    [Fact]
    public void UnsignedDraftContract_ShouldNotActivate()
    {
        var contract = new Contract
        {
            Status = ContractStatus.Draft,
            IsSignedByClient = false,
            EndDate = DateTime.UtcNow.AddDays(30)
        };

        _service.CanBeActivated(contract).Should().BeFalse();
    }
}
