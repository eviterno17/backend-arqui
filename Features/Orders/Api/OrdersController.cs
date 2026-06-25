using FuelTrack.Api.Features.Orders.Domain;
using Microsoft.AspNetCore.Mvc;

namespace FuelTrack.Api.Features.Orders.Api;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrdersRepository _repository;

    public OrdersController(IOrdersRepository repository)
    {
        _repository = repository;
    }

    // GET /api/orders?status=Scheduled
    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderSummary>>> GetOrders([FromQuery] OrderStatus? status = null)
    {
        var orders = await _repository.GetOrdersAsync(status);
        return Ok(orders);
    }

    // GET /api/orders/history?status=Delivered&fromDate=2025-11-01&toDate=2025-12-31
    [HttpGet("history")]
    public async Task<ActionResult<IEnumerable<OrderSummary>>> GetOrderHistory(
        [FromQuery] OrderStatus? status = null,
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null)
    {
        var orders = await _repository.GetOrderHistoryAsync(status, fromDate, toDate);
        return Ok(orders);
    }

    // GET /api/orders/code/FT-2025-0001
    [HttpGet("code/{code}")]
    public async Task<ActionResult<OrderDetail>> GetOrderByCode(string code)
    {
        var order = await _repository.GetOrderByCodeAsync(code);
        if (order == null) return NotFound();
        return Ok(order);
    }

    // GET /api/orders/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<OrderDetail>> GetOrderDetail(string id)
    {
        var order = await _repository.GetOrderDetailAsync(id);
        if (order == null) return NotFound();
        return Ok(order);
    }

    // POST /api/orders
    [HttpPost]
    public async Task<ActionResult<OrderDetail>> CreateOrder([FromBody] NewOrderRequest request)
    {
        var created = await _repository.CreateOrderAsync(request);
        return CreatedAtAction(nameof(GetOrderDetail), new { id = created.Id }, created);
    }

    // PATCH /api/orders/{id}/status
    [HttpPatch("{id}/status")]
    public async Task<ActionResult<OrderDetail>> UpdateOrderStatus(string id, [FromBody] UpdateOrderStatusRequest request)
    {
        var updated = await _repository.UpdateOrderStatusAsync(id, request);
        if (updated == null) return NotFound();
        return Ok(updated);
    }

    // PATCH /api/orders/{id}/vehicle
    [HttpPatch("{id}/vehicle")]
    public async Task<ActionResult<OrderDetail>> AssignVehicle(string id, [FromBody] AssignVehicleRequest request)
    {
        var updated = await _repository.AssignVehicleAsync(id, request);
        if (updated == null) return NotFound();
        return Ok(updated);
    }
}
