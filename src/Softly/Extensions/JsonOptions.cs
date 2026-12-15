namespace Softly;

/// <summary>Specifies whether null-valued members appear in serialized JSON.</summary>
public enum NullValueHandling
{
    /// <summary>Include null-valued members.</summary>
    Include,

    /// <summary>Omit null-valued members.</summary>
    Ignore
}

/// <summary>Specifies the layout of serialized JSON.</summary>
public enum Formatting
{
    /// <summary>Compact JSON on a single line.</summary>
    None,

    /// <summary>Indented, multi-line JSON.</summary>
    Indented
}
