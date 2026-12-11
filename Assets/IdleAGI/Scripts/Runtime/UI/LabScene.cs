using IdleAGI.Core.Presentation;
using System;
using static System.Math;

namespace IdleAGI.Runtime.UI
{
    /// <summary>One virtual pixel per 2x2 UI units. Architecture and scenery are cached per era.</summary>
    internal sealed class LabScene : PixelArt
    {
        private const int Ink = 0x0c1022, Gold = 0xffba59, White = 0xfff3cf;
        private const int Mint = 0x63ffe1, Violet = 0xcaa2ff, Blue = 0x66ceff;
        private readonly uint[] _backdrop;
        private readonly uint[] _previous;
        private double _transitionStart = -2;
        private int _era = -1;
        private int _accent;

        public LabScene() : base(180, 278)
        {
            _backdrop = new uint[Pixels.Length];
            _previous = new uint[Pixels.Length];
        }

        public void Draw(int era, int hardware, int staff, int discoveries, LabFocus focus, double time, double tapAge, double eraAge)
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
            if (era < 2)
            {
                for (int i = 0; i < 32; i++)
                {
                    int y = (frame * (i % 3 + 3) + i * 19) % 93;
                    int x = 33 + (i * 71 + 24 - y / 4) % 125;
                    if (x > 34 && x < 145 && Abs(x - 90) > 3)
                        Line(x, 58 + y, x - 1, 61 + y, era == 0 ? 0x536994 : 0x925aa4);
                }
            }

            Equipment(hardware, staff, discoveries, frame);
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

