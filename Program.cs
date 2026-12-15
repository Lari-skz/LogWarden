using LogWarden.Data;
using LogWarden.Exceptions;
using LogWarden.Models;

// Fișierele din sample-logs sunt copiate lângă executabil la build (vezi LogWarden.csproj).
string path = Path.Combine(AppContext.BaseDirectory, "sample-logs", "attack.log");

var reader = new LogReader();

try
{
    List<LogEntry> entries = reader.ReadFile(path);
    Console.WriteLine($"S-au încărcat {entries.Count} linii din attack.log.");
}
catch (LogFileNotFoundException ex)
{
    Console.WriteLine($"Eroare: {ex.Message}");
}
catch (InvalidLogException ex)
{
    Console.WriteLine($"Eroare: {ex.Message}");
}
