namespace StableId.Examples.Domain;

/// <summary>
/// Value Object representing the canonical identity of a cat.
/// Contains only the minimal, stable properties needed for deterministic identification.
/// </summary>
public sealed record CatIdentity
{
    // Priority 1: Physical identifiers (most stable)
    public string? MicrochipId { get; init; }
    public string? DnaProfile { get; init; }

    // Priority 2: Registration identifiers
    public string? RegistrationNumber { get; init; }
    public string? PedigreeId { get; init; }

    // Priority 3: Physical characteristics (less stable, but useful)
    public string? BreedName { get; init; }
    public string? ColorPattern { get; init; }
    public DateOnly? DateOfBirth { get; init; }

    private CatIdentity() { }

    /// <summary>
    /// Creates a CatIdentity from available properties.
    /// Validates that at least one identifier is present (priority-based fallback).
    /// </summary>
    public static CatIdentity Create(
        string? microchipId = null,
        string? dnaProfile = null,
        string? registrationNumber = null,
        string? pedigreeId = null,
        string? breedName = null,
        string? colorPattern = null,
        DateOnly? dateOfBirth = null
    )
    {
        // Normalize properties
        var identity = new CatIdentity
        {
            MicrochipId = NormalizeIdentifier(microchipId),
            DnaProfile = NormalizeIdentifier(dnaProfile),
            RegistrationNumber = NormalizeIdentifier(registrationNumber),
            PedigreeId = NormalizeIdentifier(pedigreeId),
            BreedName = NormalizeBreedName(breedName),
            ColorPattern = NormalizeColorPattern(colorPattern),
            DateOfBirth = dateOfBirth,
        };

        // Validate that we have at least one identifier (allows fallback to secondary/tertiary)
        if (
            string.IsNullOrWhiteSpace(identity.MicrochipId)
            && string.IsNullOrWhiteSpace(identity.DnaProfile)
            && string.IsNullOrWhiteSpace(identity.RegistrationNumber)
            && string.IsNullOrWhiteSpace(identity.PedigreeId)
            && string.IsNullOrWhiteSpace(identity.BreedName)
        )
        {
            throw new InvalidOperationException(
                "CatIdentity requires at least one identifying property"
            );
        }

        return identity;
    }

    /// <summary>
    /// Returns the PRIMARY KEY for deterministic ID generation.
    /// Uses highest priority available identifier to ensure consistency across systems.
    /// </summary>
    public object GetPrimaryKey()
    {
        // Use the highest priority identifier available
        // This ensures all systems with the same primary identifier produce the same GUID

        if (!string.IsNullOrWhiteSpace(MicrochipId))
            return $"CHIP:{MicrochipId}";

        if (!string.IsNullOrWhiteSpace(DnaProfile))
            return $"DNA:{DnaProfile}";

        if (!string.IsNullOrWhiteSpace(RegistrationNumber))
            return $"REG:{RegistrationNumber}";

        if (!string.IsNullOrWhiteSpace(PedigreeId))
            return $"PED:{PedigreeId}";

        // Fallback to composite of breed characteristics (less reliable)
        var fallbackParts = new List<string>();

        if (!string.IsNullOrWhiteSpace(BreedName))
            fallbackParts.Add($"BREED:{BreedName}");

        if (!string.IsNullOrWhiteSpace(ColorPattern))
            fallbackParts.Add($"COLOR:{ColorPattern}");

        if (DateOfBirth.HasValue)
            fallbackParts.Add($"DOB:{DateOfBirth.Value:yyyy-MM-dd}");

        if (fallbackParts.Count > 0)
            return string.Join("|", fallbackParts);

        throw new InvalidOperationException("No valid identifier available for primary key");
    }

    /// <summary>
    /// Returns ordered canonical properties for deterministic ID generation.
    /// Uses ALL available properties to ensure same cat produces same ID.
    /// </summary>
    public IReadOnlyList<object> GetCanonicalProperties()
    {
        var properties = new List<object>();

        // Always include all available properties in consistent order
        // Priority 1: Physical identifiers (most reliable)
        if (!string.IsNullOrWhiteSpace(MicrochipId))
            properties.Add($"CHIP:{MicrochipId}");

        if (!string.IsNullOrWhiteSpace(DnaProfile))
            properties.Add($"DNA:{DnaProfile}");

        // Priority 2: Registration identifiers
        if (!string.IsNullOrWhiteSpace(RegistrationNumber))
            properties.Add($"REG:{RegistrationNumber}");

        if (!string.IsNullOrWhiteSpace(PedigreeId))
            properties.Add($"PED:{PedigreeId}");

        return properties;
    }

    // Normalization methods ensure consistent format
    private static string? NormalizeIdentifier(string? identifier)
    {
        if (string.IsNullOrWhiteSpace(identifier))
            return null;

        // Remove spaces, dashes, and convert to uppercase
        return identifier.Replace(" ", "").Replace("-", "").Trim().ToUpperInvariant();
    }

    private static string? NormalizeBreedName(string? breed)
    {
        if (string.IsNullOrWhiteSpace(breed))
            return null;

        // Standardize breed names (handle common variations)
        var normalized = breed.Trim().ToLowerInvariant();

        // Handle common variations
        return normalized switch
        {
            "maine coon" or "mainecoon" => "maine-coon",
            "british shorthair" or "british short hair" => "british-shorthair",
            "scottish fold" or "scottishfold" => "scottish-fold",
            "bengal cat" => "bengal",
            "persian cat" => "persian",
            "siamese cat" => "siamese",
            _ => normalized.Replace(" ", "-"),
        };
    }

    private static string? NormalizeColorPattern(string? color)
    {
        if (string.IsNullOrWhiteSpace(color))
            return null;

        // Standardize color patterns
        var normalized = color.Trim().ToLowerInvariant();

        return normalized switch
        {
            "tabby orange" or "orange tabby" => "orange-tabby",
            "black and white" or "black & white" or "tuxedo" => "black-white",
            "calico" or "tri-color" => "calico",
            "tortoiseshell" or "tortie" => "tortoiseshell",
            _ => normalized.Replace(" ", "-").Replace("&", "and"),
        };
    }
}
