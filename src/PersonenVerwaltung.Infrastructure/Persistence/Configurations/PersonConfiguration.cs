using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PersonenVerwaltung.Domain.Entities;

namespace PersonenVerwaltung.Infrastructure.Persistence.Configurations;

public sealed class PersonConfiguration : IEntityTypeConfiguration<Person>
{
    public void Configure(EntityTypeBuilder<Person> builder)
    {
        builder.ToTable("person");

        builder.HasKey(p => p.PersonId);

        builder.Property(p => p.PersonId)
            .HasColumnName("personid")
            .ValueGeneratedOnAdd();

        builder.Property(p => p.Name)
            .HasColumnName("name")
            .HasMaxLength(Person.MaxNameLength)
            .IsRequired();

        builder.Property(p => p.Vorname)
            .HasColumnName("vorname")
            .HasMaxLength(Person.MaxNameLength)
            .IsRequired();

        builder.Property(p => p.Geburtsdatum)
            .HasColumnName("geburtsdatum")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(p => p.NameGross)
            .HasColumnName("namegross")
            .HasMaxLength(201);

        builder.HasMany(p => p.Anschriften)
            .WithOne(a => a.Person)
            .HasForeignKey(a => a.PersonId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(p => p.Telefonverbindungen)
            .WithOne(t => t.Person)
            .HasForeignKey(t => t.PersonId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
