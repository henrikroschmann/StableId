using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

namespace StableId.Benchmarks;

/// <summary>
/// Memory allocation and performance stress tests
/// </summary>
[MemoryDiagnoser]
[SimpleJob(RuntimeMoniker.Net90)]
[CategoriesColumn]
public class MemoryBenchmarks
{
    [Params(10, 100, 1000, 10000)]
    public int StringLength { get; set; }

    [Params(1, 10, 50, 100)]
    public int ParameterCount { get; set; }

    private string[] _parameters = null!;

    [GlobalSetup]
    public void Setup()
    {
        _parameters = new string[ParameterCount];
        for (int i = 0; i < ParameterCount; i++)
        {
            _parameters[i] = new string('x', StringLength);
        }
    }

    [Benchmark]
    [BenchmarkCategory("Memory")]
    public Guid GenerateWithVariableInputs()
    {
        return DeterministicGuidGenerator.GenerateId(_parameters);
    }

    [Benchmark]
    [BenchmarkCategory("Memory")]
    public Guid GenerateWithSingleLargeString()
    {
        var largeString = new string('y', StringLength);
        return DeterministicGuidGenerator.GenerateId(largeString);
    }
}