using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using PersonenVerwaltung.Application.DTOs;
using PersonenVerwaltung.Domain.Entities;
using PersonenVerwaltung.Infrastructure.Persistence;

namespace PersonenVerwaltung.Tests.Api;

public sealed class PersonenApiFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName = $"PersonenApiTests_{Guid.NewGuid()}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll(typeof(DbContextOptions<PersonenDbContext>));
            services.RemoveAll(typeof(PersonenDbContext));

            services.AddDbContext<PersonenDbContext>(options =>
                options.UseInMemoryDatabase(_databaseName));

            using var scope = services.BuildServiceProvider().CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<PersonenDbContext>();
            db.Database.EnsureCreated();

            if (!db.Personen.Any())
            {
                db.Personen.AddRange(
                    new Person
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
                    },
                    new Person
                    {
                        PersonId = 2,
                        Vorname = "Sophie",
                        Name = "Becker",
                        Geburtsdatum = new DateOnly(1995, 11, 30),
                        NameGross = "SOPHIE BECKER"
                    });

                db.SaveChanges();
            }
        });
    }
}

public sealed class PersonenApiIntegrationTests
{
    [Fact]
    public async Task GetPersonen_ReturnsAllAndFilteredResults()
    {
        await using var factory = new PersonenApiFactory();
        var client = factory.CreateClient();

        var all = await client.GetFromJsonAsync<List<PersonSummaryDto>>("/api/personen");
        Assert.NotNull(all);
        Assert.Equal(2, all.Count);

        var filtered = await client.GetFromJsonAsync<List<PersonSummaryDto>>("/api/personen?name=becker");
        Assert.NotNull(filtered);
        Assert.Single(filtered);
        Assert.Equal("Sophie", filtered[0].Vorname);
    }

    [Fact]
    public async Task GetPersonDetails_ReturnsDetailsWithPhoneValidationFlags()
    {
        await using var factory = new PersonenApiFactory();
        var client = factory.CreateClient();

        var details = await client.GetFromJsonAsync<PersonDetailDto>("/api/personen/1");

        Assert.NotNull(details);
        Assert.Equal("Max", details.Vorname);
        Assert.Single(details.Anschriften);
        Assert.Equal(2, details.Telefonverbindungen.Count);
        Assert.Contains(details.Telefonverbindungen, t => t.Nummer == "0351 123456" && t.IstGueltig);
        Assert.Contains(details.Telefonverbindungen, t => t.Nummer == "351999888" && !t.IstGueltig);
    }

    [Fact]
    public async Task GetPersonDetails_Returns404_ForUnknownPerson()
    {
        await using var factory = new PersonenApiFactory();
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/personen/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UpdatePersonName_UpdatesNameAndNameGross()
    {
        await using var factory = new PersonenApiFactory();
        var client = factory.CreateClient();

        var response = await client.PutAsJsonAsync(
            "/api/personen/1/name",
            new UpdatePersonNameRequest("Lukas", "Weber"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updated = await response.Content.ReadFromJsonAsync<PersonDetailDto>();
        Assert.NotNull(updated);
        Assert.Equal("Lukas", updated.Vorname);
        Assert.Equal("Weber", updated.Name);
        Assert.Equal("LUKAS WEBER", updated.NameGross);
    }

    [Fact]
    public async Task AddAndDeleteAnschrift_WorksEndToEnd()
    {
        await using var factory = new PersonenApiFactory();
        var client = factory.CreateClient();

        var createResponse = await client.PostAsJsonAsync(
            "/api/personen/1/anschriften",
            new CreateAnschriftRequest("04109", "Leipzig", "Grimmaische Straße", "8"));

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var created = await createResponse.Content.ReadFromJsonAsync<AnschriftDto>();
        Assert.NotNull(created);
        Assert.Equal("Leipzig", created.Ort);

        var deleteResponse = await client.DeleteAsync($"/api/personen/1/anschriften/{created.AnschriftId}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
    }

    [Fact]
    public async Task AddTelefonverbindung_ValidatesPhoneNumberAndReturnsProblemDetailsOnError()
    {
        await using var factory = new PersonenApiFactory();
        var client = factory.CreateClient();

        var invalidResponse = await client.PostAsJsonAsync(
            "/api/personen/1/telefonverbindungen",
            new CreateTelefonverbindungRequest("1234567"));

        Assert.Equal(HttpStatusCode.BadRequest, invalidResponse.StatusCode);
        var problem = await invalidResponse.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problem);
        Assert.Contains("0", problem.Detail);

        var validResponse = await client.PostAsJsonAsync(
            "/api/personen/1/telefonverbindungen",
            new CreateTelefonverbindungRequest("+49 351 888999"));

        Assert.Equal(HttpStatusCode.Created, validResponse.StatusCode);
        var created = await validResponse.Content.ReadFromJsonAsync<TelefonverbindungDto>();
        Assert.NotNull(created);
        Assert.True(created.IstGueltig);

        var deleteResponse = await client.DeleteAsync($"/api/personen/1/telefonverbindungen/{created.TelefonverbindungId}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
    }
}
