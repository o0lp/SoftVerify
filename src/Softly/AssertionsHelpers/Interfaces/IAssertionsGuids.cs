namespace Softly.AssertionsHelpers.Interfaces;

/// <summary>Defines soft assertions for <see cref="Guid"/> values.</summary>
public interface IAssertionsGuids
{
    /// <summary>Asserts that the GUID equals the expected value.</summary>
    void Equals(Guid expected, string? message = null);

    /// <summary>Asserts that the GUID does not equal the specified value.</summary>
    void DoesNotEqual(Guid expected, string? message = null);

    /// <summary>Asserts that the GUID is <see cref="Guid.Empty"/>.</summary>
    void IsEmpty(string? message = null);

    /// <summary>Asserts that the GUID is not <see cref="Guid.Empty"/>.</summary>
    void IsNotEmpty(string? message = null);
}
