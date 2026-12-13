namespace SoftVerify.Exceptions;

/// <summary>
/// Exception thrown when an invalid value is used for an enumeration type.
/// </summary>
[Serializable]
public class InvalidEnumException : Exception
{
    /// <summary>
    /// Default constructor: Initializes a new instance of the InvalidEnumException class.
    /// </summary>
    public InvalidEnumException()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidEnumException"/> class with a specified error message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public InvalidEnumException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidEnumException"/> class with a specified error message and a reference to the inner exception that is the cause of this exception.
    /// </summary>
    /// <param name="message">The error message that explains the reason for the exception.</param>
    /// <param name="inner">The exception that is the cause of the current exception.</param>
    public InvalidEnumException(string message, Exception inner)
        : base(message, inner)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidEnumException"/> class with serialized data.
    /// </summary>
    /// <param name="serializationInfo">The object that holds the serialized object data.</param>
    /// <param name="streamingContext">The contextual information about the source or destination.</param>
    /// <remarks>
    /// This constructor is used during deserialization to reconstruct the exception object from a stream.
    /// </remarks>
    protected InvalidEnumException(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext)
    {
        // Custom deserialization logic can be implemented here if needed.
        throw new NotImplementedException();
    }
}