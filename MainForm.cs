using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using KleinanzeigenTool.Models;
using KleinanzeigenTool.Services;

namespace KleinanzeigenTool
{
    public class MainForm : Form
    {
        private readonly DataManager _dataManager;
        private readonly KleinanzeigenAutomation _automation;
        private readonly SchedulerService _scheduler;

        private List<AdTemplate> _vorlagen = new();
        private List<ScheduleEntry> _zeitplaene = new();
        private AdTemplate? _aktuelleVorlage;

        // --- Vorlagen-Tab ---
        private ListBox lstVorlagen = null!;
        private TextBox txtVorlagenName = null!;
        private TextBox txtTitel = null!;
        private TextBox txtKategorie = null!;
        private TextBox txtUnterkategorie = null!;
        private TextBox txtArt = null!;
        private ComboBox cmbVersand = null!;
        private RichTextBox rtbBeschreibung = null!;
        private NumericUpDown numPreis = null!;
        private ComboBox cmbPreisTyp = null!;
        private TextBox txtPLZ = null!;
        private TextBox txtOrt = null!;
        private ListBox lstBilder = null!;

        // --- Automatisierung-Tab ---
        private Button btnBrowserStarten = null!;
        private Button btnBrowserSchliessen = null!;
        private Button btnEinloggen = null!;
        private Button btnLoginBestaetigen = null!;
        private Button btnStartenUndEinloggen = null!;
        private ComboBox cmbVorlageAuto = null!;
        private Button btnAnzeigeErstellen = null!;
        private Button btnAbbrechen = null!;
        private RichTextBox rtbProtokoll = null!;
        private Label lblAutoStatus = null!;

        // --- Zeitplan-Tab ---
        private ComboBox cmbVorlageZeitplan = null!;
        private ComboBox cmbWiederholungstyp = null!;
        private NumericUpDown numIntervall = null!;
        private Label lblIntervall = null!;
        private DateTimePicker dtpStartzeit = null!;
        private ListView lvZeitplaene = null!;
        private Label lblSchedulerStatus = null!;
        private Button btnSchedulerStarten = null!;
        private Button btnSchedulerStoppen = null!;

        // --- Einstellungen-Tab ---
        private TextBox txtEmail = null!;
        private TextBox txtPasswort = null!;
        private TextBox txtStandardPLZ = null!;
        private TextBox txtStandardOrt = null!;
        private TextBox txtChromeDriverPfad = null!;
        private NumericUpDown numWartezeit = null!;
        private CheckBox chkBrowserSichtbar = null!;
        private CheckBox chkWindowsAutostart = null!;
        private CheckBox chkSchedulerAutostart = null!;

        // ================================================================
        // Konstruktor
        // ================================================================

        public MainForm()
        {
            _dataManager = new DataManager();
            var settings = _dataManager.LadeEinstellungen();
            _automation  = new KleinanzeigenAutomation(settings);
            _scheduler   = new SchedulerService(_dataManager, _automation);

            InitializeComponent();
            VerbindeEvents();
            LadeAllesDaten();
        }

        // ================================================================
        // UI aufbauen
        // ================================================================

