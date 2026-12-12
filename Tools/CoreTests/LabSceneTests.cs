using System.Linq;
using IdleAGI.Core.Presentation;
using IdleAGI.Runtime.UI;
using NUnit.Framework;

namespace IdleAGI.Core.Tests
{
    public class LabSceneTests
    {
        [TestCase(LabEquipment.Calculator)]
        [TestCase(LabEquipment.Desktop)]
        [TestCase(LabEquipment.Perceptron)]
        [TestCase(LabEquipment.Gpu)]
        [TestCase(LabEquipment.Rig)]
        [TestCase(LabEquipment.Rack)]
        [TestCase(LabEquipment.Pod)]
        public void EachPurchaseMakesADistinctChangeAndResetRemovesIt(LabEquipment item)
        {
            var scene = new LabScene();
            void Draw(LabEquipment equipment) =>
                scene.Draw(0, 0, 0, 0, LabFocus.Balanced, 2, 2, 2, equipment);
            Draw(LabEquipment.None);
            var baseline = (uint[])scene.Pixels.Clone();
            Draw(item);
            Assert.That(scene.Pixels.Zip(baseline, (x, y) => x != y).Count(changed => changed), Is.GreaterThan(100));
            Draw(LabEquipment.None);
            Assert.That(scene.Pixels.SequenceEqual(baseline), Is.True);
        }

        [Test]
        public void ReadoutClearsOldDigitsAndFallsBackForUnsupportedText()
        {
            var digits = new LabDigits();
            Assert.That(digits.Draw("150.0"), Is.True);
            Assert.That(digits.Draw("0.0"), Is.True);
            var clean = new LabDigits();
            clean.Draw("0.0");
            Assert.That(digits.Pixels.SequenceEqual(clean.Pixels), Is.True);
            Assert.That(digits.Pixels.Any(pixel => pixel != 0), Is.True);
            Assert.That(digits.Draw("∞"), Is.False);
            Assert.That(digits.Draw("123456789"), Is.False);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void TransitionStartsWithPreviousFrameAndEndsInNewRoom(int era)
        {
            var scene = new LabScene();
            scene.Draw(era, 0, 0, 0, LabFocus.Balanced, 0, 2, 2, LabEquipment.None);
            var before = (uint[])scene.Pixels.Clone();
            scene.Draw(era + 1, 3, 1, 4, LabFocus.Coding, 1, 2, 0, LabEquipment.None);
            Assert.That(scene.Pixels.SequenceEqual(before), Is.True);

            scene.Draw(era + 1, 3, 1, 4, LabFocus.Coding, 3, 2, 2, LabEquipment.None);
            var loaded = new LabScene();
            loaded.Draw(era + 1, 3, 1, 4, LabFocus.Coding, 3, 2, 2, LabEquipment.None);
            Assert.That(scene.Pixels.SequenceEqual(before), Is.False);
            Assert.That(scene.Pixels.SequenceEqual(loaded.Pixels), Is.True);
            Assert.That(scene.Pixels.All(color => color >> 24 == 255), Is.True);
        }

        [TestCase(0)]
        [TestCase(1)]
        [TestCase(2)]
        public void FullStaffLeavesModelAndFramedDiscoveryClear(int era)
        {
            var scene = new LabScene();
            const LabEquipment gear = LabEquipment.Desktop | LabEquipment.Perceptron | LabEquipment.Gpu | LabEquipment.Rig;
            void Draw(int staff) => scene.Draw(era, 30, staff, 4, LabFocus.Balanced, 2, 2, 2, gear);
            Draw(0);
            var empty = (uint[])scene.Pixels.Clone();
            Draw(25);
            bool Changed(int x, int y, int width, int height)
            {
                for (int j = y; j < y + height; j++)
                for (int i = x; i < x + width; i++)
                {
                    int offset = (scene.Height - 1 - j) * scene.Width + i;
                    if (scene.Pixels[offset] != empty[offset]) return true;
                }
                return false;
            }
            Assert.That(Changed(45, 97, 90, 94), Is.False, "Tap area");
            Assert.That(Changed(67, 241, 46, 31), Is.False, "Perceptron frame");
            Assert.That(Changed(0, 282, 34, 7), Is.True, "Left chair on floor");
            Assert.That(Changed(146, 282, 34, 7), Is.True, "Right chair on floor");
        }

        [Test]
        public void EquipmentFocusAndTapChangeTheSameFrame()
        {
            var scene = new LabScene();
            scene.Draw(2, 0, 0, 0, LabFocus.Art, 1, 2, 2, LabEquipment.None);
            var baseline = (uint[])scene.Pixels.Clone();
            scene.Draw(2, 10, 2, 0, LabFocus.Art, 1, 2, 2, LabEquipment.None);
            Assert.That(scene.Pixels.SequenceEqual(baseline), Is.False);
            scene.Draw(2, 0, 0, 0, LabFocus.Coding, 1, 2, 2, LabEquipment.None);
            Assert.That(scene.Pixels.SequenceEqual(baseline), Is.False);
            scene.Draw(2, 0, 0, 0, LabFocus.Art, 1, 0, 2, LabEquipment.None);
            Assert.That(scene.Pixels.SequenceEqual(baseline), Is.False);
        }
    }
}
