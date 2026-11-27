cmake_minimum_required(VERSION 3.15.0)
project(Utils VERSION 1.0.0 LANGUAGES CXX)

set(CMAKE_CXX_STANDARD 23)
set(CMAKE_CXX_STANDARD_REQUIRED ON)
set(CMAKE_CXX_EXTENSIONS OFF) 
message(STATUS "* '${CMAKE_CXX_COMPILER}' / 'C++ REQUIRED ${CMAKE_CXX_STANDARD}' / 'STANDARD_REQUIRED ${CMAKE_CXX_STANDARD_REQUIRED}' / 'C++ EXTENSIONS ${CMAKE_CXX_EXTENSIONS}'")

# set(BUILD_SHARED_LIBS ON)
# message(STATUS "* Build shared libraries: ${BUILD_SHARED_LIBS}")

# Use /MT runtime library instead of /MD (Multi-threaded DLL) for static linking.
# Use self-contained runtime library instead of relying on system runtimes.
set(CMAKE_MSVC_RUNTIME_LIBRARY "MultiThreaded$<$<CONFIG:Debug>:Debug>")

# Output
set(OUTPUT_DIR "${CMAKE_CURRENT_LIST_DIR}/src/dist")

set(CMAKE_RUNTIME_OUTPUT_DIRECTORY ${OUTPUT_DIR})
set(CMAKE_LIBRARY_OUTPUT_DIRECTORY ${OUTPUT_DIR})
set(CMAKE_ARCHIVE_OUTPUT_DIRECTORY ${OUTPUT_DIR})

message(STATUS "* Archive output directory: ${CMAKE_LIBRARY_OUTPUT_DIRECTORY}")

# Project Metadata Configuration
configure_file(
    "${CMAKE_CURRENT_LIST_DIR}/Utils/Config.h.in"
    "${CMAKE_CURRENT_BINARY_DIR}/Utils/Config.h"
)

# Configuration for Debug build within a ConsoleApplication context
# add_library(Utils SHARED ./Utils/main.cpp)

# Define the static library target for release builds
add_library(Utils STATIC ./Utils/main.cpp)

# 
set_target_properties(Utils PROPERTIES
    # Enable Position Independent Code (PIC).
    # This is mandatory when building static libraries on Linux/macOS to allow them to be linked into C# .so files.
    POSITION_INDEPENDENT_CODE ON
    
    # Force the unified output directory structure to src/dist/release to eliminate path differences between Windows and Linux environments.
    ARCHIVE_OUTPUT_DIRECTORY "${OUTPUT_DIR}/release"
    ARCHIVE_OUTPUT_DIRECTORY_RELEASE "${OUTPUT_DIR}/release"
    ARCHIVE_OUTPUT_DIRECTORY_DEBUG "${OUTPUT_DIR}/debug"
)

target_include_directories(Utils PRIVATE "${CMAKE_CURRENT_BINARY_DIR}/Utils")
