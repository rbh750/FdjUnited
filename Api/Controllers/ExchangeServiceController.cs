using Microsoft.AspNetCore.Mvc;
using Common.Entities;
using Common.Enums;
using Services;

namespace Api.Controllers;

[ApiController]
[Route("[controller]")]
public class ExchangeServiceController(ICurrencyConverterService currencyConverterService, ILogger<ExchangeServiceController> logger) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<CurrencyConverterResponse>> Convert([FromBody] CurrencyConverterRequest request)
    {
        try
        {
            // Parse currency codes to enum values
            if (!Enum.TryParse<Currencies>(request.InputCurrency, true, out var inputCurrency))
            {
                return BadRequest($"Invalid input currency: {request.InputCurrency}");
            }

            if (!Enum.TryParse<Currencies>(request.OutputCurrency, true, out var outputCurrency))
            {
                return BadRequest($"Invalid output currency: {request.OutputCurrency}");
            }

            // Call the currency converter service
            var result = await currencyConverterService.Convert((int)request.Amount, inputCurrency, outputCurrency);

            if (result == null)
            {
                logger.LogWarning("Currency conversion failed for {Amount} {InputCurrency} to {OutputCurrency}",
                    request.Amount, request.InputCurrency, request.OutputCurrency);
                return StatusCode(500, "Currency conversion failed. Please try again later.");
            }

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning("Invalid request: {Message}", ex.Message);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error during currency conversion");
            return StatusCode(500, "An unexpected error occurred.");
        }
    }
}