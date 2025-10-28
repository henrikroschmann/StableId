using StableId;

namespace StableId.Examples.Domain;

/// <summary>
/// Domain service responsible for extracting canonical cat identity
/// and generating deterministic fingerprints.
/// </summary>
public sealed class CatIdentityService
{
    /// <summary>
    /// Extracts canonical identity from any object representing a cat.
    /// Uses reflection to find identity properties if not implementing ICatIdentifiable.
    /// </summary>
    public static CatIdentity ExtractIdentity(object cat)
    {
        ArgumentNullException.ThrowIfNull(cat);

        // Fast path: if object implements interface
        if (cat is ICatIdentifiable identifiable)
        {
            return CatIdentity.Create(
                microchipId: identifiable.MicrochipId,
                dnaProfile: identifiable.DnaProfile,
                registrationNumber: identifiable.RegistrationNumber,
                pedigreeId: identifiable.PedigreeId,
                breedName: identifiable.BreedName,
                colorPattern: identifiable.ColorPattern,
                dateOfBirth: identifiable.DateOfBirth
            );
        }

        // Slow path: use reflection to extract properties
        var type = cat.GetType();

        return CatIdentity.Create(
            microchipId: GetPropertyValue(cat, type, "MicrochipId", "Microchip", "ChipId"),
            dnaProfile: GetPropertyValue(cat, type, "DnaProfile", "DNA", "GeneticProfile"),
            registrationNumber: GetPropertyValue(
                cat,
                type,
                "RegistrationNumber",
                "RegNumber",
                "Registration"
            ),
            pedigreeId: GetPropertyValue(cat, type, "PedigreeId", "Pedigree", "LineageId"),
            breedName: GetPropertyValue(cat, type, "BreedName", "Breed"),
            colorPattern: GetPropertyValue(cat, type, "ColorPattern", "Color", "Coloring"),
            dateOfBirth: GetDatePropertyValue(cat, type, "DateOfBirth", "DOB", "BirthDate")
        );
    }

    /// <summary>
    /// Generates a deterministic GUID fingerprint for a cat using PRIMARY KEY approach.
    /// Same cat produces same GUID regardless of which properties are available across different systems.
    /// Uses highest-priority identifier available to ensure consistency.
    /// </summary>
    public Guid GenerateFingerprint(object cat)
    {
        var identity = ExtractIdentity(cat);
        var primaryKey = identity.GetPrimaryKey();

        // Single primary key ensures same cat = same ID even with different property sets
        return DeterministicGuidGenerator.GenerateId(primaryKey);
    }

    private static string? GetPropertyValue(object obj, Type type, params string[] propertyNames)
    {
        foreach (var propName in propertyNames)
        {
            var property = type.GetProperty(
                propName,
                System.Reflection.BindingFlags.Public
                    | System.Reflection.BindingFlags.Instance
                    | System.Reflection.BindingFlags.IgnoreCase
            );

            if (property != null)
            {
                var value = property.GetValue(obj);
                if (value != null)
                    return value.ToString();
            }
        }

        return null;
    }

    private static DateOnly? GetDatePropertyValue(
        object obj,
        Type type,
        params string[] propertyNames
    )
    {
        foreach (var propName in propertyNames)
        {
            var property = type.GetProperty(
                propName,
                System.Reflection.BindingFlags.Public
                    | System.Reflection.BindingFlags.Instance
                    | System.Reflection.BindingFlags.IgnoreCase
            );

            if (property != null)
            {
                var value = property.GetValue(obj);
                if (value is DateOnly dateOnly)
                    return dateOnly;
                if (value is DateTime dateTime)
                    return DateOnly.FromDateTime(dateTime);
                if (value is string dateStr && DateOnly.TryParse(dateStr, out var parsed))
                    return parsed;
            }
        }

        return null;
    }
}
