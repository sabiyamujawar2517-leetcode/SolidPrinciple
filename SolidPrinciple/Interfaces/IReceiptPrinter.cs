using SolidPrinciple.Models;

namespace SolidPrinciple.Interfaces;

public interface IReceiptPrinter
{
    void Print(Payment payment, string methodName);
}
