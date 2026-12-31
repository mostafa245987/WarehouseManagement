cmake_minimum_required(VERSION 3.16)

project(WarehouseManager VERSION 0.1 LANGUAGES CXX)

set(CMAKE_AUTOUIC ON)
set(CMAKE_AUTOMOC ON)
set(CMAKE_AUTORCC ON)

set(CMAKE_CXX_STANDARD 17)
set(CMAKE_CXX_STANDARD_REQUIRED ON)

find_package(QT NAMES Qt6 Qt5 REQUIRED COMPONENTS Widgets)
find_package(Qt${QT_VERSION_MAJOR} REQUIRED COMPONENTS Widgets)

set(PROJECT_SOURCES
        main.cpp
        mainwindow.cpp
        mainwindow.h
        WarehouseManager.h
        mainwindow.ui
        resources.qrc
)

if(${QT_VERSION_MAJOR} GREATER_EQUAL 6)
    qt_add_executable(WarehouseManager
        MANUAL_FINALIZATION
        ${PROJECT_SOURCES}
    )
# For Qt 6, you can also use qt_add_qml_module if you're using QML
else()
    if(ANDROID)
        add_library(WarehouseManager SHARED
            ${PROJECT_SOURCES}
        )
    else()
        add_executable(WarehouseManager
            ${PROJECT_SOURCES}
        )
    endif()
endif()

target_link_libraries(WarehouseManager PRIVATE Qt${QT_VERSION_MAJOR}::Widgets)

# Qt for Windows deployment
if(WIN32 AND NOT APPLE)
    set_target_properties(WarehouseManager PROPERTIES
        WIN32_EXECUTABLE ON
    )
endif()

install(TARGETS WarehouseManager
    BUNDLE DESTINATION .
    RUNTIME DESTINATION ${CMAKE_INSTALL_BINDIR}
)

qt_finalize_executable(WarehouseManager)
