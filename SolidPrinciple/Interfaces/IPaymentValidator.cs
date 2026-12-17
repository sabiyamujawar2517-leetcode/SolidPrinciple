using SolidPrinciple.Models;

namespace SolidPrinciple.Interfaces;

public interface IPaymentValidator
{
    PaymentResult Validate(Payment payment);
}
