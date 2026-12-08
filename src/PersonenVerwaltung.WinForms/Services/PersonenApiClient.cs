using System.Net.Http.Json;
using System.Text.Json;
using PersonenVerwaltung.Application.DTOs;

namespace PersonenVerwaltung.WinForms.Services;

public sealed class ApiException : Exception
{
    public int StatusCode { get; }

    public ApiException(int statusCode, string message) : base(message)
    {
        StatusCode = statusCode;
    }
}

public sealed class PersonenApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly HttpClient _httpClient;

    public PersonenApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IReadOnlyList<PersonSummaryDto>> GetPersonenAsync(
        string? nameFilter,
        CancellationToken cancellationToken = default)
    {
        var url = string.IsNullOrWhiteSpace(nameFilter)
            ? "api/personen"
            : $"api/personen?name={Uri.EscapeDataString(nameFilter.Trim())}";

        using var response = await _httpClient.GetAsync(url, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);

        return await response.Content.ReadFromJsonAsync<List<PersonSummaryDto>>(JsonOptions, cancellationToken)
            ?? new List<PersonSummaryDto>();
    }

    public async Task<PersonDetailDto> GetPersonDetailsAsync(
        int personId,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync($"api/personen/{personId}", cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);

        return await response.Content.ReadFromJsonAsync<PersonDetailDto>(JsonOptions, cancellationToken)
            ?? throw new ApiException((int)response.StatusCode, "Leere Antwort vom Server erhalten.");
    }

    public async Task<PersonDetailDto> UpdatePersonNameAsync(
        int personId,
        UpdatePersonNameRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PutAsJsonAsync(
            $"api/personen/{personId}/name",
            request,
            JsonOptions,
            cancellationToken);

        await EnsureSuccessAsync(response, cancellationToken);

        return await response.Content.ReadFromJsonAsync<PersonDetailDto>(JsonOptions, cancellationToken)
            ?? throw new ApiException((int)response.StatusCode, "Leere Antwort vom Server erhalten.");
    }

    public async Task<AnschriftDto> AddAnschriftAsync(
        int personId,
        CreateAnschriftRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsJsonAsync(
            $"api/personen/{personId}/anschriften",
            request,
            JsonOptions,
            cancellationToken);

        await EnsureSuccessAsync(response, cancellationToken);

        return await response.Content.ReadFromJsonAsync<AnschriftDto>(JsonOptions, cancellationToken)
            ?? throw new ApiException((int)response.StatusCode, "Leere Antwort vom Server erhalten.");
    }

    public async Task RemoveAnschriftAsync(
        int personId,
        int anschriftId,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.DeleteAsync(
            $"api/personen/{personId}/anschriften/{anschriftId}",
            cancellationToken);

        await EnsureSuccessAsync(response, cancellationToken);
    }

    public async Task<TelefonverbindungDto> AddTelefonverbindungAsync(
        int personId,
        CreateTelefonverbindungRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsJsonAsync(
            $"api/personen/{personId}/telefonverbindungen",
            request,
            JsonOptions,
            cancellationToken);

        await EnsureSuccessAsync(response, cancellationToken);

        return await response.Content.ReadFromJsonAsync<TelefonverbindungDto>(JsonOptions, cancellationToken)
            ?? throw new ApiException((int)response.StatusCode, "Leere Antwort vom Server erhalten.");
    }

    public async Task RemoveTelefonverbindungAsync(
        int personId,
        int telefonverbindungId,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.DeleteAsync(
            $"api/personen/{personId}/telefonverbindungen/{telefonverbindungId}",
            cancellationToken);

        await EnsureSuccessAsync(response, cancellationToken);
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var errorMessage = $"API-Fehler ({(int)response.StatusCode} {response.ReasonPhrase})";
        try
        {
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            if (!string.IsNullOrWhiteSpace(body))
            {
                using var doc = JsonDocument.Parse(body);
                if (doc.RootElement.TryGetProperty("detail", out var detailProp) &&
                    !string.IsNullOrWhiteSpace(detailProp.GetString()))
                {
                    errorMessage = detailProp.GetString()!;
                }
                else if (doc.RootElement.TryGetProperty("title", out var titleProp) &&
                         !string.IsNullOrWhiteSpace(titleProp.GetString()))
                {
                    errorMessage = titleProp.GetString()!;
                }
            }
        }
        catch (JsonException)
        {
            // Fallback to default HTTP status message
        }

        throw new ApiException((int)response.StatusCode, errorMessage);
    }
}
