using System;
using System.Collections.Generic;

namespace KleinanzeigenTool.Models
{
    public enum PreisTyp
    {
        Festpreis,
        VB,
        ZuVerschenken
    }

    public enum ScheduleType
    {
        Einmalig,
        Stuendlich,
        Taeglich,
        Woechentlich,
        Monatlich,
        Benutzerdefiniert
    }

    public class AdTemplate
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = "";
        public string Titel { get; set; } = "";
        public string Beschreibung { get; set; } = "";
        public string Kategorie { get; set; } = "";
        public string Unterkategorie { get; set; } = "";
        public string Art { get; set; } = "";
        public string Versand { get; set; } = "Versand möglich";
        public decimal Preis { get; set; }
        public PreisTyp PreisTyp { get; set; } = PreisTyp.VB;
        public string PLZ { get; set; } = "";
        public string Ort { get; set; } = "";
        public List<string> BildPfade { get; set; } = new();
        public DateTime ErstelltAm { get; set; } = DateTime.Now;
        public DateTime? LetzteVeroeffentlichung { get; set; }
    }

    public class ScheduleEntry
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid TemplateId { get; set; }
        public string TemplateName { get; set; } = "";
        public ScheduleType Typ { get; set; }
        public int IntervallStunden { get; set; } = 24;
        public DateTime NaechsteAusfuehrung { get; set; }
        public bool Aktiv { get; set; } = true;
        public DateTime? LetzteAusfuehrung { get; set; }
    }

    public class AppSettings
    {
        public string Email { get; set; } = "";
        public string Passwort { get; set; } = "";
        public string StandardPLZ { get; set; } = "";
        public string StandardOrt { get; set; } = "";
        public string ChromeDriverPfad { get; set; } = "";
        public bool BrowserSichtbar { get; set; } = true;
        public int WarteZeitSekunden { get; set; } = 3;
        public bool WindowsAutostart { get; set; } = false;
        public bool SchedulerAutostart { get; set; } = false;
    }
}
