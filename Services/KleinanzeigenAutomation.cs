using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using KleinanzeigenTool.Models;

namespace KleinanzeigenTool.Services
{
    public class KleinanzeigenAutomation : IDisposable
    {
        private IWebDriver? _driver;
        private AppSettings _settings;
        private bool _disposed;

        public event Action<string>? OnLog;
        public event Action<string>? OnError;
        public event Action<string>? OnStatusUpdate;

        public bool IstAngemeldet { get; private set; }
        public bool BrowserGeoeffnet => _driver != null;

        public KleinanzeigenAutomation(AppSettings settings)
        {
            _settings = settings;
        }

        public void AktualisierEinstellungen(AppSettings settings)
        {
            _settings = settings;
        }

        public void ManuellerLoginBestaetigt()
        {
            IstAngemeldet = true;
            Log("Login manuell vom Benutzer bestaetigt.");
            Status("Eingeloggt (manuell bestaetigt)");
        }

        // ---------- Hilfsmethoden ----------

        private void Log(string message)    => OnLog?.Invoke($"[{DateTime.Now:HH:mm:ss}] {message}");
        private void Fehler(string message) => OnError?.Invoke($"[{DateTime.Now:HH:mm:ss}] FEHLER: {message}");
        private void Status(string message) => OnStatusUpdate?.Invoke(message);

        private void Warten(int sekunden) => Thread.Sleep(sekunden * 1000);

