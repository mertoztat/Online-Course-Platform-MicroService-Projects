namespace Order.Domain.Exceptions;

// thrown by the domain objects when a business rule is broken, e.g. "an order that is paid can't be changed".
// It has its own type so it can be told apart from a bug (NullReferenceException ...) and mapped to a 4xx answer
public class DomainException(string message) : Exception(message);
