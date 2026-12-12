using System.Collections.Generic;

namespace IdleAGI.Core.Minigames
{
    public static class PixelPuzzles
    {
        public const int Size = 7;

        public static string Transform(string pixels, bool clockwise)
        {
            var result = new char[Size * Size];
            for (int y = 0; y < Size; y++)
            for (int x = 0; x < Size; x++)
            {
                int target = clockwise ? x * Size + Size - 1 - y : y * Size + Size - 1 - x;
                result[target] = pixels[y * Size + x];
            }
            return new string(result);
        }

        public static IReadOnlyList<PreferenceItem> Create()
        {
            var items = new List<PreferenceItem>();
            // The distractor has the same number of lit pixels. Shape determines the answer.
            void Add(string sprite, bool turn)
            {
                string pixels = sprite.Replace("/", "");
                string answer = Transform(pixels, turn);
                string other = Transform(pixels, !turn);
                items.Add(new PreferenceItem(
                    turn ? "Turn this a quarter turn clockwise." : "Flip this from left to right.",
                    answer, other, turn ? "The top edge moves to the right." : "The top edge stays on top.", pixels));
            }
            Add("...#.../...##../...###./#######/...###./...##../...#...", false);
            Add(".##..../.##..../.##..../.##..../.#####./.#####./.......", true);
            Add("..###../.#...#./.#...#./..###../...#.../...##../...#...", false);
            Add("......./....##./...###./..####./.#####./....##./.......", true);
            Add("..####./..#..#./..#..#./..#..#./###..#./###.##./....##.", false);
            Add("..#..../..##.../..###../..####./..#..../..#..../.###...", true);
            Add("......./.#####./.#...#./.#####./.#...../.#...../.#.....", false);
            Add("..##.../.####../######./..##.../..##.../..###../...##..", true);
            Add(".####../.#..#../.#...../.####../....#../.#..#../.####..", false);
            Add("...##../..##.../.#####./...##../..##.../.##..../.#.....", true);
            Add("....#../...##../..###../.####../...##../...##../.......", false);
            Add("......./.####../.#..##./.#..##./.####../.#...../.#.....", true);
            return items.AsReadOnly();
        }
    }
}
