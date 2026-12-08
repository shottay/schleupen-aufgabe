using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PersonenVerwaltung.Domain.Entities;

namespace PersonenVerwaltung.Infrastructure.Persistence.Configurations;

public sealed class TelefonverbindungConfiguration : IEntityTypeConfiguration<Telefonverbindung>
{
    public void Configure(EntityTypeBuilder<Telefonverbindung> builder)
    {
        builder.ToTable("telefonverbindung");

        builder.HasKey(t => t.TelefonverbindungId);

        builder.Property(t => t.TelefonverbindungId)
            .HasColumnName("telefonverbindungid")
            .ValueGeneratedOnAdd();

        builder.Property(t => t.PersonId)
            .HasColumnName("personid")
            .IsRequired();

        builder.Property(t => t.Nummer)
            .HasColumnName("nummer")
            .HasMaxLength(Telefonverbindung.MaxNummerLength)
            .IsRequired();

        builder.Ignore(t => t.IstGueltig);
    }
}
