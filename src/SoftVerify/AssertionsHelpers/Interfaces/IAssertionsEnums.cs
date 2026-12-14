namespace SoftVerify.AssertionsHelpers.Interfaces;

/// <summary>Defines assertions for enum values.</summary>
/// <typeparam name="TEnum">An enum type.</typeparam>
public interface IAssertionsEnums<TEnum> where TEnum : struct, Enum
{
    /// <summary>Asserts that the actual value equals expected.</summary>
    void Equals(TEnum expected, string message);

    /// <summary>Asserts that the actual value is a defined member of its enum type.</summary>
    void IsDefined(string message);

    /// <summary>Asserts that the actual value is not a defined member of its enum type.</summary>
    void IsNotDefined(string message);
}
