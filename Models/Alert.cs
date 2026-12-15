namespace LogWarden.Models;

// Rezultatul unei detecții: o regulă a găsit ceva suspect la un IP.
public class Alert
{
    public string IpAddress { get; }
    public string RuleName { get; }
    public Severity Severity { get; }
    public string Message { get; }
    public DateTime Timestamp { get; }

    public Alert(string ipAddress, string ruleName, Severity severity, string message, DateTime timestamp)
    {
        IpAddress = ipAddress;
        RuleName = ruleName;
        Severity = severity;
        Message = message;
        Timestamp = timestamp;
    }

    public override string ToString()
    {
        return $"[{Severity}] {RuleName} - {IpAddress}: {Message} ({Timestamp:yyyy-MM-dd HH:mm:ss})";
    }
}
