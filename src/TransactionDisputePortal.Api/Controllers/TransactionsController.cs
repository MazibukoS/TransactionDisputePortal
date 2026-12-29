using Microsoft.AspNetCore.Mvc;
using TransactionDisputePortal.Application.Interfaces;

namespace TransactionDisputePortal.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly ITransactionRepository _transactionRepository;

    public TransactionsController(ITransactionRepository transactionRepository)
    {
        _transactionRepository = transactionRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetTransactions()
    {
        // Temporary hardcoded customer ID (same as seeder)
        var customerId = Guid.Parse("11111111-1111-1111-1111-111111111111");

        var transactions = await _transactionRepository.GetByCustomerIdAsync(customerId);

        var result = transactions.Select(t => new
        {
            t.Id,
            t.Amount,
            t.Merchant,
            t.Reference,
            t.TransactionDate,
            t.Status
        });

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetTransaction(Guid id)
    {
        var transaction = await _transactionRepository.GetByIdAsync(id);

        if (transaction == null)
            return NotFound();

        return Ok(new
        {
            transaction.Id,
            transaction.Amount,
            transaction.Merchant,
            transaction.Reference,
            transaction.TransactionDate,
            transaction.Status
        });
    }
}