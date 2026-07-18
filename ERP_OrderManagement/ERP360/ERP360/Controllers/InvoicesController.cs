using ERP360.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace ERP360.API.Controllers;

[ApiController]
[Route("api/invoices")]
public class InvoicesController : ControllerBase
{
    private readonly IInvoiceService _invoiceService;

    public InvoicesController(
        IInvoiceService invoiceService)
    {
        _invoiceService = invoiceService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _invoiceService.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        int id)
    {
        return Ok(
            await _invoiceService.GetByIdAsync(id));
    }

    [HttpGet("order/{orderId:int}")]
    public async Task<IActionResult> GetByOrderId(
        int orderId)
    {
        return Ok(
            await _invoiceService.GetByOrderIdAsync(
                orderId));
    }

    [HttpPost("{orderId:int}")]
    public async Task<IActionResult> GenerateInvoice(
        int orderId)
    {
        var invoiceId =
            await _invoiceService.GenerateInvoiceAsync(
                orderId);

        return Ok(invoiceId);
    }
}