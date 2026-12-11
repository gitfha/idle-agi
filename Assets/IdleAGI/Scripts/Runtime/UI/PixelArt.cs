using System;

namespace IdleAGI.Runtime.UI
{
    // Coordinates start at the top left. The backing buffer is bottom-up RGBA32 for Texture2D.
    internal class PixelArt
    {
        public readonly int Width;
        public readonly int Height;
        public readonly uint[] Pixels;

        protected PixelArt(int width, int height)
        {
            Width = width;
            Height = height;
            Pixels = new uint[width * height];
        }

        protected static int Mix(int a, int b, double amount)
        {
            int Channel(int shift)
            {
                int x = (a >> shift) & 255;
                return (int)(x + (((b >> shift) & 255) - x) * amount);
            }
            return Channel(16) << 16 | Channel(8) << 8 | Channel(0);
        }

        private static uint Pack(int rgb) =>
            0xff000000u | (uint)((rgb & 255) << 16 | (rgb & 0xff00) | rgb >> 16);

        protected void Dot(int x, int y, int color)
        {
            if (x >= 0 && y >= 0 && x < Width && y < Height)
                Pixels[(Height - y - 1) * Width + x] = Pack(color);
        }

        protected void Box(int x, int y, int w, int h, int color)
        {
            uint packed = Pack(color);
            int right = Math.Min(x + w, Width);
            for (int j = Math.Max(0, y); j < Math.Min(y + h, Height); j++)
            {
                int row = (Height - j - 1) * Width;
                for (int i = Math.Max(0, x); i < right; i++) Pixels[row + i] = packed;
            }
        }

        protected void Line(int x, int y, int endX, int endY, int color)
        {
            int dx = endX - x, dy = endY - y;
            int steps = Math.Max(1, Math.Max(Math.Abs(dx), Math.Abs(dy)));
            for (int i = 0; i <= steps; i++)
                Dot(x + dx * i / steps, y + dy * i / steps, color);
        }

        protected void Disc(int x, int y, int radius, int color)
        {
            for (int i = -radius; i <= radius; i++)
            {
                int span = (int)Math.Sqrt(radius * radius - i * i);
                Box(x - span, y + i, span * 2 + 1, 1, color);
            }
        }

        protected void Glow(int x, int y, int radius, int color, double strength)
        {
            for (int j = Math.Max(0, y - radius); j <= Math.Min(Height - 1, y + radius); j++)
            for (int i = Math.Max(0, x - radius); i <= Math.Min(Width - 1, x + radius); i++)
            {
                int d = (x - i) * (x - i) + (y - j) * (y - j);
                if (d >= radius * radius) continue;
                uint p = Pixels[(Height - j - 1) * Width + i];
                int rgb = (int)(((p & 255) << 16) | (p & 0xff00) | ((p >> 16) & 255));
                double falloff = 1 - Math.Sqrt(d) / radius;
                Dot(i, j, Mix(rgb, color, strength * falloff * falloff));
            }
        }

        protected void Star(int x, int y, int color)
        {
            Box(x - 1, y, 3, 1, color);
            Box(x, y - 2, 1, 5, color);
        }
    }
}
