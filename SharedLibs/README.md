# SharedLibs

This project contains shared libraries and utilities used across CustomMacroExtension plugins.

## Purpose

Provide common functionality that can be shared between multiple macro plugins:
- Helper classes
- Utility functions
- Common data structures
- Shared constants

## Usage

Reference this project from your macro plugins to access shared functionality.

## Development

Add common code that multiple plugins need to this project to avoid duplication.

## Building

Build in **Release | x64** configuration. This project produces a support library that other plugins can reference.
