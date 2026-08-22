using Endpiont.api.Common;
using MatShop.Application.DTO.Payments;
using MatShop.Application.Services.Payments;
using MatShop.Application.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Endpiont.api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : BaseController
{
    private readonly IPaymentService _paymentService;

    public PaymentsController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    [HttpPost("start")]
    [Authorize]
    public async Task<IActionResult> StartPayment([FromBody] StartPaymentDto request)
    {
        if (request.OrderId == Guid.Empty)
            return BadRequest("OrderId is required.");

        var callbackUrl = Url.Action(
            nameof(VerifyPayment),
            "Payments",
            values: null,
            protocol: Request.Scheme ?? "https")!;

        var result = await _paymentService.StartPaymentAsync(
            request.OrderId,
            User.GetUserId(),
            callbackUrl);

        return ToActionResult(result);
    }

    [HttpGet("verify")]
    [AllowAnonymous]
    public async Task<IActionResult> VerifyPayment(
        [FromQuery] string authority,
        [FromQuery] string status)
    {
        var result = await _paymentService.VerifyPaymentAsync(
            authority,
            status);

        return ToActionResult(result);
    }
}

