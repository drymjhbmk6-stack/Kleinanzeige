# Kleinanzeigen Automatisierungs-Tool - Anleitung

---

## Inhaltsverzeichnis

1. [Voraussetzungen](#1-voraussetzungen)
2. [Installation & Start](#2-installation--start)
3. [Erster Start: Einstellungen konfigurieren](#3-erster-start-einstellungen-konfigurieren)
4. [Vorlagen erstellen](#4-vorlagen-erstellen)
5. [Anzeige automatisch einstellen](#5-anzeige-automatisch-einstellen)
6. [Zeitplan einrichten](#6-zeitplan-einrichten)
7. [Fehlerbehebung](#7-fehlerbehebung)

---

## 1. Voraussetzungen

Bevor du das Tool nutzen kannst, brauchst du:

- **Windows 10/11**
- **Google Chrome** (installiert, aktuelle Version)
- **.NET 8 SDK** (Download: https://dotnet.microsoft.com/download/dotnet/8.0)
- **Ein Kleinanzeigen-Konto** (https://www.kleinanzeigen.de)

### ChromeDriver-Version pruefen

Der ChromeDriver muss zur installierten Chrome-Version passen.

1. Oeffne Chrome
2. Gehe zu `chrome://settings/help`
3. Notiere die Versionsnummer (z.B. **131.0.xxxx**)
4. Der mitgelieferte ChromeDriver ist fuer Chrome 131. Falls du eine andere Version hast, aktualisiere ihn (siehe Abschnitt Fehlerbehebung)

---

## 2. Installation & Start

Oeffne ein Terminal (cmd oder PowerShell) und fuehre aus:

```
cd C:\Cam2Rent\Kleinanzeige
dotnet restore
dotnet run
```

Beim ersten Start oeffnet sich das Fenster mit 4 Tabs:
**Vorlagen | Automatisierung | Zeitplan | Einstellungen**

---

## 3. Erster Start: Einstellungen konfigurieren

> **Wichtig: Mache das ZUERST, bevor du irgendetwas anderes tust!**

### Schritt fuer Schritt:

1. Klicke auf den Tab **"Einstellungen"**

2. Fuelle folgende Felder aus:

   | Feld                | Was eintragen                                      | Beispiel                    |
   |---------------------|----------------------------------------------------|-----------------------------|
   | **E-Mail-Adresse**  | Deine Kleinanzeigen-Login-E-Mail                   | max@beispiel.de             |
   | **Passwort**        | Dein Kleinanzeigen-Passwort                        | MeinPasswort123             |
   | **Standard-PLZ**    | PLZ fuer deine Anzeigen                            | 10115                       |
   | **Standard-Ort**    | Ort fuer deine Anzeigen                            | Berlin                      |
   | **ChromeDriver-Pfad** | Leer lassen (automatisch) ODER Ordner auswaehlen | (leer lassen)               |
   | **Wartezeit**       | Sekunden zwischen Aktionen (Standard: 3)           | 3                           |
   | **Browser sichtbar**| Haken gesetzt = du siehst den Browser              | [x] angehakt                |

3. Klicke auf **"Einstellungen speichern"**

> **Hinweis:** Das Passwort wird unverschluesselt in `%APPDATA%\KleinanzeigenTool\settings.json` gespeichert. Gib dein Geraet nicht an Fremde weiter.

---

## 4. Vorlagen erstellen

Vorlagen sind gespeicherte Anzeigen-Entwuerfe, die du immer wieder verwenden kannst.

### Neue Vorlage anlegen:

1. Klicke auf den Tab **"Vorlagen"**

2. Klicke auf **"Neu"**

3. Fuelle die Felder aus:

   | Feld              | Beschreibung                                    | Beispiel                        |
   |-------------------|------------------------------------------------|---------------------------------|
   | **Vorlagenname**  | Interner Name (nur fuer dich)                   | Kamera Canon R5                 |
   | **Anzeigentitel** | Titel der Anzeige auf Kleinanzeigen             | Canon EOS R5 - Top Zustand      |
   | **Kategorie**     | Kategorie auf Kleinanzeigen                     | Foto & Kamera                   |
   | **Beschreibung**  | Ausfuehrlicher Anzeigentext                     | Verkaufe meine Canon EOS R5...  |
   | **Preis (EUR)**   | Preis in Euro                                   | 2500,00                         |
   | **Preistyp**      | Festpreis / VB / Zu verschenken                 | VB                              |
   | **PLZ**           | PLZ (falls anders als Standard)                 | 10115                           |
   | **Ort**           | Ort (falls anders als Standard)                 | Berlin                          |

4. **Bilder hinzufuegen** (optional aber empfohlen):
   - Klicke auf **"Hinzufuegen"**
   - Waehle ein oder mehrere Bilder aus (JPG, PNG, etc.)
   - Bilder erscheinen in der Liste

5. Klicke auf **"Speichern"**

### Vorlage bearbeiten:
- Klicke links auf eine Vorlage in der Liste
- Aendere die Felder
- Klicke auf **"Speichern"**

### Vorlage loeschen:
- Waehle die Vorlage links in der Liste
- Klicke auf **"Loeschen"**
- Bestatige mit **"Ja"**

---

## 5. Anzeige automatisch einstellen

Das ist der Kern des Tools: Eine gespeicherte Vorlage automatisch auf Kleinanzeigen einstellen.

### Ablauf Schritt fuer Schritt:

```
[Browser starten] --> [Einloggen] --> [ggf. CAPTCHA loesen] --> [Anzeige einstellen]
```

### Detaillierte Anleitung:

1. Klicke auf den Tab **"Automatisierung"**

2. **Browser starten:**
   - Klicke auf **"Browser starten"**
   - Ein Chrome-Fenster oeffnet sich (falls "Browser sichtbar" aktiviert ist)
   - Warte bis im Protokoll steht: `Browser erfolgreich gestartet`

3. **Einloggen:**
   - Klicke auf **"Einloggen"**
   - Das Tool navigiert automatisch zur Login-Seite
   - E-Mail und Passwort werden automatisch eingegeben
   - Der Login-Button wird automatisch geklickt

4. **CAPTCHA / 2FA** (falls noetig):
   - Wenn Kleinanzeigen ein CAPTCHA oder eine 2FA-Abfrage zeigt, erscheint eine Meldung
   - **Wechsle zum Chrome-Fenster** und loese das CAPTCHA / bestaetige die 2FA **manuell**
   - Gehe zurueck zum Tool und klicke **"Login bestaetigen"**

5. **Anzeige einstellen:**
   - Waehle im Dropdown **"Vorlage"** die gewuenschte Vorlage aus
   - Klicke auf **"Anzeige einstellen"**
   - Beobachte im schwarzen Protokoll-Fenster rechts den Fortschritt:
     ```
     [20:51:08] Erstelle Anzeige: Canon EOS R5 - Top Zustand
     [20:51:11] Titel eingegeben.
     [20:51:12] Beschreibung eingegeben.
     [20:51:13] Preis eingegeben: 2500.00 EUR
     [20:51:15] Bild hochgeladen: kamera_front.jpg
     [20:51:18] Anzeige 'Canon EOS R5' erfolgreich erstellt!
     ```

6. **Browser schliessen** (wenn fertig):
   - Klicke auf **"Browser schliessen"**

### Wichtige Hinweise:
- Lass das Chrome-Fenster waehrend der Automatisierung **im Vordergrund**
- Klicke **nichts** im Chrome-Fenster waehrend das Tool arbeitet
- Bei Fehlern: Lies das Protokoll (rote Meldungen = Fehler)

---

## 6. Zeitplan einrichten

Mit dem Zeitplan kannst du Anzeigen automatisch zu bestimmten Zeiten einstellen lassen.

### Voraussetzung:
- Mindestens eine **Vorlage** muss gespeichert sein
- Der **Browser** muss gestartet und **eingeloggt** sein (Tab "Automatisierung")

### Zeitplan erstellen:

1. Klicke auf den Tab **"Zeitplan"**

2. Fuelle oben das Formular aus:

   | Feld             | Beschreibung                              | Beispiel            |
   |------------------|------------------------------------------|---------------------|
   | **Vorlage**      | Welche Vorlage soll eingestellt werden?   | Kamera Canon R5     |
   | **Wiederholung** | Wie oft soll es wiederholt werden?        | Taeglich            |
   | **Startdatum**   | Wann soll es zum ersten Mal laufen?      | 31.03.2026 09:00    |

   **Wiederholungs-Optionen:**
   | Option             | Bedeutung                                     |
   |--------------------|-----------------------------------------------|
   | Einmalig           | Nur einmal zum angegebenen Zeitpunkt           |
   | Stuendlich         | Jede Stunde                                    |
   | Taeglich           | Jeden Tag zur gleichen Uhrzeit                 |
   | Woechentlich       | Jede Woche am gleichen Tag                     |
   | Benutzerdefiniert  | Eigenes Intervall in Stunden (z.B. alle 6 Std) |

3. Klicke auf **"Zeitplan hinzufuegen"**
   - Der Zeitplan erscheint in der Liste unten

### Scheduler starten:

4. Klicke auf **"Scheduler starten"**
   - Der Status wechselt zu **"Scheduler: Laeuft"** (gruen)
   - Der Scheduler prueft jede Minute, ob ein Zeitplan faellig ist
   - Bei Faelligkeit wird die Anzeige automatisch eingestellt

### Scheduler stoppen:
- Klicke auf **"Scheduler stoppen"**

### Zeitplan loeschen:
- Waehle einen Eintrag in der Liste
- Klicke auf **"Ausgewaehlten loeschen"**

### Wichtig beim Zeitplan:
- Das Tool muss die **ganze Zeit laufen** (nicht schliessen!)
- Der **Browser muss gestartet und eingeloggt** bleiben
- Wenn du den PC herunterfaehrst, stoppt auch der Scheduler

---

## 7. Fehlerbehebung

### "Browser konnte nicht gestartet werden"
- **Ursache:** ChromeDriver passt nicht zur Chrome-Version
- **Loesung:**
  1. Pruefe deine Chrome-Version: `chrome://settings/help`
  2. Aktualisiere den ChromeDriver im Terminal:
     ```
     cd C:\Cam2Rent\Kleinanzeige
     dotnet remove package Selenium.WebDriver.ChromeDriver
     dotnet add package Selenium.WebDriver.ChromeDriver
     ```
     (installiert automatisch die neueste Version)

### "E-Mail-Feld nicht gefunden" / "Login-Button nicht gefunden"
- **Ursache:** Kleinanzeigen hat die Webseite geaendert
- **Loesung:** Die CSS-Selektoren in `Services\KleinanzeigenAutomation.cs` muessen angepasst werden. Die Element-IDs (z.B. `login-email`, `pstad-title`) koennen sich aendern.

### "CAPTCHA erkannt"
- **Das ist normal!** Kleinanzeigen zeigt bei automatisierten Logins haeufig CAPTCHAs.
- **Loesung:**
  1. Wechsle zum Chrome-Fenster
  2. Loese das CAPTCHA manuell
  3. Gehe zurueck zum Tool
  4. Klicke **"Login bestaetigen"**

### Anzeige wird nicht korrekt ausgefuellt
- Erhoehe die **Wartezeit** in den Einstellungen (z.B. auf 5 Sekunden)
- Manche Felder auf Kleinanzeigen laden dynamisch nach - mehr Wartezeit hilft

### Tool reagiert nicht mehr
- Schliesse das Tool ueber den Task Manager
- Starte es neu mit `dotnet run`

---

## Zusammenfassung: Typischer Workflow

```
1. Tool starten:          dotnet run
2. Einstellungen:         E-Mail + Passwort eintragen, speichern
3. Vorlage erstellen:     Anzeige ausfuellen, speichern
4. Automatisierung:       Browser starten > Einloggen > Vorlage waehlen > Anzeige einstellen
5. (Optional) Zeitplan:   Vorlage + Intervall waehlen > Scheduler starten
```

---

## Wo werden meine Daten gespeichert?

Alle Daten liegen in:
```
%APPDATA%\KleinanzeigenTool\
```

Das ist normalerweise:
```
C:\Users\DEIN_NAME\AppData\Roaming\KleinanzeigenTool\
```

Dort findest du:
| Datei            | Inhalt                          |
|------------------|---------------------------------|
| settings.json    | E-Mail, Passwort, Einstellungen |
| templates.json   | Alle gespeicherten Vorlagen     |
| schedules.json   | Alle Zeitplaene                 |

Du kannst diese Dateien auch manuell sichern oder auf einen anderen PC kopieren.
