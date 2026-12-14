namespace SoftVerify.MSTest.Enums;

/// <summary>
/// Identifies the category or assertion area associated with a test.
/// </summary>
public enum TestTrait
{
    /// <summary>
    /// Tests DateTime assertions.
    /// </summary>
    DateTime = 7,

    /// <summary>
    /// Tests DateTimeOffset and related date/time assertions.
    /// </summary>
    DateTimes = 15,

    /// <summary>
    /// Tests enumerable sequence assertions.
    /// </summary>
    Enumerable = 13,

    /// <summary>
    /// Tests enum assertions.
    /// </summary>
    Enums = 5,

    /// <summary>
    /// Tests exception assertions.
    /// </summary>
    Exceptions = 10,

    /// <summary>
    /// Tests exploratory scenarios and edge cases.
    /// </summary>
    Exploratory = 1,

    /// <summary>
    /// Tests HTTP status code assertions.
    /// </summary>
    HttpStatus = 11,

    /// <summary>
    /// Tests list assertions.
    /// </summary>
    Lists = 6,

    /// <summary>
    /// Tests logging behavior.
    /// </summary>
    Logging = 14,

    /// <summary>
    /// Tests negative or failing scenarios.
    /// </summary>
    Negative = 3,

    /// <summary>
    /// Tests numeric assertions.
    /// </summary>
    Numbers = 0,

    /// <summary>
    /// Tests object assertions.
    /// </summary>
    Objects = 8,

    /// <summary>
    /// Tests positive or successful scenarios.
    /// </summary>
    Positive = 2,

    /// <summary>
    /// Tests string assertions.
    /// </summary>
    Strings = 9,

    /// <summary>
    /// Tests general unit-level behavior.
    /// </summary>
    Unit = 12,

    /// <summary>
    /// Tests Verify factory and behavior APIs.
    /// </summary>
    Verify = 4
}