        private void Backdrop()
        {
            var random = new Random(1986 + _era);
            bool garage = _era == 0;
            int light = garage ? 0xcf7146 : _era == 1 ? 0x9951ac : 0x216697;
            for (int y = 0; y < Height; y++)
                Box(0, y, Width, 1, Mix(Ink, light, Min(0.42, y / 470d)));

            if (_era == 2)
            {
                // Rows of server cabinets recede into a cold central aisle.
                for (int i = 0; i < 7; i++)
                {
                    int s = 85 - i * 10;
                    Line(90 - s, 47 + i * 10, 90 + s, 47 + i * 10, 0x233555);
                    Box(90 - s / 2, 48 + i * 10, s, 2, Mix(Blue, Ink, i / 7d));
                }
                for (int side = 0; side < 2; side++)
                for (int i = 3; i >= 0; i--)
                {
                    int x = new[] { -5, 20, 38, 51 }[i];
                    int w = new[] { 24, 17, 12, 8 }[i];
                    Rack(side == 0 ? x : Width - x - w, 46 + i * 20, w, 178 - i * 31, i + side);
                }
                for (int x = -120; x <= 300; x += 35) Line(90, 150, x, 260, 0x29486b);
            }
            else
            {
                Box(24, 47, 132, 127, Ink);
                for (int y = 0; y < 112; y++)
                    Box(29, 52 + y, 122, 1, Mix(garage ? 0x132144 : 0x241948,
                        garage ? 0x546cab : 0xdc668a, y / 112d));
                for (int i = 0; i < 75; i++) Dot(random.Next(30, 150), random.Next(54, 118), 0x939ac6);
                Glow(121, 76, 24, White, 0.38);
                Disc(121, 76, 8, 0xffe6bc);
                Disc(118, 73, 7, garage ? 0x233464 : 0x472757);
                for (int layer = 0; layer < 2; layer++)
                for (int x = 29; x < 145; x += 10)
                {
                    int roof = random.Next(garage ? 131 : 88, 151) + layer * 6;
                    int wall = layer == 0 ? 0x34406a : 0x171c39;
                    Box(x, roof, 10, 164 - roof, wall);
                    if (garage)
                    {
                        for (int j = 0; j < 5; j++) Box(x + j, roof - j, 10 - j * 2, 1, wall);
                    }
                    else Line(x + 2, roof, x + 2, roof - 5, wall);
                    for (int y = roof + 3; y < 161; y += 5)
                    for (int j = 0; j < 2; j++)
                        if (random.Next(3) == 0) Box(x + 2 + j * 4, y, 2, 2, layer == 0 ? 0xb48ba0 : Gold);
                }
                for (int x = 29; x < 151; x++)
                {
                    int sag = (int)(Sin((x - 29) * PI / 122) * 10);
                    Dot(x, 94 + sag, Ink);
                    Dot(x, 97 + sag, Ink);
                }
                Box(88, 52, 4, 112, Ink);
                Box(29, 87, 122, 3, Ink);
                Box(22, 164, 136, 6, Ink);
                Box(22, 164, 136, 1, light);
                for (int side = 0; side < 2; side++)
                {
                    int x = side == 0 ? 0 : 151;
                    for (int shelf = 0; shelf < 3; shelf++)
                    {
                        int y = 79 + shelf * 32;
                        Box(x, y, 29, 5, Ink);
                        Box(x, y, 29, 1, light);
                        for (int j = 0; j < 5; j++)
                        {
                            int h = random.Next(7, 18);
                            int book = Mix(0x273753, light, random.NextDouble());
                            Box(x + 2 + 5 * j, y - h, 4, h, book);
                            Box(x + 2 + 5 * j, y - h + 3, 4, 1, 0xc98971);
                        }
                    }
                }
                for (int j = 0; j < 3; j++)
                for (int y = 0; y < 15 + j * 6; y += 3)
                    Disc(24 + j * 4 + (int)(2 * Sin(y)), 65 + y, 3, y % 2 == 0 ? 0x337166 : 0x214048);
                if (garage)
                {
                    Line(5, 213, 11, 163, Ink);
                    Line(11, 163, 30, 151, Ink);
                    Disc(11, 163, 3, Gold);
                    Disc(32, 157, 8, 0xc36031);
                    Box(22, 157, 21, 4, Gold);
                    Box(26, 161, 13, 2, White);
                    Glow(32, 168, 42, 0xff9a35, 0.8);
                }
                else
                {
                    Rack(0, 125, 29, 95, 1);
                    Rack(151, 125, 29, 95, 2);
                }
            }

            if (_era < 2)
            {
                // Beams, notes and the warm strip of reflected light on the windowsill.
                for (int i = 0; i < 10; i++)
                {
                    int x = i * 19;
                    Line(x, 47, x + 5, 37, 0x221b32);
                    Box(x, 44, 18, 2, 0x281e36);
                }
                Box(0, 46, 180, 2, Ink);
                Box(0, 48, 180, 1, 0x412541);
                Box(24, 165, 126, 1, 0x623956);
                for (int i = 0; i < 4; i++)
                {
                    int x = 132 + i % 2 * 14, y = 172 + i / 2 * 12;
                    Box(x + 1, y + 1, 10, 10, Ink);
                    Box(x, y, 10, 10, i == 2 ? 0xb7765c : 0xba9082);
                    Box(x + 3, y - 1, 4, 2, Gold);
                    for (int j = 0; j < 3; j++) Box(x + 2, y + 3 + j * 2, 6 - j, 1, 0x68465a);
                }
                Glow(33, 201, 49, 0xff8745, garage ? 0.5 : 0.1);
            }

            // Workbench, drawers, cables and a hologram projector.
            Box(0, 214, 180, 64, Ink);
            for (int i = 0; i < 22; i++)
                Box(0, 214 + i, Width, 1, Mix(light, Ink, 0.2 + i / 35d));
            for (int i = 0; i < 65; i++)
                Box(random.Next(180), random.Next(215, 233), random.Next(2, 12), 1, Mix(light, Ink, 0.6));
            Box(0, 234, Width, 1, light);
            for (int i = 0; i < 3; i++)
            {
                Box(3, 239 + 14 * i, 45, 12, 0x2a2338);
                Box(18, 242 + 14 * i, 16, 2, 0x755065);
                for (int x = 0; x < 80; x++)
                    Dot(48 + x, 237 + (int)(Sin(x * 0.04) * (10 + 7 * i)), 0x292843);
            }
            Rack(130, 239, 46, 40, 4);
            Box(61, 220, 58, 9, Ink);
            Box(65, 217, 50, 7, 0x4c446a);
            Box(68, 217, 44, 2, _accent);
            Box(78, 225, 24, 1, _accent);
            Glow(90, 217, 33, _accent, 0.45);
        }

