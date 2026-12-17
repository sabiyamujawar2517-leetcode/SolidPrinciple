// =====================================================================
//  PAYMENT SYSTEM - SOLID PRINCIPLES DEMO (all data is hardcoded)
// =====================================================================
//  S - Single Responsibility : Services/ (one job per class)
//  O - Open/Closed           : PaymentMethods/ (add new class, no edits elsewhere)
//  L - Liskov Substitution   : any IPaymentMethod can replace another
//  I - Interface Segregation : Interfaces/IPaymentMethod + IRefundable
//  D - Dependency Inversion  : PaymentProcessor depends on interfaces only
// =====================================================================

using SolidPrinciple.Interfaces;
using SolidPrinciple.Models;
using SolidPrinciple.PaymentMethods;
using SolidPrinciple.Services;

// ---------- Composition root: wire concrete classes here (DIP) ----------
ILogger logger = new ConsoleLogger();
INotifier notifier = new EmailNotifier();
IPaymentValidator validator = new PaymentValidator();
IReceiptPrinter receiptPrinter = new ReceiptPrinter();

var processor = new PaymentProcessor(validator, logger, notifier, receiptPrinter);

// ---------- Hardcoded payment methods ----------
IPaymentMethod creditCard = new CreditCardPayment("4111-1111-1111-1234", "John Doe");
IPaymentMethod payPal     = new PayPalPayment("john@example.com");
IPaymentMethod upi        = new UpiPayment("john@okbank");
IPaymentMethod giftCard   = new GiftCardPayment("GIFT-500", balance: 500m);

// ---------- Hardcoded payments ----------
var payments = new List<(Payment Payment, IPaymentMethod Method)>
{
    (new Payment("ORD-1001", "john@example.com", 1500.00m), creditCard),
    (new Payment("ORD-1002", "john@example.com",  799.99m), payPal),
    (new Payment("ORD-1003", "john@example.com",  250.00m), upi),
    (new Payment("ORD-1004", "john@example.com",  300.00m), giftCard),
    (new Payment("ORD-1005", "john@example.com",  900.00m), giftCard), // fails: insufficient balance
    (new Payment("ORD-1006", "john@example.com",  -50.00m), upi),      // fails: validation
};

Console.WriteLine("========== PROCESSING PAYMENTS ==========\n");
foreach (var (payment, method) in payments)
{
    // LSP: every method is used the same way through IPaymentMethod
    processor.Process(payment, method);
}

Console.WriteLine("========== PROCESSING REFUNDS ==========\n");
// ISP: only methods that implement IRefundable can be refunded
processor.Refund(payments[0].Payment, creditCard); // supported
processor.Refund(payments[1].Payment, payPal);     // supported
processor.Refund(payments[3].Payment, giftCard);   // not supported (gift card isn't IRefundable)
