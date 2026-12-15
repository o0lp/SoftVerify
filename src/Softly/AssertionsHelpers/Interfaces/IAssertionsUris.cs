namespace Softly.AssertionsHelpers.Interfaces;

/// <summary>Defines soft assertions for <see cref="Uri"/> values such as API endpoints and redirects.</summary>
public interface IAssertionsUris
{
    /// <summary>Asserts that the URI is null.</summary>
    void IsNull(string? message = null);

    /// <summary>Asserts that the URI is not null.</summary>
    void IsNotNull(string? message = null);

    /// <summary>Asserts that the URI equals the expected URI.</summary>
    void Equals(Uri expected, string? message = null);

    /// <summary>Asserts that the URI has the expected scheme, such as <c>https</c>.</summary>
    void HasScheme(string expected, string? message = null);

    /// <summary>Asserts that the URI has the expected host.</summary>
    void HasHost(string expected, string? message = null);

    /// <summary>Asserts that the URI has the expected absolute path.</summary>
    void HasPath(string expected, string? message = null);

    /// <summary>Asserts that the URI has a query parameter, optionally with a specific value.</summary>
    void HasQueryParameter(string name, string? expectedValue = null, string? message = null);
}
