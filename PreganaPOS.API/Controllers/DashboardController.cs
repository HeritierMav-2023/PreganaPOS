using Microsoft.AspNetCore.Mvc;
using PreganaPOS.Application.Features.Dashboard;

namespace PreganaPOS.API.Controllers;

[ApiController]
[Route("api/dashboard")]
public sealed class DashboardController(DashboardService dashboard) : ControllerBase
{
    //[HttpGet]
    //[ProducesResponseType(typeof(DashboardDto), StatusCodes.Status200OK)]
    //[ProducesResponseType(StatusCodes.Status400BadRequest)]
    //public async Task<ActionResult<DashboardDto>> Get(
    //    [FromQuery] DateTime? start,
    //    [FromQuery] DateTime? end,
    //    [FromQuery] int lowStockThreshold = 5,
    //    CancellationToken cancellationToken = default)
    //{
    //    var now = DateTime.UtcNow;
    //    var defaultStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
    //    var defaultEnd = now;
    //    var effectiveStart = start ?? defaultStart;
    //    var effectiveEnd = end ?? defaultEnd;

    //    if (effectiveStart > effectiveEnd)
    //    {
    //        return BadRequest("La date de début doit être antérieure ou égale à la date de fin.");
    //    }

    //    if (lowStockThreshold < 0)
    //    {
    //        return BadRequest("Le seuil de stock faible ne peut pas être négatif.");
    //    }

    //    return Ok(await dashboard.GetAsync(
    //        effectiveStart,
    //        effectiveEnd,
    //        lowStockThreshold,
    //        cancellationToken));
    //}
}