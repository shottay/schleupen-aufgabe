using PersonenVerwaltung.Domain.Entities;

namespace PersonenVerwaltung.Application.Interfaces;

public interface IPersonRepository
{
    Task<IReadOnlyList<Person>> SearchAsync(string? nameFilter, CancellationToken cancellationToken = default);
    Task<Person?> GetByIdWithDetailsAsync(int personId, CancellationToken cancellationToken = default);
    Task<Person?> GetByIdAsync(int personId, CancellationToken cancellationToken = default);
    Task<Anschrift?> GetAnschriftAsync(int personId, int anschriftId, CancellationToken cancellationToken = default);
    Task<Telefonverbindung?> GetTelefonverbindungAsync(int personId, int telefonverbindungId, CancellationToken cancellationToken = default);
    Task AddAnschriftAsync(Anschrift anschrift, CancellationToken cancellationToken = default);
    void RemoveAnschrift(Anschrift anschrift);
    Task AddTelefonverbindungAsync(Telefonverbindung telefonverbindung, CancellationToken cancellationToken = default);
    void RemoveTelefonverbindung(Telefonverbindung telefonverbindung);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
