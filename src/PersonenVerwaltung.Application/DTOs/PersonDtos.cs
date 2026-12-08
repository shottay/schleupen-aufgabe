namespace PersonenVerwaltung.Application.DTOs;

public sealed record PersonSummaryDto(
    int PersonId,
    string Vorname,
    string Name,
    DateOnly Geburtsdatum,
    string? NameGross);

public sealed record PersonDetailDto(
    int PersonId,
    string Vorname,
    string Name,
    DateOnly Geburtsdatum,
    string? NameGross,
    IReadOnlyList<AnschriftDto> Anschriften,
    IReadOnlyList<TelefonverbindungDto> Telefonverbindungen);

public sealed record AnschriftDto(
    int AnschriftId,
    string Postleitzahl,
    string Ort,
    string Strasse,
    string Hausnummer);

public sealed record TelefonverbindungDto(
    int TelefonverbindungId,
    string Nummer,
    bool IstGueltig);

public sealed record UpdatePersonNameRequest(
    string Vorname,
    string Name);

public sealed record CreateAnschriftRequest(
    string Postleitzahl,
    string Ort,
    string Strasse,
    string Hausnummer);

public sealed record CreateTelefonverbindungRequest(
    string Nummer);
