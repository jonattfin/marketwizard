namespace MarketWizard.Application.Exceptions;

public sealed class ApplicationErrorException(string message, string code) : Exception(message)
{
    public string Code { get; } = code;
}