namespace Order.Domain.Enums;

// the numbers are saved in the database, so they are written down on purpose:
// changing the order of the lines must never change the meaning of the old rows.
// They start at 1, so the default value 0 is not a valid status (an order that was never initialised can't look like a real one)
public enum OrderStatus
{
    WaitingForPayment = 1,
    Paid = 2,
    Cancelled = 3
}
