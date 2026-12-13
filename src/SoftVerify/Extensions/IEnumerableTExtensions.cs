namespace SoftVerify.Extensions
{
    /// <summary>
    /// Provides extension methods for querying and enriching enumerable sequences.
    /// </summary>
    public static class IEnumerableTExtensions
    {
        /// <summary>
        /// Determines whether the sequence contains no elements.
        /// </summary>
        /// <typeparam name="T">The type of the elements in the sequence.</typeparam>
        /// <param name="self">The sequence to check.</param>
        /// <returns><see langword="true"/> if the sequence is empty; otherwise, <see langword="false"/>.</returns>
        public static bool IsEmpty<T>(this IEnumerable<T> self) => !self.Any();

        /// <summary>
        /// Adds the zero-based index to each item in a sequence.
        /// </summary>
        /// <remarks>Returns an empty sequence when <paramref name="self" /> is <see langword="null"
        /// />.</remarks>
        /// <typeparam name="T">The type of the items in the sequence.</typeparam>
        /// <param name="self">The sequence to index.</param>
        /// <returns>An enumerable of tuples containing each item and its zero-based index.</returns>
        public static IEnumerable<(T item, int index)> WithIndex<T>(this IEnumerable<T>? self) => self?.Select((item, index) => (item, index)) ?? new List<(T, int)>();
    }
}
