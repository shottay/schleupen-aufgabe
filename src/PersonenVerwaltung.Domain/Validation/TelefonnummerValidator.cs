using System.Text.RegularExpressions;
using PersonenVerwaltung.Domain.Entities;

namespace PersonenVerwaltung.Domain.Validation;

public static partial class TelefonnummerValidator
{
    private static readonly Regex AllowedCharsRegex = CreateAllowedCharsRegex();

    public static bool IsValid(string? nummer) => GetValidationError(nummer) is null;

    public static string? GetValidationError(string? nummer)
    {
        var trimmed = (nummer ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(trimmed))
        {
            return "Telefonnummer darf nicht leer sein.";
        }

        if (trimmed.Length > Telefonverbindung.MaxNummerLength)
        {
            return $"Telefonnummer darf maximal {Telefonverbindung.MaxNummerLength} Zeichen lang sein.";
        }

        if (!trimmed.StartsWith('0') && !trimmed.StartsWith('+'))
        {
            return "Telefonnummer muss mit '0' oder '+' beginnen.";
        }

        if (!AllowedCharsRegex.IsMatch(trimmed))
        {
            return "Telefonnummer enthält unzulässige Zeichen (erlaubt sind Ziffern, Leerzeichen sowie '-', '/' und '()').";
        }

        var digitCount = trimmed.Count(char.IsDigit);
        if (digitCount < 3)
        {
            return "Telefonnummer muss mindestens 3 Ziffern enthalten.";
        }

        return null;
    }

    [GeneratedRegex(@"^(\+|0)[0-9\s\-/()]+$", RegexOptions.Compiled)]
    private static partial Regex CreateAllowedCharsRegex();
}
