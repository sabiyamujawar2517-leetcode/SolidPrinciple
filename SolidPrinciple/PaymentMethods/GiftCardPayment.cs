using SolidPrinciple.Interfaces;
using SolidPrinciple.Models;

namespace SolidPrinciple.PaymentMethods;

// ISP + LSP: gift card is NOT refundable, so it simply doesn't implement IRefundable
// (no "throw new NotSupportedException()" hacks)
public class GiftCardPayment(string code, decimal balance) : IPaymentMethod
{
    private decimal _balance = balance;

    public string Name => $"Gift Card ({code}, balance {_balance:C})";

    public PaymentResult Pay(decimal amount)
    {
        if (amount > _balance)
            return new(false, $"Insufficient gift card balance ({_balance:C})");

        _balance -= amount;
        return new(true, $"Paid {amount:C} with gift card. Remaining: {_balance:C}",
            $"GC-{Guid.NewGuid():N}"[..11]);
    }
}
