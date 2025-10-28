using BenchmarkDotNet.Running;

namespace StableId.Benchmarks;

/// <summary>
/// StableId Benchmark Runner
/// </summary>
public class Program
{
    public static void Main(string[] args)
    {
        // Run all benchmark suites
        if (args.Length == 0 || args[0] == "all")
        {
            Console.WriteLine("🚀 Running all StableId benchmarks...\n");
            
            Console.WriteLine("📊 Core Performance Benchmarks");
            BenchmarkRunner.Run<StableIdBenchmarks>();
            
            Console.WriteLine("\n⚖️ Comparison Benchmarks");
            BenchmarkRunner.Run<ComparisonBenchmarks>();
            
            Console.WriteLine("\n🔀 Concurrency Benchmarks");
            BenchmarkRunner.Run<ConcurrencyBenchmarks>();
            
            Console.WriteLine("\n🧠 Memory Benchmarks");
            BenchmarkRunner.Run<MemoryBenchmarks>();
        }
        else
        {
            switch (args[0].ToLowerInvariant())
            {
                case "core":
                case "performance":
                    BenchmarkRunner.Run<StableIdBenchmarks>();
                    break;
                    
                case "comparison":
                case "compare":
                    BenchmarkRunner.Run<ComparisonBenchmarks>();
                    break;
                    
                case "concurrency":
                case "thread":
                    BenchmarkRunner.Run<ConcurrencyBenchmarks>();
                    break;
                    
                case "memory":
                case "allocation":
                    BenchmarkRunner.Run<MemoryBenchmarks>();
                    break;
                    
                default:
                    Console.WriteLine("Usage: dotnet run [all|core|comparison|concurrency|memory]");
                    Console.WriteLine();
                    Console.WriteLine("Available benchmark suites:");
                    Console.WriteLine("  all         - Run all benchmark suites (default)");
                    Console.WriteLine("  core        - Core performance benchmarks");
                    Console.WriteLine("  comparison  - Comparison with alternatives");
                    Console.WriteLine("  concurrency - Thread safety and parallel execution");
                    Console.WriteLine("  memory      - Memory allocation patterns");
                    break;
            }
        }
    }
}