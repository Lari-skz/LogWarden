# LogWarden

**Log Analyzer for Attack Detection** — a C# console app that reads server logs and detects suspicious activity such as brute-force attempts, port scans and access to sensitive paths.

> 🚧 Work in progress — university project for *Medii și Instrumente de Programare* (ULBS).

## Features

- Load server log files (`.log` / `.txt`)
- Detect attacks with extensible rules:
  - **Brute force** — many failed logins from the same IP in a short time
  - **Port scan** — one IP trying many different ports
  - **Sensitive paths** — access to `/admin`, `/.env`, `/wp-login.php`
- Alerts grouped by severity (Low / Medium / High)
- Top suspicious IP addresses
- Hourly activity heatmap (day × hour)
- Export reports to `.txt` / `.csv`

## Tech stack

- C# / .NET 10
- [Spectre.Console](https://spectreconsole.net/) for the terminal UI
- LINQ for analysis and reports

## Getting started

```bash
git clone https://github.com/<your-username>/LogWarden.git
cd LogWarden
dotnet run
```

Sample logs are in `sample-logs/`.

## Log format

```
2026-12-15 14:03:22 | 192.168.1.50 | LOGIN_FAILED | port=22 | user=admin
```

## Project structure

```
LogWarden/
├── Models/       LogEntry, Alert, Severity
├── Rules/        detection rules (abstract base + one class per attack type)
├── Data/         log reading, report writing, generic repository
├── Analysis/     analysis engine, activity heatmap
├── Exceptions/   custom exceptions
├── UI/           terminal menu
└── sample-logs/  test log files
```

## Concepts used

Abstract classes · interfaces · inheritance · polymorphism · generics · collections · LINQ & lambda expressions · custom exceptions · file I/O · 2D arrays · namespaces

## Author

Lari-skz
