#include "mainwindow.h"
#include "ui_mainwindow.h"
#include <QMessageBox>

MainWindow::MainWindow(QWidget *parent)
    : QMainWindow(parent)
    , ui(new Ui::MainWindow)
{
    ui->setupUi(this);

    // Initial table setup
    ui->tableInventory->horizontalHeader()->setStretchLastSection(true);
    ui->tableInventory->setEditTriggers(QAbstractItemView::NoEditTriggers); // Make table read-only

    // Connect sidebar buttons to switch views
    connect(ui->btnAddProductView, &QPushButton::clicked, this, &MainWindow::showAddProductView);
    connect(ui->btnInventoryView, &QPushButton::clicked, this, &MainWindow::showInventoryView);

    // Connect "Add Product" button to its logic
    connect(ui->btnAddProduct, &QPushButton::clicked, this, &MainWindow::addProduct);

    // Connect "Toggle Theme" button to its logic
    connect(ui->btnToggleTheme, &QPushButton::clicked, this, &MainWindow::toggleTheme);

    // Connect Edit and Delete buttons
    connect(ui->btnEditProduct, &QPushButton::clicked, this, &MainWindow::onEditProduct);
    connect(ui->btnDeleteProduct, &QPushButton::clicked, this, &MainWindow::onDeleteProduct);
    connect(ui->btnUpdateProduct, &QPushButton::clicked, this, &MainWindow::onUpdateProduct);

    // Connect Order buttons
    connect(ui->btnAddOrder, &QPushButton::clicked, this, &MainWindow::addOrder);
    connect(ui->btnProcessOrder, &QPushButton::clicked, this, &MainWindow::processNextOrder);

    // Initially hide the Update button
    ui->btnUpdateProduct->hide();

    // Remove text and set initial icon (Moon for Light Mode)
    ui->btnToggleTheme->setText("");
    ui->btnToggleTheme->setIcon(QIcon(":/moon.png"));
}

MainWindow::~MainWindow()
{
    delete ui;
}

void MainWindow::showAddProductView()
{
    // Switch the stacked widget to the first page (Add Product)
    ui->stackedWidget->setCurrentIndex(0);
}

void MainWindow::showInventoryView()
{
    // Switch the stacked widget to the second page (Inventory)
    ui->stackedWidget->setCurrentIndex(1);
}

void MainWindow::addProduct()
{
    // 1. Get data from input fields
    QString id = ui->editId->text().trimmed();
    QString name = ui->editName->text().trimmed();
    int quantity = ui->spinQuantity->value();
    QString location = ui->editLocation->text().trimmed();

    // 2. Validate input (Prevent empty fields)
    if (id.isEmpty() || name.isEmpty() || location.isEmpty()) {
        QMessageBox::warning(this, "Empty Fields", "Please fill in all information before adding a product.");
        return;
    }

    // 4. Update WarehouseManager (Stack - Push)
    Product p = {id, name, quantity, location};
    m_warehouse.pushToShelf(p);

    // 5. Update UI
    updateTables();

    // 6. Success message
    QMessageBox::information(this, "Success", QString("Product '%1' (ID: %2) added to Shelf!").arg(name, id));

    // 6. Clear fields for the next entry
    ui->editId->clear();
    ui->editName->clear();
    ui->spinQuantity->setValue(0);
    ui->editLocation->clear();
}

void MainWindow::toggleTheme()
{
    m_isDarkMode = !m_isDarkMode;

    if (m_isDarkMode) {
        // Dark Mode StyleSheet
        QString darkStyle = 
            "QMainWindow { background-color: #121212; }"
            "QWidget { background-color: #121212; color: white; }"
            "#sidebar { background-color: #1e1e1e; border-right: 1px solid #333333; }"
            "QPushButton { background-color: #333333; color: white; border: 1px solid #555555; padding: 8px; border-radius: 4px; }"
            "QPushButton:hover { background-color: #444444; }"
            "QLineEdit, QSpinBox { background-color: #1e1e1e; color: white; border: 1px solid #555555; padding: 4px; }"
            "QTableWidget { background-color: #1e1e1e; color: white; gridline-color: #555555; }"
            "QHeaderView::section { background-color: #333333; color: white; padding: 4px; border: 1px solid #555555; }";
        
        qApp->setStyleSheet(darkStyle);
        ui->btnToggleTheme->setIcon(QIcon(":/sun.png"));
    } else {
        // Light Mode StyleSheet (Empty returns to default Qt theme)
        qApp->setStyleSheet("");
        ui->btnToggleTheme->setIcon(QIcon(":/moon.png"));
    }
}

void MainWindow::onEditProduct()
{
    // 1. Get the current selected row
    int currentRow = ui->tableInventory->currentRow();

    // 2. Check if a row is selected
    if (currentRow < 0) {
        QMessageBox::warning(this, "No selection", "Please select a product to edit.");
        return;
    }

    // 3. Store the row index
    m_editingRow = currentRow;

    // 4. Populate input fields with data from the table
    ui->editId->setText(ui->tableInventory->item(currentRow, 0)->text());
    ui->editName->setText(ui->tableInventory->item(currentRow, 1)->text());
    ui->spinQuantity->setValue(ui->tableInventory->item(currentRow, 2)->text().toInt());
    ui->editLocation->setText(ui->tableInventory->item(currentRow, 3)->text());

    // 5. Change UI to update mode
    ui->btnAddProduct->hide();
    ui->btnUpdateProduct->show();
    ui->label->setText("Edit Product");

    // 6. Switch to the Add/Edit view
    showAddProductView();
}

