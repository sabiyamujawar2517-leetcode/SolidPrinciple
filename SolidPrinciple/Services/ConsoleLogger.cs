using SolidPrinciple.Interfaces;

namespace SolidPrinciple.Services;

// SRP: only logs
public class ConsoleLogger : ILogger
{
    public void Log(string message) => Console.WriteLine($"[LOG {DateTime.Now:HH:mm:ss}] {message}");
}
