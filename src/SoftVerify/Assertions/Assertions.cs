using SoftVerify.Assertions.Interfaces;
using SoftVerify.Logging;
using System.Net;

namespace SoftVerify.Assertions;

/// <summary>
/// Provides static assertion methods for verifying different data types.
/// </summary>
public static class Assertions
{
    /// <summary>
    /// Verifies a boolean value using an assertion.
    /// </summary>
    /// <param name="value">The boolean value to verify.</param>
    /// <param name="logging">The logging instance for assertion reporting.</param>
    /// <returns>An assertion object for boolean values.</returns>
    public static IAssertionsBool Verify(bool value, BaseLog logging) => new AssertionsBool(value, logging);

    /// <summary>
    /// Verifies if two string values are equal using an assertion.
    /// </summary>
    /// <param name="actual">The actual string value.</param>
    /// <param name="logging">The logging instance for assertion reporting.</param>
    /// <returns>An assertion object for string values.</returns>
    public static IAssertionsStrings Verify(string actual, BaseLog logging) => new AssertionsStrings(actual, logging);

    /// <summary>
    /// Verifies if two integer values are equal using an assertion.
    /// </summary>
    /// <param name="actual">The actual integer value.</param>
    /// <param name="logging">The logging instance for assertion reporting.</param>
    /// <returns>An assertion object for integer values.</returns>
    public static IAssertionsIntegers Verify(int actual, BaseLog logging) => new AssertionsIntegers(actual, logging);

    /// <summary>
    /// Verifies if two nested list collections are equal using an assertion.
    /// </summary>
    /// <param name="actual">The actual list collection.</param>
    /// <param name="logging">The logging instance for assertion reporting.</param>
    /// <returns>An assertion object for nested list collections.</returns>
    public static IAssertionsCollections Verify(List<List<string>> actual, BaseLog logging) => new AssertionsCollections(actual, logging);

    /// <summary>
    /// Verifies if two lists of strings are equal using an assertion.
    /// </summary>
    /// <param name="actual">The actual list of strings.</param>
    /// <param name="logging">The logging instance for assertion reporting.</param>
    /// <returns>An assertion object for lists of strings.</returns>
    public static IAssertionsLists Verify(List<string> actual, BaseLog logging) => new AssertionsLists(actual, logging);

    /// <summary>
    /// Verifies if two objects are equal using an assertion.
    /// </summary>
    /// <param name="actual">The actual dynamic object.</param>
    /// <param name="logging">The logging instance for assertion reporting.</param>
    /// <returns>An assertion object for dynamic objects.</returns>
    public static IAssertionsObjects Verify(object actual, BaseLog logging) => new AssertionsObjects(actual, logging);

    /// <summary>
    /// Factory method for creating an instance of AssertionsStatusCodes.
    /// This method initializes a new AssertionsStatusCodes object using the provided
    /// expected and actual HTTP status codes, as well as a logging mechanism.
    /// It serves as a convenient way to instantiate the AssertionsStatusCodes class.
    /// </summary>
    /// <param name="actual">The actual HTTP status code to be verified.</param>
    /// <param name="logging">The logging mechanism used to record assertion details.</param>
    /// <returns>An instance of IAssertionsStatusCodes initialized with the provided parameters.</returns>
    public static IAssertionsStatusCodes Verify(HttpStatusCode actual, BaseLog logging) => new AssertionsStatusCodes(actual, logging);
}