        private void InitializeComponent()
        {
            this.Text          = "Kleinanzeigen Automatisierungs-Tool";
            this.Size          = new Size(980, 720);
            this.MinimumSize   = new Size(900, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font          = new Font("Segoe UI", 9f);

            var tabControl = new TabControl { Dock = DockStyle.Fill };
            tabControl.TabPages.Add(ErstelleVorlagenTab());
            tabControl.TabPages.Add(ErstelleAutomatisierungTab());
            tabControl.TabPages.Add(ErstelleZeitplanTab());
            tabControl.TabPages.Add(ErstelleEinstellungenTab());

            this.Controls.Add(tabControl);
        }

        // ----------------------------------------------------------------
        // Tab 1: Vorlagen
        // ----------------------------------------------------------------

        private TabPage ErstelleVorlagenTab()
        {
            var tab = new TabPage("Vorlagen");

            var split = new SplitContainer
            {
                Dock             = DockStyle.Fill,
                FixedPanel       = FixedPanel.Panel1
            };

            // Linke Seite: Listenbereich
            var lblListe = new Label
            {
                Text    = "Gespeicherte Vorlagen:",
                Dock    = DockStyle.Top,
                Height  = 22,
                Padding = new Padding(3)
            };
            lstVorlagen = new ListBox { Dock = DockStyle.Fill, SelectionMode = SelectionMode.One };
            lstVorlagen.SelectedIndexChanged += LstVorlagen_SelectedIndexChanged;

            var pnlListenButtons = new FlowLayoutPanel
            {
                Dock            = DockStyle.Bottom,
                Height          = 38,
                FlowDirection   = FlowDirection.LeftToRight,
                Padding         = new Padding(2),
                AutoSize        = false
            };
            var btnNeu       = new Button { Text = "Neu",       Width = 55,  Height = 28 };
            var btnSpeichern = new Button { Text = "Speichern", Width = 78,  Height = 28 };
            var btnLoeschen  = new Button { Text = "Loeschen",  Width = 70,  Height = 28 };
            btnNeu.Click      += BtnNeuVorlage_Click;
            btnSpeichern.Click += BtnSpeichernVorlage_Click;
            btnLoeschen.Click  += BtnLoeschenVorlage_Click;
            pnlListenButtons.Controls.AddRange(new Control[] { btnNeu, btnSpeichern, btnLoeschen });

            split.Panel1.Controls.Add(lstVorlagen);
            split.Panel1.Controls.Add(lblListe);
            split.Panel1.Controls.Add(pnlListenButtons);

            // Rechte Seite: Bearbeitungsformular (absolut positioniert, scrollbar)
            var pnlForm = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
            const int lx  = 10;
            const int lw  = 115;
            const int fx  = 130;
            const int fw  = 400;
            int y = 12;

            // Vorlagenname
            pnlForm.Controls.Add(MakeLabel("Vorlagenname:", lx, y, lw));
            txtVorlagenName = new TextBox { Left = fx, Top = y, Width = fw };
            pnlForm.Controls.Add(txtVorlagenName);
            y += 30;

            // Anzeigentitel
            pnlForm.Controls.Add(MakeLabel("Anzeigentitel:", lx, y, lw));
            txtTitel = new TextBox { Left = fx, Top = y, Width = fw };
            pnlForm.Controls.Add(txtTitel);
            y += 30;

            // Kategorie
            pnlForm.Controls.Add(MakeLabel("Kategorie:", lx, y, lw));
            txtKategorie = new TextBox { Left = fx, Top = y, Width = fw };
            pnlForm.Controls.Add(txtKategorie);
            y += 30;

            // Unterkategorie
            pnlForm.Controls.Add(MakeLabel("Unterkategorie:", lx, y, lw));
            txtUnterkategorie = new TextBox { Left = fx, Top = y, Width = fw };
            pnlForm.Controls.Add(txtUnterkategorie);
            y += 30;

            // Art
            pnlForm.Controls.Add(MakeLabel("Art:", lx, y, lw));
            txtArt = new TextBox { Left = fx, Top = y, Width = fw };
            pnlForm.Controls.Add(txtArt);
            y += 30;

            // Versand
            pnlForm.Controls.Add(MakeLabel("Versand:", lx, y, lw));
            cmbVersand = new ComboBox
            {
                Left          = fx,
                Top           = y,
                Width         = 200,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbVersand.Items.AddRange(new object[] { "Versand möglich", "Nur Abholung" });
            cmbVersand.SelectedIndex = 0;
            pnlForm.Controls.Add(cmbVersand);
            y += 30;

            // Preis + Preistyp
            pnlForm.Controls.Add(MakeLabel("Preis (EUR):", lx, y, lw));
            numPreis = new NumericUpDown
            {
                Left          = fx,
                Top           = y,
                Width         = 100,
                Maximum       = 999999,
                DecimalPlaces = 2
            };
            pnlForm.Controls.Add(numPreis);

            cmbPreisTyp = new ComboBox
            {
                Left          = fx + 110,
                Top           = y,
                Width         = 130,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbPreisTyp.Items.AddRange(new object[] { "Festpreis", "VB", "Zu verschenken" });
            cmbPreisTyp.SelectedIndex = 1;
            pnlForm.Controls.Add(cmbPreisTyp);
            y += 30;

            // Beschreibung
            pnlForm.Controls.Add(MakeLabel("Beschreibung:", lx, y, lw));
            rtbBeschreibung = new RichTextBox
            {
                Left       = fx,
                Top        = y,
                Width      = fw,
                Height     = 300,
                ScrollBars = RichTextBoxScrollBars.None
            };
            rtbBeschreibung.ContentsResized += (s, e) =>
            {
                var rtb = (RichTextBox)s!;
                int newH = Math.Max(300, e.NewRectangle.Height + 10);
                int diff = newH - rtb.Height;
                if (diff == 0) return;
                rtb.Height = newH;
                foreach (Control ctrl in pnlForm.Controls)
                    if (ctrl != rtb && ctrl.Top > rtb.Top)
                        ctrl.Top += diff;
            };
            pnlForm.Controls.Add(rtbBeschreibung);
            y += 310;

            // PLZ + Ort
            pnlForm.Controls.Add(MakeLabel("PLZ:", lx, y, lw));
            txtPLZ = new TextBox { Left = fx, Top = y, Width = 80 };
            pnlForm.Controls.Add(txtPLZ);
            pnlForm.Controls.Add(MakeLabel("Ort:", fx + 90, y, 35));
            txtOrt = new TextBox { Left = fx + 130, Top = y, Width = 160 };
            pnlForm.Controls.Add(txtOrt);
            y += 30;

            // Bilder
            var grpBilder = new GroupBox
            {
                Text   = "Bilder",
                Left   = lx,
                Top    = y,
                Width  = fx + fw - lx,
                Height = 190
            };
            int bw = grpBilder.Width - 105;
            lstBilder = new ListBox { Left = 8, Top = 20, Width = bw, Height = 160 };
            var btnBildAdd  = new Button { Text = "Hinzufuegen", Left = bw + 14, Top = 20,  Width = 85, Height = 28 };
            var btnBildRem  = new Button { Text = "Entfernen",   Left = bw + 14, Top = 54,  Width = 85, Height = 28 };
            var btnBildHoch = new Button { Text = "▲ Hoch",      Left = bw + 14, Top = 100, Width = 85, Height = 28 };
            var btnBildRunt = new Button { Text = "▼ Runter",    Left = bw + 14, Top = 134, Width = 85, Height = 28 };
            btnBildAdd.Click  += BtnBildHinzufuegen_Click;
            btnBildRem.Click  += BtnBildEntfernen_Click;
            btnBildHoch.Click += (s, e) => BildVerschieben(-1);
            btnBildRunt.Click += (s, e) => BildVerschieben(1);
            grpBilder.Controls.AddRange(new Control[] { lstBilder, btnBildAdd, btnBildRem, btnBildHoch, btnBildRunt });
            pnlForm.Controls.Add(grpBilder);

            split.Panel2.Controls.Add(pnlForm);
            tab.Controls.Add(split);
            split.SplitterDistance = 220;
            return tab;
        }

        // ----------------------------------------------------------------
        // Tab 2: Automatisierung
        // ----------------------------------------------------------------

        private TabPage ErstelleAutomatisierungTab()
        {
            var tab = new TabPage("Automatisierung");

            // ---- Oberer Steuerungsbereich (feste Höhe) ----
            var pnlControls = new Panel { Dock = DockStyle.Top, Height = 250, Padding = new Padding(4) };

            // Status-Label ganz unten im Steuerungsbereich
            lblAutoStatus = new Label
            {
                Text      = "Status: Bereit",
                Dock      = DockStyle.Bottom,
                Height    = 28,
                Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
                Padding   = new Padding(4),
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlControls.Controls.Add(lblAutoStatus);

            // Gruppe: Anzeige erstellen
            var grpAnzeige = new GroupBox { Text = "Anzeige erstellen", Dock = DockStyle.Top, Height = 110, Padding = new Padding(6) };
            var tblVorlage = new TableLayoutPanel { Dock = DockStyle.Top, Height = 30, ColumnCount = 2, RowCount = 1, Margin = new Padding(0) };
            tblVorlage.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 60));
            tblVorlage.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            tblVorlage.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            tblVorlage.Controls.Add(new Label { Text = "Vorlage:", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 0);
            cmbVorlageAuto = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            tblVorlage.Controls.Add(cmbVorlageAuto, 1, 0);
            grpAnzeige.Controls.Add(tblVorlage);

            var pnlAnzeigeBtns = new TableLayoutPanel { Dock = DockStyle.Bottom, Height = 34, ColumnCount = 2 };
            pnlAnzeigeBtns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70));
            pnlAnzeigeBtns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
            btnAnzeigeErstellen = new Button { Text = "Anzeige einstellen", Dock = DockStyle.Fill, Enabled = false };
            btnAbbrechen = new Button { Text = "Abbrechen", Dock = DockStyle.Fill, Enabled = false, BackColor = System.Drawing.Color.IndianRed, ForeColor = System.Drawing.Color.White };
            btnAnzeigeErstellen.Click += BtnAnzeigeErstellen_Click;
            btnAbbrechen.Click += BtnAbbrechen_Click;
            pnlAnzeigeBtns.Controls.Add(btnAnzeigeErstellen, 0, 0);
            pnlAnzeigeBtns.Controls.Add(btnAbbrechen, 1, 0);
            grpAnzeige.Controls.Add(pnlAnzeigeBtns);

            // Gruppe: Browser & Login
            var grpBrowser = new GroupBox { Text = "Browser & Login", Dock = DockStyle.Top, Height = 100, Padding = new Padding(6) };
            var pnlBrowserBtns = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2 };
            pnlBrowserBtns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            pnlBrowserBtns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            pnlBrowserBtns.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            pnlBrowserBtns.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

            btnStartenUndEinloggen = new Button { Text = "Starten & Einloggen", Dock = DockStyle.Fill };
            btnBrowserSchliessen   = new Button { Text = "Browser schliessen",  Dock = DockStyle.Fill, Enabled = false };
            btnLoginBestaetigen    = new Button { Text = "Login bestaetigen",   Dock = DockStyle.Fill, Enabled = false };

            // Unsichtbar behalten fuer interne Logik
            btnBrowserStarten = new Button { Visible = false };
            btnEinloggen      = new Button { Visible = false };

            btnStartenUndEinloggen.Click += BtnStartenUndEinloggen_Click;
            btnBrowserSchliessen.Click   += BtnBrowserSchliessen_Click;
            btnLoginBestaetigen.Click    += BtnLoginBestaetigen_Click;

            pnlBrowserBtns.Controls.Add(btnStartenUndEinloggen, 0, 0);
            pnlBrowserBtns.Controls.Add(btnBrowserSchliessen,   1, 0);
            pnlBrowserBtns.Controls.Add(btnLoginBestaetigen,    0, 1);
            grpBrowser.Controls.Add(pnlBrowserBtns);

            // Dock.Top stapelt in umgekehrter Add-Reihenfolge: grpBrowser oben, grpAnzeige darunter
            pnlControls.Controls.Add(grpAnzeige);
            pnlControls.Controls.Add(grpBrowser);

            // ---- Unterer Protokollbereich (füllt Rest) ----
            var pnlProtokoll = new Panel { Dock = DockStyle.Fill, Padding = new Padding(4, 0, 4, 4) };

            var lblProtokoll = new Label
            {
                Text    = "Protokoll:",
                Dock    = DockStyle.Top,
                Height  = 22,
                Padding = new Padding(3)
            };
            rtbProtokoll = new RichTextBox
            {
                Dock       = DockStyle.Fill,
                BackColor  = Color.Black,
                ForeColor  = Color.Lime,
                Font       = new Font("Consolas", 9f),
                ReadOnly   = true,
                WordWrap   = true,
                ScrollBars = RichTextBoxScrollBars.Vertical
            };
            var btnLeeren = new Button { Text = "Protokoll leeren", Dock = DockStyle.Bottom, Height = 28 };
            btnLeeren.Click += (s, e) => rtbProtokoll.Clear();

            pnlProtokoll.Controls.Add(rtbProtokoll);
            pnlProtokoll.Controls.Add(lblProtokoll);
            pnlProtokoll.Controls.Add(btnLeeren);

            // Fill zuerst hinzufügen, dann Top – so bleibt Fill unten
            tab.Controls.Add(pnlProtokoll);
            tab.Controls.Add(pnlControls);

            return tab;
        }

