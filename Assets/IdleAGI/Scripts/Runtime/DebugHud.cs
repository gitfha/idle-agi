using IdleAGI.Core.Content;
using IdleAGI.Core.Economy;
using IdleAGI.Core.Numbers;
using IdleAGI.Core.Simulation;
using UnityEngine;

namespace IdleAGI.Runtime
{
    /// <summary>
    /// TEMPORARY immediate-mode UI for the prototype, so the core loop is playable before the real
    /// UI exists. It only reads from and calls into GameSimulation; delete it once the
    /// UI Toolkit screens land (Milestone 1, step 3).
    /// </summary>
    public sealed class DebugHud : MonoBehaviour
    {
        private const float VirtualWidth = 360f;
        private const float VirtualHeight = 640f;

        private BuyMode _buyMode = BuyMode.One;
        private bool _scientific;
        private bool _confirmReset;
        private Vector2 _scroll;
        private GUIStyle _label;
        private GUIStyle _button;
        private GUIStyle _bigButton;

        private void OnGUI()
        {
            GameBootstrap game = GameBootstrap.Instance;
            if (game == null || game.Simulation == null)
            {
                return;
            }

            EnsureStyles();

            // Scale a 360x640 virtual canvas to fit the screen, centred (GDD: virtual resolution).
            float scale = Mathf.Min(Screen.width / VirtualWidth, Screen.height / VirtualHeight);
            var offset = new Vector3((Screen.width - VirtualWidth * scale) / 2f, (Screen.height - VirtualHeight * scale) / 2f, 0f);
            GUI.matrix = Matrix4x4.TRS(offset, Quaternion.identity, new Vector3(scale, scale, 1f));

            GameSimulation sim = game.Simulation;
            GUI.Box(new Rect(0, 0, VirtualWidth, VirtualHeight), GUIContent.none);

            if (game.PendingOfflineReport.HasValue)
            {
                DrawOfflineReport(game);
                return;
            }

            DrawTopBar(sim);
            DrawModel(sim);
            DrawShop(sim);
            DrawFooter(game);
        }

        private void DrawTopBar(GameSimulation sim)
        {
            GUILayout.BeginArea(new Rect(8, 6, VirtualWidth - 16, 72));
            GUILayout.Label("Compute: " + NumberFormatter.FormatFlop(sim.State.Compute, _scientific)
                + "  (+" + NumberFormatter.FormatFlop(sim.ComputePerSecond, _scientific) + "/s)", _label);
            GUILayout.Label("Research: " + NumberFormatter.FormatShort(sim.State.Research, _scientific)
                + " RP  (+" + NumberFormatter.FormatShort(sim.ResearchPerSecond, _scientific) + "/s)", _label);
            GUILayout.Label("Capability: " + sim.Capability.ToString("F1")
                + "   Era " + sim.CurrentEra + ": " + sim.Content.Eras[sim.CurrentEra].DisplayName, _label);
            GUILayout.EndArea();
        }

        private void DrawModel(GameSimulation sim)
        {
            var rect = new Rect(VirtualWidth / 2f - 70f, 90f, 140f, 140f);
            if (GUI.Button(rect, "TAP\nTHE MODEL\n+" + NumberFormatter.FormatFlop(sim.ComputePerTap), _bigButton))
            {
                sim.TryTap();
            }
        }

        private void DrawShop(GameSimulation sim)
        {
            GUILayout.BeginArea(new Rect(8, 244, VirtualWidth - 16, 340));
            GUILayout.BeginHorizontal();
            GUILayout.Label("Buy:", _label, GUILayout.Width(40));
            _buyMode = (BuyMode)GUILayout.Toolbar((int)_buyMode, new[] { "x1", "x10", "Max" }, _button);
            _scientific = GUILayout.Toggle(_scientific, "1e3", _button, GUILayout.Width(44));
            GUILayout.EndHorizontal();

            _scroll = GUILayout.BeginScrollView(_scroll);
            foreach (GeneratorDefinition generator in sim.Content.Generators)
            {
                DrawGeneratorRow(sim, generator);
            }

            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }

        private void DrawGeneratorRow(GameSimulation sim, GeneratorDefinition generator)
        {
            if (!sim.IsUnlocked(generator))
            {
                GUILayout.Label("??? (unlocks in " + sim.Content.Eras[generator.Era].DisplayName + ")", _label);
                return;
            }

            int amount = sim.ResolveBuyAmount(generator, _buyMode);
            double cost = sim.GetCost(generator, amount);
            string output = generator.Produces == Currency.Compute
                ? NumberFormatter.FormatFlop(generator.BaseOutputPerSecond) + "/s"
                : NumberFormatter.FormatShort(generator.BaseOutputPerSecond) + " RP/s";

            GUILayout.BeginHorizontal();
            GUILayout.Label(generator.DisplayName + " x" + sim.GetOwned(generator) + "\n" + output + " each", _label);
            GUI.enabled = sim.CanBuy(generator, amount);
            if (GUILayout.Button("Buy " + amount + "\n" + NumberFormatter.FormatFlop(cost), _button, GUILayout.Width(110)))
            {
                sim.TryBuy(generator, amount);
            }

            GUI.enabled = true;
            GUILayout.EndHorizontal();
        }

        private void DrawFooter(GameBootstrap game)
        {
            GUILayout.BeginArea(new Rect(8, 592, VirtualWidth - 16, 44));
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Save", _button))
            {
                game.SaveNow();
            }

            if (GUILayout.Button(_confirmReset ? "Really reset?" : "Reset save", _button))
            {
                if (_confirmReset)
                {
                    game.ResetProgress();
                }

                _confirmReset = !_confirmReset;
            }

            GUILayout.EndHorizontal();
            GUILayout.EndArea();
        }

        private void DrawOfflineReport(GameBootstrap game)
        {
            OfflineReport report = game.PendingOfflineReport.Value;
            GUILayout.BeginArea(new Rect(24, 200, VirtualWidth - 48, 220), GUI.skin.box);
            GUILayout.Label("While you were away (" + NumberFormatter.FormatDuration(report.AwaySeconds)
                + "), your cluster trained for " + NumberFormatter.FormatDuration(report.EffectiveSeconds) + ".", _label);
            GUILayout.Label("+" + NumberFormatter.FormatFlop(report.ComputeGained), _label);
            GUILayout.Label("+" + NumberFormatter.FormatShort(report.ResearchGained) + " RP", _label);
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("Collect", _button, GUILayout.Height(40)))
            {
                game.PendingOfflineReport = null;
            }

            GUILayout.EndArea();
        }

        private void EnsureStyles()
        {
            if (_label != null)
            {
                return;
            }

            _label = new GUIStyle(GUI.skin.label) { fontSize = 12, wordWrap = true };
            _button = new GUIStyle(GUI.skin.button) { fontSize = 12 };
            _bigButton = new GUIStyle(GUI.skin.button) { fontSize = 16, fontStyle = FontStyle.Bold };
        }
    }
}
