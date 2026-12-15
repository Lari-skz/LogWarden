namespace LogWarden.Models;

// O singură linie din fișierul de log, după ce a fost citită și verificată.
public class LogEntry
{
    public DateTime Timestamp { get; }
    public string IpAddress { get; }
    public string EventType { get; }
    public int Port { get; }
    public string Details { get; }

    public LogEntry(DateTime timestamp, string ipAddress, string eventType, int port, string details)
    {
        Timestamp = timestamp;
        IpAddress = ipAddress;
        EventType = eventType;
        Port = port;
        Details = details;
    }

    public override string ToString()
    {
        return $"{Timestamp:yyyy-MM-dd HH:mm:ss} | {IpAddress} | {EventType} | port={Port} | {Details}";
    }
}