void MainWindow::onDeleteProduct()
{
    // 1. Get the current selected row
    int currentRow = ui->tableInventory->currentRow();

    // 2. Check if a row is selected
    if (currentRow < 0) {
        QMessageBox::warning(this, "No selection", "Please select a product to delete.");
        return;
    }

    // 3. Ask for confirmation
    QMessageBox::StandardButton reply;
    reply = QMessageBox::question(this, "Confirm Delete", "Are you sure you want to delete this product?",
                                    QMessageBox::Yes | QMessageBox::No);

    if (reply == QMessageBox::Yes) {
        // 4. Remove the product from the warehouse
        m_warehouse.removeProductAt(currentRow);
        updateTables();
        QMessageBox::information(this, "Deleted", "Product removed successfully!");
    }
}

void MainWindow::onUpdateProduct()
{
    // 1. Get data from input fields
    QString id = ui->editId->text().trimmed();
    QString name = ui->editName->text().trimmed();
    int quantity = ui->spinQuantity->value();
    QString location = ui->editLocation->text().trimmed();

    // 2. Validate input
    if (id.isEmpty() || name.isEmpty() || location.isEmpty()) {
        QMessageBox::warning(this, "Empty Fields", "Please fill in all information.");
        return;
    }

    // 3. Update the warehouse data structure
    Product p = {id, name, quantity, location};
    m_warehouse.updateProductAt(m_editingRow, p);

    // 4. Reset UI and switch back
    ui->btnAddProduct->show();
    ui->btnUpdateProduct->hide();
    ui->label->setText("Add a New Product");
    m_editingRow = -1;

    // 5. Clear fields
    ui->editId->clear();
    ui->editName->clear();
    ui->spinQuantity->setValue(0);
    ui->editLocation->clear();

    QMessageBox::information(this, "Success", "Product updated successfully!");
    updateTables();
    showInventoryView();
}

void MainWindow::addOrder()
{
    QString orderName = ui->editOrderName->text().trimmed();
    int quantity = ui->spinOrderQuantity->value();

    if (orderName.isEmpty()) {
        QMessageBox::warning(this, "Empty Order", "Please enter an order name.");
        return;
    }

    m_warehouse.enqueueOrder({orderName, quantity});
    ui->editOrderName->clear();
    ui->spinOrderQuantity->setValue(1);
    updateTables();
}

void MainWindow::processNextOrder()
{
    if (!m_warehouse.hasOrders()) {
        QMessageBox::warning(this, "No Orders", "There are no orders to process.");
        return;
    }

    if (!m_warehouse.hasInventory()) {
        QMessageBox::warning(this, "Out of Stock", "The shelf is empty! Add products first.");
        return;
    }

    const Order& order = m_warehouse.getOrders().front(); // Peek current order
    const Product& topProduct = m_warehouse.getShelf().top(); // Peek top shelf item

    int available = topProduct.quantity;
    int requested = order.requestedQuantity;
    QString message;

    if (available >= requested) {
        // Enough stock on top shelf
        if (available > requested) {
            m_warehouse.updateTopQuantity(available - requested);
            message = QString("Order '%1' fulfilled. %2 units of '%3' were taken. %4 units remain on the top shelf.")
                      .arg(order.name).arg(requested).arg(topProduct.name).arg(available - requested);
        } else {
            // Exactly enough
            m_warehouse.popFromShelf();
            message = QString("Order '%1' fulfilled. All %2 units of '%3' were taken. Shelf item removed.")
                      .arg(order.name).arg(requested).arg(topProduct.name);
        }
        m_warehouse.dequeueOrder();
        QMessageBox::information(this, "Order Processed", message);
    } else {
        // Not enough stock on top shelf - STRICT CHECK
        QMessageBox::warning(this, "Insufficient Stock", 
                             QString("Not enough stock of '%1' on the top shelf to fulfill order '%2'.\n"
                                     "Available: %3, Requested: %4")
                             .arg(topProduct.name, order.name)
                             .arg(available).arg(requested));
    }

    updateTables();
}

void MainWindow::updateTables()
{
    // Update Shelf Table (LIFO representation)
    ui->tableInventory->setRowCount(0);
    const QStack<Product>& shelf = m_warehouse.getShelf();
    
    // We display the stack such that the top is visible
    for (int i = shelf.size() - 1; i >= 0; --i) {
        const Product& p = shelf.at(i);
        int row = ui->tableInventory->rowCount();
        ui->tableInventory->insertRow(row);
        ui->tableInventory->setItem(row, 0, new QTableWidgetItem(p.id));
        ui->tableInventory->setItem(row, 1, new QTableWidgetItem(p.name));
        ui->tableInventory->setItem(row, 2, new QTableWidgetItem(QString::number(p.quantity)));
        ui->tableInventory->setItem(row, 3, new QTableWidgetItem(p.location));
    }

    // Update Orders List (FIFO)
    ui->listOrders->clear();
    const QQueue<Order>& orders = m_warehouse.getOrders();
    for (const Order& order : orders) {
        ui->listOrders->addItem(QString("%1 (Qty: %2)").arg(order.name).arg(order.requestedQuantity));
    }
}

