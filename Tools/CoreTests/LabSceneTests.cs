using System.Linq;
using IdleAGI.Core.Presentation;
using IdleAGI.Runtime.UI;
using NUnit.Framework;

namespace IdleAGI.Core.Tests
{
    public class LabSceneTests
    {
        [TestCase(0)]
        [TestCase(1)]
        public void TransitionStartsWithPreviousFrameAndEndsInNewRoom(int era)
        {
            var scene = new LabScene();
            scene.Draw(era, 0, 0, 0, LabFocus.Balanced, 0, 2, 2);
            var before = (uint[])scene.Pixels.Clone();
            scene.Draw(era + 1, 3, 1, 4, LabFocus.Coding, 1, 2, 0);
            Assert.That(scene.Pixels.SequenceEqual(before), Is.True);

            scene.Draw(era + 1, 3, 1, 4, LabFocus.Coding, 3, 2, 2);
            var loaded = new LabScene();
            loaded.Draw(era + 1, 3, 1, 4, LabFocus.Coding, 3, 2, 2);
            Assert.That(scene.Pixels.SequenceEqual(before), Is.False);
            Assert.That(scene.Pixels.SequenceEqual(loaded.Pixels), Is.True);
            Assert.That(scene.Pixels.All(color => color >> 24 == 255), Is.True);
        }

        [Test]
        public void EquipmentFocusAndTapChangeTheSameFrame()
        {
            var scene = new LabScene();
            scene.Draw(2, 0, 0, 0, LabFocus.Art, 1, 2, 2);
            var baseline = (uint[])scene.Pixels.Clone();
            scene.Draw(2, 10, 2, 0, LabFocus.Art, 1, 2, 2);
            Assert.That(scene.Pixels.SequenceEqual(baseline), Is.False);
            scene.Draw(2, 0, 0, 0, LabFocus.Coding, 1, 2, 2);
            Assert.That(scene.Pixels.SequenceEqual(baseline), Is.False);
            scene.Draw(2, 0, 0, 0, LabFocus.Art, 1, 0, 2);
            Assert.That(scene.Pixels.SequenceEqual(baseline), Is.False);
        }
    }
}
