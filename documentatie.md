# Documentație – LogWarden

Jurnalul lucrului la proiect: ce s-a făcut în fiecare etapă, de ce și cum se verifică.

**LogWarden** este o aplicație de consolă în C# (.NET 10) care citește loguri de server și detectează atacuri: încercări de brute force, scanări de porturi și accesări ale unor căi sensibile.

## Cuprins

| Data | Etapa | Commit |
| --- | --- | --- |
| 15.12.2026 | Etapa 0: crearea proiectului | `097b575` |
| 15.12.2026 | Etapa 1: structura de foldere și namespace-uri | `2dc16b5` |
| 15.12.2026 | Etapa 2: modele, excepții, citirea fișierului | `2dc16b5` |

---

## 15.12.2026 – Etapa 0: crearea proiectului

- Proiect de consolă creat cu `dotnet new console`, pentru `net10.0`.
- Pachet adăugat: `Spectre.Console` 0.57.2 (pentru meniul colorat din Etapa 5).
- Fișiere inițiale: `LogWarden.csproj`, `Program.cs` („Hello, World!”), `.gitignore`, planul proiectului.

---

## 15.12.2026 – Etapa 1: structura de foldere și namespace-uri

### Ce am făcut

Am creat câte un folder pentru fiecare parte a aplicației. Fiecare folder de cod are un fișier care deocamdată conține doar namespace-ul:

```
LogWarden/
├── Program.cs
├── Models/        namespace LogWarden.Models;
├── Rules/         namespace LogWarden.Rules;
├── Data/          namespace LogWarden.Data;
├── Analysis/      namespace LogWarden.Analysis;
├── Exceptions/    namespace LogWarden.Exceptions;
├── UI/            namespace LogWarden.UI;
└── sample-logs/   fișiere de test
```

Fișierele de început poartă numele primei clase din plan pentru fiecare folder (`LogEntry.cs`, `DetectionRule.cs`, `LogReader.cs`, `AnalysisEngine.cs`, `InvalidLogException.cs`, `Menu.cs`). Așa nu rămân fișiere de test de șters mai târziu.

### Ce am învățat

- **Namespace** = „numele de familie” al unei clase. Numele complet al unei clase este namespace-ul plus numele ei, de exemplu `LogWarden.Models.LogEntry`. Astfel pot exista două clase cu același nume în locuri diferite.
- **Namespace-ul urmează folderul** prin convenție, nu pentru că ar cere compilatorul. Din numele complet al unei clase știi imediat în ce folder e fișierul ei.
- **`using LogWarden.Models;`** e o scurtătură: îmi permite să scriu `LogEntry` în loc de `LogWarden.Models.LogEntry`. Nu copiază și nu încarcă cod. Clasele din același namespace se văd între ele și fără `using`.

### Întrebare de verificare

> Ce legătură e între un folder și un namespace?

Folderul e locul fișierului pe disc, iar namespace-ul e numele grupului din cod. Le dăm același nume ca să găsim ușor codul. Compilatorul nu impune asta.

---

## 15.12.2026 – Etapa 2: modele, excepții, citirea fișierului

### Ce am făcut

| Fișier | Conținut |
| --- | --- |
| `Models/Severity.cs` | enum cu valorile `Low`, `Medium`, `High` |
| `Models/LogEntry.cs` | o linie din log: `Timestamp`, `IpAddress`, `EventType`, `Port`, `Details` |
| `Models/Alert.cs` | o alertă: `IpAddress`, `RuleName`, `Severity`, `Message`, `Timestamp` |
| `Exceptions/InvalidLogException.cs` | excepție pentru o linie greșită; reține `LineNumber` și `LineText` |
| `Exceptions/LogFileNotFoundException.cs` | excepție pentru un fișier lipsă; reține `FilePath` |
| `Data/LogReader.cs` | metoda `ReadFile(path)` întoarce un `List<LogEntry>` |
| `sample-logs/attack.log` | 49 de linii cu trafic normal și atacuri |
| `sample-logs/normal.log` | 15 linii doar cu trafic normal |
| `Program.cs` | citește `attack.log` și afișează câte linii s-au încărcat |

### Formatul unei linii de log

```
2026-12-15 14:03:22 | 192.168.1.50 | LOGIN_FAILED | port=22 | user=admin
   data și ora      |     IP       |  eveniment   |  port   |  detalii
```

