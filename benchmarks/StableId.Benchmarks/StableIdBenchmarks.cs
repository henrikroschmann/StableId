using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Diagnosers;
using BenchmarkDotNet.Jobs;

namespace StableId.Benchmarks;

/// <summary>
/// Comprehensive benchmarks for StableId deterministic GUID generation
/// </summary>
[MemoryDiagnoser]
[SimpleJob(RuntimeMoniker.Net90)]
[CategoriesColumn]
public class StableIdBenchmarks
{
    private readonly string _shortString = "hello";
    private readonly string _mediumString = "user@example.com with some additional context";
    private readonly string _longString = new('x', 1000);
    private readonly string _veryLongString = new('y', 10000);

    private readonly object _simpleObject = new { Id = 12345, Name = "Test" };
    private readonly object _complexObject = new
    {
        Id = Guid.Parse("12345678-1234-1234-1234-123456789012"),
        User = new { Name = "John", Email = "john@example.com" },
        Items = new[] { "item1", "item2", "item3" },
        Created = DateTime.UtcNow,
        Amount = 123.45m
    };

    private readonly object[] _multipleObjects;
    private readonly string[] _multipleStrings;

    public StableIdBenchmarks()
    {
        _multipleObjects = new object[]
        {
            new { Id = 1, Name = "Object1" },
            new { Key = 2, Value = "Object2" },
            new { Identifier = 3L, Data = "Object3" }
        };

        _multipleStrings = new[] { "string1", "string2", "string3", "string4", "string5" };
    }

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Basic")]
    public Guid SingleShortString()
    {
        return DeterministicGuidGenerator.GenerateId(_shortString);
    }

    [Benchmark]
    [BenchmarkCategory("Basic")]
    public Guid SingleMediumString()
    {
        return DeterministicGuidGenerator.GenerateId(_mediumString);
    }

    [Benchmark]
    [BenchmarkCategory("Basic")]
    public Guid SingleLongString()
    {
        return DeterministicGuidGenerator.GenerateId(_longString);
    }

    [Benchmark]
    [BenchmarkCategory("Stress")]
    public Guid SingleVeryLongString()
    {
        return DeterministicGuidGenerator.GenerateId(_veryLongString);
    }

    [Benchmark]
    [BenchmarkCategory("Basic")]
    public Guid TwoStrings()
    {
        return DeterministicGuidGenerator.GenerateId("hello", "world");
    }

    [Benchmark]
    [BenchmarkCategory("Basic")]
    public Guid MultipleStrings()
    {
        return DeterministicGuidGenerator.GenerateId(_multipleStrings);
    }

    [Benchmark]
    [BenchmarkCategory("Objects")]
    public Guid SimpleObject()
    {
        return DeterministicGuidGenerator.GenerateId(_simpleObject);
    }

    [Benchmark]
    [BenchmarkCategory("Objects")]
    public Guid ComplexObject()
    {
        return DeterministicGuidGenerator.GenerateId(_complexObject);
    }

    [Benchmark]
    [BenchmarkCategory("Objects")]
    public Guid MultipleObjects()
    {
        return DeterministicGuidGenerator.GenerateId(_multipleObjects);
    }

    [Benchmark]
    [BenchmarkCategory("Mixed")]
    public Guid MixedTypes()
    {
        return DeterministicGuidGenerator.GenerateId("user", 12345, DateTime.UtcNow, 123.45m, true);
    }

    [Benchmark]
    [BenchmarkCategory("Mixed")]
    public Guid ComplexComposite()
    {
        return DeterministicGuidGenerator.GenerateId(_simpleObject, _mediumString, DateTime.UtcNow.Ticks, _multipleStrings);
    }

    [Benchmark]
    [BenchmarkCategory("Stress")]
    public Guid MaxParameters()
    {
        var parameters = new object[100];
        for (int i = 0; i < 100; i++)
        {
            parameters[i] = $"param-{i}";
        }
        return DeterministicGuidGenerator.GenerateId(parameters);
    }

    [Benchmark]
    [BenchmarkCategory("Stress")]
    public Guid LargeObjectWithReflection()
    {
        var largeObject = new
        {
            Id = Guid.NewGuid(),
            Data1 = new string('a', 1000),
            Data2 = new string('b', 1000),
            Data3 = new string('c', 1000),
            Numbers = Enumerable.Range(1, 100).ToArray(),
            Nested = new { SubId = 12345, SubData = new string('d', 500) }
        };
        return DeterministicGuidGenerator.GenerateId(largeObject);
    }
}