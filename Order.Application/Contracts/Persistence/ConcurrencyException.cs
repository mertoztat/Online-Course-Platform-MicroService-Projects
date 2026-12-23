namespace Order.Application.Contracts.Persistence;

public class ConcurrencyException(string message, Exception innerException) : Exception(message, innerException);
