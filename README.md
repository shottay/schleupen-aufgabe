# Personenverwaltung – Lösung Teil 1 (SQL) & Teil 2 (C# / .NET 8)

*Schleupen – Bereich Energie- und Wasserwirtschaft*

Dieses Repository enthält die vollständige Lösung beider Aufgabenteile:

- **Teil 1 – Datenbanken und SQL**: PostgreSQL-18-Skript ([Loesung_Teil_1_Datenbanken_und_SQL.sql](Loesung_Teil_1_Datenbanken_und_SQL.sql)) mit Datenmodell (`Person`, `Anschrift`, `Telefonverbindung`), referentieller Integrität (`ON DELETE RESTRICT`), Musterdaten, Auswertungsabfragen, View (`vw_PersonenUebersicht`), Löschbefehl und Spaltenerweiterung (`NameGross`).
- **Teil 2 – C# und .NET 8**: Personenverwaltungs-Applikation in **Clean Architecture** mit **ASP.NET Core REST/JSON Web API**, **Entity Framework Core 8 (Npgsql)**, **WinForms Desktop-Client** (inkl. Zusatzaufgabe & Telefonnummer-Validierung mit farblicher Markierung) sowie **xUnit Unit- und Integrationstests**.

---

## Architektur & Projektstruktur

```text
.
├── Loesung_Teil_1_Datenbanken_und_SQL.sql     # Teil 1: PostgreSQL-Datenbankskript
├── PersonenVerwaltung.sln                     # Teil 2: .NET 8 Solution
├── src/
│   ├── PersonenVerwaltung.Domain              # Entitäten, Domänenregeln, TelefonnummerValidator
│   ├── PersonenVerwaltung.Application         # DTOs, IPersonRepository, IPersonService, PersonService
│   ├── PersonenVerwaltung.Infrastructure      # EF Core DbContext, PostgreSQL-Schema-Mapping, PersonRepository
│   ├── PersonenVerwaltung.Api                 # ASP.NET Core REST/JSON Web API + Swagger + ProblemDetails
│   └── PersonenVerwaltung.WinForms            # WinForms Desktop-Client (kommuniziert per HttpClient mit API)
└── tests/
    └── PersonenVerwaltung.Tests               # xUnit Unit-Tests (Domain/Application) & API-Integrationstests
```

---

## Voraussetzungen

- **PostgreSQL 18** (lokal erreichbar, Standardport `5432`)
- **.NET 8 SDK** (Windows für den WinForms-Client)

---

## 1. Datenbank anlegen (Teil 1)

Das SQL-Skript legt die Datenbank `schleupen_personenverwaltung` inklusive aller Tabellen, Constraints, Musterdaten, View und der Spalte `NameGross` an:

```powershell
psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f Loesung_Teil_1_Datenbanken_und_SQL.sql
```

---

## 2. Datenbankverbindung konfigurieren

Aus Sicherheitsgründen ist **kein Datenbankpasswort** im Repository hinterlegt. Setzen Sie den Connection String lokal über **.NET User Secrets** (empfohlen):

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=schleupen_personenverwaltung;Username=postgres;Password=DEIN_PASSWORT" --project src/PersonenVerwaltung.Api
```

Alternativ kann eine lokale `src/PersonenVerwaltung.Api/appsettings.Development.json` (in `.gitignore`) oder die Umgebungsvariable `ConnectionStrings__DefaultConnection` verwendet werden.

---

## 3. Anwendung starten

### Backend (REST/JSON Web API)

```powershell
dotnet run --project src/PersonenVerwaltung.Api
```

Die API läuft standardmäßig unter `http://localhost:5035` (Swagger UI unter `http://localhost:5035/swagger`).

### Frontend (WinForms-Client)

In einem zweiten Terminal:

```powershell
dotnet run --project src/PersonenVerwaltung.WinForms
```

Falls die API unter einer anderen URL läuft, kann diese über die Umgebungsvariable `PERSONEN_API_URL` gesetzt werden.

---

## Funktionsumfang

- **Hauptfenster (`MainForm`)**:
  - Startet mit leerer Ergebnistabelle (`DataGridView`).
  - Schaltfläche **„Personen laden“** ruft die Datensätze über die REST-API ab.
  - Optionale Such-TextBox filtert case-insensitive nach Vorname, Nachname oder „Vorname Nachname“.
  - Doppelklick auf eine Zeile oder Klick auf **„Details anzeigen“** öffnet den Detail-Dialog.
- **Detail-Dialog (`PersonDetailDialog`) & Zusatzaufgabe**:
  - Anzeige der Personendaten, Anschriften und Telefonverbindungen.
  - Ändern von Vor- und Nachname inkl. automatischer Aktualisierung von `NameGross`.
  - Hinzufügen und Entfernen (mit Sicherheitsabfrage) von Anschriften und Telefonverbindungen direkt über die REST-API.
  - **Telefonnummer-Validierung**: Nummern müssen mit `'0'` oder `'+'` beginnen (wie in Teil 1). Ungültige Eingaben sowie ggf. bereits in der Datenbank vorhandene ungültige Telefonnummern werden **farblich (rot) hervorgehoben** und mit einer Validierungsmeldung versehen.

---

## REST-Endpunkte

| Methode | Pfad | Beschreibung |
| --- | --- | --- |
| `GET` | `/api/personen?name={filter}` | Lädt alle oder nach Namen gefilterte Personen |
| `GET` | `/api/personen/{id}` | Lädt Detaildaten, Anschriften & Telefonverbindungen einer Person |
| `PUT` | `/api/personen/{id}/name` | Ändert Vor- und Nachname (inkl. `NameGross`) |
| `POST` | `/api/personen/{id}/anschriften` | Fügt eine Anschrift hinzu |
| `DELETE` | `/api/personen/{id}/anschriften/{anschriftId}` | Entfernt eine Anschrift |
| `POST` | `/api/personen/{id}/telefonverbindungen` | Fügt eine validierte Telefonverbindung hinzu |
| `DELETE` | `/api/personen/{id}/telefonverbindungen/{telefonverbindungId}` | Entfernt eine Telefonverbindung |

---

## Tests ausführen

```powershell
dotnet test PersonenVerwaltung.sln
```

Die Tests laufen eigenständig mit EF Core InMemory (**ohne laufende PostgreSQL-Instanz**) und enthalten **30 xUnit-Tests**:
- **Unit-Tests**: `TelefonnummerValidatorTests`, `PersonTests`, `PersonServiceTests`
- **API-Integrationstests**: `PersonenApiIntegrationTests` via `WebApplicationFactory<Program>`
