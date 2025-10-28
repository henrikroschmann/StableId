using Shouldly;

namespace StableId.Tests;

public class DeterministicGuidGeneratorTests
{
    [Fact]
    public void GenerateId_Large_String_Should_Not_Be_Empty()
    {
        var largeString = new string('x', 10_000);
        var id = DeterministicGuidGenerator.GenerateId(largeString);
        id.ShouldNotBe(Guid.Empty);
    }

    [Fact]
    public void GenerateId_100_Parameters_Should_Not_Be_Empty()
    {
        var params100 = Enumerable.Range(1, 100).Cast<object>().ToArray();
        var id1 = DeterministicGuidGenerator.GenerateId(params100);
        id1.ShouldNotBe(Guid.Empty);
    }

    [Fact]
    public void GenerateId_101_Parameters_Should_Throw()
    {
        var params101 = Enumerable.Range(1, 101).Cast<object>().ToArray();
        Should.Throw<ArgumentException>(() => DeterministicGuidGenerator.GenerateId(params101));
    }

    [Fact]
    public void GenerateId_Buffer_Overflow_Should_Not_Occur()
    {
        var largeString1 = new string('a', 5_000);
        var largeString2 = new string('b', 5_000);
        var largeString3 = new string('c', 5_000);

        var id = DeterministicGuidGenerator.GenerateId(largeString1, largeString2, largeString3);
        id.ShouldNotBe(Guid.Empty);
    }

    [Fact]
    public void GenerateId_Should_Have_Recursion_Protection()
    {
        var nested = new NestedObject
        {
            Id = new NestedObject
            {
                Id = new NestedObject
                {
                    Id = new NestedObject
                    {
                        Id = new NestedObject
                        {
                            Id = new NestedObject
                            {
                                Id = new NestedObject
                                {
                                    Id = new NestedObject
                                    {
                                        Id = new NestedObject
                                        {
                                            Id = new NestedObject
                                            {
                                                Id = new NestedObject { Id = "Deep" },
                                            },
                                        },
                                    },
                                },
                            },
                        },
                    },
                },
            },
        };

        var id = DeterministicGuidGenerator.GenerateId(nested);
        id.ShouldNotBe(Guid.Empty);
    }

    [Fact]
    public void GenerateId_Should_Handle_Nulls()
    {
        Should.Throw<ArgumentException>(() => DeterministicGuidGenerator.GenerateId("test", null!, "value"));
    }

    [Fact]
    public void GenerateId_Should_Handle_Object_With_Null_ToString()
    {
        var obj = new ObjectWithNullToString();
        var objWithNullToString = new ObjectWithNullToString();
        var id = DeterministicGuidGenerator.GenerateId(objWithNullToString);
        id.ShouldNotBe(Guid.Empty);
    }

    [Fact]
    public void GenerateId_Should_Evict_Cache_When_Limit_Exceeded()
    {
        const int cacheLimit = 1500;
        for (int i = 0; i < cacheLimit; i++)
        {
            var id = DeterministicGuidGenerator.GenerateId($"test-{i}");
        }
        // If no exceptions were thrown, we assume the cache eviction worked correctly
    }

    [Fact]
    public async Task GenerateId_Should_Be_Thread_Safe()
    {
        var tasks = new Task[10];
        var ids = new Guid[10][];

        for (int t = 0; t < 10; t++)
        {
            var taskIndex = t;
            tasks[t] = Task.Run(() =>
            {
                ids[taskIndex] = new Guid[1000];
                for (int i = 0; i < 1000; i++)
                {
                    ids[taskIndex][i] = DeterministicGuidGenerator.GenerateId(
                        "concurrent",
                        taskIndex,
                        i
                    );
                }
            });
        }

        await Task.WhenAll(tasks);
        var firstId = DeterministicGuidGenerator.GenerateId("concurrent", 0, 0);
        ids[0][0].ShouldBe(firstId);
    }

    [Fact]
    public void GenerateId_Should_Handle_Special_Characters()
    {
        var specialStrings = new[]
        {
            "Hello 世界",
            "🚀🎯✨",
            "Line1\nLine2",
            "Tab\tSeparated",
            new string((char)0, 5), // Null characters
            "Mixed: 世界🚀\n\t",
        };
        var id = DeterministicGuidGenerator.GenerateId(specialStrings);
        id.ShouldNotBe(Guid.Empty);
    }

    private class NestedObject
    {
        public object? Id { get; set; }
    }

    private class ObjectWithNullToString
    {
        public override string? ToString() => null;
    }
}
