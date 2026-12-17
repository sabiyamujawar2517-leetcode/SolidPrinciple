using SolidPrinciple.Models;

namespace SolidPrinciple.Interfaces;

// ISP: small interface - every payment method can pay
public interface IPaymentMethod
{
    string Name { get; }
    PaymentResult Pay(decimal amount);
}
