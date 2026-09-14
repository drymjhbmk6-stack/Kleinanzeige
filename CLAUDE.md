# KleinanzeigenTool – CLAUDE.md

## Projekt
C# WinForms .NET 8 – automatisiert das Aufgeben von Kamera-Mietanzeigen auf Kleinanzeigen.de.
GitHub: https://github.com/drymjhbmk6-stack/Kleinanzeige

## Struktur
- `MainForm.cs` – gesamte UI (4 Tabs: Vorlagen, Automatisierung, Zeitplan, Einstellungen)
- `Models/AdTemplate.cs` – Datenmodelle: AdTemplate, ScheduleEntry, AppSettings, ScheduleType
- `Services/KleinanzeigenAutomation.cs` – Selenium-Automatisierung
- `Services/SchedulerService.cs` – Timer-basierter Scheduler (prüft jede Minute)
- `Services/DataManager.cs` – JSON-Persistenz unter `%AppData%\KleinanzeigenTool\`

## Datenspeicherort
`C:\Users\Cam2Rent\AppData\Roaming\KleinanzeigenTool\`
- `templates.json` – 3 Vorlagen: GoPro Hero 13 (12€), DJI Osmo Action 5 (9€), Insta360 X5 (15€)
- `schedules.json`, `settings.json`

## Build
```
dotnet build -c Release
```
Exe liegt unter `bin/Release/net8.0-windows/KleinanzeigenTool.exe`

## Wichtige technische Entscheidungen

### Selenium / Automation
- **React-Textarea**: Kein `SendKeys` für Beschreibung – Emojis außerhalb BMP schlagen fehl.
  Stattdessen JS native setter:
  ```javascript
  var setter = Object.getOwnPropertyDescriptor(window.HTMLTextAreaElement.prototype, 'value').set;
  setter.call(el, val); el.dispatchEvent(new Event('input', {bubbles:true}));
  ```
- **Stale Element bei Bildupload**: `fileInput` vor jedem einzelnen Upload neu finden – Seite re-rendert nach jedem Upload.
- **XPath exakt matchen**: `normalize-space(.)='Weiter'` statt `contains(.,'Weiter')` – sonst wird "Weitere Elektronik" geklickt.
- **Versand-Dropdown**: React-Dropdown, kein nativer `<select>` → click-basiert, nicht `SelectElement`.
- **Submit-Button**: XPath `//button[normalize-space(.)='Anzeige aufgeben']`
- **Cookie-Banner**: direkt nach Login-Bestätigung aufrufen (nicht früher).
- **Kategorie**: 3 Ebenen – Elektronik → Foto → Kamera

### UI-Layout
- **Vorlagen-Tab**: absolut positioniert in AutoScroll-Panel; Beschreibungsfeld startet bei 300px, wächst via `ContentsResized` (Minimum = 300, sonst shiften Controls nach oben).
- **Automatisierung-Tab**: oben Controls (Browser & Login + Anzeige erstellen), unten Protokoll – kein SplitContainer.
- **Vorlage-Dropdown**: `TableLayoutPanel` mit fixer Label-Spalte (60px) + Fill-Spalte für ComboBox.

### Preis
Ohne Cent-Stellen: `12 €` nicht `12,00 €` – `DecimalPlaces = 0` bei NumericUpDown.
