using System.Globalization;
using PersonenVerwaltung.Domain.Exceptions;

namespace PersonenVerwaltung.Domain.Entities;

public class Person
{
    public const int MaxNameLength = 100;

    public int PersonId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Vorname { get; set; } = string.Empty;
    public DateOnly Geburtsdatum { get; set; }
    public string? NameGross { get; set; }

    public ICollection<Anschrift> Anschriften { get; set; } = new List<Anschrift>();
    public ICollection<Telefonverbindung> Telefonverbindungen { get; set; } = new List<Telefonverbindung>();

    public void UpdateName(string vorname, string name)
    {
        var trimmedVorname = (vorname ?? string.Empty).Trim();
        var trimmedName = (name ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(trimmedVorname))
        {
            throw new DomainValidationException("Vorname darf nicht leer sein.");
        }

        if (trimmedVorname.Length > MaxNameLength)
        {
            throw new DomainValidationException($"Vorname darf maximal {MaxNameLength} Zeichen lang sein.");
        }

        if (string.IsNullOrWhiteSpace(trimmedName))
        {
            throw new DomainValidationException("Nachname darf nicht leer sein.");
        }

        if (trimmedName.Length > MaxNameLength)
        {
            throw new DomainValidationException($"Nachname darf maximal {MaxNameLength} Zeichen lang sein.");
        }

        Vorname = trimmedVorname;
        Name = trimmedName;
        NameGross = BuildNameGross(trimmedVorname, trimmedName);
    }

    public static string BuildNameGross(string vorname, string name)
    {
        return $"{vorname.Trim()} {name.Trim()}".ToUpper(new CultureInfo("de-DE"));
    }
}
