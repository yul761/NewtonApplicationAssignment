namespace VideoGameCatalogue.Api.Exceptions;

public class AppValidationException : Exception
{
    public object? Details { get; }

    public AppValidationException(string message, object? details = null) : base(message)
    {
        Details = details;
    }
}
