namespace WarehouseApp.Models;

// Mirrors the C++ ZoneNode struct exactly
public class ZoneNode
{
    public string ZoneName { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public ZoneNode? Left { get; set; }   // left child in binary tree
    public ZoneNode? Right { get; set; }  // right child in binary tree
}
