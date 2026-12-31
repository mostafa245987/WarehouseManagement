using Microsoft.AspNetCore.Mvc;
using WarehouseGUI.Services;

namespace WarehouseGUI.Controllers;

[ApiController]
[Route("api/warehouse")]
public class WarehouseController : ControllerBase
{
    private readonly WarehouseService _warehouseService;

    public WarehouseController(WarehouseService warehouseService)
    {
        _warehouseService = warehouseService;
    }

    // GET /api/warehouse — returns the full binary tree as nested JSON
    [HttpGet]
    public IActionResult GetWarehouse()
    {
        return Ok(_warehouseService.GetRoot());
    }

    // GET /api/warehouse/zones — returns flat list of all zone names (for parent dropdown)
    [HttpGet("zones")]
    public IActionResult GetZoneNames()
    {
        return Ok(_warehouseService.GetAllZoneNames());
    }

    // POST /api/warehouse/zone — add a new zone to the binary tree
    [HttpPost("zone")]
    public IActionResult AddZone([FromBody] AddZoneRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.ZoneName) || string.IsNullOrWhiteSpace(req.ProductName))
            return BadRequest(new { message = "Zone name and product name are required." });

        var (success, message) = _warehouseService.AddZone(
            req.ZoneName, req.ProductName, req.Quantity,
            req.ParentZoneName, req.Direction);

        if (success) return Ok(new { message });
        return BadRequest(new { message });
    }
}

public record AddZoneRequest(
    string ZoneName,
    string ProductName,
    int Quantity,
    string? ParentZoneName,
    string? Direction);
