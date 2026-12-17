using SolidPrinciple.Interfaces;
using SolidPrinciple.Models;

namespace SolidPrinciple.Services;

// DIP: depends only on interfaces, injected through the constructor
// OCP: never needs to change when new payment methods are added
public class PaymentProcessor(
    IPaymentValidator validator,
    ILogger logger,
    INotifier notifier,
    IReceiptPrinter receiptPrinter)
{
    public void Process(Payment payment, IPaymentMethod method)
    {
        logger.Log($"Processing {payment.OrderId} for {payment.Amount:C} using {method.Name}");

        var validation = validator.Validate(payment);
        if (!validation.IsSuccess)
        {
            Fail(payment, validation.Message);
            return;
        }

        var result = method.Pay(payment.Amount);
        if (!result.IsSuccess)
        {
            Fail(payment, result.Message);
            return;
        }

        payment.Status = PaymentStatus.Success;
        payment.TransactionId = result.TransactionId;

        logger.Log(result.Message);
        notifier.Notify(payment.CustomerEmail, $"Payment for {payment.OrderId} was successful.");
        receiptPrinter.Print(payment, method.Name);
        Console.WriteLine();
    }

    public void Refund(Payment payment, IPaymentMethod method)
    {
        logger.Log($"Refund requested for {payment.OrderId} ({method.Name})");

        if (method is not IRefundable refundable)
        {
            logger.Log($"REFUND NOT SUPPORTED: {method.Name} does not support refunds\n");
            return;
        }

        if (payment.Status != PaymentStatus.Success || payment.TransactionId is null)
        {
            logger.Log($"REFUND FAILED: {payment.OrderId} has no successful payment\n");
            return;
        }

        var result = refundable.Refund(payment.TransactionId, payment.Amount);
        payment.Status = PaymentStatus.Refunded;

        logger.Log(result.Message);
        notifier.Notify(payment.CustomerEmail, $"Refund for {payment.OrderId} processed.");
        Console.WriteLine();
    }

    private void Fail(Payment payment, string reason)
    {
        payment.Status = PaymentStatus.Failed;
        logger.Log($"FAILED: {payment.OrderId} - {reason}");
        notifier.Notify(payment.CustomerEmail, $"Payment for {payment.OrderId} failed: {reason}");
        Console.WriteLine();
    }
}
