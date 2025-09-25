using Microsoft.AspNetCore.Mvc;
using Void.Application.Brains.Arbitrage.Abstractions;
using Void.Application.Brains.Enumerations;

namespace Void.Api.Controllers;

[ApiController]
[Route("api/arbitrage")]
public class ArbitrageController : ControllerBase
{
    private readonly IArbitrageBookRegistry arbitrageBookRegistry;

    public ArbitrageController(IArbitrageBookRegistry arbitrageBookRegistry)
    {
        this.arbitrageBookRegistry = arbitrageBookRegistry;
    }

    [HttpGet("expected-total")]
    [ProducesResponseType(typeof(decimal), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<decimal>> GetExpectedTotal(
        string symbol, decimal amount, Exchange exchange, CancellationToken cancellationToken)
    {
        var arbitrageBook = await arbitrageBookRegistry.Find(symbol, exchange, cancellationToken);

        if (arbitrageBook is null)
            return NotFound(symbol);

        return Ok(arbitrageBook.CalculateExpectedTotal(amount));
    }

    [HttpGet("affordable-amount")]
    [ProducesResponseType(typeof(decimal), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<decimal>> GetAffordableAmount(
        string symbol, decimal budget, Exchange exchange, CancellationToken cancellationToken)
    {
        var arbitrageBook = await arbitrageBookRegistry.Find(symbol, exchange, cancellationToken);

        if (arbitrageBook is null)
            return NotFound(symbol);

        return Ok(arbitrageBook.CalculateAffordableAmount(budget));
    }
}
