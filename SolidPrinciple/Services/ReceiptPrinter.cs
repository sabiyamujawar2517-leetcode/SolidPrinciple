using SolidPrinciple.Interfaces;
using SolidPrinciple.Models;

namespace SolidPrinciple.Services;

// SRP: only prints receipts
public class ReceiptPrinter : IReceiptPrinter
{
    public void Print(Payment payment, string methodName)
    {
        Console.WriteLine("   ---------- RECEIPT ----------");
        Console.WriteLine($"   Order   : {payment.OrderId}");
        Console.WriteLine($"   Amount  : {payment.Amount:C}");
        Console.WriteLine($"   Method  : {methodName}");
        Console.WriteLine($"   Txn ID  : {payment.TransactionId}");
        Console.WriteLine($"   Status  : {payment.Status}");
        Console.WriteLine("   -----------------------------");
    }
}
