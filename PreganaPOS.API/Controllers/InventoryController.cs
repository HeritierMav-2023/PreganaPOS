using Microsoft.AspNetCore.Mvc;
//using PreganaPOS.Application.Inventory;

namespace PreganaPOS.API.Controllers;

public sealed record StockMovementCommand(int Quantity, string Reason);

//[ApiController]
//[Route("api/inventory")]
//public sealed class InventoryController(InventoryService inventory) : ControllerBase
//{
//    [HttpGet]
//    [ProducesResponseType(typeof(IReadOnlyCollection<InventoryItemDto>), StatusCodes.Status200OK)]
//    public async Task<ActionResult<IReadOnlyCollection<InventoryItemDto>>> Get(
//        CancellationToken cancellationToken = default)
//    {
//        return Ok(await inventory.GetAsync(cancellationToken));
//    }

//    [HttpGet("low-stock")]
//    [ProducesResponseType(typeof(IReadOnlyCollection<InventoryItemDto>), StatusCodes.Status200OK)]
//    [ProducesResponseType(StatusCodes.Status400BadRequest)]
//    public async Task<ActionResult<IReadOnlyCollection<InventoryItemDto>>> GetLowStock(
//        [FromQuery] int threshold = 5,
//        CancellationToken cancellationToken = default)
//    {
//        try
//        {
//            return Ok(await inventory.GetLowStockAsync(threshold, cancellationToken));
//        }
//        catch (ArgumentOutOfRangeException exception)
//        {
//            return BadRequest(exception.Message);
//        }
//    }

//    [HttpGet("movements")]
//    [ProducesResponseType(typeof(IReadOnlyCollection<StockMovementDto>), StatusCodes.Status200OK)]
//    [ProducesResponseType(StatusCodes.Status400BadRequest)]
//    public async Task<ActionResult<IReadOnlyCollection<StockMovementDto>>> GetMovements(
//        [FromQuery] DateTime? start,
//        [FromQuery] DateTime? end,
//        CancellationToken cancellationToken = default)
//    {
//        if (start.HasValue && end.HasValue && start.Value > end.Value)
//        {
//            return BadRequest("La date de début doit être antérieure ou égale à la date de fin.");
//        }

//        return Ok(await inventory.GetMovementsAsync(start, end, cancellationToken));
//    }

//    [HttpPost("{productId:int}/entries")]
//    [ProducesResponseType(typeof(StockMovementDto), StatusCodes.Status201Created)]
//    [ProducesResponseType(StatusCodes.Status400BadRequest)]
//    [ProducesResponseType(StatusCodes.Status404NotFound)]
//    public async Task<ActionResult<StockMovementDto>> Entry(
//        int productId,
//        [FromBody] StockMovementCommand command,
//        CancellationToken cancellationToken = default)
//    {
//        try
//        {
//            var movement = await inventory.RecordEntryAsync(
//                productId,
//                command.Quantity,
//                command.Reason,
//                cancellationToken);

//            return StatusCode(StatusCodes.Status201Created, movement);
//        }
//        catch (KeyNotFoundException exception)
//        {
//            return NotFound(exception.Message);
//        }
//        catch (ArgumentException exception)
//        {
//            return BadRequest(exception.Message);
//        }
//    }

//    [HttpPost("{productId:int}/outputs")]
//    [ProducesResponseType(typeof(StockMovementDto), StatusCodes.Status201Created)]
//    [ProducesResponseType(StatusCodes.Status400BadRequest)]
//    [ProducesResponseType(StatusCodes.Status404NotFound)]
//    [ProducesResponseType(StatusCodes.Status409Conflict)]
//    public async Task<ActionResult<StockMovementDto>> Output(
//        int productId,
//        [FromBody] StockMovementCommand command,
//        CancellationToken cancellationToken = default)
//    {
//        try
//        {
//            var movement = await inventory.RecordOutputAsync(
//                productId,
//                command.Quantity,
//                command.Reason,
//                cancellationToken);

//            return StatusCode(StatusCodes.Status201Created, movement);
//        }
//        catch (KeyNotFoundException exception)
//        {
//            return NotFound(exception.Message);
//        }
//        catch (ArgumentException exception)
//        {
//            return BadRequest(exception.Message);
//        }
//        catch (InvalidOperationException exception)
//        {
//            return Conflict(exception.Message);
//        }
//    }
//}