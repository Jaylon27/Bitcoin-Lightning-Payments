using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

[ApiController]

[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly PaymentService _paymentService;
    private readonly SettlementService _settlementService;
    private readonly ILogger<PaymentsController> _logger;

    public PaymentsController(
        PaymentService paymentService,
        SettlementService settlementService,
        ILogger<PaymentsController> logger)
    {

        _paymentService = paymentService;
        _settlementService = settlementService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> CreatePayment([FromBody] CreatePaymentRequest request)
    {
        try
        {
            var idempotencyKey = Request.Headers["Idempotency-Key"].FirstOrDefault();
            if (string.IsNullOrEmpty(idempotencyKey))
                return BadRequest("Missing Idempotency-Key header");

            var payment = await _paymentService.CreatePaymentAsync(request.FromUserId, request.ToUserId, request.AmountBtc);
            return Created($"/api/payments/{payment.Id}", payment);
        }

        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Validation failed while creating payment");
            return BadRequest(new { error = ex.Message });
        }
        // catch (ConflictException ex)
        // {
        //     _logger.LogWarning(ex, "Duplicate payment detected");
        //     return Conflict(new { error = ex.Message });
        // }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error creating payment");
            return StatusCode(500, new { error = "Internal Server Error" });
        }
    }

    [HttpPost("{id}/settle")]
    public async Task<IActionResult> SettlePayment(Guid id)
    {
        try
        {
            var result = await _settlementService.SettlePaymentAsync(id);
            return Ok(result);
        }
        // catch (NotFoundException)
        // {
        //     return NotFound(new { error = "Payment not found" });
        // }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during settlement");
            return StatusCode(500, new { error = "Internal Server Error" });
        }
    }
    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetPaymentById(Guid id)
    {
        var payment = await _paymentService.GetPaymentByIdAsync(id);
        if (payment == null)
            return NotFound();

        return Ok(payment);
    }
}