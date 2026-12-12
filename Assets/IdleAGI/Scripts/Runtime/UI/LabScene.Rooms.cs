using System;
using static System.Math;

namespace IdleAGI.Runtime.UI
{
    internal sealed partial class LabScene
    {
        private const int Wood = 0x935047, Honey = 0xf3a764, Plum = 0x35203b, Steel = 0x354970;

        private void Gradient(int x, int y, int width, int height, int top, int bottom)
        {
            for (int i = 0; i < height; i++)
                Box(x, y + i, width, 1, Mix(top, bottom, i / (double)height));
        }

        private void Backdrop()
        {
            var random = new Random(1986 + _era);
            Gradient(0, 0, Width, Height, Ink, Plum);
            if (_era == 0) Garage(random);
            else if (_era == 1) Studio(random);
            else Facility();

            // Quiet band behind the Intelligence display. The outer rails match the model.
            Gradient(0, 0, 180, 46, Ink, Mix(Ink, _accent, 0.1));
            Glow(90, 22, 50, _accent, 0.12);
            for (int side = 0; side < 2; side++)
            {
                int x = side == 0 ? 0 : 139;
                for (int j = 0; j < 3; j++)
                {
                    int start = side == 0 ? x : x + j * 7;
                    Box(start, 19 + 4 * j, 41 - j * 7, 1, Mix(Ink, _accent, 0.26));
                    Box(side == 0 ? 38 - j * 7 : start, 19 + 4 * j, 3, 1, _accent);
                }
            }
            Desk(random);
        }

