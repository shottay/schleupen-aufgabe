using Microsoft.EntityFrameworkCore;
using PersonenVerwaltung.Domain.Entities;

namespace PersonenVerwaltung.Infrastructure.Persistence;

public class PersonenDbContext : DbContext
{
    public PersonenDbContext(DbContextOptions<PersonenDbContext> options) : base(options)
    {
    }

    public DbSet<Person> Personen => Set<Person>();
    public DbSet<Anschrift> Anschriften => Set<Anschrift>();
    public DbSet<Telefonverbindung> Telefonverbindungen => Set<Telefonverbindung>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PersonenDbContext).Assembly);
    }
}
