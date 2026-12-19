
using CounterQuote.Api.DTOs;
using CounterQuote.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CounterQuote.Api.Controllers;

[ApiController]
[Route("api/quotes")]
public class QuotesController(
    QuoteCalculator quoteCalculator) : ControllerBase
{
    [HttpPost("calculate")]
    public ActionResult<QuoteBreakdown> Calculate(
        CalculateQuoteRequest request)
    {
        try
        {
            var quote = quoteCalculator.CalculateQuote(
            request.Material,
            request.AreaSquareFeet,
            request.EdgeType,
            request.ChargeableEdgeLength,
            request.NumberOfSinkCutouts,
            request.IncludeInstallation,
            request.CornerType,
            request.NumberOfCorners
            );

            return Ok(quote);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
