#ifndef MAINWINDOW_H
#define MAINWINDOW_H

#include <QMainWindow>
#include "WarehouseManager.h"

QT_BEGIN_NAMESPACE
namespace Ui { class MainWindow; }
QT_END_NAMESPACE

class MainWindow : public QMainWindow
{
    Q_OBJECT

public:
    MainWindow(QWidget *parent = nullptr);
    ~MainWindow();

private slots:
    // Navigation functions (to switch between views)
    void showAddProductView();
    void showInventoryView();

    // Logic to add a product to the warehouse list
    void addProduct();

    // Logic for Orders
    void addOrder();
    void processNextOrder();
    void updateTables();

    // Logic to switch between Light and Dark mode
    void toggleTheme();

    // Edit and Delete logic
    void onEditProduct();
    void onDeleteProduct();
    void onUpdateProduct();

private:
    Ui::MainWindow *ui;
    WarehouseManager m_warehouse; // Core logic integration
    bool m_isDarkMode = false; // Track current theme
    int m_editingRow = -1;     // Track which row is being edited (-1 means not editing)
};
#endif // MAINWINDOW_H
