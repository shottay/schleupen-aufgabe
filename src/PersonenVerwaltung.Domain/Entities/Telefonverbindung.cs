using PersonenVerwaltung.Domain.Exceptions;
using PersonenVerwaltung.Domain.Validation;

namespace PersonenVerwaltung.Domain.Entities;

public class Telefonverbindung
{
    public const int MaxNummerLength = 30;

    public int TelefonverbindungId { get; set; }
    public int PersonId { get; set; }
    public string Nummer { get; set; } = string.Empty;

    public Person? Person { get; set; }

    public bool IstGueltig => TelefonnummerValidator.IsValid(Nummer);

    public static Telefonverbindung Create(int personId, string nummer)
    {
        var trimmed = (nummer ?? string.Empty).Trim();
        var error = TelefonnummerValidator.GetValidationError(trimmed);
        if (error is not null)
        {
            throw new DomainValidationException(error);
        }

        return new Telefonverbindung
        {
            PersonId = personId,
            Nummer = trimmed
        };
    }
}
