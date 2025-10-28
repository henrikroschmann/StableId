namespace StableId.Examples.Domain;

/// <summary>
/// Interface for objects that represent cats and can provide identity properties.
/// Implementations may have different subsets of properties available.
/// </summary>
public interface ICatIdentifiable
{
    string? MicrochipId { get; }
    string? DnaProfile { get; }
    string? RegistrationNumber { get; }
    string? PedigreeId { get; }
    string? BreedName { get; }
    string? ColorPattern { get; }
    DateOnly? DateOfBirth { get; }
}
