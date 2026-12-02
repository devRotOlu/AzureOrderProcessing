
using Microsoft.AspNetCore.Mvc;
using OrderProcessing.Application.Features.Orders.CreateOrder;

namespace OrderProcessing.API.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly CreateOrderService _createOrderService;

    public OrdersController(CreateOrderService createOrderService)
    {
        _createOrderService = createOrderService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder(
        [FromBody] CreateOrderRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await _createOrderService.ExecuteAsync(
                request,
                cancellationToken);

            return Created(
                $"/api/orders/{response.OrderId}",
                response);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