        private void Garage(Random random)
        {
            // Exposed brick, rafters and the blue light of a rainy valley.
            for (int y = 46; y < 218; y += 6)
            for (int x = -(y % 12); x < Width; x += 14)
                Box(x, y, 13, 5, Mix(0x301f38, 0x734046, random.NextDouble()));
            Box(26, 54, 128, 128, Ink);
            Gradient(31, 57, 118, 115, 0x15204c, 0x957dae);
            for (int i = 0; i < 80; i++) Dot(random.Next(32, 148), random.Next(60, 127), 0x92abd7);
            Glow(117, 94, 29, Blue, 0.6);
            Disc(117, 94, 10, 0xd7faff);
            Disc(113, 90, 9, 0x414f85);
            for (int i = 0; i < 10; i++)
                Box(random.Next(33, 125), random.Next(98, 117), random.Next(6, 24), 1, 0x827faa);
            for (int layer = 0; layer < 3; layer++)
            for (int x = 31; x < 149; x++)
            {
                int y = 124 + layer * 14 + (int)(7 * Sin(x * 0.12 + layer) + 4 * Sin(x * 0.27)) + random.Next(3);
                Box(x, y, 1, 174 - y, layer == 0 ? 0x4b5186 : layer == 1 ? 0x343b6c : 0x1e284d);
            }
            for (int x = 34; x < 145; x += 9)
            {
                int y = random.Next(149, 163);
                for (int j = 0; j < 5; j++) Box(x - j, y + j, j * 2 + 1, 1, Ink);
                Box(x - 3, y + 5, 7, 168 - y, 0x141933);
                Box(x - 1, y + 6, 2, 2, random.Next(3) == 0 ? Gold : Steel);
            }
            for (int x = 32; x <= 146; x += 114)
            for (int i = 0; i < 4; i++)
            {
                int top = 108 + i * 13 + (x == 32 ? 7 : 0);
                for (int j = 0; j < 33; j++)
                {
                    int w = j / 4 - j % 4 / 2;
                    Box(x - w, top + j, 2 * w + 1, 1, 0x12223c);
                }
            }
            Box(88, 52, 4, 121, Ink);
            Box(29, 109, 120, 3, Ink);
            Box(29, 112, 120, 1, 0x535586);
            Box(24, 172, 132, 7, Ink);
            Box(25, 172, 130, 2, Wood);
            Box(27, 172, 126, 1, Honey);
            for (int side = 0; side < 2; side++)
            {
                int x = side == 0 ? 0 : 151;
                for (int j = 0; j < 2; j++)
                {
                    int shelf = 87 + j * 30;
                    Box(x, shelf, 29, 5, Ink);
                    Box(x, shelf, 29, 2, Wood);
                    Box(x, shelf, 29, 1, Honey);
                    for (int k = 0; k < 5; k++)
                    {
                        int h = random.Next(9, 21), book = x + 2 + 5 * k;
                        Box(book, shelf - h, 4, h, Mix(Steel, 0xcc674b, random.NextDouble()));
                        Box(book, shelf - h + 2, 4, 1, Honey);
                        Box(book, shelf - 4, 3, 1, Plum);
                    }
                }
            }
            for (int i = 0; i < 180; i += 23)
            {
                Box(i, 46, 22, 10, 0x472839);
                Box(i, 47, 21, 1, Wood);
                Box(i + 3, 49, 1, 3, Ink);
            }
            Box(0, 55, 180, 3, Ink);
            for (int x = 0; x < Width; x++)
            {
                int y = 53 + (int)(17 * Abs(Sin(x * PI / 90)));
                Dot(x, y, Ink);
                if (x % 14 != 6) continue;
                Box(x - 1, y, 3, 4, Ink);
                Disc(x, y + 5, 2, Gold);
                Box(x, y + 4, 1, 3, White);
                Glow(x, y + 5, 11, Gold, 0.75);
            }
            Plant(21, 86);
            for (int i = 0; i < 4; i++)
            for (int j = 0; j < 10 - i; j++)
                Disc(23 + i * 3 + (int)(Sin(j) * 2), 87 + j * 3, 2, (i+j)%2 == 0 ? 0x28504c : 0x497e56);

            // Angled task lamp with a wide pool of amber light.
            Line(3, 218, 9, 161, Ink);
            Line(5, 218, 11, 161, Gold);
            Line(10, 161, 30, 144, Ink);
            Line(10, 162, 30, 145, Honey);
            Disc(10, 161, 4, Ink);
            Disc(10, 161, 2, Honey);
            Disc(32, 153, 9, 0xb64031);
            Box(28, 145, 7, 2, Honey);
            Box(20, 153, 25, 5, 0xde5d31);
            Box(22, 157, 21, 2, Gold);
            Box(25, 159, 15, 2, White);
            Glow(32, 165, 43, 0xff932d, 0.92);
            Glow(32, 206, 44, 0xff9635, 0.49);
            NoticeBoard(145, 126);
        }

        private void NoticeBoard(int x, int y)
        {
            Box(x, y, 37, 39, Ink);
            Box(x + 2, y + 2, 33, 35, 0x885147);
            for (int i = 0; i < 4; i++)
            {
                int px = x + 4 + i % 2 * 15, py = y + 5 + i / 2 * 16;
                Box(px + 1, py + 1, 12, 12, Plum);
                Box(px, py, 12, 12, i == 1 ? Gold : 0xe7b485);
                Box(px + 4, py - 1, 4, 2, 0xcb5349);
                for (int j = 0; j < 3; j++) Box(px + 2, py + 3 + j * 2, 7 - j, 1, Wood);
            }
        }

        private void Plant(int x, int y)
        {
            for (int i = -3; i <= 3; i++)
            {
                int top = y - 25 + Abs(i) * 4;
                Line(x, y - 7, x + i * 4, top, 0x29544f);
                for (int j = 0; j < 8; j++)
                {
                    int left = x + i * 4 - i * j / 4;
                    Disc(left, top + j, j <= 1 ? 1 : 2, i % 2 == 0 ? 0x367863 : 0x214949);
                    Dot(left, top + j, 0x75b67d);
                }
            }
            Box(x - 6, y - 9, 12, 9, 0xa64639);
            Box(x - 4, y - 7, 4, 6, 0xef8050);
            Box(x - 8, y - 10, 16, 3, Honey);
        }

