using SolidPrinciple.Interfaces;
using SolidPrinciple.Models;

namespace SolidPrinciple.PaymentMethods;

// OCP + LSP: new payment method added without touching PaymentProcessor
public class CreditCardPayment(string cardNumber, string holderName) : IPaymentMethod, IRefundable
{
    public string Name => $"Credit Card (****{cardNumber[^4..]}, {holderName})";

    public PaymentResult Pay(decimal amount) =>
        new(true, $"Charged {amount:C} to credit card", $"CC-{Guid.NewGuid():N}"[..11]);

    public PaymentResult Refund(string transactionId, decimal amount) =>
        new(true, $"Refunded {amount:C} to credit card (txn {transactionId})");
}
