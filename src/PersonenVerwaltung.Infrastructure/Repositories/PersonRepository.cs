using Microsoft.EntityFrameworkCore;
using PersonenVerwaltung.Application.Interfaces;
using PersonenVerwaltung.Domain.Entities;
using PersonenVerwaltung.Infrastructure.Persistence;

namespace PersonenVerwaltung.Infrastructure.Repositories;

public sealed class PersonRepository : IPersonRepository
{
    private readonly PersonenDbContext _dbContext;

    public PersonRepository(PersonenDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<Person>> SearchAsync(
        string? nameFilter,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Person> query = _dbContext.Personen.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(nameFilter))
        {
            var term = nameFilter.Trim().ToLower();
            query = query.Where(p =>
                p.Vorname.ToLower().Contains(term) ||
                p.Name.ToLower().Contains(term) ||
                (p.Vorname + " " + p.Name).ToLower().Contains(term) ||
                (p.Name + " " + p.Vorname).ToLower().Contains(term));
        }

        return await query
            .OrderBy(p => p.Name)
            .ThenBy(p => p.Vorname)
            .ThenBy(p => p.PersonId)
            .ToListAsync(cancellationToken);
    }

    public Task<Person?> GetByIdWithDetailsAsync(
        int personId,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Personen
            .Include(p => p.Anschriften)
            .Include(p => p.Telefonverbindungen)
            .AsSplitQuery()
            .FirstOrDefaultAsync(p => p.PersonId == personId, cancellationToken);
    }

    public Task<Person?> GetByIdAsync(
        int personId,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Personen
            .FirstOrDefaultAsync(p => p.PersonId == personId, cancellationToken);
    }

    public Task<Anschrift?> GetAnschriftAsync(
        int personId,
        int anschriftId,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Anschriften
            .FirstOrDefaultAsync(
                a => a.PersonId == personId && a.AnschriftId == anschriftId,
                cancellationToken);
    }

    public Task<Telefonverbindung?> GetTelefonverbindungAsync(
        int personId,
        int telefonverbindungId,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Telefonverbindungen
            .FirstOrDefaultAsync(
                t => t.PersonId == personId && t.TelefonverbindungId == telefonverbindungId,
                cancellationToken);
    }

    public async Task AddAnschriftAsync(Anschrift anschrift, CancellationToken cancellationToken = default)
    {
        await _dbContext.Anschriften.AddAsync(anschrift, cancellationToken);
    }

    public void RemoveAnschrift(Anschrift anschrift)
    {
        _dbContext.Anschriften.Remove(anschrift);
    }

    public async Task AddTelefonverbindungAsync(
        Telefonverbindung telefonverbindung,
        CancellationToken cancellationToken = default)
    {
        await _dbContext.Telefonverbindungen.AddAsync(telefonverbindung, cancellationToken);
    }

    public void RemoveTelefonverbindung(Telefonverbindung telefonverbindung)
    {
        _dbContext.Telefonverbindungen.Remove(telefonverbindung);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }
}
