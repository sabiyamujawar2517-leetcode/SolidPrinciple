using SolidPrinciple.Interfaces;
using SolidPrinciple.Models;

namespace SolidPrinciple.PaymentMethods;

public class PayPalPayment(string email) : IPaymentMethod, IRefundable
{
    public string Name => $"PayPal ({email})";

    public PaymentResult Pay(decimal amount) =>
        new(true, $"Paid {amount:C} via PayPal", $"PP-{Guid.NewGuid():N}"[..11]);

    public PaymentResult Refund(string transactionId, decimal amount) =>
        new(true, $"Refunded {amount:C} to PayPal account (txn {transactionId})");
}
