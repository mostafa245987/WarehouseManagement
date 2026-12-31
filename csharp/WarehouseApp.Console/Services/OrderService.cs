using WarehouseApp.Models;

namespace WarehouseApp.Services;

/// <summary>
/// Implements the same Linked List logic as the C++ code.
/// head = front of queue (next to process), tail = end of queue.
/// </summary>
public class OrderService
{
    private OrderNode? _head = null;
    private OrderNode? _tail = null;

    // Equivalent to C++ addOrder()
    public void AddOrder(string customerName, string requestedProduct, int quantity)
    {
        var newNode = new OrderNode
        {
            CustomerName = customerName,
            RequestedProduct = requestedProduct,
            Quantity = quantity
        };

        if (_head == null)
        {
            _head = newNode;
            _tail = newNode;
        }
        else
        {
            _tail!.Next = newNode;
            _tail = newNode;
        }
    }

    // Equivalent to C++ getNextOrder()
    public OrderNode? GetNextOrder() => _head;

    // Equivalent to C++ removeProcessedOrder()
    public void RemoveNextOrder()
    {
        if (_head != null)
        {
            _head = _head.Next;
            if (_head == null) _tail = null;
        }
    }

    // Returns all orders as a flat list (for the GUI to display the queue)
    public List<OrderNode> GetAllOrders()
    {
        var list = new List<OrderNode>();
        var current = _head;
        while (current != null)
        {
            // Return copies so the Next pointer doesn't leak linked-list internals to JSON
            list.Add(new OrderNode
            {
                CustomerName = current.CustomerName,
                RequestedProduct = current.RequestedProduct,
                Quantity = current.Quantity
            });
            current = current.Next;
        }
        return list;
    }
}
