using Microsoft.AspNetCore.Mvc;
using InsurancePremium.API.Models;
using InsurancePremium.API.Services;

namespace InsurancePremium.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PremiumController : ControllerBase
    {
        private readonly IPremiumCalculator _calculator;
        private readonly ILogger<PremiumController> _logger;

        public PremiumController(IPremiumCalculator calculator, ILogger<PremiumController> logger)
        {
            _calculator = calculator;
            _logger = logger;
        }

        [HttpPost("calculate")]
        public IActionResult Calculate([FromBody] PremiumRequest request)
        {
            if (request == null)
                return BadRequest("Request body is required.");

            // Basic model-level validation
            var validation = request.Validate();
            if (!validation.IsValid)
                return BadRequest(new { errors = validation.Errors });

            try
            {
                var result = _calculator.CalculateMonthlyPremium(request);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Validation error in premium calculation");
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error");
                return StatusCode(500, new { error = "Unexpected server error" });
            }
        }
    }
}
