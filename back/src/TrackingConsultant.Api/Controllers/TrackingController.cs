using Microsoft.AspNetCore.Mvc;
using TrackingConsultant.Application.Interfaces;

namespace TrackingConsultant.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class TrackingController : ControllerBase
{
    private readonly ITrackingConsultationService _trackingConsultationService;

    public TrackingController(ITrackingConsultationService trackingConsultationService)
    {
        _trackingConsultationService = trackingConsultationService;
    }

    [HttpGet("{orderCode}")]
    public async Task<IActionResult> GetByOrderCode(string orderCode, CancellationToken cancellationToken)
    {
        var result = await _trackingConsultationService.ConsultAsync(orderCode, cancellationToken);
        if (result is null)
        {
            return NotFound(new { message = "Codigo do pedido nao encontrado." });
        }

        return Ok(result);
    }
}
