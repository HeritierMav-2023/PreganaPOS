using Microsoft.AspNetCore.Mvc;

namespace PreganaPOS.API.Controllers;

//[ApiController]
//[Route("api/sales")]
//public sealed class SalesController(
////    SaleQueryService queries,
////    CreateSaleService creator,
////    ReturnSaleService returns) : ControllerBase
////{
////    [HttpGet]
////    [ProducesResponseType(typeof(IReadOnlyCollection<SaleDto>), StatusCodes.Status200OK)]
////    [ProducesResponseType(StatusCodes.Status400BadRequest)]
////    public async Task<ActionResult<IReadOnlyCollection<SaleDto>>> GetAll(
////        [FromQuery] DateTime? start,
////        [FromQuery] DateTime? end,
////        CancellationToken cancellationToken = default)
////    {
////        if (start.HasValue && end.HasValue && start.Value > end.Value)
////        {
////            return BadRequest("La date de début doit être antérieure ou égale à la date de fin.");
////        }

////        return Ok(await queries.GetAsync(start, end, cancellationToken));
////    }

////    [HttpGet("{id:int}")]
////    [ProducesResponseType(typeof(SaleDto), StatusCodes.Status200OK)]
////    [ProducesResponseType(StatusCodes.Status404NotFound)]
////    public async Task<ActionResult<SaleDto>> GetById(
////        int id,
////        CancellationToken cancellationToken = default)
////    {
////        try
////        {
////            return Ok(await queries.GetByIdAsync(id, cancellationToken));
////        }
////        catch (KeyNotFoundException exception)
////        {
////            return NotFound(exception.Message);
////        }
////    }

////    [HttpPost]
////    [ProducesResponseType(typeof(SaleDto), StatusCodes.Status201Created)]
////    [ProducesResponseType(StatusCodes.Status400BadRequest)]
////    [ProducesResponseType(StatusCodes.Status404NotFound)]
////    [ProducesResponseType(StatusCodes.Status409Conflict)]
////    public async Task<ActionResult<SaleDto>> Create(
////        [FromBody] CreateSaleCommand command,
////        CancellationToken cancellationToken = default)
////    {
////        try
////        {
////            var sale = await creator.ExecuteAsync(command, cancellationToken);
////            return CreatedAtAction(nameof(GetById), new { id = sale.Id }, sale);
////        }
////        catch (KeyNotFoundException exception)
////        {
////            return NotFound(exception.Message);
////        }
////        catch (ArgumentException exception)
////        {
////            return BadRequest(exception.Message);
////        }
////        catch (InvalidOperationException exception)
////        {
////            return Conflict(exception.Message);
////        }
////    }

////    [HttpPost("{id:int}/return")]
////    [ProducesResponseType(typeof(SaleReturnDto), StatusCodes.Status200OK)]
////    [ProducesResponseType(StatusCodes.Status400BadRequest)]
////    [ProducesResponseType(StatusCodes.Status404NotFound)]
////    [ProducesResponseType(StatusCodes.Status409Conflict)]
////    public async Task<ActionResult<SaleReturnDto>> Return(
////        int id,
////        [FromBody] ReturnSaleCommand command,
////        CancellationToken cancellationToken = default)
////    {
////        try
////        {
////            return Ok(await returns.ExecuteAsync(id, command, cancellationToken));
////        }
////        catch (KeyNotFoundException exception)
////        {
////            return NotFound(exception.Message);
////        }
////        catch (ArgumentException exception)
////        {
////            return BadRequest(exception.Message);
////        }
////        catch (InvalidOperationException exception)
////        {
////            return Conflict(exception.Message);
////        }
////    }
//}