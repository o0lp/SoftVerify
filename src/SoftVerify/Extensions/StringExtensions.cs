namespace SoftVerify.Extensions;

/// <summary>
/// Provides extension members for <see cref="string"/> values.
/// </summary>
public static class StringExtensions
{
    extension(string s)
    {
        /// <summary>
        /// Determines whether the string is null or empty.
        /// </summary>
        /// <returns><see langword="true"/> if the string is null or empty; otherwise, <see langword="false"/>.</returns>
        public bool IsNullOrEmpty()
        {
            return string.IsNullOrEmpty(s);
        }
    }
}