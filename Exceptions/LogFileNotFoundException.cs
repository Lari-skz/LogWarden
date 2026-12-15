namespace LogWarden.Exceptions;

// Aruncată când fișierul de log cerut nu există.
public class LogFileNotFoundException : Exception
{
    public string FilePath { get; }

    public LogFileNotFoundException(string filePath)
        : base($"Fișierul de log nu a fost găsit: {filePath}")
    {
        FilePath = filePath;
    }
}