        private void AkzeptiereCookieBanner()
        {
            try
            {
                // Kurz warten damit Banner erscheint
                Thread.Sleep(1500);

                // 1. Versuch: Standard-CSS-Selektoren
                bool geklickt = TryClickElement(By.CssSelector(
                    "#gdpr-banner-accept, [data-testid='gdpr-banner-accept'], " +
                    "#didomi-notice-agree-button, .gdpr-banner-accept, " +
                    "button.btn-prm-lrg, .accept-all-button"),
                    "Cookie-Banner akzeptiert (CSS)");

                if (geklickt) return;

                // 2. Versuch: XPath nach Button-Text
                geklickt = TryClickElement(
                    By.XPath("//button[contains(., 'Alle akzeptieren')] | //button[contains(., 'alle akzeptieren')]"),
                    "Cookie-Banner akzeptiert (XPath)");

                if (geklickt) return;

                // 3. Versuch: JavaScript (fuer Shadow DOM / versteckte Elemente)
                var js = (IJavaScriptExecutor)_driver!;
                js.ExecuteScript(@"
                    // Usercentrics Shadow DOM
                    var root = document.querySelector('#usercentrics-root');
                    if (root && root.shadowRoot) {
                        var btn = root.shadowRoot.querySelector('[data-testid=""uc-accept-all-button""]');
                        if (btn) { btn.click(); return; }
                    }
                    // Normaler Button-Text-Fallback
                    var buttons = document.querySelectorAll('button');
                    for (var b of buttons) {
                        if (b.textContent.includes('Alle akzeptieren')) { b.click(); return; }
                    }
                ");
                Log("Cookie-Banner: JavaScript-Fallback ausgefuehrt.");
                Thread.Sleep(1000);
            }
            catch
            {
                Log("Kein Cookie-Banner gefunden oder bereits weggeklickt.");
            }
        }

        private IWebElement? WaitForElement(By by, int timeoutSekunden)
        {
            try
            {
                var wait = new WebDriverWait(_driver!, TimeSpan.FromSeconds(timeoutSekunden));
                return wait.Until(d => d.FindElement(by));
            }
            catch
            {
                return null;
            }
        }

        private bool TryClickElement(By by, string successMessage = "")
        {
            try
            {
                var element = _driver?.FindElement(by);
                if (element == null) return false;
                element.Click();
                if (!string.IsNullOrEmpty(successMessage))
                    Log(successMessage);
                return true;
            }
            catch
            {
                return false;
            }
        }

        // ---------- Browser ----------

        public Task BrowserStartenAsync()
        {
            return Task.Run(() =>
            {
                try
                {
                    Log("Browser wird gestartet...");
                    Status("Browser startet...");

                    var options = new ChromeOptions();
                    options.AddArgument("--disable-blink-features=AutomationControlled");
                    options.AddArgument("--user-agent=Mozilla/5.0 (Windows NT 10.0; Win64; x64) " +
                        "AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0.0.0 Safari/537.36");
                    options.AddExcludedArgument("enable-automation");
                    options.AddAdditionalOption("useAutomationExtension", false);

                    if (!_settings.BrowserSichtbar)
                        options.AddArgument("--headless=new");

                    // ChromeDriver-Pfad bestimmen:
                    // 1. Benutzerdefiniert (Einstellungen)
                    // 2. Build-Verzeichnis (NuGet-Paket)
                    // 3. Fallback: Selenium sucht selbst
                    string? driverDir = null;

                    if (!string.IsNullOrWhiteSpace(_settings.ChromeDriverPfad))
                    {
                        // Pruefen ob Pfad direkt auf chromedriver.exe zeigt oder ein Verzeichnis ist
                        if (File.Exists(Path.Combine(_settings.ChromeDriverPfad, "chromedriver.exe")))
                            driverDir = _settings.ChromeDriverPfad;
                        else if (File.Exists(_settings.ChromeDriverPfad))
                            driverDir = Path.GetDirectoryName(_settings.ChromeDriverPfad);
                    }

                    if (driverDir == null)
                    {
                        // Im Build-Verzeichnis suchen
                        string exeDir = Path.GetDirectoryName(
                            System.Reflection.Assembly.GetExecutingAssembly().Location)!;
                        if (File.Exists(Path.Combine(exeDir, "chromedriver.exe")))
                            driverDir = exeDir;
                    }

                    ChromeDriver driver;
                    if (driverDir != null)
                    {
                        Log($"ChromeDriver gefunden in: {driverDir}");
                        var service = ChromeDriverService.CreateDefaultService(driverDir);
                        service.HideCommandPromptWindow = true;
                        driver = new ChromeDriver(service, options);
                    }
                    else
                    {
                        Log("Kein lokaler ChromeDriver gefunden, Selenium sucht automatisch...");
                        driver = new ChromeDriver(options);
                    }

                    _driver = driver;
                    Log("Browser erfolgreich gestartet.");
                    Status("Browser bereit");
                }
                catch (Exception ex)
                {
                    Fehler($"Browser konnte nicht gestartet werden: {ex.Message}");
                    Status("Fehler beim Browserstart");
                    throw;
                }
            });
        }

        // ---------- Login ----------

        public async Task<bool> EinloggenAsync()
        {
            if (_driver == null)
            {
                Fehler("Browser ist nicht geoffnet.");
                return false;
            }

            return await Task.Run(() =>
            {
                try
                {
                    Log("Navigiere zur Login-Seite...");
                    Status("Einloggen...");
                    _driver.Navigate().GoToUrl("https://www.kleinanzeigen.de/m-einloggen.html");

                    AkzeptiereCookieBanner();

                    // ========== SCHRITT 1: E-Mail eingeben ==========
                    // Ein kombinierter Selektor statt sequenzieller Einzelsuche
                    var emailField = WaitForElement(By.CssSelector(
                        "#login-email, input[type='email'], input[name='email'], " +
                        "input[placeholder*='mail'], input[autocomplete='email'], " +
                        "input[autocomplete='username']"), 8);

                    if (emailField == null)
                    {
                        Fehler("E-Mail-Feld nicht gefunden.");
                        return false;
                    }
                    emailField.Clear();
                    emailField.SendKeys(_settings.Email);
                    Log("E-Mail eingegeben.");

                    // "Weiter"-Button klicken
                    if (!TryClickElement(By.CssSelector(
                        "button[type='submit'], #login-submit, input[type='submit']"),
                        "Weiter geklickt"))
                    {
                        emailField.SendKeys(OpenQA.Selenium.Keys.Enter);
                    }

                    // ========== SCHRITT 2: Passwort eingeben ==========
                    // Warten bis Passwort-Feld erscheint (max 8 Sek, aber sofort weiter wenn da)
                    var passField = WaitForElement(By.CssSelector(
                        "input[type='password'], #login-password, " +
                        "input[name='password']"), 8);

                    if (passField == null)
                    {
                        Log("Passwort-Feld nicht gefunden. Evtl. CAPTCHA oder 2FA.");
                        Status("Manuelle Bestaetigung erforderlich");
                        return false;
                    }
                    passField.Clear();
                    passField.SendKeys(_settings.Passwort);
                    Log("Passwort eingegeben.");

                    // Login abschicken
                    if (!TryClickElement(By.CssSelector(
                        "button[type='submit'], #login-submit, input[type='submit']"),
                        "Login abgeschickt"))
                    {
                        passField.SendKeys(OpenQA.Selenium.Keys.Enter);
                    }

                    // Kurz warten bis Redirect passiert
                    Warten(2);

                    // ========== Ergebnis pruefen ==========
                    string url = _driver.Url;
                    Log($"URL nach Login: {url}");

                    if (url.Contains("login") || url.Contains("captcha") || url.Contains("verify")
                        || url.Contains("challenge") || url.Contains("identifier"))
                    {
                        Log("Login nicht abgeschlossen – bitte CAPTCHA/2FA im Browser loesen.");
                        Status("Manuelle Bestaetigung erforderlich");
                        return false;
                    }

                    IstAngemeldet = true;
                    Log("Erfolgreich eingeloggt!");
                    Status("Eingeloggt");
                    return true;
                }
                catch (Exception ex)
                {
                    Fehler($"Fehler beim Einloggen: {ex.Message}");
                    Status("Login fehlgeschlagen");
                    return false;
                }
            });
        }

        // ---------- Anzeige erstellen ----------

        public async Task<bool> AnzeigeErstellenAsync(AdTemplate vorlage)
        {
            if (_driver == null)
            {
                Fehler("Browser ist nicht geoffnet.");
                return false;
            }

            return await Task.Run(() =>
            {
                try
                {
                    Log($"Erstelle Anzeige: {vorlage.Titel}");
                    Status("Anzeige wird erstellt...");

                    _driver.Navigate().GoToUrl("https://www.kleinanzeigen.de/p-anzeige-aufgeben.html");
                    Warten(_settings.WarteZeitSekunden);

                    // Cookie-Banner wegklicken falls er erscheint
                    AkzeptiereCookieBanner();

                    // Kategorie-Baum: Stufe 1 → Stufe 2 → Stufe 3
                    if (!string.IsNullOrWhiteSpace(vorlage.Kategorie))
                    {
                        Log($"Waehle Kategorie: {vorlage.Kategorie}...");
                        var kat1 = WaitForElement(By.XPath($"//*[normalize-space(text())='{vorlage.Kategorie}']"), 8);
                        if (kat1 != null)
                        {
                            kat1.Click();
                            Log($"{vorlage.Kategorie} geklickt.");
                            Warten(1);

                            if (!string.IsNullOrWhiteSpace(vorlage.Unterkategorie))
                            {
                                Log($"Waehle Unterkategorie: {vorlage.Unterkategorie}...");
                                var kat2 = WaitForElement(By.XPath($"//*[normalize-space(text())='{vorlage.Unterkategorie}']"), 5);
                                if (kat2 != null)
                                {
                                    kat2.Click();
                                    Log($"{vorlage.Unterkategorie} geklickt.");
                                    Warten(1);

                                    if (!string.IsNullOrWhiteSpace(vorlage.Art))
                                    {
                                        Log($"Waehle Art: {vorlage.Art}...");
                                        var kat3 = WaitForElement(By.XPath($"//*[normalize-space(text())='{vorlage.Art}']"), 5);
                                        if (kat3 != null)
                                        {
                                            kat3.Click();
                                            Log($"{vorlage.Art} geklickt.");
                                            Warten(1);
                                        }
                                        else Log($"'{vorlage.Art}' nicht gefunden.");
                                    }
                                }
                                else Log($"'{vorlage.Unterkategorie}' nicht gefunden.");
                            }
                        }
                        else Log($"'{vorlage.Kategorie}' nicht gefunden, ueberspringe.");
                    }

                    // Weiter zu Schritt 2
                    Log("Klicke Weiter zu Schritt 2...");
                    bool weiterGeklickt = TryClickElement(
                        By.XPath("//button[contains(.,'Weiter')] | //a[contains(.,'Weiter')]"),
                        "Weiter-Button geklickt");

                    if (!weiterGeklickt)
                        weiterGeklickt = TryClickElement(
                            By.CssSelector("#pstad-cat-btn, button[type='submit'], .btn-prm-lrg"),
                            "Weiter-Button (CSS) geklickt");

                    Warten(_settings.WarteZeitSekunden);

                    if (!_driver.Url.Contains("schritt2"))
                    {
                        Log("Direktnavigation zu Schritt 2...");
                        _driver.Navigate().GoToUrl("https://www.kleinanzeigen.de/p-anzeige-aufgeben-schritt2.html");
                        Warten(_settings.WarteZeitSekunden);
                    }

                    // Titel
                    var titelField = WaitForElement(By.CssSelector("#pstad-title, input[name='title'], input[id*='title']"), 10);
                    if (titelField == null)
                    {
                        Fehler("Titel-Feld nicht gefunden.");
                        return false;
                    }
                    titelField.Clear();
                    titelField.SendKeys(vorlage.Titel);
                    Log("Titel eingegeben.");
                    Warten(1);

                    // Beschreibung
                    var beschField = WaitForElement(By.CssSelector("#pstad-descrptn, textarea[name='description'], textarea[id*='descr']"), 5);
                    if (beschField != null)
                    {
                        beschField.Clear();
                        beschField.SendKeys(vorlage.Beschreibung);
                        Log("Beschreibung eingegeben.");
                        Warten(1);
                    }
                    else
                    {
                        Log("Beschreibungs-Feld nicht gefunden, ueberspringe.");
                    }

                    // Preis
                    if (vorlage.PreisTyp != PreisTyp.ZuVerschenken)
                    {
                        var preisField = WaitForElement(By.CssSelector("#pstad-price, input[name='price'], input[id*='price']"), 5);
                        if (preisField != null)
                        {
                            preisField.Clear();
                            preisField.SendKeys(vorlage.Preis.ToString("F2").Replace(",", "."));
                            Log($"Preis eingegeben: {vorlage.Preis:F2} EUR");
                            Warten(1);
                        }
                    }

                    // Preistyp
                    AuswaehlPreisTyp(vorlage.PreisTyp);

                    // Bilder hochladen
                    if (vorlage.BildPfade.Count > 0)
                    {
                        Log($"Lade {vorlage.BildPfade.Count} Bild(er) hoch...");
                        var fileInput = WaitForElement(By.CssSelector("input[type='file']"), 5);
                        if (fileInput != null)
                        {
                            foreach (var pfad in vorlage.BildPfade)
                            {
                                if (File.Exists(pfad))
                                {
                                    fileInput.SendKeys(pfad);
                                    Warten(2);
                                    Log($"Bild hochgeladen: {Path.GetFileName(pfad)}");
                                }
                                else
                                {
                                    Log($"Bild-Datei nicht gefunden: {pfad}");
                                }
                            }
                        }
                        else
                        {
                            Log("Datei-Upload-Feld nicht gefunden, ueberspringe Bilder.");
                        }
                    }

                    // PLZ
                    string plz = !string.IsNullOrWhiteSpace(vorlage.PLZ)
                        ? vorlage.PLZ : _settings.StandardPLZ;
                    if (!string.IsNullOrWhiteSpace(plz))
                    {
                        var plzField = WaitForElement(By.CssSelector("#pstad-zip, input[name='zipCode'], input[id*='zip'], input[placeholder*='PLZ']"), 5);
                        if (plzField != null)
                        {
                            plzField.Clear();
                            plzField.SendKeys(plz);
                            Log($"PLZ eingegeben: {plz}");
                            Warten(1);
                        }
                        else
                        {
                            Log("PLZ-Feld nicht gefunden.");
                        }
                    }

                    // Vorschau
                    Log("Klicke auf Vorschau...");
                    TryClickElement(By.Id("pstad-frmprview"), "Vorschau geklickt");
                    Warten(_settings.WarteZeitSekunden);

                    // Absenden
                    Log("Klicke auf Absenden...");
                    TryClickElement(By.Id("pstad-submit"), "Anzeige abgesendet");
                    Warten(_settings.WarteZeitSekunden);

                    Log($"Anzeige '{vorlage.Titel}' erfolgreich erstellt!");
                    Status("Anzeige erstellt");
                    return true;
                }
                catch (Exception ex)
                {
                    Fehler($"Fehler beim Erstellen der Anzeige: {ex.Message}");
                    Status("Fehler beim Erstellen der Anzeige");
                    return false;
                }
            });
        }

        private void AuswaehlPreisTyp(PreisTyp typ)
        {
            try
            {
                switch (typ)
                {
                    case PreisTyp.VB:
                        TryClickElement(
                            By.CssSelector("input[value='VB'], label[for*='vb']"),
                            "Preistyp VB ausgewaehlt");
                        break;
                    case PreisTyp.ZuVerschenken:
                        TryClickElement(
                            By.CssSelector("input[value='GIVE_AWAY'], label[for*='give']"),
                            "Preistyp 'Zu verschenken' ausgewaehlt");
                        break;
                    // Festpreis ist Standard, nichts tun
                }
            }
            catch
            {
                Log("Preistyp konnte nicht gesetzt werden, ueberspringe.");
            }
        }

        // ---------- Bereinigung ----------

        public void BrowserSchliessen()
        {
            try
            {
                _driver?.Quit();
            }
            catch { /* ignorieren */ }
            finally
            {
                _driver = null;
                IstAngemeldet = false;
                Log("Browser geschlossen.");
                Status("Browser geschlossen");
            }
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                BrowserSchliessen();
                _disposed = true;
            }
        }
    }
}
