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
            if (staff >= 5)
            {
                // A flat tablet sits in front of the GPU bays at the second seat.
                Box(126, 221, 29, 11, Ink);
                Box(127, 222, 27, 8, Steel);
                Box(128, 223, 25, 6, 0x123644);
                for (int i = 0; i < 6; i++)
                {
                    int h = 1 + (i * 3 + frame / 8) % 5;
                    Box(130 + i * 3, 229 - h, 2, h, Mint);
                }
            }
            else if (fans < 2)
            {
                if (_era == 0 && fans == 0) Plant(165, 220);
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
            // One researcher per workstation. Extra hires share the same two shifts.
            if (staff > 0) Person(17, false, frame, 0xbe5260, 0x47263c);
            if (staff >= 5) Person(162, true, frame + 3, 0x4373ae, 0x231e3e);
        }

        private void Person(int x, bool faceLeft, int frame, int coat, int hair)
        {
            // Mirror each rectangle around the seat so both hands reach the desktop.
            void Part(int offset, int y, int width, int height, int color) =>
                Box(x + (faceLeft ? 1 - offset - width : offset), y, width, height, color);

            int bob = frame / 7 % 2, h = 212 + bob;
            const int Skin = 0xf6a572;
            // Shoes, bent knees and the chair pedestal share the floor's perspective.
            Box(x - 16, 286, 33, 3, Ink);
            Part(1, 245, 13, 9, Ink);
            Part(8, 252, 7, 23, Ink);
            Part(10, 254, 4, 17, 0x333354);
            Part(8, 274, 11, 5, Ink);
            Part(9, 277, 10, 1, 0x847893);
            Part(-5, 253, 5, 29, Ink);
            Part(-4, 258, 2, 22, 0x524769);
            Part(-13, 280, 24, 4, Ink);
            Part(-12, 280, 22, 1, 0x66527a);
            Part(-13, 283, 5, 4, Ink);
            Part(7, 283, 5, 4, Ink);

            Part(-8, 222, 17, 24, Ink);
            Part(-7, 222, 15, 20, coat);
            Part(4, 224, 8, 7, coat);
            Part(10, 225 - bob, 6, 4, Skin);
            Part(11, 224 - bob, 5, 1, White);
            Disc(x, h, 11, Ink);
            Disc(x, h, 10, hair);
            Part(1, h - 4, 9, 12, Skin);
            Part(4, h + 8, 5, 1, 0xc4655b);
            Part(6, h - 3, 6, 6, Ink);
            Part(7, h - 2, 4, 3, Mint);
            Part(1, h - 2, 6, 2, Ink);
            Part(0, h, 3, 4, Skin);
            Part(-6, h - 7, 14, 3, hair);
            Part(-7, h - 8, 10, 1, 0xab6361);
            Part(-9, h - 6, 3, 5, 0x87505b);
            Part(-7, 221, 12, 3, Mix(coat, White, 0.25));
            Part(-12, 230, 18, 24, Ink);
            Part(-10, 232, 14, 17, 0x483855);
            Part(-9, 233, 12, 1, 0x806380);
            Part(-11, 250, 22, 5, Ink);
            Part(-10, 251, 20, 2, 0x483855);
        }
    }
}