        private void Studio(Random random)
        {
            Gradient(0, 46, 180, 90, 0x432579, 0xff8877);
            Gradient(0, 136, 180, 70, 0xff8877, 0x73326e);
            Glow(130, 102, 52, 0xff905d, 0.9);
            Disc(130, 102, 16, 0xffde90);
            for (int i = 0; i < 4; i++) Box(113, 104 + i * 4, 35, 1 + i / 2, 0xf57f76);
            for (int i = 0; i < 18; i++)
            {
                int x = random.Next(180), y = random.Next(69, 119);
                Box(x, y, random.Next(5, 33), 1, 0xf198ae);
            }
            for (int layer = 0; layer < 3; layer++)
            for (int x = -6; x < Width;)
            {
                int w = random.Next(8, 24), y = 110 + layer * 19 + random.Next(-8, 25);
                if (x < 37 || x > 146) y -= 25;
                int color = layer == 0 ? 0x994576 : layer == 1 ? 0x502e69 : 0x24204a;
                Box(x, y, w, 210 - y, color);
                Box(x + 2, y - 4, w / 2, 4, color);
                Box(x, y, 2, 210 - y, Mix(color, White, 0.18));
                Box(x + 4, y - 11, 1, 10, color);
                Dot(x + 4, y - 12, 0xff807b);
                for (int row = y + 3; row < 198; row += 4)
                for (int col = x + 3; col < x + w - 2; col += 4)
                    if (random.Next(3) == 0) Box(col, row, 2, 2, row % 3 == 0 ? Violet : Gold);
                x += w;
            }
            for (int x = 14; x < 180; x += 50)
            {
                Box(x, 47, 3, 150, Ink);
                Box(x + 3, 47, 1, 150, 0xa66493);
            }
            Box(0, 46, Width, 10, Ink);
            Box(0, 57, Width, 2, 0x73326e);
            for (int x = 0; x < 180; x += 10) Box(x, 47, 8, 6, 0x35284e);
            for (int x = 40; x <= 92; x += 52)
            {
                Box(x, 49, 1, 24, Ink);
                Disc(x, 76, 8, Ink);
                Box(x - 11, 76, 23, 7, Ink);
                Box(x - 10, 82, 21, 2, Gold);
                Glow(x, 85, 24, Honey, 0.7);
            }
            Box(0, 169, 180, 4, Ink);
            Box(0, 173, 180, 1, 0xc36cb6);
            Box(0, 195, 180, 22, 0x1e1e3e);
            // The pot rests on the horizontal sill, clear of the equipment below.
            Box(149, 169, 31, 1, Violet);
            Plant(164, 169);
            Box(0, 117, 41, 47, Ink);
            Box(0, 119, 39, 43, 0xc1acbf);
            for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
            {
                Line(5, 126 + i * 9, 20, 126 + j * 9, Steel);
                Line(20, 126 + i * 9, 33, 135, Steel);
                Disc(5, 126 + i * 9, 2, Plum);
                Disc(20, 126 + j * 9, 2, Plum);
            }
            Disc(33, 135, 2, 0xb64031);
            for (int i = 0; i < 4; i++) Box(4 + i * 8, 151, 6, 7, i % 2 == 0 ? Gold : 0xe16e71);
        }

