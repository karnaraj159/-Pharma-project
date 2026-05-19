using Backend.Data;
using Backend.Models;
using Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MedicinesController : ControllerBase
{
    private readonly MedicineService _medicineService;

    public MedicinesController(MedicineService medicineService)
    {
        _medicineService = medicineService;
    }

    [HttpGet]
    public async Task<List<Medicine>> GetAll(CancellationToken ct)
    {
        return await _medicineService.GetAllAsync(ct);
    }

    [HttpPost]
    public async Task<IActionResult> Add([FromBody] CreateMedicineRequest request, CancellationToken ct)
    {
        var created = await _medicineService.AddAsync(request, ct);
        return Ok(created);
    }

    [HttpGet("search")]
    public async Task<List<Medicine>> Search([FromQuery] string name, CancellationToken ct)
    {
        return await _medicineService.SearchByNameAsync(name, ct);
    }
}

