namespace Softly.AssertionsHelpers.Interfaces;

/// <summary>Defines assertions for enum values.</summary>
/// <typeparam name="TEnum">An enum type.</typeparam>
public interface IAssertionsEnums<TEnum> where TEnum : struct, Enum
{
    /// <summary>Asserts that the actual value equals expected.</summary>
    void Equals(TEnum expected, string? message = null);

    /// <summary>Asserts that the actual value does not equal the specified value.</summary>
    void DoesNotEqual(TEnum expected, string? message = null);

    /// <summary>Asserts that the actual value has the specified flag(s) set.</summary>
    void HasFlag(TEnum flag, string? message = null);

    /// <summary>Asserts that the actual value is one of the specified values.</summary>
    void IsOneOf(IEnumerable<TEnum> expected, string? message = null);
    /// <summary>Asserts that the actual value is a defined member of its enum type.</summary>
    void IsDefined(string? message = null);

    /// <summary>Asserts that the actual value is not a defined member of its enum type.</summary>
    void IsNotDefined(string? message = null);
}