        private void Facility()
        {
            // Light strips, door and reflection share a vanishing point behind the model.
            Gradient(0, 46, 180, 170, 0x142141, 0x337fa2);
            for (int i = 0; i < 7; i++)
            {
                int x = i * 8, y = 47 + i * 9;
                Box(x, y, 180 - x * 2, 7, 0x172b4c);
                Box(x + 8, y + 2, 164 - x * 2, 1, Steel);
                Box(45 + i * 5, y + 4, 90 - i * 10, 2, Blue);
            }
            for (int x = -120; x <= 300; x += 32) Line(90, 133, x, 246, 0x5391b5);
            for (int i = 0; i < 6; i++) Box(15, 170 + i * i * 2, 150, 1, 0x204565);
            for (int side = 0; side < 2; side++)
            {
                for (int i = 4; i >= 0; i--)
                {
                    int x = 71 - (int)(78 * Pow(0.65, i));
                    int w = (int)(28 * Pow(0.65, i)) + 2;
                    int y = 136 - (int)(89 * Pow(0.76, i));
                    Rack(side == 0 ? x : Width - x - w, y, w, 2 * (136 - y) + 4, i);
                }
                int rail = side == 0 ? 26 : 153;
                Box(rail, 66, 2, 136, Blue);
                Glow(rail, 102, 36, Blue, 0.4);
            }
            Glow(90, 134, 64, Blue, 0.56);
        }

        private void Rack(int x, int y, int w, int h, int seed)
        {
            Box(x, y, w, h, Ink);
            Box(x + 1, y + 1, w - 2, 2, Steel);
            Box(x + 1, y + 3, 1, h - 4, Steel);
            for (int j = 5; j < h - 6; j += 7)
            {
                Box(x + 3, y + j, w - 4, 5, 0x203352);
                Box(x + 3, y + j, w - 4, 1, Steel);
                Box(x + 3, y + j + 2, 2, 1, (j + seed) % 4 == 0 ? Gold : _accent);
                for (int k = 7; k < w - 2; k += 2) Box(x + k, y + j + 2, 1, 2, Ink);
            }
        }

        private void Desk(Random random)
        {
            int edge = _era == 0 ? Honey : _accent;
            int surface = _era == 0 ? Wood : _era == 1 ? 0x704064 : Steel;
            Box(0, 215, 180, 63, Ink);
            Gradient(0, 215, Width, 21, surface, Mix(surface, Ink, 0.65));
            for (int j = 0; j < 85; j++)
                Box(random.Next(Width), random.Next(216, 235), random.Next(3, 14), 1, Mix(surface, Ink, 0.48));
            Box(0, 235, Width, 1, edge);
            Box(0, 236, Width, 3, surface);
            for (int i = 0; i < 3; i++)
            {
                Box(1, 242 + i * 13, 47, 11, Mix(surface, Ink, 0.56));
                Box(2, 242 + i * 13, 45, 1, surface);
                Box(14, 244 + i * 13, 19, 4, Ink);
                Box(15, 245 + i * 13, 17, 1, Mix(edge, Ink, 0.4));
                for (int x = 0; x < 83; x++)
                    Dot(48 + x, 238 + (int)(Sin(x * PI / 82) * (9 + i * 8)), Mix(surface, Ink, 0.3));
            }
            if (_era == 0)
            {
                for (int i = 0; i < 9; i++)
                {
                    int h = random.Next(15, 34);
                    Box(132 + i * 5, 278 - h, 4, h, Mix(Steel, Wood, random.NextDouble()));
                    Box(132 + i * 5, 280 - h, 4, 1, Honey);
                    Box(133 + i * 5, 270, 2, 4, Plum);
                }
            }
            else Rack(130, 242, 48, 40, 4);
            // Recessed plinth and floor under the desk, including the chair contact line.
            Box(0, 278, Width, 4, Ink);
            Gradient(0, 282, Width, Height - 282, Mix(surface, Ink, 0.62), Ink);
            Box(0, 282, Width, 1, Mix(edge, Ink, 0.72));
            // Stepped glass emitter with a metallic rim.
            Box(57, 224, 66, 6, Ink);
            Box(60, 218, 60, 9, Ink);
            Box(64, 215, 52, 9, Steel);
            Box(62, 220, 56, 3, 0x627797);
            Box(68, 214, 44, 5, Ink);
            Box(69, 214, 42, 2, _accent);
            Box(75, 214, 30, 1, White);
            Box(79, 225, 22, 1, _accent);
            Glow(90, 216, 32, _accent, 0.47);
        }
    }
}
