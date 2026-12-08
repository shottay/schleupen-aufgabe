using Microsoft.EntityFrameworkCore;
using PersonenVerwaltung.Application.DTOs;
using PersonenVerwaltung.Application.Services;
using PersonenVerwaltung.Domain.Entities;
using PersonenVerwaltung.Domain.Exceptions;
using PersonenVerwaltung.Infrastructure.Persistence;
using PersonenVerwaltung.Infrastructure.Repositories;

namespace PersonenVerwaltung.Tests.Application;

public sealed class PersonServiceTests
{
    private static PersonenDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<PersonenDbContext>()
            .UseInMemoryDatabase($"PersonServiceTests_{Guid.NewGuid()}")
            .Options;

        var context = new PersonenDbContext(options);

        var max = new Person
        {
            PersonId = 1,
            Vorname = "Max",
            Name = "Mustermann",
            Geburtsdatum = new DateOnly(1985, 4, 12),
            NameGross = "MAX MUSTERMANN",
            Anschriften =
            {
                new Anschrift
                {
                    AnschriftId = 1,
                    PersonId = 1,
                    Postleitzahl = "01067",
                    Ort = "Dresden",
                    Strasse = "Prager Straße",
                    Hausnummer = "10"
                }
            },
            Telefonverbindungen =
            {
                new Telefonverbindung { TelefonverbindungId = 1, PersonId = 1, Nummer = "0351 123456" },
                new Telefonverbindung { TelefonverbindungId = 2, PersonId = 1, Nummer = "351999888" }
            }
        };

        var baerbel = new Person
        {
            PersonId = 2,
            Vorname = "Bärbel",
            Name = "Müller",
            Geburtsdatum = new DateOnly(1990, 9, 23),
            NameGross = "BÄRBEL MÜLLER"
        };

        context.Personen.AddRange(max, baerbel);
        context.SaveChanges();
        return context;
    }

    [Fact]
    public async Task GetPersonenAsync_FiltersCaseInsensitivelyAcrossFirstLastAndFullName()
    {
        await using var context = CreateInMemoryContext();
        var service = new PersonService(new PersonRepository(context));

        var all = await service.GetPersonenAsync(null);
        var byLast = await service.GetPersonenAsync("muster");
        var byFirst = await service.GetPersonenAsync("BÄRB");
        var byFull = await service.GetPersonenAsync("max mustermann");

        Assert.Equal(2, all.Count);
        Assert.Single(byLast);
        Assert.Equal("Mustermann", byLast[0].Name);
        Assert.Single(byFirst);
        Assert.Equal("Müller", byFirst[0].Name);
        Assert.Single(byFull);
        Assert.Equal(1, byFull[0].PersonId);
    }

    [Fact]
    public async Task GetPersonDetailsAsync_MarksInvalidExistingPhoneNumbers()
    {
        await using var context = CreateInMemoryContext();
        var service = new PersonService(new PersonRepository(context));

        var details = await service.GetPersonDetailsAsync(1);

        Assert.Equal(2, details.Telefonverbindungen.Count);
        Assert.True(details.Telefonverbindungen.Single(t => t.Nummer == "0351 123456").IstGueltig);
        Assert.False(details.Telefonverbindungen.Single(t => t.Nummer == "351999888").IstGueltig);
    }

    [Fact]
    public async Task AddTelefonverbindungAsync_RejectsInvalidNumber()
    {
        await using var context = CreateInMemoryContext();
        var service = new PersonService(new PersonRepository(context));

        await Assert.ThrowsAsync<DomainValidationException>(() =>
            service.AddTelefonverbindungAsync(1, new CreateTelefonverbindungRequest("1234567")));
    }

    [Fact]
    public async Task UpdatePersonName_And_ManageAddressesAndPhones_PersistsChanges()
    {
        await using var context = CreateInMemoryContext();
        var service = new PersonService(new PersonRepository(context));

        var updated = await service.UpdatePersonNameAsync(1, new UpdatePersonNameRequest("Maximilian", "Muster"));
        Assert.Equal("Maximilian", updated.Vorname);
        Assert.Equal("Muster", updated.Name);
        Assert.Equal("MAXIMILIAN MUSTER", updated.NameGross);

        var addedAddress = await service.AddAnschriftAsync(1, new CreateAnschriftRequest("01097", "Dresden", "Hauptstraße", "22a"));
        Assert.Equal("01097", addedAddress.Postleitzahl);

        await service.RemoveAnschriftAsync(1, addedAddress.AnschriftId);

        var addedPhone = await service.AddTelefonverbindungAsync(1, new CreateTelefonverbindungRequest("+49 351 555666"));
        Assert.True(addedPhone.IstGueltig);

        await service.RemoveTelefonverbindungAsync(1, addedPhone.TelefonverbindungId);

        var refreshed = await service.GetPersonDetailsAsync(1);
        Assert.Single(refreshed.Anschriften);
        Assert.Equal(2, refreshed.Telefonverbindungen.Count);
    }

    [Fact]
    public async Task GetPersonDetailsAsync_ThrowsNotFoundException_WhenPersonDoesNotExist()
    {
        await using var context = CreateInMemoryContext();
        var service = new PersonService(new PersonRepository(context));

        await Assert.ThrowsAsync<NotFoundException>(() => service.GetPersonDetailsAsync(999));
    }
}
