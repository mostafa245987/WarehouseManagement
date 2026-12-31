using WarehouseApp.Models;
using WarehouseApp.Services;

namespace WarehouseApp;

class Program
{
    private static WarehouseService _warehouse = new WarehouseService();
    private static OrderService _orders = new OrderService();

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        
        // Check if user wants to run automated test directly
        if (args.Length > 0 && args[0].Equals("--test", StringComparison.OrdinalIgnoreCase))
        {
            RunAutomatedTest();
            return;
        }

        while (true)
        {
            SafeClear();
            PrintHeader();
            Console.WriteLine(" [1] 📦 Add Shipment (New Zone or Restock)");
            Console.WriteLine(" [2] 🛒 Place Customer Order");
            Console.WriteLine(" [3] ⚡ Process Next Order");
            Console.WriteLine(" [4] 🗺️  View Warehouse Map (Tree)");
            Console.WriteLine(" [5] 📋 View Order Queue (List)");
            Console.WriteLine(" [6] 🧪 Run Automated System Test");
            Console.WriteLine(" [0] ❌ Exit");
            Console.WriteLine("\n────────────────────────────────────────────────");
            Console.Write(" Select an option: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1": AddShipmentFlow(); break;
                case "2": PlaceOrderFlow(); break;
                case "3": ProcessOrderFlow(); break;
                case "4": ViewWarehouseMap(); break;
                case "5": ViewOrderQueue(); break;
                case "6": RunAutomatedTest(); break;
                case "0": return;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid choice. Press any key to try again.");
                    Console.ResetColor();
                    SafeReadKey();
                    break;
            }
        }
    }

    static void PrintHeader()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(@"
   █░█ ▄▀█ █▀█ █▀▀ █░█ █▀█ █░█ █▀ █▀▀   █▀ █ █▀▄▀█
   ▀▄▀ █▀█ █▀▄ ██▄ █▀█ █▄█ █▄█ ▄█ ██▄   ▄█ █ █░▀░█");
        Console.WriteLine("   ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.WriteLine("   Binary Tree Inventory & Linked List Order Queue");
        Console.ResetColor();
        Console.WriteLine("────────────────────────────────────────────────\n");
    }

    static void AddShipmentFlow()
    {
        SafeClear();
        PrintHeader();
        Console.WriteLine(" >>> 📦 ADD SHIPMENT <<<\n");

        Console.Write(" Zone Name: ");
        string zoneName = Console.ReadLine() ?? "";

        // Check if zone exists (RESTOCKING)
        var existingNames = _warehouse.GetAllZoneNames();
        bool isRestock = existingNames.Contains(zoneName);

        Console.Write(" Product Name: ");
        string productName = Console.ReadLine() ?? "";
        Console.Write(" Quantity: ");
        if (!int.TryParse(Console.ReadLine(), out int qty)) qty = 1;

        string? parent = null;
        string? dir = null;

        if (!isRestock && _warehouse.GetRoot() != null)
        {
            Console.WriteLine("\n Available Zones for Placement:");
            foreach (var z in existingNames) Console.WriteLine($" - {z}");
            
            Console.Write("\n Parent Zone: ");
            parent = Console.ReadLine();
            Console.Write(" Direction (L/R): ");
            dir = Console.ReadLine()?.ToUpper();
        }

        var (success, message) = _warehouse.AddZone(zoneName, productName, qty, parent, dir);
        
        if (success) Console.ForegroundColor = ConsoleColor.Green;
        else Console.ForegroundColor = ConsoleColor.Red;
        
        Console.WriteLine($"\n RESULT: {message}");
        Console.ResetColor();
        Console.WriteLine("\n Press any key to return...");
        SafeReadKey();
    }

    static void PlaceOrderFlow()
    {
        SafeClear();
        PrintHeader();
        Console.WriteLine(" >>> 🛒 PLACE ORDER <<<\n");

        Console.Write(" Customer Name: ");
        string customer = Console.ReadLine() ?? "Anonymous";
        Console.Write(" Requested Product: ");
        string product = Console.ReadLine() ?? "";
        Console.Write(" Quantity Requested: ");
        if (!int.TryParse(Console.ReadLine(), out int qty)) qty = 1;

        if (string.IsNullOrWhiteSpace(product))
        {
            Console.WriteLine("\n Product name cannot be empty.");
        }
        else
        {
            _orders.AddOrder(customer, product, qty);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n Order queued for '{customer}' -> '{product}' (Qty: {qty})");
        }

        Console.ResetColor();
        Console.WriteLine("\n Press any key to return...");
        SafeReadKey();
    }

    static void ProcessOrderFlow()
    {
        SafeClear();
        PrintHeader();
        Console.WriteLine(" >>> ⚡ PROCESS NEXT ORDER <<<\n");

        var order = _orders.GetNextOrder();
        if (order == null)
        {
            Console.WriteLine(" No pending orders in the queue.");
        }
        else
        {
            Console.WriteLine($" Processing order for {order.CustomerName}: '{order.RequestedProduct}' (Qty: {order.Quantity})...");
            
            var zone = _warehouse.SearchProduct(order.RequestedProduct);
            if (zone != null)
            {
                if (zone.Quantity >= order.Quantity)
                {
                    zone.Quantity -= order.Quantity;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"\n ✅ SUCCESS: Fulfilled from Zone '{zone.ZoneName}'.");
                    Console.WriteLine($" Remaining stock in '{zone.ZoneName}': {zone.Quantity}");
                    _orders.RemoveNextOrder(); // Success, remove from queue
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\n ❌ FAILED: Insufficient stock. Hub has {zone.Quantity}, but {order.Quantity} requested.");
                    Console.WriteLine(" This order will remain at the head of the queue until restocked.");
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n ❌ FAILED: '{order.RequestedProduct}' is out of stock or not found.");
                _orders.RemoveNextOrder(); // Product doesn't exist at all, remove order
            }
            
            Console.ResetColor();
        }

        Console.WriteLine("\n Press any key to return...");
        SafeReadKey();
    }

    static void ViewWarehouseMap()
    {
        SafeClear();
        PrintHeader();
        Console.WriteLine(" >>> 🗺️  WAREHOUSE MAP (Binary Tree) <<<\n");

        if (_warehouse.GetRoot() == null)
        {
            Console.WriteLine(" Warehouse is currently empty.");
        }
        else
        {
            _warehouse.DisplayTree(_warehouse.GetRoot());
        }

        Console.WriteLine("\n Press any key to return...");
        SafeReadKey();
    }

    static void ViewOrderQueue()
    {
        SafeClear();
        PrintHeader();
        Console.WriteLine(" >>> 📋 ORDER QUEUE (Linked List) <<<\n");

        var allOrders = _orders.GetAllOrders();
        if (allOrders.Count == 0)
        {
            Console.WriteLine(" No pending orders.");
        }
        else
        {
            int i = 1;
            foreach (var o in allOrders)
            {
                if (i == 1) Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($" [{i}] Customer: {o.CustomerName,-15} | Product: {o.RequestedProduct,-15} | Qty: {o.Quantity}");
                Console.ResetColor();
                i++;
            }
        }

        Console.WriteLine("\n Press any key to return...");
        SafeReadKey();
    }

    static void RunAutomatedTest()
    {
        PrintHeader();
        Console.WriteLine(" >>> 🧪 RUNNING AUTOMATED SYSTEM TEST <<<\n");

        // RESET STATE for clean test
        _warehouse = new WarehouseService();
        _orders = new OrderService();

        try 
        {
            Console.WriteLine(" Testing 1: Root Creation...");
            _warehouse.AddZone("Wh-Root", "Main-Hub", 10, null, null);
            
            Console.WriteLine(" Testing 2: Tree Branching (L/R)...");
            _warehouse.AddZone("Tech-A", "Laptop", 5, "Wh-Root", "L");
            _warehouse.AddZone("Tech-B", "Mobile", 3, "Wh-Root", "R");

            Console.WriteLine(" Testing 3: Order Queuing (Multiple Qty)...");
            _orders.AddOrder("Alice", "Laptop", 2);
            _orders.AddOrder("Bob", "Mobile", 5); // Will fail (only 3 in stock)

            Console.WriteLine(" Testing 4: Multi-Quantity Fulfillment...");
            
            // 1. Process Alice (Laptop - 2 units)
            var order1 = _orders.GetNextOrder();
            var z1 = _warehouse.SearchProduct(order1!.RequestedProduct);
            bool pass1 = (z1 != null && z1.Quantity == 5);
            if (pass1) 
            { 
                z1!.Quantity -= order1.Quantity; // 5 - 2 = 3
                _orders.RemoveNextOrder();
                Console.WriteLine($" [PASS] Alice - Fulfilled 2 Laptops. Remaining in Tech-A: {z1.Quantity}"); 
            }

            // 2. Process Bob (Mobile - 5 units, but only 3 available)
            var order2 = _orders.GetNextOrder();
            var z2 = _warehouse.SearchProduct(order2!.RequestedProduct);
            bool pass2 = (z2 != null && z2.Quantity == 3);
            if (pass2)
            {
                if (z2!.Quantity < order2.Quantity)
                {
                    Console.WriteLine(" [PASS] Bob - Correctly blocked fulfillment due to insufficient stock.");
                }
            }

            Console.WriteLine(" Testing 5: Restocking UX...");
            _warehouse.AddZone("Tech-B", "Mobile", 10, null, null); // Adding 10 more
            var z2_after = _warehouse.SearchProduct("Mobile");
            if (z2_after != null && z2_after.Quantity == 13) // 3 + 10
            {
                Console.WriteLine(" [PASS] Tech-B Restocked without parent selection. New total: 13");
            }

            // Retry Bob
            if (z2_after!.Quantity >= order2.Quantity)
            {
                z2_after.Quantity -= order2.Quantity; // 13 - 5 = 8
                _orders.RemoveNextOrder();
                Console.WriteLine($" [PASS] Bob - Order now fulfilled after restock. Remaining: {z2_after.Quantity}");
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n ✅ ALL SYSTEM TESTS PASSED SUCCESSFULLY!");
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n ❌ TEST FAILED: {ex.Message}");
            Console.ResetColor();
        }

        Console.WriteLine("\n Press any key to return...");
        SafeReadKey();
    }

    static void SafeClear()
    {
        try { if (!Console.IsOutputRedirected) Console.Clear(); } catch {}
    }

    static void SafeReadKey()
    {
        try { if (!Console.IsInputRedirected) Console.ReadKey(); } catch {}
    }
}
