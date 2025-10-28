using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

namespace StableId.Benchmarks;

/// <summary>
/// Thread safety and concurrency benchmarks
/// </summary>
[MemoryDiagnoser]
[SimpleJob(RuntimeMoniker.Net90)]
[CategoriesColumn]
public class ConcurrencyBenchmarks
{
    private readonly string[] _testInputs;

    public ConcurrencyBenchmarks()
    {
        _testInputs = Enumerable.Range(0, 1000).Select(i => $"concurrent-test-{i}").ToArray();
    }

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Concurrency")]
    public Guid[] SequentialGeneration()
    {
        var results = new Guid[_testInputs.Length];
        for (int i = 0; i < _testInputs.Length; i++)
        {
            results[i] = DeterministicGuidGenerator.GenerateId(_testInputs[i]);
        }
        return results;
    }

    [Benchmark]
    [BenchmarkCategory("Concurrency")]
    public async Task<Guid[]> ParallelGeneration()
    {
        var tasks = _testInputs.Select(input => Task.Run(() => DeterministicGuidGenerator.GenerateId(input))).ToArray();
        return await Task.WhenAll(tasks);
    }

    [Benchmark]
    [BenchmarkCategory("Concurrency")]
    public Guid[] ParallelForGeneration()
    {
        var results = new Guid[_testInputs.Length];

        Parallel.For(0, _testInputs.Length, i =>
        {
            results[i] = DeterministicGuidGenerator.GenerateId(_testInputs[i]);
        });

        return results;
    }
}