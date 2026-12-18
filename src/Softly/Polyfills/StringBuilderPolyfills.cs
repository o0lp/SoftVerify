#if NETSTANDARD2_0 || NETSTANDARD2_1
namespace Softly.Polyfills;

internal static class StringBuilderPolyfills
{
    public static StringBuilder AppendLine(this StringBuilder builder, IFormatProvider provider, FormattableString value)
    {
        Guard.ThrowIfNull(value);
        return builder.AppendLine(value.ToString(provider));
    }

    public static StringBuilder Append(this StringBuilder builder, IFormatProvider provider, FormattableString value)
    {
        Guard.ThrowIfNull(value);
        return builder.Append(value.ToString(provider));
    }
}
#endif
