using Backend.Models;
using Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SalesController : ControllerBase
{
    private readonly SalesService _salesService;

    public SalesController(SalesService salesService)
    {
        _salesService = salesService;
    }

    [HttpPost]
    public async Task<IActionResult> Sell([FromBody] SellMedicineRequest request, CancellationToken ct)
    {
        var sale = await _salesService.SellAsync(request, ct);
        return Ok(sale);
    }

    [HttpGet]
    public async Task<List<SaleRecord>> GetAll(CancellationToken ct)
    {
        return await _salesService.GetAllAsync(ct);
    }
}

