using SolidPrinciple.Interfaces;
using SolidPrinciple.Models;

namespace SolidPrinciple.Services;

// SRP: only validates payments
public class PaymentValidator : IPaymentValidator
{
    private const decimal MaxAmount = 100_000m;

    public PaymentResult Validate(Payment payment)
    {
        if (string.IsNullOrWhiteSpace(payment.OrderId)) return new(false, "Order id is required");
        if (payment.Amount <= 0) return new(false, "Amount must be greater than zero");
        if (payment.Amount > MaxAmount) return new(false, $"Amount exceeds limit of {MaxAmount:C}");
        return new(true, "Valid");
    }
}
