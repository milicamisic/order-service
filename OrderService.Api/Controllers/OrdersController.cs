using Microsoft.AspNetCore.Mvc;
using OrderService.Application;
using OrderService.Application.Dtos;
using OrderService.Domain;

namespace OrderService.Api.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _service;

    public OrdersController(IOrderService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
    CreateOrderDto request,
    [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey)
    {
        var result = await _service.CreateAsync(request, idempotencyKey);

        return CreatedAtAction(
        nameof(Get),
        new { id = result.Id },
        result
    );
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var order = await _service.GetByIdAsync(id);
        return order == null ? NotFound() : Ok(order);
    }

    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetByUser(
    Guid userId,
    int page = 1,
    int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var result = await _service.GetByUserAsync(userId, page, pageSize);
        return Ok(result);
    }

    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, UpdateOrderStatusDto dto)
    {
        await _service.UpdateStatusAsync(id, dto.Status);
        return NoContent();
    }
}