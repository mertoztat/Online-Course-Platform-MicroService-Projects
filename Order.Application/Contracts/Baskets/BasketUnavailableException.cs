namespace Order.Application.Contracts.Baskets;

// the order can't be created without the basket, and the caller can't fix that: it is a failure of another service
public class BasketUnavailableException(string message, Exception? innerException = null) : Exception(message, innerException);
