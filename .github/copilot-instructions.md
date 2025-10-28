# Copilot Instructions for StableId

## Project Overview

StableId is a **Zero-Allocation, High-Performance Deterministic GUID Generator for .NET**. This library is designed to generate stable, deterministic GUIDs with exceptional performance characteristics and no heap allocations.

### Use Cases
- Generating consistent GUIDs for the same input across different systems
- High-throughput scenarios requiring millions of GUID generations per second
- Memory-constrained environments where allocation overhead must be minimized
- Testing scenarios requiring reproducible GUID values
- Distributed systems requiring deterministic ID generation

## Key Principles

### Performance First
- **Zero-allocation**: All code must avoid heap allocations wherever possible
- **High-performance**: Optimize for speed and minimal CPU cycles
- Use `Span<T>` and `ReadOnlySpan<T>` for memory-efficient operations
- Prefer stack allocation over heap allocation
- Benchmark critical paths to ensure performance targets are met

### Deterministic Behavior
- GUID generation must be deterministic given the same input
- Ensure reproducible results across different runs
- Maintain consistency across different platforms and .NET versions

## Coding Standards

### .NET Best Practices
- Target .NET 6.0 or later (current: check project files for specific version)
- Use latest C# language features appropriately (pattern matching, records, etc.)
- Follow Microsoft's .NET coding conventions
- Implement proper XML documentation for public APIs
- Use nullable reference types to prevent null reference exceptions

### Code Quality
- Write clean, readable, and maintainable code
- Keep methods focused and single-purpose
- Use meaningful variable and method names
- Avoid unnecessary complexity
- Follow SOLID principles

### Performance Considerations
- Use `stackalloc` for small, temporary buffers
- Leverage `Span<T>` and `Memory<T>` for zero-copy operations
- Avoid boxing value types
- Minimize LINQ usage in hot paths (prefer explicit loops)
- Use `AggressiveInlining` for small, frequently-called methods
- Consider `ref` and `in` parameters to avoid copying structs

## Testing Requirements

### Unit Tests
- All public APIs must have comprehensive unit tests
- Test edge cases and boundary conditions
- Verify deterministic behavior with reproducible test cases
- Follow existing test framework patterns in the project (check test project dependencies)

### Performance Tests
- Include benchmark tests for critical operations
- Use BenchmarkDotNet for accurate performance measurements
- Verify zero-allocation claims with memory profiling
- Document performance characteristics and targets

### Test Organization
- Keep tests close to the code they test
- Use descriptive test method names that explain the scenario
- Follow Arrange-Act-Assert pattern
- Mock external dependencies appropriately

## Building and Dependencies

### Build Process
- Use standard .NET build tools (`dotnet build`, `dotnet test`)
- Ensure the project builds cleanly with no warnings
- Support CI/CD pipelines
- Maintain compatibility with both Visual Studio and command-line builds

### Dependencies
- Minimize external dependencies
- Prefer BCL (Base Class Library) types and methods
- Document why each dependency is necessary
- Keep dependencies up-to-date and secure

## Documentation

### Code Documentation
- Use XML documentation comments for all public APIs
- Include `<summary>`, `<param>`, `<returns>`, and `<exception>` tags
- Provide usage examples in documentation
- Document performance characteristics and limitations

### README and Guides
- Keep README.md up-to-date with current features
- Include quick start examples
- Document performance benchmarks
- Provide migration guides for breaking changes

## Security and Safety

### Memory Safety
- Validate input parameters
- Check buffer bounds before operations
- Handle edge cases gracefully
- Use defensive programming techniques

### Thread Safety
- Document thread-safety guarantees
- Use appropriate synchronization primitives if needed
- Prefer lock-free algorithms where possible
- Test concurrent scenarios

## Version Control

### Commit Messages
- Write clear, descriptive commit messages
- Use conventional commits format when appropriate
- Reference issues in commits when applicable

### Pull Requests
- Keep changes focused and atomic
- Include tests with code changes
- Update documentation as needed
- Ensure CI passes before merging

## Additional Guidelines

- Write correct code first, then optimize for performance with measurements
- Always measure before and after optimizing to verify improvements
- Maintain code clarity even in performance-critical sections (use comments when needed)
- Write code that is easy to debug and maintain
- Consider backward compatibility for public APIs
- Follow semantic versioning principles
