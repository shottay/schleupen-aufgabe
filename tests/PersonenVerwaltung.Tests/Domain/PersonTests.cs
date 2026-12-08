using PersonenVerwaltung.Domain.Entities;
using PersonenVerwaltung.Domain.Exceptions;

namespace PersonenVerwaltung.Tests.Domain;

public sealed class PersonTests
{
    [Fact]
    public void UpdateName_UpdatesVornameNameAndNameGross()
    {
        var person = new Person
        {
            PersonId = 1,
            Vorname = "Bärbel",
            Name = "Müller",
            Geburtsdatum = new DateOnly(1990, 9, 23)
        };

        person.UpdateName("  Jürgen  ", "  Schröder ");

        Assert.Equal("Jürgen", person.Vorname);
        Assert.Equal("Schröder", person.Name);
        Assert.Equal("JÜRGEN SCHRÖDER", person.NameGross);
    }

    [Theory]
    [InlineData("", "Mustermann")]
    [InlineData("   ", "Mustermann")]
    [InlineData("Max", "")]
    [InlineData("Max", "   ")]
    public void UpdateName_ThrowsDomainValidationException_WhenNameIsEmpty(string vorname, string name)
    {
        var person = new Person { PersonId = 1 };

        Assert.Throws<DomainValidationException>(() => person.UpdateName(vorname, name));
    }
}
