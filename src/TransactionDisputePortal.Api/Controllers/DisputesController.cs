using Microsoft.AspNetCore.Mvc;
using TransactionDisputePortal.Application.DTOs;
using TransactionDisputePortal.Application.Interfaces;

namespace TransactionDisputePortal.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DisputesController : ControllerBase
{
    private readonly IDisputeService _disputeService;

    public DisputesController(IDisputeService disputeService)
    {
        _disputeService = disputeService;
    }

    [HttpGet]
    public async Task<IActionResult> GetDisputes()
    {
        // Temporary hardcoded customer ID for now
        var customerId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var disputes = await _disputeService.GetCustomerDisputesAsync(customerId);
        return Ok(disputes);
    }

    [HttpPost]
    public async Task<IActionResult> CreateDispute([FromBody] CreateDisputeRequest request)
    {
        var customerId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var dispute = await _disputeService.CreateDisputeAsync(customerId, request);
        return CreatedAtAction(nameof(GetDisputes), new { id = dispute.Id }, dispute);
    }
}