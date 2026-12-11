using System;
using IdleAGI.Core.State;

namespace IdleAGI.Runtime
{
    internal static class GarageArt
    {
        private const int Ink = 0x141329;
        private const int Light = 0xffe6af;
        private const int Mint = 0x69ffcc;

        public static void Draw(PixelCanvas p, GameState state, double t, double sinceTap)
        {
            // Window rain and the CRT cursor.
            for (int i = 0; i < 32; i++)
            {
                int y = (int)(t * (65 + i % 4 * 13) + i * 27) % 66;
                int x = 119 + i * 53 % 140 - y / 4;
                if (Math.Abs(x - 186) > 3 && x > 112)
                {
                    p.Box(x, 116 + y, 1, 4, 0x5282b3);
                }
            }
            if ((int)(t * 2) % 2 == 0)
            {
                p.Box(62, 200, 5, 7, 0x183034);
            }

            // Compact groups leave space for the model even with hundreds of units.
            int calculators = state.GetOwned("hw.pocket_calculator");
            int desktops = state.GetOwned("hw.beige_desktop");
            int accelerators = state.GetOwned("hw.gaming_gpu") + state.GetOwned("hw.gpu_rig")
                + state.GetOwned("hw.server_rack") + state.GetOwned("hw.tpu_pod");
            for (int i = 0; i < Groups(calculators); i++)
            {
                Calculator(p, 106 + i * 13, 236);
            }
            for (int i = 0; i < Groups(desktops); i++)
            {
                Computer(p, 300 - 29 * i, 223);
            }
            for (int i = 0; i < Groups(accelerators); i++)
            {
                p.Box(316, 235 - i * 10, 29, 10, Ink);
                p.Box(317, 236 - i * 10, 27, 7, 0x525376);
                p.Box(319, 238 - i * 10, 3, 3, (int)(t * 3 + i) % 2 == 0 ? Mint : Light);
            }
            int people = state.GetOwned("rs.grad_student") + state.GetOwned("rs.postdoc")
                + state.GetOwned("rs.research_engineer");
            for (int i = 0; i < Groups(people); i++)
            {
                Researcher(p, 320 - 32 * i, 252, (int)(t * 5 + i) % 2);
            }
            Neuron(p, state.HasPerceptron, t, sinceTap);
        }

        private static int Groups(int n) => n >= 10 ? 3 : n >= 5 ? 2 : n > 0 ? 1 : 0;

        public static void Calculator(PixelCanvas p, int x, int y)
        {
            p.Box(x - 1, y - 1, 14, 18, Ink);
            p.Box(x, y, 12, 16, 0xc48158);
            p.Box(x + 1, y + 1, 10, 5, Ink);
            p.Box(x + 3, y + 2, 7, 3, Mint);
            for (int i = 0; i < 9; i++)
            {
                p.Box(x + 2 + i % 3 * 3, y + 7 + i / 3 * 3, 2, 2, i == 8 ? 0xff684e : Light);
            }
        }

        public static void Computer(PixelCanvas p, int x, int y)
        {
            p.Box(x - 2, y - 2, 29, 27, Ink);
            p.Box(x, y, 25, 19, 0xc18a6b);
            p.Box(x, y, 23, 17, Light);
            p.Box(x + 2, y + 2, 19, 13, 0x1b3941);
            p.Text(x + 5, y + 5, ">", Mint);
            p.Box(x + 12, y + 10, 4, 2, Mint);
            p.Box(x, y + 20, 25, 3, 0xe9ae78);
        }

        public static void Researcher(PixelCanvas p, int x, int y, int typing)
        {
            p.Box(x - 10, y + 7, 20, 19, Ink);
            p.Box(x - 8, y + 9, 16, 13, 0x6774ae);
            p.Disc(x, y, 11, Ink);
            p.Disc(x - 2, y + 1, 8, 0xde9567);
            p.Box(x - 11, y - 8, 19, 7, 0x562e3b);
            p.Box(x + 3, y - 4, 6, 11, 0x562e3b);
            p.Box(x - 10, y, 11, 4, Ink);
            p.Box(x - 8, y, 3, 2, Mint);
            p.Box(x - 15, y + 11 + typing * 2, 10, 4, Light);
        }

        private static void Neuron(PixelCanvas p, bool evolved, double t, double age)
        {
            int y = 273 + (int)(3 * Math.Sin(t * 3));
            int accent = evolved ? 0xffbc59 : Mint;
            int radius = 27 + (int)(6 * Math.Max(0, 1 - age * 6));
            for (int r = radius + 24; r > radius; r -= 3)
            {
                p.Disc(180, y, r, accent, (byte)((radius + 24 - r) * 5));
            }
            for (int i = 0; i < 6; i++)
            {
                double angle = i * Math.PI / 3 + Math.Sin(t * 2 + i) * 0.13;
                for (int j = 63; j >= 20; j--)
                {
                    double a = angle + Math.Sin(j * 0.1 + t * 3) * 0.11;
                    int x = 180 + (int)(Math.Cos(a) * j);
                    int dy = y + (int)(Math.Sin(a) * j * 0.78);
                    if (j == 63) p.Disc(x, dy, 6, Ink);
                    p.Disc(x, dy, j == 63 ? 4 : 1, (j + (int)(t * 55)) % 43 < 6 ? Light : accent);
                }
            }
            p.Disc(180, y, radius + 4, Ink);
            p.Disc(180, y, radius + 1, accent);
            p.Disc(180, y, radius - 3, evolved ? 0x93492b : 0x247271);
            p.Disc(180, y - 2, radius - 6, Ink);
            for (int side = -1; side <= 1; side += 2)
            {
                p.Box(178 + side * 7, y - 6, 4, age < 0.12 || t % 4 < 0.15 ? 2 : 8, accent);
            }
            p.Box(177, y + 5, 6, 2, accent);
            p.Box(175, y + 3, 2, 2, accent);
            p.Box(183, y + 3, 2, 2, accent);
            if (age < 0.45)
            {
                for (int i = 0; i < 14; i++)
                {
                    double distance = 25 + age * 115;
                    p.Box(180 + (int)(distance * Math.Cos(i * 2.4)),
                        y + (int)(distance * Math.Sin(i * 2.4)), 3, 3, i % 2 == 0 ? accent : Light);
                }
            }
        }
    }
}
