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
set(CMAKE_LIBRARY_OUTPUT_DIRECTORY "${OUTPUT_DIR}/release")
set(CMAKE_ARCHIVE_OUTPUT_DIRECTORY ${OUTPUT_DIR})

message(STATUS "* Archive output directory: ${CMAKE_ARCHIVE_OUTPUT_DIRECTORY}")
message(STATUS "* Library output directory: ${CMAKE_LIBRARY_OUTPUT_DIRECTORY}")

# Project Metadata Configuration
configure_file(
    "${CMAKE_CURRENT_LIST_DIR}/Utils/Config.h.in"
    "${CMAKE_CURRENT_BINARY_DIR}/Utils/Config.h"
)

set(SOURCES
  ./Utils/main.cpp
)

# Shared Library (.dll / .so)
add_library(Utils_Shared SHARED ${SOURCES})
set_target_properties(Utils_Shared PROPERTIES OUTPUT_NAME "Utils")

set_target_properties(Utils_Shared PROPERTIES
  # Enable Position Independent Code (PIC).
  # This is mandatory when building static libraries on Linux/macOS to allow them to be linked into C# .so files.
  POSITION_INDEPENDENT_CODE ON
  
  # Force the unified output directory structure to src/dist/release to eliminate path differences between Windows and Linux environments.
  ARCHIVE_OUTPUT_DIRECTORY "${OUTPUT_DIR}/release"
  ARCHIVE_OUTPUT_DIRECTORY_RELEASE "${OUTPUT_DIR}/release"
  ARCHIVE_OUTPUT_DIRECTORY_DEBUG "${OUTPUT_DIR}/debug"
)

target_include_directories(Utils_Shared PRIVATE "${CMAKE_CURRENT_BINARY_DIR}/Utils")

# Static Library (.lib / .a)
add_library(Utils_Static STATIC ${SOURCES})
set_target_properties(Utils_Static PROPERTIES OUTPUT_NAME "Utils")

set_target_properties(Utils_Static PROPERTIES
  # Enable Position Independent Code (PIC).
  # This is mandatory when building static libraries on Linux/macOS to allow them to be linked into C# .so files.
  POSITION_INDEPENDENT_CODE ON
  
  # Force the unified output directory structure to src/dist/release to eliminate path differences between Windows and Linux environments.
  ARCHIVE_OUTPUT_DIRECTORY "${OUTPUT_DIR}/release"
  ARCHIVE_OUTPUT_DIRECTORY_RELEASE "${OUTPUT_DIR}/release"
  ARCHIVE_OUTPUT_DIRECTORY_DEBUG "${OUTPUT_DIR}/debug"
)

target_include_directories(Utils_Static PRIVATE "${CMAKE_CURRENT_BINARY_DIR}/Utils")
