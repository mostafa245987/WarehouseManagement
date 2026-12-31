using Microsoft.AspNetCore.Mvc;
using WarehouseGUI.Services;

namespace WarehouseGUI.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly OrderService _orderService;
    private readonly WarehouseService _warehouseService;

    public OrdersController(OrderService orderService, WarehouseService warehouseService)
    {
        _orderService = orderService;
        _warehouseService = warehouseService;
    }

    // GET /api/orders — returns all pending orders for the queue display
    [HttpGet]
    public IActionResult GetOrders()
    {
        var orders = _orderService.GetAllOrders()
            .Select(o => new { o.CustomerName, o.RequestedProduct });
        return Ok(orders);
    }

    // POST /api/orders — place a new customer order
    [HttpPost]
    public IActionResult PlaceOrder([FromBody] PlaceOrderRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.CustomerName) || string.IsNullOrWhiteSpace(req.RequestedProduct))
            return BadRequest(new { message = "Customer name and product are required." });

        int qty = req.Quantity > 0 ? req.Quantity : 1;
        _orderService.AddOrder(req.CustomerName, req.RequestedProduct, qty);
        return Ok(new { message = $"Order placed: {req.CustomerName} requested {qty} x '{req.RequestedProduct}'" });
    }

    // POST /api/orders/process — process the next order in queue (head of linked list)
    [HttpPost("process")]
    public IActionResult ProcessNextOrder()
    {
        var order = _orderService.GetNextOrder();
        if (order == null)
            return Ok(new { success = false, message = "No pending orders to process." });

        // Search the warehouse binary tree for the item
        var zone = _warehouseService.SearchProduct(order.RequestedProduct);
        bool success;
        string message;

        if (zone != null)
        {
            if (zone.Quantity >= order.Quantity)
            {
                zone.Quantity -= order.Quantity; // deduct inventory
                success = true;
                message = $"✅ {order.CustomerName}'s order for '{order.RequestedProduct}' ({order.Quantity} units) fulfilled " +
                          $"from zone '{zone.ZoneName}'. Remaining qty: {zone.Quantity}";
                _orderService.RemoveNextOrder();
            }
            else
            {
                success = false;
                message = $"⚠️ Insufficient stock for '{order.RequestedProduct}'. " +
                          $"Available: {zone.Quantity}, Requested: {order.Quantity}. " +
                          "Restock the zone to process this order.";
                // Order stays in queue (FIFO)
            }
        }
        else
        {
            success = false;
            message = $"❌ '{order.RequestedProduct}' is out of stock or not found in the warehouse!";
            _orderService.RemoveNextOrder(); // Remove if product doesn't exist
        }
        return Ok(new { success, message, customer = order.CustomerName, product = order.RequestedProduct });
    }
}

public record PlaceOrderRequest(string CustomerName, string RequestedProduct, int Quantity);
