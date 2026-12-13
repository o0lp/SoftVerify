namespace SoftVerify.Extensions
{
    /// <summary>
    /// 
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
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="self"></param>
        /// <returns></returns>
        public static IEnumerable<(T item, int index)> WithIndex<T>(this IEnumerable<T>? self) => self?.Select((item, index) => (item, index)) ?? new List<(T, int)>();
    }
}
