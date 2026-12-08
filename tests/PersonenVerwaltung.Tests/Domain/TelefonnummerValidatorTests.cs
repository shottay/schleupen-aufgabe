using PersonenVerwaltung.Domain.Validation;

namespace PersonenVerwaltung.Tests.Domain;

public sealed class TelefonnummerValidatorTests
{
    [Theory]
    [InlineData("0351 123456")]
    [InlineData("+49 170 1112223")]
    [InlineData("030-987654")]
    [InlineData("+49 (351) 777/888")]
    [InlineData("0110")]
    public void IsValid_ReturnsTrue_ForValidPhoneNumbers(string nummer)
    {
        Assert.True(TelefonnummerValidator.IsValid(nummer));
        Assert.Null(TelefonnummerValidator.GetValidationError(nummer));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("351999888")]
    [InlineData("4930111222")]
    [InlineData("1234567")]
    [InlineData("+49 abc 123")]
    [InlineData("01")]
    [InlineData("+1")]
    [InlineData("+49 123456789012345678901234567890")]
    public void IsValid_ReturnsFalse_ForInvalidPhoneNumbers(string nummer)
    {
        Assert.False(TelefonnummerValidator.IsValid(nummer));
        Assert.NotNull(TelefonnummerValidator.GetValidationError(nummer));
    }
}