### Cum funcționează `LogReader`

1. Dacă fișierul nu există, aruncă `LogFileNotFoundException`.
2. Citește toate liniile cu `File.ReadAllLines` și sare peste cele goale.
3. Pentru fiecare linie, `ParseLine` verifică pe rând:
   - să aibă exact 5 câmpuri separate prin `|`;
   - data să aibă formatul `yyyy-MM-dd HH:mm:ss`;
   - IP-ul să fie valid (`999.1.1.1` e respins);
   - tipul evenimentului să nu lipsească;
   - portul să aibă forma `port=` urmat de un număr între 0 și 65535.
4. La prima problemă aruncă `InvalidLogException`, cu numărul liniei și motivul.

Am folosit `TryParse...` în loc de `Parse` ca să aruncăm excepția noastră, cu un mesaj clar, nu una generică de la .NET.

### Ce conține `attack.log`

| IP | Ce face | Ce regulă îl va prinde (Etapa 3) |
| --- | --- | --- |
| `192.168.1.10`–`13` | trafic normal: login-uri, pagini web | niciuna |
| `203.0.113.45` | 14 × `LOGIN_FAILED` pe portul 22 în ~40 de secunde, apoi `LOGIN_SUCCESS` | `BruteForceRule` |
| `198.51.100.77` | `CONNECTION_ATTEMPT` pe 16 porturi diferite în 8 secunde | `PortScanRule` |
| `192.0.2.99` | accesează `/admin`, `/.env`, `/wp-login.php` | `SensitivePathRule` |

IP-urile atacatorilor sunt din intervalele rezervate pentru documentație, deci nu aparțin nimănui real.

### Modificări de configurare

- **`LogWarden.csproj`:** folderul `sample-logs/` se copiază lângă programul compilat (în `bin/`), ca programul să găsească fișierele indiferent de unde e pornit.
- **`.gitignore`:** fișierul standard pentru .NET ignora toate fișierele `*.log`. Am adăugat excepția `!sample-logs/*.log`, ca fișierele de test să ajungă pe GitHub.

### Ce am învățat

- **Proprietate cu doar `get`:** valoarea se setează o singură dată, în constructor, apoi poate fi doar citită. O linie de log nu trebuie modificată după citire.
- **Constructor:** metoda care rulează la `new LogEntry(...)`. Obligă să dai toate valorile, deci nu poți crea un obiect incomplet.
- **Enum:** o listă fixă de valori cu nume. `Severity.High` nu poate fi scris greșit, cum s-ar putea întâmpla cu un text `"high"`.
- **Moștenire din `Exception`:** `InvalidLogException : Exception` preia tot ce are o excepție (mesaj, `throw`, `catch`) și adaugă informații proprii. `: base(mesaj)` trimite mesajul către constructorul clasei `Exception`.

### Testare

| Test | Rezultat |
| --- | --- |
| `dotnet run` cu `attack.log` | `S-au încărcat 49 linii din attack.log.` |
| Linie cu 4 câmpuri | `Linia 50 este invalidă: trebuie să aibă 5 câmpuri, are 4.` |
| Dată greșită (`2026-13-45`) | `data "2026-13-45 14:03:22" nu are formatul yyyy-MM-dd HH:mm:ss` |
| IP greșit (`999.1.1.1`) | `"999.1.1.1" nu este o adresă IP validă` |
| Port greșit (`port=abc`) | `"port=abc" nu are forma port=<număr între 0 și 65535>` |
| Fișier lipsă | `Fișierul de log nu a fost găsit: ...` |

În toate cazurile programul afișează eroarea și se oprește normal, fără crash.

### Întrebare de verificare

> Ce se întâmplă când o linie e greșită și unde e prinsă excepția?

`ParseLine` aruncă `InvalidLogException`. `ReadFile` nu o prinde, așa că excepția urcă mai departe până în blocul `try` din `Program.cs`. Acolo `catch (InvalidLogException ex)` o prinde și afișează `ex.Message`. La Etapa 5, acest `try/catch` se va muta în `Menu`.

---

## Cum se rulează

```bash
dotnet build
dotnet run
```

## Următorul pas

**Etapa 3: regulile de detecție.** De creat `IDetectionRule`, `DetectionRule` (clasă abstractă), `BruteForceRule`, `PortScanRule` și `SensitivePathRule`.
