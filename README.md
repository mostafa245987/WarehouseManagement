# Warehouse Management System

Academic data-structures project demonstrating warehouse storage zones and order management. Includes the C++/Qt desktop GUI and original console source, plus a C# .NET 8 console application, ASP.NET Core web GUI, and standalone HTML prototype.

## Repository structure

- **cpp-qt/** — C++17, Qt Widgets, CMake; includes UI, resources, and the original standalone console source in Main project.
- **csharp/WarehouseApp.Console/** — .NET 8 console implementation.
- **csharp/WarehouseGUI/** — ASP.NET Core .NET 8 API and web UI (HTML/CSS/JS).
- **csharp/warehouse_gui.html** — standalone prototype.

## Running locally

For C++ desktop, install Qt 6 with Qt Widgets, CMake and a C++17 compiler. From cpp-qt, configure with **cmake -S . -B build**, then **cmake --build build**. Set CMAKE_PREFIX_PATH to the Qt installation if required; launch the generated WarehouseManager executable.

For C# console, install the .NET 8 SDK and run **dotnet run --project csharp/WarehouseApp.Console/WarehouseApp.Console.csproj** from the repository root.

For the C# web GUI, run **dotnet run --project csharp/WarehouseGUI/WarehouseGUI.csproj**, then open the localhost address displayed in the terminal.

The original application designs are preserved. Generated binaries, local IDE configuration, build output, and the separate training scratch project are not included.
