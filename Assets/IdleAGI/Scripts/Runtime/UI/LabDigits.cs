namespace IdleAGI.Runtime.UI
{
    // Five-bit rows. Integer scaling keeps the readout aligned to the Lab's pixel grid.
    internal sealed class LabDigits : PixelArt
    {
        private static readonly byte[,] Glyphs =
        {
            { 14, 17, 19, 21, 25, 17, 14 }, { 4, 12, 4, 4, 4, 4, 14 },
            { 14, 17, 1, 6, 8, 16, 31 }, { 30, 1, 1, 14, 1, 1, 30 },
            { 2, 6, 10, 18, 31, 2, 2 }, { 31, 16, 30, 1, 1, 17, 14 },
            { 6, 8, 16, 30, 17, 17, 14 }, { 31, 1, 2, 4, 8, 8, 8 },
            { 14, 17, 17, 14, 17, 17, 14 }, { 14, 17, 17, 15, 1, 2, 12 }
        };

        public LabDigits() : base(96, 18) { }

        public bool Draw(string value)
        {
            System.Array.Clear(Pixels, 0, Pixels.Length);
            int width = 0;
            foreach (char c in value)
            {
                if (c != '.' && (c < '0' || c > '9')) return false;
                width += c == '.' ? 6 : 12;
            }
            if (width > Width) return false;
            int x = (Width - width + 2) / 2;
            foreach (char c in value)
            {
                if (c == '.')
                {
                    Box(x, 13, 3, 3, 0xffbb68);
                    x += 6;
                    continue;
                }
                for (int j = 0; j < 7; j++)
                for (int i = 0; i < 5; i++)
                {
                    if ((Glyphs[c - '0', j] & (16 >> i)) == 0) continue;
                    Box(x + i * 2, 3 + j * 2, 2, 2, 0x624096);
                    Box(x + i * 2, 1 + j * 2, 2, 2, j < 4 ? 0xfff3e4 : 0xe6cdff);
                }
                x += 12;
            }
            return true;
        }
    }
}
