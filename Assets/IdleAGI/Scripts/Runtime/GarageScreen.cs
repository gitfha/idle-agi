using System;
using System.Collections.Generic;
using System.Globalization;
using IdleAGI.Core.Content;
using IdleAGI.Core.Economy;
using IdleAGI.Core.Numbers;
using IdleAGI.Core.Simulation;

namespace IdleAGI.Runtime
{
    internal enum Feedback { None, Tap, Buy, Discovery, Collect, Save, Reset }

    // Shared by the Unity presenter and headless interface tests.
    internal sealed class GarageScreen
    {
        private const int Ink = 0x100f22, Panel = 0x24213d, Edge = 0x443c5f;
        private const int Paper = 0xffefd1, Gold = 0xffbe63, Mint = 0x6ce1be, Muted = 0xb5afcb;
        private const int ShopTop = 407, RowHeight = 82, TabTop = 578;
        private enum Tab { Hardware, Research, Lab }

        public readonly PixelCanvas Canvas = new PixelCanvas();
        public bool Sound { get; private set; } = true;
        public bool Haptics { get; private set; }
        private readonly List<GeneratorDefinition> _items = new List<GeneratorDefinition>();
        private Tab _tab;
        private BuyMode _mode;
        private int _page;
        private bool _scientific;
        private double _tapTime = -10, _resetUntil = -1, _noticeUntil;
        private string _notice = "";

        private string Flop(double value) => NumberFormatter.FormatFlop(value, _scientific);
        private string Rp(double value) => NumberFormatter.FormatShort(value, _scientific) + " RP";

        private void Refresh(GameSimulation sim)
        {
            _items.Clear();
            if (_tab == Tab.Research)
            {
                _items.Add(null); // The first row is the breakthrough.
            }
            foreach (var item in sim.Content.Generators)
            {
                if (sim.IsUnlocked(item) && item.Track == (_tab == Tab.Hardware ? GeneratorTrack.Hardware : GeneratorTrack.Researcher))
                {
                    _items.Add(item);
                }
            }
        }

        public Feedback Press(GameSimulation sim, bool offline, int x, int y, double now)
        {
            if (x < 0 || x >= 360 || y < 0 || y >= 640)
            {
                return Feedback.None;
            }
            if (offline)
            {
                return x >= 60 && x < 300 && y >= 360 && y < 412 ? Feedback.Collect : Feedback.None;
            }
            if (y >= TabTop)
            {
                _tab = (Tab)(x / 120);
                _page = 0;
                _resetUntil = -1;
            }
            else if (y >= 201 && y < 360 && x >= 95 && x < 265 && sim.TryTap())
            {
                _tapTime = now;
                return Feedback.Tap;
            }
            else if (y >= 360 && _tab == Tab.Lab)
            {
                if (y >= 410 && y < 459)
                {
                    if (x < 120) Sound = !Sound;
                    else if (x < 240) Haptics = !Haptics;
                    else _scientific = !_scientific;
                }
                else if (y >= 481 && y < 535)
                {
                    if (x < 180)
                    {
                        _resetUntil = -1;
                        Notice("LAB SAVED", now);
                        return Feedback.Save;
                    }
                    if (now < _resetUntil)
                    {
                        _resetUntil = -1;
                        _tab = Tab.Hardware;
                        _mode = BuyMode.One;
                        Notice("FRESH START", now);
                        return Feedback.Reset;
                    }
                    _resetUntil = now + 3;
                }
            }
            else if (y >= 360)
            {
                Refresh(sim);
                if (y < ShopTop)
                {
                    if (x >= 180) _mode = (BuyMode)((x - 180) / 60);
                    else if (_items.Count > 2)
                    {
                        int pages = (_items.Count + 1) / 2;
                        if (x < 52) _page = (_page + pages - 1) % pages;
                        if (x >= 115 && x < 168) _page = (_page + 1) % pages;
                    }
                }
                else if (x >= 220 && x < 350 && y < ShopTop + 2 * RowHeight)
                {
                    int index = _page * 2 + (y - ShopTop) / RowHeight;
                    if (index >= _items.Count) return Feedback.None;
                    var item = _items[index];
                    if (item == null)
                    {
                        if (sim.TryResearchPerceptron())
                        {
                            Notice("EUREKA!  PERCEPTRON  /  TAPS X" + sim.Balance.PerceptronTapMultiplier, now);
                            _tapTime = now;
                            return Feedback.Discovery;
                        }
                    }
                    else
                    {
                        int count = sim.ResolveBuyAmount(item, _mode);
                        if (sim.TryBuy(item, count))
                        {
                            Notice("+" + count + "  " + item.DisplayName.ToUpperInvariant(), now);
                            return Feedback.Buy;
                        }
                    }
                }
            }
            return Feedback.None;
        }

