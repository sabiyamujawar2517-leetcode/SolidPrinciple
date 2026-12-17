using SolidPrinciple.Interfaces;

namespace SolidPrinciple.Services;

// SRP: only sends notifications
public class EmailNotifier : INotifier
{
    public void Notify(string to, string message) => Console.WriteLine($"[EMAIL -> {to}] {message}");
}
