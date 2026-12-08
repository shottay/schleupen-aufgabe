using PersonenVerwaltung.Application.DTOs;

namespace PersonenVerwaltung.Application.Interfaces;

public interface IPersonService
{
    Task<IReadOnlyList<PersonSummaryDto>> GetPersonenAsync(string? nameFilter, CancellationToken cancellationToken = default);
    Task<PersonDetailDto> GetPersonDetailsAsync(int personId, CancellationToken cancellationToken = default);
    Task<PersonDetailDto> UpdatePersonNameAsync(int personId, UpdatePersonNameRequest request, CancellationToken cancellationToken = default);
    Task<AnschriftDto> AddAnschriftAsync(int personId, CreateAnschriftRequest request, CancellationToken cancellationToken = default);
    Task RemoveAnschriftAsync(int personId, int anschriftId, CancellationToken cancellationToken = default);
    Task<TelefonverbindungDto> AddTelefonverbindungAsync(int personId, CreateTelefonverbindungRequest request, CancellationToken cancellationToken = default);
    Task RemoveTelefonverbindungAsync(int personId, int telefonverbindungId, CancellationToken cancellationToken = default);
}
