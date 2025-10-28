using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;
using System.Text;

namespace StableId.Benchmarks;

/// <summary>
/// Comparison benchmarks against common alternatives
/// </summary>
[MemoryDiagnoser]
[SimpleJob(RuntimeMoniker.Net90)]
[CategoriesColumn]
public class ComparisonBenchmarks
{
    private readonly string _testString = "test@example.com";

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Comparison")]
    public Guid StableId_GenerateId()
    {
        return DeterministicGuidGenerator.GenerateId(_testString);
    }

    [Benchmark]
    [BenchmarkCategory("Comparison")]
    public Guid StandardGuid_NewGuid()
    {
        // Not deterministic, but shows baseline GUID generation performance
        return Guid.NewGuid();
    }

    [Benchmark]
    [BenchmarkCategory("Comparison")]
    public Guid Manual_SHA256_Implementation()
    {
        // Manual implementation for comparison
        using var sha256 = System.Security.Cryptography.SHA256.Create();
        var inputBytes = Encoding.UTF8.GetBytes(_testString);
        var hashBytes = sha256.ComputeHash(inputBytes);

        var guidBytes = new byte[16];
        Array.Copy(hashBytes, guidBytes, 16);

        // Set version and variant bits
        guidBytes[6] = (byte)((guidBytes[6] & 0x0F) | 0x50);
        guidBytes[8] = (byte)((guidBytes[8] & 0x3F) | 0x80);

        return new Guid(guidBytes);
    }

    [Benchmark]
    [BenchmarkCategory("Comparison")]
    public int StringHashCode()
    {
        // Standard string hash code for comparison
        return _testString.GetHashCode();
    }
}