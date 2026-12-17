namespace SolidPrinciple.Models;

public record PaymentResult(bool IsSuccess, string Message, string? TransactionId = null);
