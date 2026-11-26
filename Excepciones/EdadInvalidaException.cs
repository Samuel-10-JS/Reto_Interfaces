using System;

public class EdadInvalidaException : Exception
{
    public EdadInvalidaException() { }

    public EdadInvalidaException(string message) : base(message) { }

    public EdadInvalidaException(string message, Exception inner) : base(message, inner) { }
}