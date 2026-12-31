namespace WarehouseGUI.Models;

// Mirrors the C++ OrderNode struct exactly
public class OrderNode
{
    public string CustomerName { get; set; } = string.Empty;
    public string RequestedProduct { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public OrderNode? Next { get; set; }  // pointer to next node in linked list
}
