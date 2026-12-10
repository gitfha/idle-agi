using System;
using System.IO;
using IdleAGI.Core.Content;
using IdleAGI.Core.Persistence;
using IdleAGI.Core.Simulation;
using IdleAGI.Runtime.UI;
using UnityEngine;

namespace IdleAGI.Runtime
{
    /// <summary>
    /// Composition root: builds the simulation, drives it from Unity's frame loop, and handles
    /// saving, loading and offline progress. All game rules live in IdleAGI.Core.
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    public sealed class GameBootstrap : MonoBehaviour
    {
        // Frames longer than this (debugger pauses, hitches) are not simulated as play time;
        // real absences are handled by the offline progress path instead.
        private const double MaxFrameSeconds = 1.0;

        private ISaveStore _saveStore;
        private double _autosaveTimer;
        private DateTime? _pausedAtUtc;

        public static GameBootstrap Instance { get; private set; }

        public GameSimulation Simulation { get; private set; }

        /// <summary>Raised when <see cref="Simulation"/> is replaced (save reset; later: prestige).</summary>
        public event Action SimulationChanged;

        /// <summary>Set when the player returns after a meaningful absence; the UI shows and clears it.</summary>
        public OfflineReport? PendingOfflineReport { get; set; }

        // The game builds itself in code, so it runs in any scene with no setup.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureExists()
        {
            if (FindAnyObjectByType<GameBootstrap>() == null)
            {
                var root = new GameObject("IdleAGI");
                root.AddComponent<GameBootstrap>();
                root.AddComponent<GameUI>();
            }
        }

        public void SaveNow()
        {
            _saveStore.Save(SaveMapper.ToSaveData(Simulation.State, DateTime.UtcNow));
            _autosaveTimer = 0d;
        }

        /// <summary>Wipes the save and starts a fresh run. Debug only until prestige exists.</summary>
        public void ResetProgress()
        {
            _saveStore.Delete();
            Simulation = new GameSimulation(Simulation.Content, Simulation.Balance);
            PendingOfflineReport = null;
            SimulationChanged?.Invoke();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            Application.targetFrameRate = 60;

            _saveStore = new JsonFileSaveStore(Path.Combine(Application.persistentDataPath, "save.json"));
            Load(PrototypeContent.Create(), BalanceConfig.CreateDefault());
        }

        private void Update()
        {
            Simulation.Tick(Math.Min(Time.unscaledDeltaTime, MaxFrameSeconds));

            _autosaveTimer += Time.unscaledDeltaTime;
            if (_autosaveTimer >= Simulation.Balance.AutosaveIntervalSeconds)
            {
                SaveNow();
            }
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused)
            {
                _pausedAtUtc = DateTime.UtcNow;
                SaveNow();
            }
            else if (_pausedAtUtc.HasValue)
            {
                double away = Math.Max(0d, (DateTime.UtcNow - _pausedAtUtc.Value).TotalSeconds);
                _pausedAtUtc = null;
                ApplyOffline(away);
            }
        }

        private void OnApplicationQuit()
        {
            SaveNow();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void Load(ContentCatalog content, BalanceConfig balance)
        {
            if (_saveStore.TryLoad(out SaveData data))
            {
                try
                {
                    Simulation = new GameSimulation(content, balance, SaveMapper.FromSaveData(data, content));
                    ApplyOffline(SaveMapper.SecondsSinceSave(data, DateTime.UtcNow));
                    return;
                }
                catch (Exception exception)
                {
                    Debug.LogError("Save could not be loaded, starting fresh: " + exception);
                }
            }

            Simulation = new GameSimulation(content, balance);
        }

        private void ApplyOffline(double awaySeconds)
        {
            OfflineReport report = Simulation.ApplyOfflineProgress(awaySeconds);
            if (report.AwaySeconds >= Simulation.Balance.OfflineReportMinimumSeconds && report.ComputeGained + report.ResearchGained > 0d)
            {
                PendingOfflineReport = report;
            }
        }
    }
}
