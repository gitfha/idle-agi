using System;

namespace IdleAGI.Runtime
{
    // Top-left virtual coordinates. Store rows bottom-up for Unity's RGBA32 texture.
    internal sealed class PixelCanvas
    {
        public const int Width = 360;
        public const int Height = 640;
        public readonly uint[] Pixels = new uint[Width * Height];

        public void Clear() => Array.Clear(Pixels, 0, Pixels.Length);

        public void Box(int x, int y, int w, int h, int rgb, byte alpha = 255)
        {
            uint color = ((uint)alpha << 24) | (uint)((rgb & 255) << 16 | (rgb & 0xff00) | rgb >> 16);
            int right = Math.Min(x + w, Width);
            int bottom = Math.Min(y + h, Height);
            for (int j = Math.Max(0, y); j < bottom; j++)
            {
                int row = (Height - j - 1) * Width;
                for (int i = Math.Max(0, x); i < right; i++)
                {
                    Pixels[row + i] = color;
                }
            }
        }

        public void Disc(int x, int y, int radius, int color, byte alpha = 255)
        {
            for (int dy = -radius; dy <= radius; dy++)
            {
                int dx = (int)Math.Sqrt(radius * radius - dy * dy);
                Box(x - dx, y + dy, 2 * dx + 1, 1, color, alpha);
            }
        }

        // Five columns per glyph, low bit at the top. Use compact capitals with distinct lowercase unit and exponent symbols.
        private const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789.+-/<>:!?%kesmh";
        private static readonly byte[] Font =
        {
            126,9,9,9,126, 127,73,73,73,54, 62,65,65,65,34, 127,65,65,34,28,
            127,73,73,73,65, 127,9,9,9,1, 62,65,73,73,122, 127,8,8,8,127,
            65,65,127,65,65, 32,64,65,63,1, 127,8,20,34,65, 127,64,64,64,64,
            127,2,12,2,127, 127,4,8,16,127, 62,65,65,65,62, 127,9,9,9,6,
            62,65,81,33,94, 127,9,25,41,70, 38,73,73,73,50, 1,1,127,1,1,
            63,64,64,64,63, 31,32,64,32,31, 127,32,24,32,127, 99,20,8,20,99,
            3,4,120,4,3, 97,81,73,69,67,
            62,81,73,69,62, 0,66,127,64,0, 98,81,73,73,70, 34,65,73,73,54,
            24,20,18,127,16, 39,69,69,69,57, 62,73,73,73,50, 1,113,9,5,3,
            54,73,73,73,54, 38,73,73,73,62,
            0,96,96,0,0, 8,8,62,8,8, 8,8,8,8,8, 64,48,8,6,1,
            8,20,34,65,0, 0,65,34,20,8, 0,54,54,0,0, 0,0,95,0,0,
            2,1,81,9,6, 67,51,8,102,97,
            127,16,40,68,0, 56,84,84,84,24, 72,84,84,84,32, 124,4,24,4,120, 127,8,4,4,120,
        };

        public void Text(int x, int y, string text, int color, int size = 1, bool center = false, bool condensed = false)
        {
            int advance = condensed ? 8 : size == 1 && text.Length <= 16 ? 7 : 6 * size;
            if (center)
            {
                x -= (text.Length * advance - 1) / 2;
            }

            foreach (char c in text)
            {
                int index = Alphabet.IndexOf(c);
                if (index < 0) index = Alphabet.IndexOf(char.ToUpperInvariant(c));
                if (index >= 0)
                {
                    for (int column = 0; column < 5; column++)
                    {
                        int bits = Font[index * 5 + column];
                        for (int row = 0; row < 7; row++)
                        {
                            if ((bits & (1 << row)) != 0)
                            {
                                int top = size == 1 && row > 3 ? row + 1 : row * size;
                                int height = size == 1 && row == 3 ? 2 : size;
                                int left = condensed ? column * 3 / 2 : column * size;
                                int width = condensed ? 1 + column % 2 : size;
                                Box(x + left, y + top, width, height, color);
                            }
                        }
                    }
                }
                x += advance;
            }
        }
    }
}
