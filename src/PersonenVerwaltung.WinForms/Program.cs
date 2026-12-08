using PersonenVerwaltung.WinForms.Forms;
using PersonenVerwaltung.WinForms.Services;

namespace PersonenVerwaltung.WinForms;

internal static class Program
{
    private const string DefaultApiBaseUrl = "http://localhost:5035";

    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var baseUrl = Environment.GetEnvironmentVariable("PERSONEN_API_URL");
        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            baseUrl = DefaultApiBaseUrl;
        }

        if (!baseUrl.EndsWith('/'))
        {
            baseUrl += "/";
        }

        using var httpClient = new HttpClient
        {
            BaseAddress = new Uri(baseUrl),
            Timeout = TimeSpan.FromSeconds(15)
        };

        var apiClient = new PersonenApiClient(httpClient);
        System.Windows.Forms.Application.Run(new MainForm(apiClient));
    }
}
