using System.ComponentModel;
using PersonenVerwaltung.Application.DTOs;
using PersonenVerwaltung.Domain.Validation;
using PersonenVerwaltung.WinForms.Services;

namespace PersonenVerwaltung.WinForms.Forms;

public sealed class PersonDetailDialog : Form
{
    private readonly PersonenApiClient _apiClient;
    private readonly int _personId;
    private PersonDetailDto? _currentPerson;

    private readonly TextBox _txtVorname = new();
    private readonly TextBox _txtName = new();
    private readonly Label _lblGeburtsdatumValue = new();
    private readonly Label _lblNameGrossValue = new();
    private readonly Button _btnNameSpeichern = new();

    private readonly DataGridView _dgvAnschriften = new();
    private readonly TextBox _txtPlz = new();
    private readonly TextBox _txtOrt = new();
    private readonly TextBox _txtStrasse = new();
    private readonly TextBox _txtHausnummer = new();
    private readonly Button _btnAnschriftHinzufuegen = new();
    private readonly Button _btnAnschriftEntfernen = new();

    private readonly DataGridView _dgvTelefonverbindungen = new();
    private readonly TextBox _txtTelefonnummer = new();
    private readonly Label _lblTelefonValidation = new();
    private readonly Button _btnTelefonHinzufuegen = new();
    private readonly Button _btnTelefonEntfernen = new();

    private readonly Button _btnSchliessen = new();

    public bool HasChanges { get; private set; }

    public PersonDetailDialog(PersonenApiClient apiClient, int personId)
    {
        _apiClient = apiClient;
        _personId = personId;

        InitializeLayout();
        Load += async (_, _) => await LoadPersonDetailsAsync();
    }

    private void InitializeLayout()
    {
        Text = "Personendetails";
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(780, 680);
        Size = new Size(840, 720);
        Font = new Font("Segoe UI", 9.5f);
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = false;
        MinimizeBox = false;

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(12),
            ColumnCount = 1,
            RowCount = 4
        };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        root.Controls.Add(BuildPersonGroup(), 0, 0);
        root.Controls.Add(BuildAnschriftenGroup(), 0, 1);
        root.Controls.Add(BuildTelefonGroup(), 0, 2);
        root.Controls.Add(BuildFooterPanel(), 0, 3);

