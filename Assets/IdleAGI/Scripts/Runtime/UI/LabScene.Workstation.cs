using IdleAGI.Core.Presentation;
using static System.Math;

namespace IdleAGI.Runtime.UI
{
    internal sealed partial class LabScene
    {
        private void Workstation(LabEquipment owned, int hardware, int staff, int discoveries, int frame)
        {
            bool Has(LabEquipment item) => (owned & item) != 0;
            if (Has(LabEquipment.Desktop))
            {
                int shell = _era == 0 ? 0xf2bc80 : 0x9292bf;
                Box(12, 181, 39, 40, Ink);
                Box(13, 182, 37, 29, shell);
                Box(13, 182, 37, 1, White);
                Box(15, 184, 32, 24, 0x80555b);
                Box(16, 185, 30, 22, 0x132937);
                Box(13, 212, 37, 7, shell);
                Box(30, 215, 15, 1, Ink);
                Box(16, 215, 3, 2, Mint);
                Box(19, 222, 34, 6, Ink);
                Box(19, 222, 33, 5, shell);
                for (int i = 0; i < 10; i++) Box(20 + i * 3, 223, 2, 2, 0x77515c);
                for (int i = 0; i < 4; i++) Box(19, 188 + 3 * i, 5 + (i * 13 + frame / 4) % 18, 1, Mint);
                if (frame % 12 < 7) Box(19, 201, 3, 2, Mint);
                Glow(31, 198, 22, Mint, 0.21);
            }
            else
            {
                // A pencil and an open notebook before the first desktop arrives.
                Box(18, 219, 35, 10, Plum);
                Box(18, 217, 16, 10, 0xe9a979);
                Box(35, 217, 17, 10, 0xffdaa4);
                for (int i = 0; i < 3; i++) Box(20, 219 + i * 2, 10 - i, 1, Wood);
                Line(39, 224, 52, 218, Ink);
                Line(39, 223, 52, 217, Gold);
            }
            if (Has(LabEquipment.Calculator))
            {
                Box(50, 201, 13, 23, Ink);
                Box(51, 202, 11, 20, Gold);
                Box(52, 204, 9, 6, Ink);
                Box(53, 205, 7, 3, Mint);
                for (int i = 0; i < 12; i++) Box(52 + i % 3 * 3, 211 + i / 3 * 3, 2, 2, i == 11 ? 0xda413a : Plum);
            }
            if (Has(LabEquipment.Perceptron))
            {
                // A framed diagram from the first breakthrough stays with the lab.
                Box(67, 241, 46, 31, Ink);
                Box(68, 242, 44, 29, 0xad5a3f);
                Box(69, 243, 42, 27, Gold);
                Box(71, 245, 38, 23, Plum);
                for (int j = -1; j <= 1; j++)
                {
                    Line(77, 256 + j * 7, 91, 256, Honey);
                    Disc(77, 256 + j * 7, 2, White);
                }
                Line(91, 256, 104, 256, Honey);
                Disc(104, 256, 2, White);
                Disc(91, 256, 6, Gold);
                Disc(91, 256, 4, Ink);
                Dot(90, 255, White);
                Dot(92, 255, White);
                Box(90, 257, 3, 1, Gold);
                Glow(91, 256, 22, Gold, 0.17);
            }
            if (Has(LabEquipment.Rack)) Rack(0, 164, 12, 53, 2);
            if (Has(LabEquipment.Pod)) Rack(135, 160, 44, 31, 3);
            int fans = (Has(LabEquipment.Rig) ? 1 : 0) + (Has(LabEquipment.Gpu) ? 1 : 0);
            for (int i = 0; i < fans; i++)
            {
                int x = 155 - 25 * i;
                Box(x, 189, 24, 34, Ink);
                Box(x + 1, 190, 22, 31, Steel);
                Box(x + 3, 192, 18, 2, i == 0 && Has(LabEquipment.Gpu) ? _accent : Gold);
                Disc(x + 12, 206, 10, Ink);
                double angle = frame * 0.26 + i;
                for (int blade = 0; blade < 5; blade++, angle += 2 * PI / 5)
                    Line(x + 12, 206, x + 12 + (int)(9 * Cos(angle)), 206 + (int)(9 * Sin(angle)), _accent);
                Disc(x + 12, 206, 3, Steel);
                Box(x + 3, 218, 3, 1, Mint);
            }
            if (fans == 0) Plant(165, 219);
            if (fans < 2)
            {
                Disc(140, 222, 5, White);
                Disc(140, 222, 3, Ink);
                Box(126, 216, 13, 12, 0xe6b388);
                Box(126, 220, 13, 3, 0xc65345);
                Box(127, 216, 11, 2, 0x603333);
                for (int j = 0; j < 11; j++)
                    Dot(132 + (int)(2 * Sin((frame + j) * 0.55)), 214 - j, 0xb197ac);
            }
            for (int i = 0; i < 12; i++)
            {
                Box(61 + 5 * i, 231, 3, 2, i < discoveries ? Gold : Ink);
                if (i > hardware + 2) continue;
                int phase = (frame + i * 17) % 48;
                Dot(75 + i * 7 % 30, 213 - phase, Mix(_accent, Ink, phase / 48d));
            }
            if (staff > 0) Person(19, 222, frame, 0xbe5260, 0x47263c);
            if (staff >= 5) Person(147, 226, frame + 3, 0x4373ae, 0x231e3e);
            if (staff >= 20) Person(120, 242, frame + 7, 0x34716c, 0x78434a);
        }

        private void Person(int x, int y, int frame, int coat, int hair)
        {
            int bob = frame / 7 % 2, h = y - 10 + bob;
            int skin = 0xf6a572;
            Box(x - 7, y, 16, 19, Ink);
            Box(x - 6, y, 14, 16, coat);
            Box(x + 4, y + 3, 7, 6, coat);
            Box(x + 9, y + 4 - bob, 6, 4, skin);
            Box(x + 10, y + 3 - bob, 5, 1, White);
            Disc(x, h, 11, Ink);
            Disc(x, h, 10, hair);
            Box(x + 1, h - 4, 9, 12, skin);
            Box(x + 4, h + 8, 5, 1, 0xc4655b);
            Box(x + 6, h - 3, 6, 6, Ink);
            Box(x + 7, h - 2, 4, 3, Mint);
            Box(x + 1, h - 2, 6, 2, Ink);
            Box(x, h, 3, 4, skin);
            Box(x - 6, h - 7, 14, 3, hair);
            Box(x - 7, h - 8, 10, 1, 0xab6361);
            Box(x - 9, h - 6, 3, 5, 0x87505b);
            Box(x - 7, y - 1, 12, 3, Mix(coat, White, 0.25));
            Box(x - 12, y + 6, 18, 17, Ink);
            Box(x - 10, y + 7, 14, 12, 0x483855);
            Box(x - 9, y + 8, 12, 1, 0x806380);
            Box(x - 5, y + 22, 4, 8, Ink);
            Box(x - 10, y + 29, 14, 2, Ink);
        }
    }
}
