using ERP360.Application.DTOs;
using ERP360.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace ERP360.API.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(
        IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _orderService.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        int id)
    {
        return Ok(
            await _orderService.GetByIdAsync(id));
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateOrderRequest request)
    {
        var orderId =
            await _orderService.CreateAsync(request);

        return CreatedAtAction(
            nameof(GetById),
            new { id = orderId },
            orderId);
    }

    [HttpPut("{id:int}/confirm")]
    public async Task<IActionResult> Confirm(
        int id)
    {
        await _orderService.ConfirmAsync(id);

        return NoContent();
    }

    [HttpPut("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(
        int id)
    {
        await _orderService.CancelAsync(id);

        return NoContent();
    }
}