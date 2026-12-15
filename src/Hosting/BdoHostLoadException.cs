using System;

namespace BindOpen.Hosting;

/// <summary>
/// This class represents the exception thrown when a BindOpen host fails to load.
/// </summary>
public class BdoHostLoadException : Exception
{
    /// <summary>
    /// Initializes a new instance of the BdoHostLoadException class.
    /// </summary>
    public BdoHostLoadException() : base()
    {
    }

    /// <summary>
    /// Initializes a new instance of the BdoHostLoadException class.
    /// </summary>
    /// <param name="message">The message to consider.</param>
    public BdoHostLoadException(string message) : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the BdoHostLoadException class.
    /// </summary>
    /// <param name="message">The message to consider.</param>
    /// <param name="innerException">The inner exception to consider.</param>
    public BdoHostLoadException(string message, Exception innerException = null) : base(message, innerException)
    {
    }
}