using WarehouseApp.Models;

namespace WarehouseApp.Services;

/// <summary>
/// Implements the same Binary Tree logic as the C++ code.
/// Zones are manually placed left or right by the worker, just like the C++ version.
/// </summary>
public class WarehouseService
{
    private ZoneNode? _root = null;

    public ZoneNode? GetRoot() => _root;

    // Equivalent to C++ addZone() — non-interactive version for the GUI.
    // Instead of console prompts, the GUI sends parentZoneName + direction.
    public (bool Success, string Message) AddZone(
        string zoneName, string productName, int quantity,
        string? parentZoneName, string? direction)
    {
        // Try to find existing zone first (RESTOCKING logic)
        var existing = FindZone(_root, zoneName);
        if (existing != null)
        {
            // Update quantity, and optionally product name if it's currently empty/generic
            existing.Quantity += quantity;
            if (string.IsNullOrWhiteSpace(existing.ProductName) || existing.ProductName == "Empty")
            {
                existing.ProductName = productName;
            }
            return (true, $"Restocked zone '{zoneName}'. Added {quantity} units of '{productName}'. Total: {existing.Quantity}");
        }

        var newNode = new ZoneNode
        {
            ZoneName = zoneName,
            ProductName = productName,
            Quantity = quantity
        };

        // No existing tree — this becomes root (same as C++ base case)
        if (_root == null)
        {
            _root = newNode;
            return (true, $"Root zone '{zoneName}' created successfully.");
        }

        // Logical Category support: If no parent is selected, try to create a new top-level section
        if (string.IsNullOrWhiteSpace(parentZoneName))
        {
            // If already a hub, try to place in the other main branch
            if (_root.ZoneName == "Global Warehouse Hub")
            {
                if (_root.Left == null) { _root.Left = newNode; return (true, $"Zone '{zoneName}' added as a new Section (Left)."); }
                if (_root.Right == null) { _root.Right = newNode; return (true, $"Zone '{zoneName}' added as a new Section (Right)."); }
                return (false, "Warehouse Hub is full. Please pick a major category (like Food or Electronics) as the parent.");
            }

            // Otherwise, promote current root to be a child of a new hub
            var hub = new ZoneNode { ZoneName = "Global Warehouse Hub", ProductName = "Management", Quantity = 0 };
            hub.Left = _root;
            hub.Right = newNode;
            _root = hub;
            return (true, $"Zone '{zoneName}' added as a new parallel section to '{hub.Left.ZoneName}'. Both are now under a 'Global Warehouse Hub'.");
        }

        var parent = FindZone(_root, parentZoneName);
        if (parent == null)
            return (false, $"Parent zone '{parentZoneName}' not found in the warehouse.");

        if (direction == "L")
        {
            if (parent.Left != null)
                return (false, $"Left slot of '{parentZoneName}' is already occupied by '{parent.Left.ZoneName}'.");
            parent.Left = newNode;
            return (true, $"Zone '{zoneName}' added to the LEFT of '{parentZoneName}'.");
        }
        else if (direction == "R")
        {
            if (parent.Right != null)
                return (false, $"Right slot of '{parentZoneName}' is already occupied by '{parent.Right.ZoneName}'.");
            parent.Right = newNode;
            return (true, $"Zone '{zoneName}' added to the RIGHT of '{parentZoneName}'.");
        }

        return (false, "Invalid direction. Must be 'L' or 'R'.");
    }

    // Equivalent to C++ searchProduct() — recursive search across the whole tree
    public ZoneNode? SearchProduct(string productName)
    {
        // 1. Try exact match first
        var exactMatch = SearchProductRecursive(_root, productName);
        if (exactMatch != null) return exactMatch;

        // 2. If no exact match, try fuzzy matching (Edit Distance)
        return FindBestFuzzyMatch(_root, productName);
    }

    private ZoneNode? SearchProductRecursive(ZoneNode? node, string productName)
    {
        if (node == null) return null;
        if (node.ProductName.Equals(productName, StringComparison.OrdinalIgnoreCase) && node.Quantity > 0) return node;

        var left = SearchProductRecursive(node.Left, productName);
        if (left != null) return left;

        return SearchProductRecursive(node.Right, productName);
    }

    private ZoneNode? FindBestFuzzyMatch(ZoneNode? root, string target)
    {
        ZoneNode? bestNode = null;
        int minDistance = 3; // Threshold: max 2 edits allowed

        void Traverse(ZoneNode? node)
        {
            if (node == null) return;
            if (node.Quantity > 0 && !string.IsNullOrEmpty(node.ProductName))
            {
                int dist = ComputeLevenshteinDistance(node.ProductName.ToLower(), target.ToLower());
                if (dist < minDistance)
                {
                    minDistance = dist;
                    bestNode = node;
                }
            }
            Traverse(node.Left);
            Traverse(node.Right);
        }

        Traverse(root);
        return bestNode;
    }

    private int ComputeLevenshteinDistance(string s, string t)
    {
        int n = s.Length;
        int m = t.Length;
        int[,] d = new int[n + 1, m + 1];

        if (n == 0) return m;
        if (m == 0) return n;

        for (int i = 0; i <= n; d[i, 0] = i++) ;
        for (int j = 0; j <= m; d[0, j] = j++) ;

        for (int i = 1; i <= n; i++)
        {
            for (int j = 1; j <= m; j++)
            {
                int cost = (t[j - 1] == s[i - 1]) ? 0 : 1;
                d[i, j] = Math.Min(
                    Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1),
                    d[i - 1, j - 1] + cost);
            }
        }
        return d[n, m];
    }

    // Find a zone anywhere in the tree by name (used when adding child zones)
    private ZoneNode? FindZone(ZoneNode? node, string zoneName)
    {
        if (node == null) return null;
        if (node.ZoneName == zoneName) return node;

        var left = FindZone(node.Left, zoneName);
        if (left != null) return left;

        return FindZone(node.Right, zoneName);
    }

    // Collect all zone names for the "parent zone" dropdown in the GUI
    public List<string> GetAllZoneNames()
    {
        var names = new List<string>();
        CollectZoneNames(_root, names);
        return names;
    }

    private void CollectZoneNames(ZoneNode? node, List<string> names)
    {
        if (node == null) return;
        names.Add(node.ZoneName);
        CollectZoneNames(node.Left, names);
        CollectZoneNames(node.Right, names);
    }

    // New method for Console visualization
    public void DisplayTree(ZoneNode? node, int depth = 0, string prefix = "Root: ")
    {
        if (node == null) return;

        Console.WriteLine(new string(' ', depth * 4) + prefix + $"[{node.ZoneName}] -> Product: {node.ProductName}, Qty: {node.Quantity}");
        
        if (node.Left != null)
            DisplayTree(node.Left, depth + 1, "L: ");
        if (node.Right != null)
            DisplayTree(node.Right, depth + 1, "R: ");
    }
}
