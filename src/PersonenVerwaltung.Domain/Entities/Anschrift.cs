using PersonenVerwaltung.Domain.Exceptions;

namespace PersonenVerwaltung.Domain.Entities;

public class Anschrift
{
    public const int MaxPostleitzahlLength = 10;
    public const int MaxOrtLength = 100;
    public const int MaxStrasseLength = 150;
    public const int MaxHausnummerLength = 20;

    public int AnschriftId { get; set; }
    public int PersonId { get; set; }
    public string Postleitzahl { get; set; } = string.Empty;
    public string Ort { get; set; } = string.Empty;
    public string Strasse { get; set; } = string.Empty;
    public string Hausnummer { get; set; } = string.Empty;

    public Person? Person { get; set; }

    public static Anschrift Create(int personId, string postleitzahl, string ort, string strasse, string hausnummer)
    {
        var plz = (postleitzahl ?? string.Empty).Trim();
        var trimmedOrt = (ort ?? string.Empty).Trim();
        var trimmedStrasse = (strasse ?? string.Empty).Trim();
        var trimmedHausnummer = (hausnummer ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(plz) || plz.Length > MaxPostleitzahlLength)
        {
            throw new DomainValidationException($"Postleitzahl muss zwischen 1 und {MaxPostleitzahlLength} Zeichen lang sein.");
        }

        if (string.IsNullOrWhiteSpace(trimmedOrt) || trimmedOrt.Length > MaxOrtLength)
        {
            throw new DomainValidationException($"Ort muss zwischen 1 und {MaxOrtLength} Zeichen lang sein.");
        }

        if (string.IsNullOrWhiteSpace(trimmedStrasse) || trimmedStrasse.Length > MaxStrasseLength)
        {
            throw new DomainValidationException($"Straße muss zwischen 1 und {MaxStrasseLength} Zeichen lang sein.");
        }

        if (string.IsNullOrWhiteSpace(trimmedHausnummer) || trimmedHausnummer.Length > MaxHausnummerLength)
        {
            throw new DomainValidationException($"Hausnummer muss zwischen 1 und {MaxHausnummerLength} Zeichen lang sein.");
        }

        return new Anschrift
        {
            PersonId = personId,
            Postleitzahl = plz,
            Ort = trimmedOrt,
            Strasse = trimmedStrasse,
            Hausnummer = trimmedHausnummer
        };
    }
}
