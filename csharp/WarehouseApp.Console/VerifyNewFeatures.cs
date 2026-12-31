using WarehouseApp.Services;
using WarehouseApp.Models;

var warehouse = new WarehouseService();

Console.WriteLine("--- Testing Structural Logical Categories ---");
warehouse.AddZone("Food", "Apple", 10, null, null);
Console.WriteLine("Added Food (Root)");

warehouse.AddZone("Electronics", "Phone", 5, null, null);
Console.WriteLine("Added Electronics (New Main Section)");

var root = warehouse.GetRoot();
Console.WriteLine($"Current Root: {root.ZoneName}"); // Should be Global Warehouse Hub
if (root.Left != null) Console.WriteLine($"Left Branch: {root.Left.ZoneName}");
if (root.Right != null) Console.WriteLine($"Right Branch: {root.Right.ZoneName}");

Console.WriteLine("\n--- Testing Fuzzy Search ---");
var resultExact = warehouse.SearchProduct("Apple");
Console.WriteLine($"Exact search 'Apple': {(resultExact != null ? "Found" : "Not Found")}");

var resultFuzzy = warehouse.SearchProduct("Aple");
Console.WriteLine($"Fuzzy search 'Aple': {(resultFuzzy != null ? "Found (" + resultFuzzy.ProductName + ")" : "Not Found")}");

var resultMiss = warehouse.SearchProduct("Xbox"); // Should fail threshold
Console.WriteLine($"Search 'Xbox' (should not match): {(resultMiss != null ? "Found" : "Not Found")}");

if (resultFuzzy != null && root.ZoneName == "Global Warehouse Hub") {
    Console.WriteLine("\n✅ VERIFICATION SUCCESSFUL: Fuzzy Search and Virtual Hub working.");
} else {
    Console.WriteLine("\n❌ VERIFICATION FAILED.");
}
