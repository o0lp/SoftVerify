namespace SoftVerify.MSTest;

/// <summary>
/// Custom TestCategory attribute for categorizing test cases based on traits or custom category names.
/// Supports both enum-based and string-based categories for flexibility and consistency.
/// </summary>
public class TestCategoryAttribute : TestCategoryBaseAttribute
{
    private readonly IList<string> _categories;

    /// <summary>
    /// Initializes a new instance of the <see cref="TestCategoryAttribute"/> class using predefined <see cref="TestTrait"/> enum values.
    /// </summary>
    /// <param name="traits">An array of <see cref="TestTrait"/> values to use as test categories.</param>
    public TestCategoryAttribute(params TestTrait[] traits)
    {
        _categories = [.. traits.Select(c => Enum.GetName(typeof(TestTrait), c)!)];
    }

    /// <summary>
    /// Gets the list of test categories associated with this attribute instance.
    /// </summary>
    public override IList<string> TestCategories => _categories;
}