        Controls.Add(root);
    }

    private GroupBox BuildPersonGroup()
    {
        var group = new GroupBox
        {
            Text = "Personendaten",
            Dock = DockStyle.Fill,
            AutoSize = true,
            Padding = new Padding(10)
        };

        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            ColumnCount = 5,
            RowCount = 2
        };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45f));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45f));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        _txtVorname.Dock = DockStyle.Fill;
        _txtName.Dock = DockStyle.Fill;

        _btnNameSpeichern.Text = "Name speichern";
        _btnNameSpeichern.AutoSize = true;
        _btnNameSpeichern.Padding = new Padding(8, 2, 8, 2);
        _btnNameSpeichern.Click += async (_, _) => await SaveNameAsync();

        _lblGeburtsdatumValue.AutoSize = true;
        _lblGeburtsdatumValue.Anchor = AnchorStyles.Left;

        _lblNameGrossValue.AutoSize = true;
        _lblNameGrossValue.Anchor = AnchorStyles.Left;
        _lblNameGrossValue.ForeColor = Color.DimGray;

        grid.Controls.Add(CreateFieldLabel("Vorname:"), 0, 0);
        grid.Controls.Add(_txtVorname, 1, 0);
        grid.Controls.Add(CreateFieldLabel("Nachname:"), 2, 0);
        grid.Controls.Add(_txtName, 3, 0);
        grid.Controls.Add(_btnNameSpeichern, 4, 0);

        grid.Controls.Add(CreateFieldLabel("Geburtsdatum:"), 0, 1);
        grid.Controls.Add(_lblGeburtsdatumValue, 1, 1);
        grid.Controls.Add(CreateFieldLabel("Großschreibung:"), 2, 1);
        grid.Controls.Add(_lblNameGrossValue, 3, 1);
        grid.SetColumnSpan(_lblNameGrossValue, 2);

        group.Controls.Add(grid);
        return group;
    }

    private GroupBox BuildAnschriftenGroup()
    {
        var group = new GroupBox
        {
            Text = "Anschriften",
            Dock = DockStyle.Fill,
            Padding = new Padding(10)
        };

        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2
        };
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        ConfigureGrid(_dgvAnschriften);
        _dgvAnschriften.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Postleitzahl",
            HeaderText = "PLZ",
            DataPropertyName = nameof(AnschriftDto.Postleitzahl),
            Width = 85
        });
        _dgvAnschriften.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Ort",
            HeaderText = "Ort",
            DataPropertyName = nameof(AnschriftDto.Ort),
            Width = 170
        });
        _dgvAnschriften.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Strasse",
            HeaderText = "Straße",
            DataPropertyName = nameof(AnschriftDto.Strasse),
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        });
        _dgvAnschriften.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Hausnummer",
            HeaderText = "Nr.",
            DataPropertyName = nameof(AnschriftDto.Hausnummer),
            Width = 70
        });
        _dgvAnschriften.SelectionChanged += (_, _) => UpdateActionButtons();

        var inputBar = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            ColumnCount = 6,
            RowCount = 1,
            Margin = new Padding(0, 6, 0, 0)
        };
        inputBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80));
        inputBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30f));
        inputBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45f));
        inputBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70));
        inputBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        inputBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        _txtPlz.Dock = DockStyle.Fill;
        _txtPlz.PlaceholderText = "PLZ";
        _txtOrt.Dock = DockStyle.Fill;
        _txtOrt.PlaceholderText = "Ort";
        _txtStrasse.Dock = DockStyle.Fill;
        _txtStrasse.PlaceholderText = "Straße";
        _txtHausnummer.Dock = DockStyle.Fill;
        _txtHausnummer.PlaceholderText = "Nr.";

        _btnAnschriftHinzufuegen.Text = "Hinzufügen";
        _btnAnschriftHinzufuegen.AutoSize = true;
        _btnAnschriftHinzufuegen.Click += async (_, _) => await AddAnschriftAsync();

        _btnAnschriftEntfernen.Text = "Entfernen";
        _btnAnschriftEntfernen.AutoSize = true;
        _btnAnschriftEntfernen.Enabled = false;
        _btnAnschriftEntfernen.Click += async (_, _) => await RemoveSelectedAnschriftAsync();

        inputBar.Controls.Add(_txtPlz, 0, 0);
        inputBar.Controls.Add(_txtOrt, 1, 0);
        inputBar.Controls.Add(_txtStrasse, 2, 0);
        inputBar.Controls.Add(_txtHausnummer, 3, 0);
        inputBar.Controls.Add(_btnAnschriftHinzufuegen, 4, 0);
        inputBar.Controls.Add(_btnAnschriftEntfernen, 5, 0);

        panel.Controls.Add(_dgvAnschriften, 0, 0);
        panel.Controls.Add(inputBar, 0, 1);

        group.Controls.Add(panel);
        return group;
    }

    private GroupBox BuildTelefonGroup()
    {
        var group = new GroupBox
        {
            Text = "Telefonverbindungen (gültig: Beginn mit '0' oder '+'; ungültige Nummern werden rot markiert)",
            Dock = DockStyle.Fill,
            Padding = new Padding(10)
        };

        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3
        };
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        ConfigureGrid(_dgvTelefonverbindungen);
        _dgvTelefonverbindungen.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Nummer",
            HeaderText = "Telefonnummer",
            DataPropertyName = nameof(TelefonverbindungDto.Nummer),
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        });
        _dgvTelefonverbindungen.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Status",
            HeaderText = "Validierung",
            Width = 170
        });
        _dgvTelefonverbindungen.SelectionChanged += (_, _) => UpdateActionButtons();
        _dgvTelefonverbindungen.CellFormatting += OnTelefonCellFormatting;

        var inputBar = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            ColumnCount = 3,
            RowCount = 1,
            Margin = new Padding(0, 6, 0, 0)
        };
        inputBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        inputBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        inputBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        _txtTelefonnummer.Dock = DockStyle.Fill;
        _txtTelefonnummer.PlaceholderText = "z. B. 0351 123456 oder +49 170 1112223";
        _txtTelefonnummer.TextChanged += (_, _) => ValidateTelefonInputVisual();

        _btnTelefonHinzufuegen.Text = "Hinzufügen";
        _btnTelefonHinzufuegen.AutoSize = true;
        _btnTelefonHinzufuegen.Click += async (_, _) => await AddTelefonverbindungAsync();

        _btnTelefonEntfernen.Text = "Entfernen";
        _btnTelefonEntfernen.AutoSize = true;
        _btnTelefonEntfernen.Enabled = false;
        _btnTelefonEntfernen.Click += async (_, _) => await RemoveSelectedTelefonverbindungAsync();

        inputBar.Controls.Add(_txtTelefonnummer, 0, 0);
        inputBar.Controls.Add(_btnTelefonHinzufuegen, 1, 0);
        inputBar.Controls.Add(_btnTelefonEntfernen, 2, 0);

        _lblTelefonValidation.AutoSize = true;
        _lblTelefonValidation.Margin = new Padding(2, 4, 0, 0);
        _lblTelefonValidation.ForeColor = Color.DimGray;
        _lblTelefonValidation.Text = "Hinweis: Telefonnummern müssen mit '0' oder '+' beginnen.";

        panel.Controls.Add(_dgvTelefonverbindungen, 0, 0);
        panel.Controls.Add(inputBar, 0, 1);
        panel.Controls.Add(_lblTelefonValidation, 0, 2);

        group.Controls.Add(panel);
        return group;
    }

    private FlowLayoutPanel BuildFooterPanel()
    {
        var footer = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            AutoSize = true,
            Margin = new Padding(0, 8, 0, 0)
        };

        _btnSchliessen.Text = "Schließen";
        _btnSchliessen.AutoSize = true;
        _btnSchliessen.Padding = new Padding(12, 3, 12, 3);
        _btnSchliessen.Click += (_, _) => Close();
        CancelButton = _btnSchliessen;

        footer.Controls.Add(_btnSchliessen);
        return footer;
    }

    private static Label CreateFieldLabel(string text) => new()
    {
        Text = text,
        AutoSize = true,
        Anchor = AnchorStyles.Left,
        Margin = new Padding(3, 6, 6, 6)
    };

    private static void ConfigureGrid(DataGridView grid)
    {
        grid.Dock = DockStyle.Fill;
        grid.AutoGenerateColumns = false;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.RowHeadersVisible = false;
        grid.BackgroundColor = SystemColors.Window;
    }

    private void OnTelefonCellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= _dgvTelefonverbindungen.Rows.Count)
        {
            return;
        }

        if (_dgvTelefonverbindungen.Rows[e.RowIndex].DataBoundItem is not TelefonverbindungDto telefon)
        {
            return;
        }

        if (_dgvTelefonverbindungen.Columns[e.ColumnIndex].Name == "Status")
        {
            e.Value = telefon.IstGueltig ? "Gültig" : "Ungültig";
            e.FormattingApplied = true;
        }

        if (e.CellStyle is null)
        {
            return;
        }

        if (!telefon.IstGueltig)
        {
            e.CellStyle.BackColor = Color.MistyRose;
            e.CellStyle.ForeColor = Color.DarkRed;
            e.CellStyle.SelectionBackColor = Color.Firebrick;
            e.CellStyle.SelectionForeColor = Color.White;
            e.CellStyle.Font = new Font(_dgvTelefonverbindungen.Font, FontStyle.Bold);
        }
        else if (_dgvTelefonverbindungen.Columns[e.ColumnIndex].Name == "Status")
        {
            e.CellStyle.ForeColor = Color.DarkGreen;
        }
    }

    private void ValidateTelefonInputVisual()
    {
        var input = _txtTelefonnummer.Text;
        if (string.IsNullOrWhiteSpace(input))
        {
            _txtTelefonnummer.BackColor = SystemColors.Window;
            _txtTelefonnummer.ForeColor = SystemColors.WindowText;
            _lblTelefonValidation.ForeColor = Color.DimGray;
            _lblTelefonValidation.Text = "Hinweis: Telefonnummern müssen mit '0' oder '+' beginnen.";
            return;
        }

        var error = TelefonnummerValidator.GetValidationError(input);
        if (error is null)
        {
            _txtTelefonnummer.BackColor = Color.FromArgb(232, 245, 233);
            _txtTelefonnummer.ForeColor = Color.DarkGreen;
            _lblTelefonValidation.ForeColor = Color.DarkGreen;
            _lblTelefonValidation.Text = "Gültige Telefonnummer.";
        }
        else
        {
            _txtTelefonnummer.BackColor = Color.MistyRose;
            _txtTelefonnummer.ForeColor = Color.DarkRed;
            _lblTelefonValidation.ForeColor = Color.DarkRed;
            _lblTelefonValidation.Text = error;
        }
    }

    private async Task LoadPersonDetailsAsync()
    {
        var loaded = await RunBusyAsync(async () =>
        {
            _currentPerson = await _apiClient.GetPersonDetailsAsync(_personId);
            BindPerson(_currentPerson);
        });

        if (!loaded)
        {
            Close();
        }
    }

    private void BindPerson(PersonDetailDto person)
    {
        Text = $"Personendetails – {person.Vorname} {person.Name}";
        _txtVorname.Text = person.Vorname;
        _txtName.Text = person.Name;
        _lblGeburtsdatumValue.Text = person.Geburtsdatum.ToString("dd.MM.yyyy");
        _lblNameGrossValue.Text = string.IsNullOrWhiteSpace(person.NameGross) ? "-" : person.NameGross;

        _dgvAnschriften.DataSource = new BindingList<AnschriftDto>(person.Anschriften.ToList());
        _dgvTelefonverbindungen.DataSource = new BindingList<TelefonverbindungDto>(person.Telefonverbindungen.ToList());

        UpdateActionButtons();
    }

    private void UpdateActionButtons()
    {
        _btnAnschriftEntfernen.Enabled = _dgvAnschriften.SelectedRows.Count > 0;
        _btnTelefonEntfernen.Enabled = _dgvTelefonverbindungen.SelectedRows.Count > 0;
    }

    private async Task SaveNameAsync()
    {
        var vorname = _txtVorname.Text.Trim();
        var name = _txtName.Text.Trim();

        if (string.IsNullOrWhiteSpace(vorname) || string.IsNullOrWhiteSpace(name))
        {
            MessageBox.Show(
                this,
                "Vorname und Nachname dürfen nicht leer sein.",
                "Eingabe prüfen",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        await RunBusyAsync(async () =>
        {
            _currentPerson = await _apiClient.UpdatePersonNameAsync(
                _personId,
                new UpdatePersonNameRequest(vorname, name));

            HasChanges = true;
            BindPerson(_currentPerson);
        });
    }

    private async Task AddAnschriftAsync()
    {
        var request = new CreateAnschriftRequest(
            _txtPlz.Text.Trim(),
            _txtOrt.Text.Trim(),
            _txtStrasse.Text.Trim(),
            _txtHausnummer.Text.Trim());

        if (string.IsNullOrWhiteSpace(request.Postleitzahl) ||
            string.IsNullOrWhiteSpace(request.Ort) ||
            string.IsNullOrWhiteSpace(request.Strasse) ||
            string.IsNullOrWhiteSpace(request.Hausnummer))
        {
            MessageBox.Show(
                this,
                "Bitte füllen Sie PLZ, Ort, Straße und Hausnummer vollständig aus.",
                "Eingabe prüfen",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        await RunBusyAsync(async () =>
        {
            await _apiClient.AddAnschriftAsync(_personId, request);
            HasChanges = true;

            _txtPlz.Clear();
            _txtOrt.Clear();
            _txtStrasse.Clear();
            _txtHausnummer.Clear();

            _currentPerson = await _apiClient.GetPersonDetailsAsync(_personId);
            BindPerson(_currentPerson);
        });
    }

    private async Task RemoveSelectedAnschriftAsync()
    {
        if (_dgvAnschriften.CurrentRow?.DataBoundItem is not AnschriftDto anschrift)
        {
            return;
        }

        var confirmation = MessageBox.Show(
            this,
            $"Möchten Sie die Anschrift \"{anschrift.Strasse} {anschrift.Hausnummer}, {anschrift.Postleitzahl} {anschrift.Ort}\" wirklich entfernen?",
            "Anschrift entfernen",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        if (confirmation != DialogResult.Yes)
        {
            return;
        }

        await RunBusyAsync(async () =>
        {
            await _apiClient.RemoveAnschriftAsync(_personId, anschrift.AnschriftId);
            HasChanges = true;

            _currentPerson = await _apiClient.GetPersonDetailsAsync(_personId);
            BindPerson(_currentPerson);
        });
    }

    private async Task AddTelefonverbindungAsync()
    {
        var nummer = _txtTelefonnummer.Text.Trim();
        var validationError = TelefonnummerValidator.GetValidationError(nummer);
        if (validationError is not null)
        {
            _txtTelefonnummer.BackColor = Color.MistyRose;
            _txtTelefonnummer.ForeColor = Color.DarkRed;
            _lblTelefonValidation.ForeColor = Color.DarkRed;
            _lblTelefonValidation.Text = validationError;
            _txtTelefonnummer.Focus();
            return;
        }

        await RunBusyAsync(async () =>
        {
            await _apiClient.AddTelefonverbindungAsync(_personId, new CreateTelefonverbindungRequest(nummer));
            HasChanges = true;

            _txtTelefonnummer.Clear();
            ValidateTelefonInputVisual();

            _currentPerson = await _apiClient.GetPersonDetailsAsync(_personId);
            BindPerson(_currentPerson);
        });
    }

    private async Task RemoveSelectedTelefonverbindungAsync()
    {
        if (_dgvTelefonverbindungen.CurrentRow?.DataBoundItem is not TelefonverbindungDto telefon)
        {
            return;
        }

        var confirmation = MessageBox.Show(
            this,
            $"Möchten Sie die Telefonnummer \"{telefon.Nummer}\" wirklich entfernen?",
            "Telefonnummer entfernen",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        if (confirmation != DialogResult.Yes)
        {
            return;
        }

        await RunBusyAsync(async () =>
        {
            await _apiClient.RemoveTelefonverbindungAsync(_personId, telefon.TelefonverbindungId);
            HasChanges = true;

            _currentPerson = await _apiClient.GetPersonDetailsAsync(_personId);
            BindPerson(_currentPerson);
        });
    }

    private async Task<bool> RunBusyAsync(Func<Task> action)
    {
        try
        {
            Cursor = Cursors.WaitCursor;
            Enabled = false;
            await action();
            return true;
        }
        catch (ApiException ex)
        {
            MessageBox.Show(this, ex.Message, "Fehler vom Webservice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        catch (TaskCanceledException)
        {
            MessageBox.Show(
                this,
                "Der Webservice hat nicht rechtzeitig geantwortet (Zeitüberschreitung nach 15 Sekunden).\nBitte versuchen Sie es erneut.",
                "Zeitüberschreitung",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return false;
        }
        catch (HttpRequestException ex)
        {
            MessageBox.Show(
                this,
                $"Webservice ist nicht erreichbar.\n\nDetails: {ex.Message}",
                "Verbindungsfehler",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return false;
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                this,
                $"Ein unerwarteter Fehler ist aufgetreten.\n\nDetails: {ex.Message}",
                "Fehler",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return false;
        }
        finally
        {
            Enabled = true;
            Cursor = Cursors.Default;
            Cursor.Current = Cursors.Default;
            UpdateActionButtons();
        }
    }
}
