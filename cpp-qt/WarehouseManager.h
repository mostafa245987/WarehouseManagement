#ifndef WAREHOUSEMANAGER_H
#define WAREHOUSEMANAGER_H

#include <QString>
#include <QStack>
#include <QQueue>
#include <QStringList>

struct Product {
    QString id;
    QString name;
    int quantity;
    QString location;
};

struct Order {
    QString name;
    int requestedQuantity;
};

class WarehouseManager {
public:
    WarehouseManager() = default;

    // Shelf logic (Stack - LIFO)
    void pushToShelf(const Product& product) {
        // Check if product with the same ID already exists
        for (int i = 0; i < m_shelf.size(); ++i) {
            if (m_shelf[i].id == product.id) {
                // Product exists, just add to its quantity
                m_shelf[i].quantity += product.quantity;
                return;
            }
        }
        // Product doesn't exist, push to top of stack
        m_shelf.push(product);
    }

    Product popFromShelf() {
        if (m_shelf.isEmpty()) return {};
        return m_shelf.pop();
    }

    // New: Update top item quantity instead of just popping
    void updateTopQuantity(int newQuantity) {
        if (!m_shelf.isEmpty()) {
            m_shelf.top().quantity = newQuantity;
        }
    }

    // Update a product based on its UI row index (0 is top of stack)
    void updateProductAt(int guiRow, const Product& updatedProduct) {
        int index = m_shelf.size() - 1 - guiRow;
        if (index >= 0 && index < m_shelf.size()) {
            m_shelf[index] = updatedProduct;
        }
    }

    // Remove a product based on its UI row index
    void removeProductAt(int guiRow) {
        int index = m_shelf.size() - 1 - guiRow;
        if (index >= 0 && index < m_shelf.size()) {
            m_shelf.remove(index);
        }
    }

    // Order logic (Queue - FIFO)
    void enqueueOrder(const Order& order) {
        m_orders.enqueue(order);
    }

    Order dequeueOrder() {
        if (m_orders.isEmpty()) return {};
        return m_orders.dequeue();
    }

    // Status helpers
    bool hasInventory() const { return !m_shelf.isEmpty(); }
    bool hasOrders() const { return !m_orders.isEmpty(); }
    
    const QStack<Product>& getShelf() const { return m_shelf; }
    const QQueue<Order>& getOrders() const { return m_orders; }

    // Clear everything (optional)
    void clear() {
        m_shelf.clear();
        m_orders.clear();
    }

private:
    QStack<Product> m_shelf;
    QQueue<Order> m_orders;
};

#endif // WAREHOUSEMANAGER_H
