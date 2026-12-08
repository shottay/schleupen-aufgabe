using PersonenVerwaltung.Application.DTOs;
using PersonenVerwaltung.Application.Interfaces;
using PersonenVerwaltung.Domain.Entities;
using PersonenVerwaltung.Domain.Exceptions;

namespace PersonenVerwaltung.Application.Services;

public sealed class PersonService : IPersonService
{
    private readonly IPersonRepository _repository;

    public PersonService(IPersonRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<PersonSummaryDto>> GetPersonenAsync(
        string? nameFilter,
        CancellationToken cancellationToken = default)
    {
        var personen = await _repository.SearchAsync(nameFilter, cancellationToken);
        return personen
            .Select(MapToSummaryDto)
            .ToList();
    }

    public async Task<PersonDetailDto> GetPersonDetailsAsync(
        int personId,
        CancellationToken cancellationToken = default)
    {
        var person = await _repository.GetByIdWithDetailsAsync(personId, cancellationToken)
            ?? throw new NotFoundException($"Person mit ID {personId} wurde nicht gefunden.");

        return MapToDetailDto(person);
    }

    public async Task<PersonDetailDto> UpdatePersonNameAsync(
        int personId,
        UpdatePersonNameRequest request,
        CancellationToken cancellationToken = default)
    {
        var person = await _repository.GetByIdWithDetailsAsync(personId, cancellationToken)
            ?? throw new NotFoundException($"Person mit ID {personId} wurde nicht gefunden.");

        person.UpdateName(request.Vorname, request.Name);
        await _repository.SaveChangesAsync(cancellationToken);

        return MapToDetailDto(person);
    }

    public async Task<AnschriftDto> AddAnschriftAsync(
        int personId,
        CreateAnschriftRequest request,
        CancellationToken cancellationToken = default)
    {
        var person = await _repository.GetByIdAsync(personId, cancellationToken)
            ?? throw new NotFoundException($"Person mit ID {personId} wurde nicht gefunden.");

        var anschrift = Anschrift.Create(
            person.PersonId,
            request.Postleitzahl,
            request.Ort,
            request.Strasse,
            request.Hausnummer);

        await _repository.AddAnschriftAsync(anschrift, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return MapToAnschriftDto(anschrift);
    }

    public async Task RemoveAnschriftAsync(
        int personId,
        int anschriftId,
        CancellationToken cancellationToken = default)
    {
        var anschrift = await _repository.GetAnschriftAsync(personId, anschriftId, cancellationToken)
            ?? throw new NotFoundException($"Anschrift mit ID {anschriftId} für Person {personId} wurde nicht gefunden.");

        _repository.RemoveAnschrift(anschrift);
        await _repository.SaveChangesAsync(cancellationToken);
    }

    public async Task<TelefonverbindungDto> AddTelefonverbindungAsync(
        int personId,
        CreateTelefonverbindungRequest request,
        CancellationToken cancellationToken = default)
    {
        var person = await _repository.GetByIdAsync(personId, cancellationToken)
            ?? throw new NotFoundException($"Person mit ID {personId} wurde nicht gefunden.");

        var telefonverbindung = Telefonverbindung.Create(person.PersonId, request.Nummer);

        await _repository.AddTelefonverbindungAsync(telefonverbindung, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return MapToTelefonverbindungDto(telefonverbindung);
    }

    public async Task RemoveTelefonverbindungAsync(
        int personId,
        int telefonverbindungId,
        CancellationToken cancellationToken = default)
    {
        var telefonverbindung = await _repository.GetTelefonverbindungAsync(personId, telefonverbindungId, cancellationToken)
            ?? throw new NotFoundException($"Telefonverbindung mit ID {telefonverbindungId} für Person {personId} wurde nicht gefunden.");

        _repository.RemoveTelefonverbindung(telefonverbindung);
        await _repository.SaveChangesAsync(cancellationToken);
    }

    private static PersonSummaryDto MapToSummaryDto(Person person) =>
        new(
            person.PersonId,
            person.Vorname,
            person.Name,
            person.Geburtsdatum,
            person.NameGross);

    private static PersonDetailDto MapToDetailDto(Person person) =>
        new(
            person.PersonId,
            person.Vorname,
            person.Name,
            person.Geburtsdatum,
            person.NameGross,
            person.Anschriften
                .OrderBy(a => a.AnschriftId)
                .Select(MapToAnschriftDto)
                .ToList(),
            person.Telefonverbindungen
                .OrderBy(t => t.TelefonverbindungId)
                .Select(MapToTelefonverbindungDto)
                .ToList());

    private static AnschriftDto MapToAnschriftDto(Anschrift anschrift) =>
        new(
            anschrift.AnschriftId,
            anschrift.Postleitzahl,
            anschrift.Ort,
            anschrift.Strasse,
            anschrift.Hausnummer);

    private static TelefonverbindungDto MapToTelefonverbindungDto(Telefonverbindung telefonverbindung) =>
        new(
            telefonverbindung.TelefonverbindungId,
            telefonverbindung.Nummer,
            telefonverbindung.IstGueltig);
}