        private void Rack(int x, int y, int width, int height, int seed)
        {
            Box(x, y, width, height, Ink);
            Box(x + 1, y + 1, 1, height - 2, 0x546082);
            for (int i = 3; i < height - 4; i += 6)
            {
                Box(x + 3, y + i, width - 5, 4, 0x253253);
                Box(x + 4, y + i + 1, 2, 1, (i + seed) % 5 == 0 ? Gold : _accent);
                if (width > 12) Box(x + width - 7, y + i + 1, 4, 1, 0x496186);
            }
        }

        private void Equipment(int hardware, int staff, int discoveries, int frame)
        {
            int casing = _era == 0 ? 0xf2bc80 : 0x585583;
            Box(15, 188, 35, 33, Ink);
            Box(16, 189, 33, 24, casing);
            Box(18, 191, 28, 19, 0x132937);
            Box(16, 214, 33, 5, casing);
            Box(33, 216, 12, 1, Ink);
            Box(20, 223, 32, 5, casing);
            for (int i = 0; i < 10; i++) Box(21 + i * 3, 224, 2, 2, 0x624658);
            for (int i = 0; i < 4; i++) Box(21, 194 + 3 * i, 5 + (i * 13 + frame / 4) % 17, 1, Mint);
            if (frame % 12 < 7) Box(21, 206, 3, 2, Mint);
            Glow(31, 202, 20, Mint, 0.18);

            if (_era < 2 && hardware < 25)
            {
                // Enamel mug and curling steam.
                Disc(136, 223, 4, 0xe6b388);
                Disc(136, 223, 2, Ink);
                Box(125, 219, 10, 9, 0xe6b388);
                Box(125, 222, 10, 2, 0xc65345);
                Box(126, 219, 8, 1, 0x603333);
                for (int j = 0; j < 9; j++)
                    Dot(130 + (int)(2 * Sin((frame + j) * 0.55)), 217 - j, 0xb197ac);
            }
            if (hardware > 0)
            {
                Box(53, 211, 8, 12, Ink);
                Box(54, 212, 6, 3, Mint);
                for (int i = 0; i < 9; i++) Dot(54 + i % 3 * 2, 216 + i / 3 * 2, Gold);
            }
            int units = hardware >= 25 ? 3 : hardware >= 10 ? 2 : hardware >= 3 ? 1 : 0;
            for (int i = 0; i < units; i++)
            {
                int x = 160 - 18 * i;
                Box(x - 1, 190, 18, 31, Ink);
                Box(x, 191, 16, 29, casing);
                Box(x + 2, 193, 12, 3, Ink);
                Disc(x + 8, 205, 7, Ink);
                double angle = frame * 0.26 + i;
                for (int blade = 0; blade < 4; blade++, angle += PI / 2)
                    Line(x + 8, 205, x + 8 + (int)(6 * Cos(angle)), 205 + (int)(6 * Sin(angle)), _accent);
                Box(x + 2, 216, 3, 1, frame % 7 == i ? Ink : Mint);
            }
            for (int i = 0; i < Min(12, discoveries); i++) Box(63 + 5 * i, 231, 3, 1, Gold);
            for (int i = 0; i < 12; i++)
            {
                int phase = (frame + i * 17) % 48;
                Dot(75 + i * 7 % 30, 215 - phase, Mix(_accent, Ink, phase / 48d));
                if (_era > 0) Dot(i % 2 == 0 ? 12 : 167, 146 + (frame + 13 * i) % 41, Mint);
            }
            if (staff > 0) Person(28, 217, frame, 0x74476a);
            if (staff >= 5) Person(148, 220, frame + 3, 0x325782);
            if (staff >= 20) Person(126, 238, frame + 7, 0x34716c);
        }

        private void Person(int x, int y, int frame, int coat)
        {
            int bob = frame / 6 % 2;
            Box(x - 6, y, 14, 17, coat);
            Box(x + 6, y + 3 + bob, 6, 4, 0xe89977);
            Disc(x, y - 5 + bob, 8, Ink);
            Box(x + 1, y - 7 + bob, 7, 8, 0xe89977);
            Box(x + 4, y - 6 + bob, 6, 3, 0x264252);
            Box(x + 5, y - 6 + bob, 4, 1, Mint);
            Box(x - 9, y + 7, 14, 13, Ink);
            Box(x - 8, y + 8, 12, 8, 0x423551);
            Box(x - 3, y + 19, 3, 6, Ink);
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
