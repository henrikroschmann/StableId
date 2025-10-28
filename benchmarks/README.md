# StableId Benchmarks

This project contains comprehensive performance benchmarks for the StableId library using BenchmarkDotNet.

## Benchmark Suites

### 1. Core Performance Benchmarks (`StableIdBenchmarks`)
Tests fundamental GUID generation performance across different scenarios:

- **Basic Operations**: Short, medium, and long string inputs
- **Object Handling**: Simple and complex objects with ID extraction
- **Mixed Types**: Various parameter types in single call
- **Stress Tests**: Maximum parameters (100), very large strings (10K chars)

### 2. Comparison Benchmarks (`ComparisonBenchmarks`)
Compares StableId against alternatives:

- **StableId vs Guid.NewGuid()**: Performance comparison (non-deterministic)
- **Manual SHA-256**: Raw implementation without optimizations
- **String.GetHashCode()**: Basic hash code generation

### 3. Concurrency Benchmarks (`ConcurrencyBenchmarks`)
Tests thread safety and parallel execution:

- **Sequential Generation**: Baseline single-threaded performance
- **Parallel Tasks**: Async Task-based parallel execution
- **Parallel.For**: Parallel loop execution

### 4. Memory Benchmarks (`MemoryBenchmarks`)
Tests memory allocation patterns with varying parameters:

- **Variable String Lengths**: 10, 100, 1K, 10K characters
- **Variable Parameter Counts**: 1, 10, 50, 100 parameters
- **Memory Allocation Analysis**: Heap allocations and GC pressure

## Running Benchmarks

### Prerequisites
- .NET 9.0 SDK
- Windows, macOS, or Linux
- Administrator/root privileges (recommended for accurate measurements)

### Basic Usage

```bash
# Navigate to benchmark directory
cd benchmarks/StableId.Benchmarks

# Run all benchmarks (default)
dotnet run -c Release

# Run specific benchmark suite
dotnet run -c Release -- core
dotnet run -c Release -- comparison
dotnet run -c Release -- concurrency
dotnet run -c Release -- memory
```

### Command Options

- `all` or no argument - Run all benchmark suites
- `core` or `performance` - Core performance benchmarks only
- `comparison` or `compare` - Comparison benchmarks only
- `concurrency` or `thread` - Concurrency benchmarks only
- `memory` or `allocation` - Memory allocation benchmarks only

## Expected Results

### Performance Targets

Based on typical hardware (modern CPU, adequate RAM):

| Scenario | Expected Performance | Memory |
|----------|---------------------|--------|
| Short String (5 chars) | 100K+ ops/sec | < 1KB |
| Medium String (50 chars) | 80K+ ops/sec | < 2KB |
| Long String (1K chars) | 50K+ ops/sec | < 5KB |
| Simple Object | 90K+ ops/sec | < 2KB |
| Complex Object | 70K+ ops/sec | < 10KB |
| Max Parameters (100) | 30K+ ops/sec | < 50KB |

### Memory Efficiency

- **Stack Allocation**: Small buffers (≤1KB) use `stackalloc`
- **Array Pooling**: Larger buffers use `ArrayPool<byte>.Shared`
- **Cached Reflection**: Property lookups cached after first access
- **Bounded Cache**: Maximum 1000 cached property lookups

## Interpreting Results

### Key Metrics

1. **Mean/Median**: Average execution time per operation
2. **Allocated**: Total heap memory allocated per operation
3. **Gen0/Gen1**: Garbage collection pressure
4. **Ratio**: Performance relative to baseline

### What to Look For

- ✅ **Low allocation**: Most operations should show 0-1KB allocation
- ✅ **Consistent performance**: Similar operations should have similar timings
- ✅ **Scale efficiency**: Performance should degrade gracefully with input size
- ✅ **Thread safety**: Concurrent operations should not show race conditions

### Red Flags

- ❌ **High allocation**: >10KB per simple operation
- ❌ **High GC pressure**: Frequent Gen0/Gen1 collections
- ❌ **Inconsistent timing**: High standard deviation
- ❌ **Memory leaks**: Increasing allocation over time

## Configuration

The benchmarks use the following BenchmarkDotNet configuration:

- **Job**: SimpleJob with .NET 9.0 runtime
- **Memory Diagnoser**: Tracks heap allocations and GC
- **Categories**: Groups related benchmarks together
- **Baseline**: Shortest string benchmark used as performance baseline

## Hardware Considerations

Performance results vary significantly based on:

- **CPU**: Single-core performance affects sequential operations
- **Memory**: Available RAM affects large buffer operations  
- **Storage**: SSD vs HDD affects benchmark startup time
- **Thermal**: CPU throttling can affect sustained performance

## CI/CD Integration

For automated performance regression testing:

```bash
# Run benchmarks with machine-readable output
dotnet run -c Release -- core --exporters json
```

Results can be parsed and compared against baseline measurements to detect performance regressions.

## Troubleshooting

### Common Issues

1. **Insufficient Privileges**: Run as administrator/root for accurate timing
2. **Background Processes**: Close unnecessary applications during benchmarking
3. **Thermal Throttling**: Ensure adequate cooling for sustained tests
4. **Debug Mode**: Always use Release configuration (`-c Release`)

### Getting Help

- Check BenchmarkDotNet documentation for configuration options
- Review StableId source code for implementation details
- File issues on GitHub for benchmark-specific problems

---

*Benchmarks provide valuable performance insights but should be interpreted in context of your specific use case and hardware configuration.*