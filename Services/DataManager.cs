using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using KleinanzeigenTool.Models;

namespace KleinanzeigenTool.Services
{
    public class DataManager
    {
        private readonly string _dataDir;
        private readonly string _templatesFile;
        private readonly string _schedulesFile;
        private readonly string _settingsFile;

        public string DataDirectory => _dataDir;

        public DataManager()
        {
            _dataDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "KleinanzeigenTool");
            Directory.CreateDirectory(_dataDir);
            _templatesFile = Path.Combine(_dataDir, "templates.json");
            _schedulesFile = Path.Combine(_dataDir, "schedules.json");
            _settingsFile  = Path.Combine(_dataDir, "settings.json");
        }

        // ---------- Vorlagen ----------

        public List<AdTemplate> LadeVorlagen()
        {
            if (!File.Exists(_templatesFile)) return new List<AdTemplate>();
            var json = File.ReadAllText(_templatesFile);
            return JsonConvert.DeserializeObject<List<AdTemplate>>(json) ?? new List<AdTemplate>();
        }

        public void SpeichereVorlagen(List<AdTemplate> vorlagen)
        {
            File.WriteAllText(_templatesFile,
                JsonConvert.SerializeObject(vorlagen, Formatting.Indented));
        }

        // ---------- Zeitpläne ----------

        public List<ScheduleEntry> LadeZeitplaene()
        {
            if (!File.Exists(_schedulesFile)) return new List<ScheduleEntry>();
            var json = File.ReadAllText(_schedulesFile);
            return JsonConvert.DeserializeObject<List<ScheduleEntry>>(json) ?? new List<ScheduleEntry>();
        }

        public void SpeichereZeitplaene(List<ScheduleEntry> zeitplaene)
        {
            File.WriteAllText(_schedulesFile,
                JsonConvert.SerializeObject(zeitplaene, Formatting.Indented));
        }

        // ---------- Einstellungen ----------

        public AppSettings LadeEinstellungen()
        {
            if (!File.Exists(_settingsFile)) return new AppSettings();
            var json = File.ReadAllText(_settingsFile);
            return JsonConvert.DeserializeObject<AppSettings>(json) ?? new AppSettings();
        }

        public void SpeichereEinstellungen(AppSettings settings)
        {
            File.WriteAllText(_settingsFile,
                JsonConvert.SerializeObject(settings, Formatting.Indented));
        }
    }
}
