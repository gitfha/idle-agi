using IdleAGI.Core.Presentation;
using System;
using static System.Math;

namespace IdleAGI.Runtime.UI
{
    /// <summary>One virtual pixel per 2x2 UI units. Architecture and scenery are cached per era.</summary>
    internal sealed partial class LabScene : PixelArt
    {
        private const int Ink = 0x0c1022, Gold = 0xffba59, White = 0xfff3cf;
        private const int Mint = 0x63ffe1, Violet = 0xcaa2ff, Blue = 0x66ceff;
        private readonly uint[] _backdrop;
        private readonly uint[] _previous;
        private double _transitionStart = -2;
        private int _era = -1;
        private int _accent;

        public LabScene() : base(180, 294)
        {
            _backdrop = new uint[Pixels.Length];
            _previous = new uint[Pixels.Length];
        }

        public void Draw(int era, int hardware, int staff, int discoveries, LabFocus focus, double time, double tapAge, double eraAge, LabEquipment equipment)
        {
            era = Min(2, era);
            if (_era != era)
            {
                if (_era >= 0 && _era < era)
                {
                    Array.Copy(Pixels, _previous, Pixels.Length);
                    _transitionStart = time;
                }
                else _transitionStart = -2;
                _era = era;
                _accent = era == 0 ? Mint : era == 1 ? Violet : Blue;
                Backdrop();
                Array.Copy(Pixels, _backdrop, Pixels.Length);
            }
            else Array.Copy(_backdrop, Pixels, Pixels.Length);

            int frame = (int)(time * 12);
            if (era == 0)
            {
                for (int i = 0; i < 32; i++)
                {
                    int y = (frame * (i % 3 + 3) + i * 19) % 93;
                    int x = 33 + (i * 71 + 24 - y / 4) % 125;
                    if (x > 34 && x < 145 && Abs(x - 90) > 3 && y > 18)
                        Line(x, 58 + y, x - 1, 61 + y, 0x6979ac);
                }
            }

            Workstation(equipment, hardware, staff, discoveries, frame);
            int cy = 140 + (int)(3 * Sin(time * 2.4));
            int radius = 16 + (int)(Max(0, 1 - tapAge * 6) * 4);
            Glow(90, cy, 49, _accent, 0.64 + 0.1 * Sin(time * 3));
            if (era == 0) Neuron(cy, time, discoveries);
            else if (era == 1) Network(cy, time);
            else Cube(cy, time, focus);
            Face(cy, radius, time, tapAge);
            if (eraAge < 1.2)
            {
                for (int i = 0; i < 24; i++)
                {
                    double distance = 25 + eraAge * (30 + i % 4 * 13);
                    Star(90 + (int)(distance * Cos(i * 2.4)), cy + (int)(distance * Sin(i * 2.4)), _accent);
                }
            }
            // Reveal the new room in staggered strips, leaving the tap position unchanged.
            if (time - _transitionStart < 0.65)
            {
                double phase = (time - _transitionStart) / 0.65;
                for (int y = 0; y < Height; y++)
                {
                    int offset = y * Width;
                    int cut = (int)(phase * (Width + 32)) - (y / 5 * 13) % 32;
                    cut = Max(0, Min(Width, cut));
                    Array.Copy(_previous, offset + cut, Pixels, offset + cut, Width - cut);
                }
            }
        }

        private void Neuron(int cy, double t, int discoveries)
        {
            for (int arm = 0; arm < 3 + Min(3, discoveries); arm++)
            {
                double a = arm * PI * 2 / 3 + (arm >= 3 ? PI / 3 : 0) + 0.18 * Sin(t + arm);
                for (int i = 15; i <= 36; i++)
                {
                    double angle = a + 0.12 * Sin(i / 5d + t * 3);
                    int x = 90 + (int)(i * Cos(angle)), y = cy + (int)(i * Sin(angle));
                    Disc(x, y, i == 36 ? 3 : 1, (i + (int)(t * 27)) % 22 < 4 ? White : _accent);
                }
            }
        }

        private void Network(int cy, double t)
        {
            for (int side = -1; side <= 1; side += 2)
            for (int i = -1; i <= 1; i++)
            {
                int x = 90 + side * 33, y = cy + 24 * i;
                Line(x, y, 90, cy - 30, 0x9362d8);
                Line(x, y, 90, cy + 30, 0x9362d8);
                Line(x, y, 90, cy, Violet);
                Disc(x, y, 4, Ink);
                Disc(x, y, 3, Sin(t * 4 + side + i) > 0 ? White : Violet);
            }
            Line(90, cy - 30, 90, cy + 30, Violet);
            Disc(90, cy - 30, 3, White);
            Disc(90, cy + 30, 3, White);
        }

        private void Cube(int cy, double t, LabFocus focus)
        {
            int tint = focus switch
            {
                LabFocus.Art => Gold,
                LabFocus.Writing => Violet,
                LabFocus.Coding => Mint,
                _ => Blue,
            };
            for (int i = 0; i < 4; i++)
            {
                double a = t * 0.45 + i * PI / 2;
                int x = 90 + (int)(36 * Cos(a)), y = cy + (int)(13 * Sin(a));
                int nx = 90 - (int)(36 * Sin(a)), ny = cy + (int)(13 * Cos(a));
                Line(x, y - 24, x, y + 24, tint);
                for (int j = -1; j <= 1; j++)
                {
                    Line(x, y + 24 * j, nx, ny + 24 * j, j == 0 ? Blue : tint);
                    Disc(x, y + 24 * j, 2, White);
                }
                Line(x, y - 24, nx, ny + 24, 0x457ba8);
            }
        }

        private void Face(int cy, int r, double t, double age)
        {
            Disc(90, cy, r + 2, Ink);
            Disc(90, cy, r, _accent);
            Disc(90, cy + 1, r - 2, Mix(Ink, _accent, 0.32));
            Disc(90, cy, r - 3, Ink);
            // Reflected light in the glass and a pair of small cheek LEDs.
            Box(85, cy - 10, 10, 1, Mix(Ink, _accent, 0.26));
            Box(83, cy - 9, 3, 1, Mix(Ink, _accent, 0.22));
            Box(81, cy + 2, 3, 1, 0xe97783);
            Box(97, cy + 2, 3, 1, 0xe97783);
            int look = (int)(Sin(t * 1.6) * 2);
            for (int side = -1; side <= 1; side += 2)
                Box(89 + side * 5 + look, cy - 4, 3, age < 0.15 || t % 4 < 0.15 ? 1 : 5, White);
            Box(88, cy + 5, 5, 1, _accent);
            Dot(87, cy + 4, _accent);
            Dot(93, cy + 4, _accent);
            Star(81, cy - r + 3, White);
        }
    }
}
