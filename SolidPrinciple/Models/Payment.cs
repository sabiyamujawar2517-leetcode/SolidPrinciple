namespace SolidPrinciple.Models;

// SRP: only holds payment data, no business logic
public class Payment(string orderId, string customerEmail, decimal amount)
{
    public string OrderId { get; } = orderId;
    public string CustomerEmail { get; } = customerEmail;
    public decimal Amount { get; } = amount;
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public string? TransactionId { get; set; }
}
