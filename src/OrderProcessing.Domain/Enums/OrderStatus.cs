namespace OrderProcessing.Domain.Enums;

public enum OrderStatus
{
    Pending = 1,
    Processing = 2,
    Confirmed = 3,
    PaymentFailed = 4,
    Cancelled = 5,
    Completed = 6
}