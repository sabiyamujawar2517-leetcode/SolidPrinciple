using SolidPrinciple.Interfaces;
using SolidPrinciple.Models;

namespace SolidPrinciple.PaymentMethods;

public class UpiPayment(string upiId) : IPaymentMethod, IRefundable
{
    public string Name => $"UPI ({upiId})";

    public PaymentResult Pay(decimal amount) =>
        new(true, $"Paid {amount:C} via UPI", $"UPI-{Guid.NewGuid():N}"[..12]);

    public PaymentResult Refund(string transactionId, decimal amount) =>
        new(true, $"Refunded {amount:C} to UPI (txn {transactionId})");
}