        private void Notice(string text, double time)
        {
            _notice = text;
            _noticeUntil = time + 1.6;
        }

        public void Draw(GameSimulation sim, OfflineReport? report, double now)
        {
            var p = Canvas;
            p.Clear();
            p.Box(0, 0, 360, 90, Ink);
            p.Box(0, 330, 360, 310, Ink);
            Header(sim);
            GarageArt.Draw(p, sim.State, now, now - _tapTime);
            if (now - _tapTime < 0.45)
            {
                int y = 206 - (int)((now - _tapTime) * 55);
                p.Box(126, y - 5, 108, 18, Ink);
                p.Text(180, y, "+" + Flop(sim.ComputePerTap), Paper, 1, true);
            }
            string prompt = now < _noticeUntil ? _notice : "TAP TO TRAIN   +" + Flop(sim.ComputePerTap);
            if (now >= _noticeUntil && _tab == Tab.Hardware && (int)now % 6 >= 3)
            {
                if (sim.CanResearchPerceptron) prompt = "RESEARCH  >  PERCEPTRON READY!";
                else if (sim.ResearchPerSecond == 0 && sim.ComputePerSecond > 0)
                    prompt = "RESEARCH  >  HIRE A GRAD STUDENT";
            }
            p.Text(180, 339, prompt, now < _noticeUntil ? Gold : Mint, 1, true);
            p.Box(0, 358, 360, 2, Edge);
            if (_tab == Tab.Lab) Lab(sim, now);
            else Shop(sim);

            for (int i = 0; i < 3; i++)
            {
                bool active = (int)_tab == i;
                int color = active ? Mint : Muted;
                int x = i * 120;
                p.Box(x, TabTop, 120, 62, active ? 0x193535 : Panel);
                p.Box(x, TabTop, 120, 3, active ? Mint : Edge);
                if (i == 0) GarageArt.Computer(p, x + 48, 588);
                if (i == 1) Bulb(x + 60, 597);
                if (i == 2)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        p.Box(x + 48, 591 + j * 7, 24, 2, color);
                        p.Box(x + 51 + j % 2 * 11, 589 + j * 7, 5, 6, color);
                    }
                }
                p.Text(x + 60, 619, ((Tab)i).ToString().ToUpperInvariant(), color, 1, true);
            }
            if (sim.CanResearchPerceptron) p.Disc(202, 591, 4, Gold);
            if (report.HasValue) Offline(report.Value);
        }

        private void Header(GameSimulation sim)
        {
            var p = Canvas;
            p.Text(16, 10, "COMPUTE", Gold);
            p.Text(199, 10, "RESEARCH", Mint);
            p.Box(182, 10, 1, 44, Edge);
            string compute = Flop(sim.State.Compute);
            p.Text(16, 24, compute, Paper, compute.Length > 13 ? 1 : 2);
            p.Text(199, 24, Rp(sim.State.Research), Paper, 2);
            p.Text(16, 47, "+" + Flop(sim.ComputePerSecond) + "/s", Gold);
            p.Text(199, 47, "+" + Rp(sim.ResearchPerSecond) + "/s", Mint);
            int era = sim.CurrentEra;
            var eras = sim.Content.Eras;
            double start = eras[era].CapabilityThreshold;
            double end = era + 1 < eras.Count ? eras[era + 1].CapabilityThreshold : start;
            double fraction = end == start ? 1 : (sim.Capability - start) / (end - start);
            p.Text(16, 65, "0" + era + " / " + eras[era].DisplayName.ToUpperInvariant(), Paper);
            string progress = (Math.Floor(sim.Capability * 10) / 10).ToString("F1", CultureInfo.InvariantCulture);
            p.Text(213, 65, "CAPABILITY " + progress + (end == start ? "" : "/" + end), Muted);
            p.Box(16, 79, 328, 4, Edge);
            p.Box(16, 79, (int)(328 * fraction), 4, Mint);
        }

        private void Button(int x, int y, int w, int h, string label, int fill)
        {
            Canvas.Box(x, y + 3, w, h - 3, fill == Edge ? Panel : 0x826044);
            Canvas.Box(x, y, w, h - 4, fill);
            Canvas.Text(x + w / 2, y + h / 2 - 6, label, fill == Edge ? Paper : Ink, 1, true);
        }

        private void Bulb(int x, int y)
        {
            Canvas.Disc(x, y, 8, Gold);
            Canvas.Disc(x - 2, y - 2, 4, Paper);
            Canvas.Box(x - 4, y + 7, 9, 3, Gold);
            Canvas.Box(x - 3, y + 11, 7, 2, Muted);
        }

        private void Shop(GameSimulation sim)
        {
            Refresh(sim);
            var p = Canvas;
            if (_items.Count > 2)
            {
                Button(10, 367, 40, 35, "<", Edge);
                p.Text(83, 379, (_page + 1) + "/" + ((_items.Count + 1) / 2), Muted, 1, true);
                Button(117, 367, 40, 35, ">", Edge);
            }
            else p.Text(17, 379, _tab == Tab.Hardware ? "EQUIPMENT" : "RESEARCH LAB", Muted);
            for (int i = 0; i < 3; i++)
            {
                Button(182 + 60 * i, 367, 54, 35, i == 0 ? "X1" : i == 1 ? "X10" : "MAX",
                    i == (int)_mode ? Gold : Edge);
            }

            for (int i = 0; i < 2 && _page * 2 + i < _items.Count; i++)
            {
                int y = ShopTop + i * RowHeight;
                var item = _items[_page * 2 + i];
                p.Box(10, y, 340, 76, Panel);
                p.Box(10, y, 340, 1, Edge);
                p.Box(19, y + 17, 42, 42, Ink);
                if (item == null)
                {
                    Bulb(40, y + 36);
                    p.Text(72, y + 13, "PERCEPTRON", Gold, 2, condensed: true);
                    p.Text(72, y + 38, "REAL / 1958", Muted);
                    p.Text(72, y + 53, "TAP POWER X" + sim.Balance.PerceptronTapMultiplier, Mint);
                    Button(220, y + 12, 120, 54, sim.State.HasPerceptron ? "LEARNED" : "LEARN  " + Rp(sim.Balance.PerceptronCost),
                        sim.CanResearchPerceptron ? Mint : Edge);
                    continue;
                }

                bool hardware = item.Produces == Currency.Compute;
                if (!hardware) GarageArt.Researcher(p, 40, y + 31, 0);
                else if (item.Id == "hw.pocket_calculator") GarageArt.Calculator(p, 34, y + 30);
                else GarageArt.Computer(p, 28, y + 27);
                int count = sim.ResolveBuyAmount(item, _mode);
                bool available = sim.CanBuy(item, count);
                string output = hardware ? Flop(item.BaseOutputPerSecond) : Rp(item.BaseOutputPerSecond);
                string name = item.DisplayName.ToUpperInvariant();
                p.Text(72, y + 13, name, Paper, 2, condensed: true);
                p.Text(72, y + 36, "+" + output + "/s EACH", hardware ? Gold : Mint);
                p.Text(72, y + 53, "OWNED " + sim.GetOwned(item), Muted);
                int fill = available ? Gold : Edge;
                Button(220, y + 12, 120, 54, "", fill);
                p.Text(280, y + 24, (hardware ? "BUY " : "HIRE ") + count, available ? Ink : Muted, 1, true);
                string price = Flop(sim.GetCost(item, count));
                p.Text(280, y + 40, price, available ? Ink : Paper, price.Length <= 14 ? 2 : 1, true, price.Length <= 14);
            }
        }

        private void Lab(GameSimulation sim, double now)
        {
            Canvas.Text(16, 378, "LIFETIME  " + Flop(sim.State.LifetimeCompute), Paper);
            Button(10, 410, 106, 49, Sound ? "SOUND ON" : "SOUND OFF", Sound ? Mint : Edge);
            Button(127, 410, 106, 49, Haptics ? "HAPTICS ON" : "HAPTICS OFF", Haptics ? Mint : Edge);
            Button(244, 410, 106, 49, _scientific ? "SCIENTIFIC" : "SI UNITS", Edge);
            Button(10, 481, 164, 54, "SAVE NOW", Gold);
            Button(186, 481, 164, 54, now < _resetUntil ? "CONFIRM ERASE" : "RESET SAVE", Edge);
            Canvas.Text(180, 550, "AUTOSAVE EVERY " + sim.Balance.AutosaveIntervalSeconds + " SECONDS", Muted, 1, true);
        }

        private void Offline(OfflineReport report)
        {
            Canvas.Box(26, 198, 308, 236, Ink);
            Canvas.Box(30, 202, 300, 228, Panel);
            Canvas.Text(180, 224, "WELCOME BACK", Paper, 2, true);
            Canvas.Text(180, 260, "AWAY " + NumberFormatter.FormatDuration(report.AwaySeconds)
                + " / TRAINED " + NumberFormatter.FormatDuration(report.EffectiveSeconds), Muted, 1, true);
            Canvas.Text(180, 289, "+" + Flop(report.ComputeGained), Gold, 2, true);
            Canvas.Text(180, 319, "+" + Rp(report.ResearchGained), Mint, 2, true);
            Button(60, 360, 240, 52, "COLLECT", Mint);
        }
    }
}
