namespace Order.Application.Contracts.Payments;

public class PaymentRequestFailedException(string message, Exception? innerException = null)
    : Exception(message, innerException);
