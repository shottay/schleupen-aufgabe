using System.ComponentModel;
using PersonenVerwaltung.Application.DTOs;
using PersonenVerwaltung.WinForms.Services;

namespace PersonenVerwaltung.WinForms.Forms;

public sealed class MainForm : Form
{
    private readonly PersonenApiClient _apiClient;

    private readonly TextBox _txtSuchname = new();
    private readonly Button _btnLaden = new();
    private readonly Button _btnDetails = new();
    private readonly DataGridView _dgvPersonen = new();
    private readonly StatusStrip _statusStrip = new();
    private readonly ToolStripStatusLabel _statusLabel = new();

    public MainForm(PersonenApiClient apiClient)
    {
        _apiClient = apiClient;
        InitializeLayout();
    }

    private void InitializeLayout()
    {
        Text = "Personenverwaltung";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(760, 480);
        Size = new Size(860, 560);
        Font = new Font("Segoe UI", 9.5f);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(12),
            ColumnCount = 1,
            RowCount = 2
        };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        var searchBar = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            ColumnCount = 4,
            RowCount = 1,
            Margin = new Padding(0, 0, 0, 10)
        };
        searchBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        searchBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        searchBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        searchBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        var lblSuche = new Label
        {
            Text = "Name (optional):",
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(0, 6, 8, 6)
        };

        _txtSuchname.Dock = DockStyle.Fill;
        _txtSuchname.PlaceholderText = "Vor- oder Nachname eingeben ...";

        _btnLaden.Text = "Personen laden";
        _btnLaden.AutoSize = true;
        _btnLaden.Padding = new Padding(10, 2, 10, 2);
        _btnLaden.Margin = new Padding(8, 0, 0, 0);
        _btnLaden.Click += async (_, _) => await LoadPersonenAsync();

        _btnDetails.Text = "Details anzeigen";
        _btnDetails.AutoSize = true;
        _btnDetails.Padding = new Padding(10, 2, 10, 2);
        _btnDetails.Margin = new Padding(8, 0, 0, 0);
        _btnDetails.Enabled = false;
        _btnDetails.Click += async (_, _) => await OpenSelectedPersonDetailsAsync();

        AcceptButton = _btnLaden;

        searchBar.Controls.Add(lblSuche, 0, 0);
        searchBar.Controls.Add(_txtSuchname, 1, 0);
        searchBar.Controls.Add(_btnLaden, 2, 0);
        searchBar.Controls.Add(_btnDetails, 3, 0);

        ConfigurePersonenGrid();

        root.Controls.Add(searchBar, 0, 0);
        root.Controls.Add(_dgvPersonen, 0, 1);

        _statusLabel.Text = "Bereit – klicken Sie auf \"Personen laden\", um Datensätze abzurufen.";
        _statusStrip.Items.Add(_statusLabel);

        Controls.Add(root);
        Controls.Add(_statusStrip);
    }

    private void ConfigurePersonenGrid()
    {
        _dgvPersonen.Dock = DockStyle.Fill;
        _dgvPersonen.AutoGenerateColumns = false;
        _dgvPersonen.ReadOnly = true;
        _dgvPersonen.AllowUserToAddRows = false;
        _dgvPersonen.AllowUserToDeleteRows = false;
        _dgvPersonen.MultiSelect = false;
        _dgvPersonen.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _dgvPersonen.RowHeadersVisible = false;
        _dgvPersonen.BackgroundColor = SystemColors.Window;

        _dgvPersonen.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "PersonId",
            HeaderText = "ID",
            DataPropertyName = nameof(PersonSummaryDto.PersonId),
            Width = 60
        });
        _dgvPersonen.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Vorname",
            HeaderText = "Vorname",
            DataPropertyName = nameof(PersonSummaryDto.Vorname),
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        });
        _dgvPersonen.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Name",
            HeaderText = "Nachname",
            DataPropertyName = nameof(PersonSummaryDto.Name),
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        });
        _dgvPersonen.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Geburtsdatum",
            HeaderText = "Geburtsdatum",
            DataPropertyName = nameof(PersonSummaryDto.Geburtsdatum),
            Width = 130,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy" }
        });

        // Startet bewusst mit leerer Ergebnistabelle
        _dgvPersonen.DataSource = new BindingList<PersonSummaryDto>();

        _dgvPersonen.SelectionChanged += (_, _) =>
        {
            _btnDetails.Enabled = _dgvPersonen.SelectedRows.Count > 0;
        };

        _dgvPersonen.CellDoubleClick += async (_, e) =>
        {
            if (e.RowIndex >= 0)
            {
                await OpenSelectedPersonDetailsAsync();
            }
        };
    }

    private async Task LoadPersonenAsync()
    {
        try
        {
            Cursor = Cursors.WaitCursor;
            _btnLaden.Enabled = false;
            _statusLabel.Text = "Lade Personendaten ...";

            var filter = _txtSuchname.Text;
            var personen = await _apiClient.GetPersonenAsync(filter);

            _dgvPersonen.DataSource = new BindingList<PersonSummaryDto>(personen.ToList());
            _btnDetails.Enabled = _dgvPersonen.SelectedRows.Count > 0;

            _statusLabel.Text = personen.Count switch
            {
                0 => "Keine passenden Personendatensätze gefunden.",
                1 => "1 Personendatensatz geladen. Doppelklick oder \"Details anzeigen\" für Details.",
                _ => $"{personen.Count} Personendatensätze geladen. Doppelklick oder \"Details anzeigen\" für Details."
            };
        }
        catch (ApiException ex)
        {
            _statusLabel.Text = "Fehler beim Laden.";
            MessageBox.Show(this, ex.Message, "Fehler vom Webservice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (TaskCanceledException)
        {
            _statusLabel.Text = "Zeitüberschreitung bei der Anfrage.";
            MessageBox.Show(
                this,
                "Der Webservice hat nicht rechtzeitig geantwortet (Zeitüberschreitung nach 15 Sekunden).\nBitte prüfen Sie die Verbindung und versuchen Sie es erneut.",
                "Zeitüberschreitung",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
        catch (HttpRequestException ex)
        {
            _statusLabel.Text = "Webservice nicht erreichbar.";
            MessageBox.Show(
                this,
                $"Die Verbindung zum Webservice ist fehlgeschlagen.\nBitte prüfen Sie, ob PersonenVerwaltung.Api gestartet ist.\n\nDetails: {ex.Message}",
                "Verbindungsfehler",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            _statusLabel.Text = "Unerwarteter Fehler.";
            MessageBox.Show(
                this,
                $"Ein unerwarteter Fehler ist aufgetreten.\n\nDetails: {ex.Message}",
                "Fehler",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            _btnLaden.Enabled = true;
            Cursor = Cursors.Default;
            Cursor.Current = Cursors.Default;
        }
    }

    private async Task OpenSelectedPersonDetailsAsync()
    {
        if (_dgvPersonen.CurrentRow?.DataBoundItem is not PersonSummaryDto selectedPerson)
        {
            return;
        }

        using var dialog = new PersonDetailDialog(_apiClient, selectedPerson.PersonId);
        dialog.ShowDialog(this);

        if (dialog.HasChanges)
        {
            await LoadPersonenAsync();
        }
    }
}
