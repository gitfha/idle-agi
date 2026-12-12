using UnityEngine;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    // Small, point-filtered emblems shared by the shop, discovery popup and Archive.
    internal sealed class PixelIcon : PixelArt
    {
        private const int Ink = 0x14182b, Paper = 0xffe6bd, Mint = 0x69f3ce;
        private const int Gold = 0xffb358, Sky = 0x83ceff, Lilac = 0xc394ff;

        private PixelIcon(string id) : base(16, 16)
        {
            switch (id)
            {
                case "milestone":
                    Box(4, 2, 8, 6, Gold);
                    Box(2, 3, 2, 4, Gold);
                    Box(12, 3, 2, 4, Gold);
                    Box(5, 8, 6, 2, Gold);
                    Box(7, 10, 2, 3, Paper);
                    Box(4, 13, 8, 2, Gold);
                    Box(5, 3, 1, 4, Paper);
                    break;
                case "hw.pocket_calculator":
                    Box(3, 1, 10, 14, Gold);
                    Box(4, 2, 8, 4, Ink);
                    Box(5, 3, 6, 2, Mint);
                    for (int i = 0; i < 9; i++) Dot(5 + i % 3 * 3, 8 + i / 3 * 2, Ink);
                    break;
                case "hw.beige_desktop":
                    Box(1, 2, 14, 11, Paper);
                    Box(2, 3, 12, 8, Ink);
                    Box(3, 5, 5, 1, Mint);
                    Box(3, 7, 8, 1, Mint);
                    Box(2, 14, 12, 1, Gold);
                    break;
                case "hw.gaming_gpu":
                case "hw.gpu_rig":
                    Box(0, 3, 16, 10, Mint);
                    Box(2, 13, 9, 2, Gold);
                    for (int i = 4; i < 16; i += 8)
                    {
                        Disc(i, 8, 3, Ink);
                        Disc(i, 8, 1, id == "hw.gpu_rig" ? Lilac : Paper);
                    }
                    break;
                case "hw.server_rack":
                case "hw.tpu_pod":
                    for (int y = 1; y < 14; y += 5)
                    {
                        Box(1, y, 14, 4, id == "hw.tpu_pod" ? Lilac : Sky);
                        Box(3, y + 1, 6, 2, Ink);
                        Dot(12, y + 1, Gold);
                    }
                    break;
                case "rs.grad_student":
                case "rs.postdoc":
                case "rs.research_engineer":
                    Disc(8, 6, 5, Paper);
                    Box(3, 2, 11, 3, Gold);
                    Box(3, 6, 10, 2, Ink);
                    Box(5, 6, 2, 1, Mint);
                    Box(10, 6, 2, 1, Mint);
                    Box(3, 11, 11, 5, id == "rs.grad_student" ? Sky : id == "rs.postdoc" ? Lilac : Mint);
                    Box(7, 11, 3, 3, Paper);
                    break;
                case "garage":
                    Box(2, 7, 12, 7, Gold);
                    Box(4, 8, 8, 6, Ink);
                    for (int j = 0; j < 3; j++) Box(5, 9 + j * 2, 6, 1, Mint);
                    Line(0, 7, 7, 1, Paper);
                    Line(8, 1, 15, 7, Paper);
                    break;
                case "studio":
                    Box(1, 6, 5, 8, Lilac);
                    Box(7, 2, 7, 12, Lilac);
                    Box(10, 0, 1, 2, Paper);
                    for (int j = 0; j < 3; j++)
                    {
                        Box(8, 4 + 3 * j, 2, 2, Ink);
                        Box(11, 4 + 3 * j, 2, 2, Gold);
                    }
                    break;
                case "facility":
                    for (int j = 0; j < 3; j++)
                    {
                        Box(1, 1 + j * 5, 14, 4, Sky);
                        Box(3, 2 + j * 5, 7, 2, Ink);
                        Box(12, 2 + j * 5, 2, 2, Paper);
                    }
                    break;
                case "Lab":
                case "bt.perceptron":
                    Line(1, 2, 8, 8, Mint);
                    Line(1, 13, 8, 8, Mint);
                    Line(8, 8, 15, 8, Mint);
                    Disc(8, 8, 4, Mint);
                    Disc(8, 8, 3, Ink);
                    Dot(7, 7, Paper);
                    Dot(9, 7, Paper);
                    break;
                case "Upgrades":
                    for (int i = 0; i < 3; i++)
                    {
                        Line(2, 7 + 4 * i, 8, 2 + 4 * i, Gold);
                        Line(8, 2 + 4 * i, 14, 7 + 4 * i, Gold);
                    }
                    break;
                case "Benchmarks":
                case "bt.scaling_laws":
                    for (int i = 0; i < 3; i++) Box(2 + i * 5, 10 - 4 * i, 3, 4 + 4 * i, Lilac);
                    break;
                case "Training":
                case "bt.residual_networks":
                    Disc(8, 8, 7, Sky);
                    Disc(8, 8, 5, Ink);
                    Disc(8, 8, 2, Gold);
                    Line(8, 8, 15, 1, Paper);
                    break;
                case "Archive":
                case "bt.pretraining":
                    Box(2, 2, 12, 13, Paper);
                    Box(2, 1, 12, 11, Lilac);
                    Box(4, 1, 1, 11, Ink);
                    Box(7, 4, 5, 2, Paper);
                    break;
                case "bt.convolutional_nets":
                case "bt.superhuman_go":
                    for (int i = 0; i < 9; i++)
                        Box(1 + i % 3 * 5, 1 + i / 3 * 5, 4, 4,
                            i % 2 == 0 ? Paper : id == "bt.superhuman_go" ? 0x485076 : Sky);
                    break;
                case "bt.lstm":
                case "bt.protein_folding":
                    for (int x = 1; x < 15; x++)
                    {
                        int dy = (int)(5 * System.Math.Sin(x * 0.6));
                        Disc(x, 8 + dy, 1, Mint);
                        Disc(x, 8 - dy, 1, id == "bt.lstm" ? Gold : Lilac);
                    }
                    break;
                case "bt.word_embeddings":
                    Line(2, 3, 13, 8, Lilac);
                    Line(9, 2, 4, 13, Mint);
                    Disc(2, 3, 2, Sky);
                    Disc(13, 8, 2, Gold);
                    Disc(4, 13, 2, Mint);
                    Disc(9, 2, 2, Lilac);
                    break;
                case "bt.transformer":
                case "bt.alexnet":
                case "bt.universal_approximation":
                    for (int y = 2; y <= 14; y += 6)
                    {
                        Line(2, y, 13, 15 - y, id == "bt.transformer" ? Sky : Lilac);
                        Line(2, y, 13, 8, id == "bt.alexnet" ? Gold : Mint);
                        Disc(2, y, 1, Paper);
                        Disc(13, 15 - y, 1, Paper);
                    }
                    break;
                default:
                    Disc(8, 6, 4, 0x656e94);
                    Disc(8, 6, 2, Ink);
                    Box(2, 7, 12, 8, 0x656e94);
                    Box(7, 9, 2, 4, Ink);
                    break;
            }
        }

        public static Image Create(string id)
        {
            // Archive cards are rebuilt on discovery. Match each texture's lifetime to its panel.
            var icon = new Image { pickingMode = PickingMode.Ignore };
            icon.AddToClassList("pixel-icon");
            icon.RegisterCallback<AttachToPanelEvent>(evt =>
            {
                var art = new PixelIcon(id);
                var texture = new Texture2D(16, 16, TextureFormat.RGBA32, false)
                {
                    filterMode = FilterMode.Point,
                    wrapMode = TextureWrapMode.Clamp,
                };
                texture.SetPixelData(art.Pixels, 0);
                texture.Apply(false, true);
                icon.image = texture;
            });
            icon.RegisterCallback<DetachFromPanelEvent>(evt =>
            {
                Object.Destroy(icon.image);
                icon.image = null;
            });
            return icon;
        }
    }
}
