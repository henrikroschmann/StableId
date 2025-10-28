using StableId.Examples.Domain;

namespace StableId.Examples;

/// <summary>
/// Demonstrates fuzzy matching: same cat produces same ID across different systems
/// even when different properties are available or formatted differently.
/// </summary>
public static class CatIdentityExample
{
    public static void RunExample()
    {
        Console.WriteLine("\n🐱 Cat Identity Purry Matching Example");
        Console.WriteLine(new string('=', 70));

        var service = new CatIdentityService();

        // Scenario: Same cat scanned by 4 different systems
        // Each system has different data, different formats, but it's the SAME cat

        // System 1: Veterinary clinic (has microchip, different format with dashes)
        var vetRecord = new VetRecord
        {
            MicrochipId = "982-000123-456789", // Format with dashes
            BreedName = "persian", // lowercase
            ColorPattern = "WHITE", // uppercase
        };

        // System 2: Cat show registration (has microchip, different format without dashes)
        var showRecord = new ShowRecord
        {
            MicrochipId = "982000123456789", // Format without dashes
            BreedName = "Persian", // Title case
            ColorPattern = "White", // Title case
        };

        // System 3: Adoption agency (has microchip, with spaces)
        var adoptionRecord = new AdoptionRecord
        {
            MicrochipId = "982 000 123 456789", // Format with spaces
            BreedName = "PERSIAN", // UPPERCASE
            ColorPattern = "white", // lowercase
        };

        // System 4: DNA testing lab (NO microchip, only DNA profile)
        var dnaRecord = new DnaTestRecord
        {
            DnaProfile = "ATCG-PERSIAN-MARKER-XYZ",
            BreedName = "Persian Cat",
            ColorPattern = "Pure White",
        };

        Console.WriteLine(
            "\n✅ Generating IDs using CatIdentityService (AUTOMATIC FUZZY MATCHING):\n"
        );

        // Generate fingerprints - service automatically normalizes and selects primary key
        var vetId = service.GenerateFingerprint(vetRecord);
        var showId = service.GenerateFingerprint(showRecord);
        var adoptionId = service.GenerateFingerprint(adoptionRecord);
        var dnaId = service.GenerateFingerprint(dnaRecord);

        Console.WriteLine($"Vet System:      {vetId}");
        Console.WriteLine($"Show System:     {showId}");
        Console.WriteLine($"Adoption System: {adoptionId}");
        Console.WriteLine($"DNA Lab System:  {dnaId}");

        // Verify: First three should be SAME (same microchip), DNA different (no microchip)
        Console.WriteLine("\n📊 Fuzzy Matching Results:");
        var microchipMatch = vetId == showId && showId == adoptionId;
        Console.WriteLine($"   Vet == Show == Adoption? {microchipMatch} ✅");
        Console.WriteLine($"   (Same microchip despite different formats)");
        Console.WriteLine($"   DNA different (no microchip)? {dnaId != vetId} ✅");

        Console.WriteLine("\n🔍 How it works:");
        Console.WriteLine("   1. Service extracts identity from each system");
        Console.WriteLine(
            "   2. Automatic normalization (removes dashes, spaces, case-insensitive)"
        );
        Console.WriteLine("   3. Primary key selection (microchip > DNA > registration > breed)");
        Console.WriteLine("   4. Same primary key = same GUID, regardless of other properties");

        Console.WriteLine("\n🎯 Key Benefits:");
        Console.WriteLine("   ✓ No database needed to track identity");
        Console.WriteLine("   ✓ Works across different systems with partial data");
        Console.WriteLine("   ✓ Automatic normalization handles formatting differences");
        Console.WriteLine("   ✓ Priority-based selection ensures consistency");
        Console.WriteLine("   ✓ Same cat = same ID, even years later");

        // Show a different cat produces a different ID
        Console.WriteLine("\n🐈 Different Cat Test:");
        var differentCat = new VetRecord
        {
            MicrochipId = "982-999888-777666", // Different microchip
            BreedName = "Siamese",
            ColorPattern = "Seal Point",
        };

        var differentId = service.GenerateFingerprint(differentCat);
        Console.WriteLine($"   Siamese Cat ID: {differentId}");
        Console.WriteLine($"   Different from Persian? {differentId != vetId} ✅");
    }

    // Different systems have different record structures

    private class VetRecord
    {
        public string? MicrochipId { get; init; }
        public string? BreedName { get; init; }
        public string? ColorPattern { get; init; }
    }

    private class ShowRecord
    {
        public string? MicrochipId { get; init; }
        public string? BreedName { get; init; }
        public string? ColorPattern { get; init; }
        public DateOnly RegistrationDate { get; init; }
    }

    private class AdoptionRecord
    {
        public string? MicrochipId { get; init; }
        public string? BreedName { get; init; }
        public string? ColorPattern { get; init; }
        public int Age { get; init; }
    }

    private class DnaTestRecord
    {
        public string? DnaProfile { get; init; }
        public string? BreedName { get; init; }
        public string? ColorPattern { get; init; }
        public decimal Confidence { get; init; }
    }
}
