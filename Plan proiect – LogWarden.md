# Plan proiect – LogWarden

Dec 15, 2026 @Asriel

## Despre proiect

LogWarden este o aplicație Console în C# (.NET) care citește fișiere de loguri de server, detectează atacuri și generează alerte și rapoarte. Se face în aproximativ 15–20 de ore, pe parcursul a 1–2 săptămâni.

Ce face aplicația:

- Încarcă un fișier de loguri (text sau CSV).
- Rulează regulile de detecție: brute force, scanare de porturi, acces la căi sensibile.
- Afișează alertele, clasamentul IP-urilor suspecte și o hartă a activității pe ore.
- Salvează raportul într-un fișier.

Exemplu de linie din log:

```
2026-12-15 14:03:22 | 192.168.1.50 | LOGIN_FAILED | port=22 | user=admin
```

Ce scrii în Excel: **LogWarden – Log Analyzer for Attack Detection (ex clase: LogEntry, DetectionRule, Alert, ActivityHeatmap)**

## Tehnologii și instalare pe Linux

Proiectul e Console App, deci rulează nativ pe Linux, fără Mono. Windows Forms nu e suportat de .NET pe Linux, așa că îl evităm.

| Ce | De ce |
| --- | --- |
| .NET SDK 10 (LTS) | Compilează și rulează proiectul |
| Spectre.Console (NuGet) | Tabele colorate, meniuri cu săgeți, grafice în terminal |
| VS Code + extensia C# Dev Kit, sau JetBrains Rider | Editor (Rider e gratuit pentru uz necomercial) |
| Git + GitHub | Salvezi progresul și îl pui în CV |

Instalare SDK (alege comanda pentru distribuția ta):

```bash
# Ubuntu / Debian
sudo apt install dotnet-sdk-10.0
# Fedora
sudo dnf install dotnet-sdk-10.0
# Arch
sudo pacman -S dotnet-sdk

dotnet --version   # verifici că merge
```

Crearea proiectului:

```bash
dotnet new console -n LogWarden
cd LogWarden
dotnet add package Spectre.Console
dotnet run
```

Întreabă profesorul dacă ai voie cu pachete externe (Spectre.Console). Dacă nu, aplicația merge la fel și cu `Console.WriteLine` simplu.

## Structura proiectului

Fiecare folder are propriul spațiu de nume (namespace), iar fiecare clasă stă în fișierul ei. Așa bifezi cerința „lucru multi-fișier cu spații de nume”.

```
LogWarden/
├── Program.cs                    namespace LogWarden
├── Models/                       namespace LogWarden.Models
│   ├── LogEntry.cs
│   ├── Alert.cs
│   ├── Severity.cs               (enum: Low, Medium, High)
│   └── IExportable.cs
├── Rules/                        namespace LogWarden.Rules
│   ├── IDetectionRule.cs
│   ├── DetectionRule.cs          (clasă abstractă)
│   ├── BruteForceRule.cs
│   ├── PortScanRule.cs
│   └── SensitivePathRule.cs
├── Data/                         namespace LogWarden.Data
│   ├── Repository.cs             (clasă generică)
│   ├── LogReader.cs
│   └── ReportWriter.cs
├── Analysis/                     namespace LogWarden.Analysis
│   ├── AnalysisEngine.cs
│   └── ActivityHeatmap.cs        (matricea)
├── Exceptions/                   namespace LogWarden.Exceptions
│   ├── InvalidLogException.cs
│   └── LogFileNotFoundException.cs
├── UI/                           namespace LogWarden.UI
│   └── Menu.cs
└── sample-logs/                  fișiere de test
    ├── normal.log
    └── attack.log
```

## Clasele principale

Inima proiectului e clasa abstractă `DetectionRule`: fiecare tip de atac e o subclasă care își face propria detecție.

| Clasă | Tip | Ce face |
| --- | --- | --- |
| `LogEntry` | clasă | O linie din log: `Timestamp`, `IpAddress`, `EventType`, `Port`, `Details` |
| `Alert` | clasă | Rezultatul unei detecții: IP, regula, severitatea, mesajul, data |
| `Severity` | enum | `Low`, `Medium`, `High` |
| `IExportable` | interfață | Metoda `ToCsv()`, implementată de `LogEntry` și `Alert` |
| `IDetectionRule` | interfață | Contractul: `List<Alert> Analyze(List<LogEntry> entries)` |
| `DetectionRule` | clasă abstractă | `Name`, `Severity`, metoda abstractă `Analyze` și metoda comună `CreateAlert` |
| `BruteForceRule` | subclasă | Minim 5 `LOGIN_FAILED` de la același IP în 1 minut |
| `PortScanRule` | subclasă | Același IP încearcă minim 10 porturi diferite |
| `SensitivePathRule` | subclasă | Acces la căi ca `/admin`, `/.env`, `/wp-login.php` |
| `Repository<T>` | clasă generică | `Add`, `GetAll`, `Find(Func<T, bool>)`, folosită pentru loguri și alerte |
| `LogReader` | clasă | Citește fișierul și transformă liniile în `LogEntry`; aruncă `InvalidLogException` |
| `ReportWriter` | clasă | Salvează raportul în `.txt` sau `.csv` |
| `ActivityHeatmap` | clasă | Matricea `int[7, 24]`: zile × ore, câte evenimente în fiecare oră |
| `AnalysisEngine` | clasă | Rulează toate regulile și face rapoartele cu LINQ |
| `Menu` | clasă | Interfața din terminal |

