namespace LogWarden.Exceptions;

// Aruncată când o linie din log nu are formatul așteptat.
public class InvalidLogException : Exception
{
    public int LineNumber { get; }
    public string LineText { get; }

    public InvalidLogException(int lineNumber, string lineText, string reason)
        : base($"Linia {lineNumber} este invalidă: {reason}. Conținut: \"{lineText}\"")
    {
        LineNumber = lineNumber;
        LineText = lineText;
    }
}