        // ----------------------------------------------------------------
        // Tab 3: Zeitplan
        // ----------------------------------------------------------------

        private TabPage ErstelleZeitplanTab()
        {
            var tab = new TabPage("Zeitplan");

            var layout = new TableLayoutPanel
            {
                Dock      = DockStyle.Fill,
                RowCount  = 2,
                ColumnCount = 1
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 185));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent,  100));

            // Obere Gruppe: Neuer Zeitplan
            var grpNeu = new GroupBox { Text = "Neuer Zeitplan", Dock = DockStyle.Fill };
            const int lx2 = 10;
            const int lw2 = 130;
            const int fx2 = 145;
            const int fw2 = 200;
            int y2 = 22;

            grpNeu.Controls.Add(MakeLabel("Vorlage:", lx2, y2, lw2));
            cmbVorlageZeitplan = new ComboBox
            {
                Left          = fx2,
                Top           = y2,
                Width         = fw2,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            grpNeu.Controls.Add(cmbVorlageZeitplan);
            y2 += 30;

            grpNeu.Controls.Add(MakeLabel("Wiederholung:", lx2, y2, lw2));
            cmbWiederholungstyp = new ComboBox
            {
                Left          = fx2,
                Top           = y2,
                Width         = 150,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbWiederholungstyp.Items.AddRange(new object[]
            {
                "Einmalig", "Stuendlich", "Taeglich", "Woechentlich", "Monatlich", "Benutzerdefiniert"
            });
            cmbWiederholungstyp.SelectedIndex = 2;
            cmbWiederholungstyp.SelectedIndexChanged += CmbWiederholungstyp_SelectedIndexChanged;
            grpNeu.Controls.Add(cmbWiederholungstyp);

            lblIntervall = new Label
            {
                Text    = "Intervall (Std):",
                Left    = fx2 + 160,
                Top     = y2 + 3,
                Width   = 100,
                Visible = false
            };
            numIntervall = new NumericUpDown
            {
                Left    = fx2 + 265,
                Top     = y2,
                Width   = 70,
                Minimum = 1,
                Maximum = 8760,
                Value   = 24,
                Visible = false
            };
            grpNeu.Controls.AddRange(new Control[] { lblIntervall, numIntervall });
            y2 += 30;

            grpNeu.Controls.Add(MakeLabel("Startdatum/-zeit:", lx2, y2, lw2));
            dtpStartzeit = new DateTimePicker
            {
                Left         = fx2,
                Top          = y2,
                Width        = 200,
                Format       = DateTimePickerFormat.Custom,
                CustomFormat = "dd.MM.yyyy HH:mm"
            };
            dtpStartzeit.Value = DateTime.Now.AddMinutes(5);
            grpNeu.Controls.Add(dtpStartzeit);
            y2 += 30;

            var btnHinzufuegen = new Button
            {
                Text   = "Zeitplan hinzufuegen",
                Left   = fx2,
                Top    = y2,
                Width  = 160,
                Height = 28
            };
            btnHinzufuegen.Click += BtnZeitplanHinzufuegen_Click;
            grpNeu.Controls.Add(btnHinzufuegen);

            layout.Controls.Add(grpNeu, 0, 0);

            // Unterer Bereich: Liste und Scheduler-Steuerung
            var pnlUnten = new Panel { Dock = DockStyle.Fill };

            lvZeitplaene = new ListView
            {
                Dock         = DockStyle.Fill,
                View         = View.Details,
                FullRowSelect = true,
                GridLines    = true
            };
            lvZeitplaene.Columns.Add("Vorlage",            160);
            lvZeitplaene.Columns.Add("Typ",                110);
            lvZeitplaene.Columns.Add("Naechste Ausfuehrung", 155);
            lvZeitplaene.Columns.Add("Letzte Ausfuehrung",  155);
            lvZeitplaene.Columns.Add("Status",               80);

            var pnlButtons = new FlowLayoutPanel
            {
                Dock          = DockStyle.Bottom,
                Height        = 38,
                FlowDirection = FlowDirection.LeftToRight,
                Padding       = new Padding(3)
            };
            var btnZpLoeschen = new Button { Text = "Ausgewählten löschen", Width = 180, Height = 28 };
            btnSchedulerStarten = new Button { Text = "Scheduler starten",  Width = 150, Height = 28 };
            btnSchedulerStoppen = new Button { Text = "Scheduler stoppen",  Width = 150, Height = 28, Enabled = false };
            lblSchedulerStatus  = new Label  { Text = "Scheduler: Gestoppt", Width = 200, Height = 28, TextAlign = ContentAlignment.MiddleLeft };

            btnZpLoeschen.Click       += BtnZeitplanLoeschen_Click;
            btnSchedulerStarten.Click += BtnSchedulerStarten_Click;
            btnSchedulerStoppen.Click += BtnSchedulerStoppen_Click;

            pnlButtons.Controls.AddRange(new Control[]
            {
                btnZpLoeschen, btnSchedulerStarten, btnSchedulerStoppen, lblSchedulerStatus
            });

            pnlUnten.Controls.Add(lvZeitplaene);
            pnlUnten.Controls.Add(pnlButtons);
            layout.Controls.Add(pnlUnten, 0, 1);

            tab.Controls.Add(layout);
            return tab;
        }

        // ----------------------------------------------------------------
        // Tab 4: Einstellungen
        // ----------------------------------------------------------------

        private TabPage ErstelleEinstellungenTab()
        {
            var tab = new TabPage("Einstellungen");
            var pnl = new Panel { Dock = DockStyle.Fill, AutoScroll = true };

            const int lx3 = 10;
            const int lw3 = 185;
            const int fx3 = 200;
            const int fw3 = 290;
            int y3 = 15;

            void AddRow(string labelText, Control field)
            {
                pnl.Controls.Add(new Label
                {
                    Text      = labelText,
                    Left      = lx3,
                    Top       = y3 + 3,
                    Width     = lw3,
                    TextAlign = ContentAlignment.MiddleRight
                });
                field.Left  = fx3;
                field.Top   = y3;
                field.Width = fw3;
                pnl.Controls.Add(field);
                y3 += 32;
            }

            txtEmail = new TextBox();
            AddRow("E-Mail-Adresse:", txtEmail);

            txtPasswort = new TextBox { PasswordChar = '●' };
            AddRow("Passwort:", txtPasswort);

            pnl.Controls.Add(new Label
            {
                Text      = "⚠ Passwort wird unverschluesselt gespeichert!",
                Left      = fx3,
                Top       = y3,
                Width     = 360,
                ForeColor = Color.DarkRed,
                Font      = new Font("Segoe UI", 8f)
            });
            y3 += 22;

            txtStandardPLZ = new TextBox();
            AddRow("Standard-PLZ:", txtStandardPLZ);

            txtStandardOrt = new TextBox();
            AddRow("Standard-Ort:", txtStandardOrt);

            // ChromeDriver-Pfad mit Browse-Button
            pnl.Controls.Add(new Label
            {
                Text      = "ChromeDriver-Pfad:",
                Left      = lx3,
                Top       = y3 + 3,
                Width     = lw3,
                TextAlign = ContentAlignment.MiddleRight
            });
            txtChromeDriverPfad = new TextBox { Left = fx3, Top = y3, Width = fw3 - 48 };
            var btnBrowse = new Button { Text = "...", Left = fx3 + fw3 - 44, Top = y3, Width = 40, Height = 26 };
            btnBrowse.Click += BtnChromeDriverBrowse_Click;
            pnl.Controls.Add(txtChromeDriverPfad);
            pnl.Controls.Add(btnBrowse);
            y3 += 32;

            numWartezeit = new NumericUpDown { Minimum = 1, Maximum = 30, Value = 3 };
            AddRow("Wartezeit (Sekunden):", numWartezeit);

            chkBrowserSichtbar = new CheckBox
            {
                Text    = "Browser sichtbar (nicht headless)",
                Left    = fx3,
                Top     = y3,
                Width   = 280,
                Checked = true
            };
            pnl.Controls.Add(chkBrowserSichtbar);
            y3 += 32;

            chkWindowsAutostart = new CheckBox
            {
                Text  = "Programm automatisch mit Windows starten",
                Left  = fx3,
                Top   = y3,
                Width = 320
            };
            pnl.Controls.Add(chkWindowsAutostart);
            y3 += 32;

            chkSchedulerAutostart = new CheckBox
            {
                Text  = "Scheduler automatisch starten beim Programmstart",
                Left  = fx3,
                Top   = y3,
                Width = 340
            };
            pnl.Controls.Add(chkSchedulerAutostart);
            y3 += 32;

            var btnSpeichern = new Button
            {
                Text   = "Einstellungen speichern",
                Left   = fx3,
                Top    = y3,
                Width  = 200,
                Height = 30
            };
            btnSpeichern.Click += BtnEinstellungenSpeichern_Click;
            pnl.Controls.Add(btnSpeichern);
            y3 += 44;

            pnl.Controls.Add(new Label
            {
                Text      = $"Datenspeicherort: {_dataManager.DataDirectory}",
                Left      = lx3,
                Top       = y3,
                Width     = 650,
                ForeColor = Color.Gray,
                Font      = new Font("Segoe UI", 8f)
            });

            tab.Controls.Add(pnl);
            return tab;
        }

        // ================================================================
        // Hilfsmethode: Label erstellen
        // ================================================================

        private static Label MakeLabel(string text, int left, int top, int width)
        {
            return new Label
            {
                Text      = text,
                Left      = left,
                Top       = top + 3,
                Width     = width,
                Height    = 20,
                AutoSize  = false,
                TextAlign = ContentAlignment.MiddleRight
            };
        }

        // ================================================================
        // Events verbinden und Daten laden
        // ================================================================

        private void VerbindeEvents()
        {
            _automation.OnLog          += LogNachricht;
            _automation.OnError        += FehlerNachricht;
            _automation.OnStatusUpdate += StatusAktualisieren;
            _scheduler.OnLog           += LogNachricht;
            _scheduler.OnZeitplaeneAktualisiert += ZeitplaeneAktualisieren;

            this.FormClosing += MainForm_FormClosing;
        }

        private void LadeAllesDaten()
        {
            _vorlagen    = _dataManager.LadeVorlagen();
            _zeitplaene  = _dataManager.LadeZeitplaene();
            var settings = _dataManager.LadeEinstellungen();

            AktualisiereVorlagenListe();
            AktualisiereVorlagenComboboxen();
            AktualisiereZeitplanListe();
            LadeEinstellungenInUI(settings);
        }

        private void AktualisiereVorlagenListe()
        {
            lstVorlagen.Items.Clear();
            foreach (var v in _vorlagen)
                lstVorlagen.Items.Add(v.Name);
        }

        private void AktualisiereVorlagenComboboxen()
        {
            cmbVorlageAuto.Items.Clear();
            cmbVorlageZeitplan.Items.Clear();
            foreach (var v in _vorlagen)
            {
                cmbVorlageAuto.Items.Add(v.Name);
                cmbVorlageZeitplan.Items.Add(v.Name);
            }
            if (cmbVorlageAuto.Items.Count > 0)      cmbVorlageAuto.SelectedIndex = 0;
            if (cmbVorlageZeitplan.Items.Count > 0)   cmbVorlageZeitplan.SelectedIndex = 0;
        }

        private void AktualisiereZeitplanListe()
        {
            lvZeitplaene.Items.Clear();
            foreach (var e in _zeitplaene)
            {
                var item = new ListViewItem(e.TemplateName);
                item.SubItems.Add(e.Typ.ToString());
                item.SubItems.Add(e.NaechsteAusfuehrung.ToString("dd.MM.yyyy HH:mm"));
                item.SubItems.Add(e.LetzteAusfuehrung?.ToString("dd.MM.yyyy HH:mm") ?? "-");
                item.SubItems.Add(e.Aktiv ? "Aktiv" : "Inaktiv");
                item.Tag = e;
                if (!e.Aktiv) item.ForeColor = Color.Gray;
                lvZeitplaene.Items.Add(item);
            }
        }

        private void LadeEinstellungenInUI(AppSettings s)
        {
            txtEmail.Text              = s.Email;
            txtPasswort.Text           = s.Passwort;
            txtStandardPLZ.Text        = s.StandardPLZ;
            txtStandardOrt.Text        = s.StandardOrt;
            txtChromeDriverPfad.Text   = s.ChromeDriverPfad;
            numWartezeit.Value         = Math.Clamp(s.WarteZeitSekunden, 1, 30);
            chkBrowserSichtbar.Checked = s.BrowserSichtbar;
            chkWindowsAutostart.Checked   = s.WindowsAutostart;
            chkSchedulerAutostart.Checked = s.SchedulerAutostart;

            if (s.SchedulerAutostart)
            {
                _scheduler.Starten();
                btnSchedulerStarten.Enabled = false;
                btnSchedulerStoppen.Enabled = true;
                lblSchedulerStatus.Text     = "Scheduler: Läuft";
                lblSchedulerStatus.ForeColor = Color.Green;
            }
        }

        private void LadeVorlageInFormular(AdTemplate v)
        {
            txtVorlagenName.Text        = v.Name;
            txtTitel.Text               = v.Titel;
            txtKategorie.Text           = v.Kategorie;
            txtUnterkategorie.Text      = v.Unterkategorie;
            txtArt.Text                 = v.Art;
            cmbVersand.SelectedIndex    = v.Versand == "Nur Abholung" ? 1 : 0;
            rtbBeschreibung.Text        = v.Beschreibung;
            numPreis.Value              = v.Preis;
            cmbPreisTyp.SelectedIndex   = (int)v.PreisTyp;
            txtPLZ.Text                 = v.PLZ;
            txtOrt.Text                 = v.Ort;
            lstBilder.Items.Clear();
            foreach (var pfad in v.BildPfade)
                lstBilder.Items.Add(new BildItem(pfad));
        }

        private void LeereVorlageFormular()
        {
            txtVorlagenName.Text      = "";
            txtTitel.Text             = "";
            txtKategorie.Text         = "";
            txtUnterkategorie.Text    = "";
            txtArt.Text               = "";
            cmbVersand.SelectedIndex  = 0;
            rtbBeschreibung.Text      = "";
            numPreis.Value            = 0;
            cmbPreisTyp.SelectedIndex = 1;
            txtPLZ.Text               = "";
            txtOrt.Text               = "";
            lstBilder.Items.Clear();
        }

        // ================================================================
        // Event-Handler: Vorlagen-Tab
        // ================================================================

        private void LstVorlagen_SelectedIndexChanged(object? sender, EventArgs e)
        {
            int idx = lstVorlagen.SelectedIndex;
            if (idx >= 0 && idx < _vorlagen.Count)
            {
                _aktuelleVorlage = _vorlagen[idx];
                LadeVorlageInFormular(_aktuelleVorlage);
            }
        }

        private void BtnNeuVorlage_Click(object? sender, EventArgs e)
        {
            _aktuelleVorlage = new AdTemplate();
            lstVorlagen.ClearSelected();
            LeereVorlageFormular();
            txtVorlagenName.Focus();
        }

        private void BtnSpeichernVorlage_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtVorlagenName.Text))
            {
                MessageBox.Show("Bitte einen Vorlagennamen eingeben.",
                    "Fehlende Angabe", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_aktuelleVorlage == null)
                _aktuelleVorlage = new AdTemplate();

            _aktuelleVorlage.Name          = txtVorlagenName.Text.Trim();
            _aktuelleVorlage.Titel         = txtTitel.Text.Trim();
            _aktuelleVorlage.Kategorie     = txtKategorie.Text.Trim();
            _aktuelleVorlage.Unterkategorie = txtUnterkategorie.Text.Trim();
            _aktuelleVorlage.Art           = txtArt.Text.Trim();
            _aktuelleVorlage.Versand       = cmbVersand.SelectedItem?.ToString() ?? "Versand möglich";
            _aktuelleVorlage.Beschreibung  = rtbBeschreibung.Text;
            _aktuelleVorlage.Preis       = numPreis.Value;
            _aktuelleVorlage.PreisTyp    = (PreisTyp)cmbPreisTyp.SelectedIndex;
            _aktuelleVorlage.PLZ         = txtPLZ.Text.Trim();
            _aktuelleVorlage.Ort         = txtOrt.Text.Trim();
            _aktuelleVorlage.BildPfade   = lstBilder.Items.Cast<BildItem>().Select(b => b.FullPath).ToList();

            if (!_vorlagen.Any(v => v.Id == _aktuelleVorlage.Id))
                _vorlagen.Add(_aktuelleVorlage);

            _dataManager.SpeichereVorlagen(_vorlagen);
            AktualisiereVorlagenListe();
            AktualisiereVorlagenComboboxen();

            int idx = _vorlagen.IndexOf(_aktuelleVorlage);
            if (idx >= 0) lstVorlagen.SelectedIndex = idx;

            MessageBox.Show("Vorlage gespeichert.", "Erfolg",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnLoeschenVorlage_Click(object? sender, EventArgs e)
        {
            if (_aktuelleVorlage == null || !_vorlagen.Contains(_aktuelleVorlage))
            {
                MessageBox.Show("Keine Vorlage ausgewaehlt.", "Hinweis",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show($"Vorlage '{_aktuelleVorlage.Name}' wirklich loeschen?",
                    "Bestaetigung", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _vorlagen.Remove(_aktuelleVorlage);
                _dataManager.SpeichereVorlagen(_vorlagen);
                _aktuelleVorlage = null;
                LeereVorlageFormular();
                AktualisiereVorlagenListe();
                AktualisiereVorlagenComboboxen();
            }
        }

        private void BtnBildHinzufuegen_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Title      = "Bilder auswaehlen",
                Filter     = "Bilder|*.jpg;*.jpeg;*.png;*.gif;*.bmp;*.webp|Alle Dateien|*.*",
                Multiselect = true
            };
            if (ofd.ShowDialog() == DialogResult.OK)
                foreach (var file in ofd.FileNames)
                    if (!lstBilder.Items.Cast<BildItem>().Any(b => b.FullPath == file))
                        lstBilder.Items.Add(new BildItem(file));
        }

        private void BtnBildEntfernen_Click(object? sender, EventArgs e)
        {
            if (lstBilder.SelectedIndex >= 0)
                lstBilder.Items.RemoveAt(lstBilder.SelectedIndex);
        }

        private sealed class BildItem
        {
            public string FullPath { get; }
            public BildItem(string path) { FullPath = path; }
            public override string ToString() => System.IO.Path.GetFileName(FullPath);
        }

        private void BildVerschieben(int richtung)
        {
            int idx = lstBilder.SelectedIndex;
            int ziel = idx + richtung;
            if (idx < 0 || ziel < 0 || ziel >= lstBilder.Items.Count) return;
            var item = lstBilder.Items[idx];
            lstBilder.Items.RemoveAt(idx);
            lstBilder.Items.Insert(ziel, item);
            lstBilder.SelectedIndex = ziel;
        }

        // ================================================================
        // Event-Handler: Automatisierung-Tab
        // ================================================================

        private async void BtnBrowserStarten_Click(object? sender, EventArgs e)
        {
            btnBrowserStarten.Enabled = false;
            try
            {
                await _automation.BrowserStartenAsync();
                btnBrowserSchliessen.Enabled = true;
                btnEinloggen.Enabled         = true;
            }
            catch
            {
                btnBrowserStarten.Enabled = true;
            }
        }

        private async void BtnStartenUndEinloggen_Click(object? sender, EventArgs e)
        {
            btnStartenUndEinloggen.Enabled = false;
            btnBrowserSchliessen.Enabled   = false;
            try
            {
                await _automation.BrowserStartenAsync();
                btnBrowserSchliessen.Enabled = true;
                bool erfolg = await _automation.EinloggenAsync();
                if (erfolg)
                {
                    btnAnzeigeErstellen.Enabled = true;
                }
                else
                {
                    btnLoginBestaetigen.Enabled = true;
                    MessageBox.Show(
                        "Bitte CAPTCHA / 2FA im Browser loesen und dann 'Login bestaetigen' klicken.",
                        "Manuelle Aktion erforderlich",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch
            {
                btnBrowserSchliessen.Enabled = false;
            }
            finally
            {
                btnStartenUndEinloggen.Enabled = true;
            }
        }

        private void BtnBrowserSchliessen_Click(object? sender, EventArgs e)
        {
            _automation.BrowserSchliessen();
            btnBrowserStarten.Enabled    = true;
            btnBrowserSchliessen.Enabled = false;
            btnEinloggen.Enabled         = false;
            btnLoginBestaetigen.Enabled  = false;
            btnAnzeigeErstellen.Enabled  = false;
        }

        private async void BtnEinloggen_Click(object? sender, EventArgs e)
        {
            btnEinloggen.Enabled = false;
            bool erfolg = await _automation.EinloggenAsync();

            if (erfolg)
            {
                btnAnzeigeErstellen.Enabled = true;
                btnLoginBestaetigen.Enabled = false;
            }
            else
            {
                btnLoginBestaetigen.Enabled = true;
                MessageBox.Show(
                    "Login konnte nicht automatisch abgeschlossen werden.\n" +
                    "Bitte losen Sie das CAPTCHA / 2FA im Browser und klicken Sie dann auf 'Login bestaetigen'.",
                    "Manuelle Aktion erforderlich",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            btnEinloggen.Enabled = true;
        }

        private void BtnLoginBestaetigen_Click(object? sender, EventArgs e)
        {
            _automation.ManuellerLoginBestaetigt();
            btnAnzeigeErstellen.Enabled = true;
            btnLoginBestaetigen.Enabled = false;
        }

        private void BtnAbbrechen_Click(object? sender, EventArgs e)
        {
            btnAbbrechen.Enabled = false;
            _automation.BrowserSchliessen();
            btnAnzeigeErstellen.Enabled = true;
            btnStartenUndEinloggen.Enabled = true;
            btnBrowserSchliessen.Enabled = false;
            btnLoginBestaetigen.Enabled = false;
        }

        private async void BtnAnzeigeErstellen_Click(object? sender, EventArgs e)
        {
            int idx = cmbVorlageAuto.SelectedIndex;
            if (idx < 0 || idx >= _vorlagen.Count)
            {
                MessageBox.Show("Bitte eine Vorlage auswaehlen.", "Hinweis",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            btnAnzeigeErstellen.Enabled = false;
            btnAbbrechen.Enabled = true;
            var vorlage = _vorlagen[idx];
            bool erfolg = await _automation.AnzeigeErstellenAsync(vorlage);
            if (erfolg)
            {
                vorlage.LetzteVeroeffentlichung = DateTime.Now;
                _dataManager.SpeichereVorlagen(_vorlagen);
            }
            btnAnzeigeErstellen.Enabled = true;
            btnAbbrechen.Enabled = false;
        }

        // Thread-sichere Protokoll-Ausgabe

        private void LogNachricht(string message)
        {
            if (rtbProtokoll.InvokeRequired)
            {
                rtbProtokoll.Invoke(() => LogNachricht(message));
                return;
            }
            rtbProtokoll.AppendText(message + "\n");
            rtbProtokoll.ScrollToCaret();
        }

        private void FehlerNachricht(string message)
        {
            if (rtbProtokoll.InvokeRequired)
            {
                rtbProtokoll.Invoke(() => FehlerNachricht(message));
                return;
            }
            rtbProtokoll.SelectionColor = Color.Red;
            rtbProtokoll.AppendText(message + "\n");
            rtbProtokoll.SelectionColor = Color.Lime;
            rtbProtokoll.ScrollToCaret();
        }

        private void StatusAktualisieren(string status)
        {
            if (lblAutoStatus.InvokeRequired)
            {
                lblAutoStatus.Invoke(() => StatusAktualisieren(status));
                return;
            }
            lblAutoStatus.Text = $"Status: {status}";
        }

        // ================================================================
        // Event-Handler: Zeitplan-Tab
        // ================================================================

        private void CmbWiederholungstyp_SelectedIndexChanged(object? sender, EventArgs e)
        {
            bool benutzerdefiniert = cmbWiederholungstyp.SelectedItem?.ToString() == "Benutzerdefiniert";
            lblIntervall.Visible  = benutzerdefiniert;
            numIntervall.Visible  = benutzerdefiniert;
        }

        private void BtnZeitplanHinzufuegen_Click(object? sender, EventArgs e)
        {
            int vIdx = cmbVorlageZeitplan.SelectedIndex;
            if (vIdx < 0 || vIdx >= _vorlagen.Count)
            {
                MessageBox.Show("Bitte eine Vorlage auswaehlen.", "Hinweis",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var vorlage = _vorlagen[vIdx];
            var eintrag = new ScheduleEntry
            {
                TemplateId         = vorlage.Id,
                TemplateName       = vorlage.Name,
                Typ                = (ScheduleType)cmbWiederholungstyp.SelectedIndex,
                IntervallStunden   = (int)numIntervall.Value,
                NaechsteAusfuehrung = dtpStartzeit.Value,
                Aktiv              = true
            };

            _zeitplaene.Add(eintrag);
            _dataManager.SpeichereZeitplaene(_zeitplaene);
            AktualisiereZeitplanListe();
        }

        private void BtnZeitplanLoeschen_Click(object? sender, EventArgs e)
        {
            if (lvZeitplaene.SelectedItems.Count == 0)
            {
                MessageBox.Show("Bitte einen Zeitplan auswaehlen.", "Hinweis",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (lvZeitplaene.SelectedItems[0].Tag is ScheduleEntry eintrag)
            {
                _zeitplaene.Remove(eintrag);
                _dataManager.SpeichereZeitplaene(_zeitplaene);
                AktualisiereZeitplanListe();
            }
        }

        private void BtnSchedulerStarten_Click(object? sender, EventArgs e)
        {
            _scheduler.Starten();
            btnSchedulerStarten.Enabled = false;
            btnSchedulerStoppen.Enabled = true;
            lblSchedulerStatus.Text      = "Scheduler: Laeuft";
            lblSchedulerStatus.ForeColor = Color.Green;
        }

        private void BtnSchedulerStoppen_Click(object? sender, EventArgs e)
        {
            _scheduler.Stoppen();
            btnSchedulerStarten.Enabled = true;
            btnSchedulerStoppen.Enabled = false;
            lblSchedulerStatus.Text      = "Scheduler: Gestoppt";
            lblSchedulerStatus.ForeColor = SystemColors.ControlText;
        }

        private void ZeitplaeneAktualisieren(List<ScheduleEntry> zeitplaene)
        {
            if (lvZeitplaene.InvokeRequired)
            {
                lvZeitplaene.Invoke(() => ZeitplaeneAktualisieren(zeitplaene));
                return;
            }
            _zeitplaene = zeitplaene;
            AktualisiereZeitplanListe();
        }

        // ================================================================
        // Event-Handler: Einstellungen-Tab
        // ================================================================

        private void BtnChromeDriverBrowse_Click(object? sender, EventArgs e)
        {
            using var fbd = new FolderBrowserDialog
            {
                Description = "ChromeDriver-Verzeichnis auswaehlen"
            };
            if (fbd.ShowDialog() == DialogResult.OK)
                txtChromeDriverPfad.Text = fbd.SelectedPath;
        }

        private void BtnEinstellungenSpeichern_Click(object? sender, EventArgs e)
        {
            var settings = new AppSettings
            {
                Email              = txtEmail.Text.Trim(),
                Passwort           = txtPasswort.Text,
                StandardPLZ        = txtStandardPLZ.Text.Trim(),
                StandardOrt        = txtStandardOrt.Text.Trim(),
                ChromeDriverPfad   = txtChromeDriverPfad.Text.Trim(),
                WarteZeitSekunden  = (int)numWartezeit.Value,
                BrowserSichtbar    = chkBrowserSichtbar.Checked,
                WindowsAutostart   = chkWindowsAutostart.Checked,
                SchedulerAutostart = chkSchedulerAutostart.Checked
            };

            _dataManager.SpeichereEinstellungen(settings);
            _automation.AktualisierEinstellungen(settings);
            SetzeWindowsAutostart(settings.WindowsAutostart);

            MessageBox.Show("Einstellungen gespeichert.", "Erfolg",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static void SetzeWindowsAutostart(bool aktiv)
        {
            const string keyName = "KleinanzeigenTool";
            using var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(
                @"Software\Microsoft\Windows\CurrentVersion\Run", writable: true);
            if (key == null) return;

            if (aktiv)
            {
                string exePfad = System.Diagnostics.Process.GetCurrentProcess().MainModule!.FileName;
                key.SetValue(keyName, $"\"{exePfad}\"");
            }
            else
            {
                key.DeleteValue(keyName, throwOnMissingValue: false);
            }
        }

        // ================================================================
        // Fenster schliessen
        // ================================================================

        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            _scheduler.Stoppen();
            _automation.BrowserSchliessen();
            _scheduler.Dispose();
            _automation.Dispose();
        }
    }
}
