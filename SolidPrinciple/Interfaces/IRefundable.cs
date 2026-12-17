using SolidPrinciple.Models;

namespace SolidPrinciple.Interfaces;

// ISP: refund is separate - only methods that support refunds implement it
public interface IRefundable
{
    PaymentResult Refund(string transactionId, decimal amount);
}
