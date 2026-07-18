using ERP360.Application.DTOs;
using ERP360.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace ERP360.API.Controllers;

[ApiController]
[Route("api/inventory")]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _inventoryService;

    public InventoryController(
        IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _inventoryService.GetAllAsync());
    }

    [HttpGet("product/{productId:int}")]
    public async Task<IActionResult> GetByProduct(
        int productId)
    {
        return Ok(
            await _inventoryService.GetByProductIdAsync(
                productId));
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateInventoryRequest request)
    {
        var id = await _inventoryService.CreateAsync(
            request);

        return Ok(id);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateInventoryRequest request)
    {
        await _inventoryService.UpdateAsync(
            id,
            request);

        return NoContent();
    }
}