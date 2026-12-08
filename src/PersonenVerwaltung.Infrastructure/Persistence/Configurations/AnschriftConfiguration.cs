using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PersonenVerwaltung.Domain.Entities;

namespace PersonenVerwaltung.Infrastructure.Persistence.Configurations;

public sealed class AnschriftConfiguration : IEntityTypeConfiguration<Anschrift>
{
    public void Configure(EntityTypeBuilder<Anschrift> builder)
    {
        builder.ToTable("anschrift");

        builder.HasKey(a => a.AnschriftId);

        builder.Property(a => a.AnschriftId)
            .HasColumnName("anschriftid")
            .ValueGeneratedOnAdd();

        builder.Property(a => a.PersonId)
            .HasColumnName("personid")
            .IsRequired();

        builder.Property(a => a.Postleitzahl)
            .HasColumnName("postleitzahl")
            .HasMaxLength(Anschrift.MaxPostleitzahlLength)
            .IsRequired();

        builder.Property(a => a.Ort)
            .HasColumnName("ort")
            .HasMaxLength(Anschrift.MaxOrtLength)
            .IsRequired();

        builder.Property(a => a.Strasse)
            .HasColumnName("strasse")
            .HasMaxLength(Anschrift.MaxStrasseLength)
            .IsRequired();

        builder.Property(a => a.Hausnummer)
            .HasColumnName("hausnummer")
            .HasMaxLength(Anschrift.MaxHausnummerLength)
            .IsRequired();
    }
}
