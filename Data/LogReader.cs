using System.Globalization;
using System.Net;
using LogWarden.Exceptions;
using LogWarden.Models;

namespace LogWarden.Data;

// Citește un fișier de log și transformă fiecare linie într-un LogEntry.
// Format așteptat:
// 2026-12-15 14:03:22 | 192.168.1.50 | LOGIN_FAILED | port=22 | user=admin
public class LogReader
{
    private const string TimestampFormat = "yyyy-MM-dd HH:mm:ss";

    public List<LogEntry> ReadFile(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new LogFileNotFoundException(filePath);
        }

        var entries = new List<LogEntry>();
        string[] lines = File.ReadAllLines(filePath);

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];

            // Sărim peste liniile goale.
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            // i începe de la 0, dar oamenii numără liniile de la 1.
            entries.Add(ParseLine(line, i + 1));
        }

        return entries;
    }

    private LogEntry ParseLine(string line, int lineNumber)
    {
        // 1. Tăiem linia în 5 bucăți după caracterul '|'.
        string[] parts = line.Split('|');
        if (parts.Length != 5)
        {
            throw new InvalidLogException(lineNumber, line, $"trebuie să aibă 5 câmpuri, are {parts.Length}");
        }

        // Scoatem spațiile de la începutul și sfârșitul fiecărei bucăți.
        for (int i = 0; i < parts.Length; i++)
        {
            parts[i] = parts[i].Trim();
        }

        // 2. Data și ora.
        if (!DateTime.TryParseExact(parts[0], TimestampFormat, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime timestamp))
        {
            throw new InvalidLogException(lineNumber, line, $"data \"{parts[0]}\" nu are formatul {TimestampFormat}");
        }

        // 3. Adresa IP.
        string ipAddress = parts[1];
        if (!IPAddress.TryParse(ipAddress, out _))
        {
            throw new InvalidLogException(lineNumber, line, $"\"{ipAddress}\" nu este o adresă IP validă");
        }

        // 4. Tipul evenimentului (ex. LOGIN_FAILED).
        string eventType = parts[2];
        if (eventType.Length == 0)
        {
            throw new InvalidLogException(lineNumber, line, "tipul evenimentului lipsește");
        }

        // 5. Portul, scris ca "port=22".
        string portText = parts[3];
        if (!portText.StartsWith("port=")
            || !int.TryParse(portText.Substring("port=".Length), out int port)
            || port < 0 || port > 65535)
        {
            throw new InvalidLogException(lineNumber, line, $"\"{portText}\" nu are forma port=<număr între 0 și 65535>");
        }

        // 6. Detaliile (ex. user=admin) rămân text liber.
        string details = parts[4];

        return new LogEntry(timestamp, ipAddress, eventType, port, details);
    }
}
