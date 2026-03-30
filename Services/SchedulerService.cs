using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KleinanzeigenTool.Models;

namespace KleinanzeigenTool.Services
{
    public class SchedulerService : IDisposable
    {
        private readonly DataManager _dataManager;
        private readonly KleinanzeigenAutomation _automation;
        private System.Threading.Timer? _timer;
        private bool _laeuft;
        private bool _disposed;

        public event Action<string>? OnLog;
        public event Action<ScheduleEntry>? OnAusfuehrung;
        public event Action<List<ScheduleEntry>>? OnZeitplaeneAktualisiert;

        public bool Laeuft => _laeuft;

        public SchedulerService(DataManager dataManager, KleinanzeigenAutomation automation)
        {
            _dataManager = dataManager;
            _automation  = automation;
        }

        private void Log(string message)
            => OnLog?.Invoke($"[{DateTime.Now:HH:mm:ss}] [Scheduler] {message}");

        public void Starten()
        {
            if (_laeuft) return;
            _laeuft = true;
            // Sofortige erste Pruefung, danach jede Minute
            _timer = new System.Threading.Timer(PruefeZeitplaene, null, TimeSpan.Zero, TimeSpan.FromMinutes(1));
            Log("Scheduler gestartet.");
        }

        public void Stoppen()
        {
            if (!_laeuft) return;
            _laeuft = false;
            _timer?.Dispose();
            _timer = null;
            Log("Scheduler gestoppt.");
        }

        private async void PruefeZeitplaene(object? state)
        {
            var zeitplaene = _dataManager.LadeZeitplaene();
            var vorlagen   = _dataManager.LadeVorlagen();
            var jetzt      = DateTime.Now;
            bool geaendert = false;

            foreach (var eintrag in zeitplaene.Where(e => e.Aktiv))
            {
                if (eintrag.NaechsteAusfuehrung > jetzt) continue;

                Log($"Fuehre Zeitplan aus: {eintrag.TemplateName}");
                OnAusfuehrung?.Invoke(eintrag);

                var vorlage = vorlagen.FirstOrDefault(v => v.Id == eintrag.TemplateId);
                if (vorlage != null)
                {
                    try
                    {
                        bool erfolg = await _automation.AnzeigeErstellenAsync(vorlage);
                        eintrag.LetzteAusfuehrung = jetzt;

                        if (erfolg)
                        {
                            vorlage.LetzteVeroeffentlichung = jetzt;
                            _dataManager.SpeichereVorlagen(vorlagen);
                        }
                    }
                    catch (Exception ex)
                    {
                        Log($"Fehler bei Ausfuehrung: {ex.Message}");
                    }
                }
                else
                {
                    Log($"Vorlage '{eintrag.TemplateName}' nicht mehr vorhanden, deaktiviere Zeitplan.");
                    eintrag.Aktiv = false;
                }

                if (eintrag.Aktiv)
                {
                    if (eintrag.Typ == ScheduleType.Einmalig)
                        eintrag.Aktiv = false;
                    else
                        eintrag.NaechsteAusfuehrung = BerechneNaechsteAusfuehrung(eintrag, jetzt);
                }

                geaendert = true;
            }

            if (geaendert)
            {
                _dataManager.SpeichereZeitplaene(zeitplaene);
                OnZeitplaeneAktualisiert?.Invoke(zeitplaene);
            }
        }

        public static DateTime BerechneNaechsteAusfuehrung(ScheduleEntry eintrag, DateTime basis)
        {
            return eintrag.Typ switch
            {
                ScheduleType.Einmalig          => basis,
                ScheduleType.Stuendlich        => basis.AddHours(1),
                ScheduleType.Taeglich          => basis.AddDays(1),
                ScheduleType.Woechentlich      => basis.AddDays(7),
                ScheduleType.Monatlich         => basis.AddMonths(1),
                ScheduleType.Benutzerdefiniert => basis.AddHours(eintrag.IntervallStunden),
                _                              => basis.AddDays(1)
            };
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                Stoppen();
                _disposed = true;
            }
        }
    }
}
