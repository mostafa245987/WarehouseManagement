#include <iostream>
#include <string>
using namespace std;

// ==========================================
// Basic System Limits
// ==========================================
const int MAX_SIZE = 100; // Maximum capacity for our Warehouse

// ==========================================
// 1. Stack (LIFO) - For Warehouse Shelf
// ==========================================
string shelf[MAX_SIZE];
int top = -1; // Represents an empty Stack

void push(string newItem) {
    if (top >= MAX_SIZE - 1) {
        cout << "Error: Shelf is Full!" << endl;
    } else {
        top++; // Move top index up
        shelf[top] = newItem; // Place item at the new top
        cout << "Added to Shelf: " << newItem << endl;
    }
}

string pop() {
    if (top < 0) {
        cout << "Error: Shelf is empty!" << endl;
        return "";
    } else {
        string result = shelf[top]; // Get the top item
        top--; // Move top index down
        return result;
    }
}

// ==========================================
// 2. Queue (FIFO) - For Customer Orders
// ==========================================
string orders[MAX_SIZE];
int front = 0;
int rear = -1;
int orderCount = 0;

void enqueue(string newOrder) {
    if (orderCount >= MAX_SIZE) {
        cout << "Error: Orders waitlist is Full!" << endl;
    } else {
        rear++; // Move rear index forward
        orders[rear] = newOrder; // Place order at the new rear
        orderCount++;
        cout << "Added to Orders: " << newOrder << endl;
    }
}

string dequeue() {
    if (orderCount <= 0) {
        cout << "Error: No orders waitlist!" << endl;
        return "";
    } else {
        string result = orders[front]; // Get the front order
        front++; // Move front index forward to the next order
        orderCount--;
        
        // Optional Reset: if queue becomes empty, reset indices to save array space
        if (orderCount == 0) {
            front = 0;
            rear = -1;
        }
        return result;
    }
}

// ==========================================
// 3. Main Program (Simple Menu)
// ==========================================
int main() {
    int choice;
    string input;

    while (true) {
        cout << "\n1. Add Item to Shelf (Push)" << endl;
        cout << "2. Add Order (Enqueue)" << endl;
        cout << "3. Process Next Order (Pop + Dequeue)" << endl;
        cout << "4. Exit" << endl;
        cout << "Enter choice: ";
        cin >> choice;

        if (choice == 1) {
            cout << "Enter Item Name: ";
            cin >> input;
            push(input);
        } 
        else if (choice == 2) {
            cout << "Enter Order Name: ";
            cin >> input;
            enqueue(input);
        } 
        else if (choice == 3) {
            if (orderCount <= 0) {
                cout << "Cannot process: No orders waitlist." << endl;
            } else if (top < 0) {
                cout << "Cannot process: Shelf is empty." << endl;
            } else {
                string currentOrder = dequeue(); // Take first order
                string currentItem = pop();      // Take top item
                cout << "SUCCESS -> Order '" << currentOrder << "' received Item '" << currentItem << "'" << endl;
            }
        } 
        else if (choice == 4) {
            cout << "Exiting..." << endl;
            break;
        } 
        else {
            cout << "Invalid choice! Please try again." << endl;
        }
    }
    return 0;
}