## Unde intră fiecare cerință

Toate cele 12 cerințe din enunț au un loc clar. Tabelul ăsta e și fișa ta pentru prezentare.

| Cerință | Unde | Exemplu concret |
| --- | --- | --- |
| Matrice | `ActivityHeatmap` | `int[7, 24]`: zi × oră, afișată ca hartă colorată |
| Proprietăți și constructori | `LogEntry`, `Alert` | `public string IpAddress { get; }` setat în constructor |
| Moștenire simplă | `Rules/` | `BruteForceRule : DetectionRule` |
| Clase abstracte | `DetectionRule` | `public abstract List<Alert> Analyze(...)` |
| Interfețe | `IDetectionRule`, `IExportable` | `Alert` implementează `ToCsv()` |
| Polimorfism | `AnalysisEngine` | Parcurge `List<DetectionRule>` și apelează `Analyze()`; fiecare regulă se comportă altfel |
| Fișiere text | `LogReader`, `ReportWriter` | Citește `attack.log`, scrie `report.csv` |
| Excepții (și proprii) | `Exceptions/`, `Menu` | `InvalidLogException`, prinsă cu `try/catch` în meniu |
| Colecții | peste tot | `List<LogEntry>`, `Dictionary<string, int>` (încercări per IP) |
| Genericitate | `Repository<T>` | `Repository<LogEntry>` și `Repository<Alert>` |
| LINQ / lambda | `AnalysisEngine` | Top 5 IP-uri: `GroupBy(e => e.IpAddress).OrderByDescending(g => g.Count()).Take(5)` |
| Multi-fișier + namespaces | toată structura | `LogWarden.Rules`, `LogWarden.Data` etc. |

## Etapele de lucru

Lucrează o etapă pe rând: ceri codul în Claude Code, rulezi cu `dotnet run`, faci un commit în Git, apoi răspunzi singură la întrebarea de verificare. Dacă nu știi răspunsul, cere explicația înainte să treci mai departe.

### Etapa 1: Setup și structura (1–2 h)

- [ ] Instalat .NET, creat proiectul și folderele

Cere: „Creează structura de foldere și namespace-uri din plan. Explică-mi ce e un namespace și de ce scriu `using LogWarden.Models;`.”

Verifică: Ce legătură e între un folder și un namespace?

### Etapa 2: Modele, citire fișier, excepții (3–4 h)

- [ ] `LogEntry`, `Alert`, `Severity`, `LogReader`, cele două excepții proprii, fișierele din `sample-logs/`

Cere: „Creează clasele cu proprietăți și constructori și un `attack.log` de test cu 50 de linii. `LogReader` aruncă `InvalidLogException` la o linie greșită. Explică pas cu pas.”

Verifică: Ce se întâmplă când o linie e greșită și unde e prinsă excepția?

### Etapa 3: Regulile de detecție (3–4 h)

- [ ] `IDetectionRule`, `DetectionRule`, `BruteForceRule`, `PortScanRule`
- [ ] `SensitivePathRule` scrisă de tine, după modelul celorlalte

Cere: „Explică-mi diferența dintre interfață și clasă abstractă pe exemplul ăsta.”

Verifică: De ce nu poți scrie `new DetectionRule()`?

### Etapa 4: LINQ și matricea (2–3 h)

- [ ] `AnalysisEngine` cu 3 rapoarte LINQ: top 5 IP-uri, alerte pe severitate, orele de vârf
- [ ] `ActivityHeatmap` cu `int[7, 24]`

Verifică: Explică pe hârtie ce face fiecare pas din `GroupBy(...).OrderByDescending(...).Take(5)`.

### Etapa 5: Meniul din terminal (2–3 h)

- [ ] `Menu` cu Spectre.Console: încarcă log, vezi alerte, vezi harta, top IP-uri, salvează raport, ieșire

Verifică: Cum ajunge alegerea din meniu la metoda potrivită?

### Etapa 6: Repository generic și salvarea rapoartelor (1–2 h)

- [ ] `Repository<T>` folosit pentru loguri și alerte
- [ ] `ReportWriter` scrie `.txt` și `.csv`

Verifică: Ce înseamnă `T` și de ce același cod merge și pentru `LogEntry`, și pentru `Alert`?

### Etapa 7: Finalizare (2–3 h)

- [ ] Testat cu un fișier normal, unul cu atac și unul stricat
- [ ] README + captură de ecran, urcat pe GitHub
- [ ] Exersat prezentarea

## Prezentare, GitHub și CV

Demo-ul de la prezentare durează 3 minute și arată un atac detectat pe loc.

1. Pornești aplicația și încarci `attack.log`.
2. Arăți alertele: brute force pe portul 22 și scanare de porturi.
3. Arăți top 5 IP-uri și harta activității pe ore.
4. Salvezi raportul în `.csv` și îl deschizi.
5. Încarci un fișier stricat și arăți că eroarea e tratată elegant, fără crash.

Pe GitHub, README-ul conține: o descriere în 2 rânduri, o captură de ecran, comenzile de rulare și fișierele din `sample-logs/`.

Rândul pentru CV:

> **LogWarden – Log Analyzer for Attack Detection** (C#, .NET, LINQ) Console app that parses server logs and detects brute-force attempts, port scans and access to sensitive paths using extensible detection rules. Generates alerts, top suspicious IPs and an hourly activity heatmap.
