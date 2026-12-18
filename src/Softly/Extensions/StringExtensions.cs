namespace Softly.Extensions;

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

        /// <summary>
        /// Uses StringComparison to determine if the <paramref name="s"/> string contains
        /// an instance of the <paramref name="value"/> string
        /// </summary>
        /// <param name="value"></param>
        /// <param name="comparison"></param>
        /// <returns>A <see cref="Boolean"/> value. (<see langword="true"/> or <see langword="false"/>) value.</returns>
        public bool HasValue(
            string value,
            StringComparison comparison = StringComparison.OrdinalIgnoreCase)
        {
#if NETSTANDARD2_0
            return !s.IsNullOrEmpty() && s.IndexOf(value, comparison) >= 0;
#else
            return !s.IsNullOrEmpty() && s.Contains(value, comparison);
#endif
        }
    }
}
