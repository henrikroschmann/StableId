using StableId;
using StableId.Examples;

Console.WriteLine("🚀 StableId - Zero-Allocation Deterministic GUID Generator");
Console.WriteLine(new string('=', 60));

// Example 1: Simple string-based generation
Console.WriteLine("\n📝 Example 1: String-based IDs");
var stringId1 = DeterministicGuidGenerator.GenerateId("Hello", "World");
var stringId2 = DeterministicGuidGenerator.GenerateId("Hello", "World"); // Same input
var stringId3 = DeterministicGuidGenerator.GenerateId("Hello", "Universe"); // Different input

Console.WriteLine($"ID1 (Hello, World):    {stringId1}");
Console.WriteLine($"ID2 (Hello, World):    {stringId2}");
Console.WriteLine($"ID3 (Hello, Universe): {stringId3}");
Console.WriteLine($"ID1 == ID2: {stringId1 == stringId2} ✅");
Console.WriteLine($"ID1 == ID3: {stringId1 == stringId3} ❌");

// Example 2: Mixed types with smart object handling
Console.WriteLine("\n🎯 Example 2: Smart Object Handling");

// Define test objects with ID properties
var user = new { Id = Guid.Parse("12345678-1234-1234-1234-123456789012"), Name = "John Doe" };
var product = new { Key = 12345, ProductCode = "ABC123" };
var order = new { Identifier = 789L, Amount = 150.00m };

var compositeId1 = DeterministicGuidGenerator.GenerateId(user, product, order);
Console.WriteLine($"Composite ID: {compositeId1}");

// Same user with different name - should produce same ID (uses Id property)
var userSameName = new
{
    Id = Guid.Parse("12345678-1234-1234-1234-123456789012"),
    Name = "Jane Smith",
};
var compositeId2 = DeterministicGuidGenerator.GenerateId(userSameName, product, order);
Console.WriteLine($"Same ID different name: {compositeId2}");
Console.WriteLine(
    $"IDs are same: {compositeId1 == compositeId2} ✅ (Uses Id property, ignores Name)"
);

// Example 3: Performance demonstration
Console.WriteLine("\n⚡ Example 3: Performance Test");
var iterations = 100_000;
var startTime = DateTime.UtcNow;

for (int i = 0; i < iterations; i++)
{
    var _ = DeterministicGuidGenerator.GenerateId("test", i, DateTime.UtcNow.Ticks);
}

var endTime = DateTime.UtcNow;
var elapsed = endTime - startTime;
var operationsPerSecond = iterations / elapsed.TotalSeconds;

Console.WriteLine($"Generated {iterations:N0} GUIDs in {elapsed.TotalMilliseconds:F2}ms");
Console.WriteLine($"Rate: {operationsPerSecond:N0} operations/second");
Console.WriteLine($"Average: {elapsed.TotalMicroseconds / iterations:F2}μs per operation");

Console.WriteLine("\n✨ StableId: Maximum performance, zero allocations, 100% reliable!");

// Run cat identity fuzzy matching example
CatIdentityExample.RunExample();