using System;
using IdleAGI.Core.Content;
using IdleAGI.Core.Persistence;
using IdleAGI.Core.State;
using NUnit.Framework;

namespace IdleAGI.Core.Tests
{
    public class SaveMapperTests
    {
        private readonly ContentCatalog _content = PrototypeContent.Create();

        [Test]
        public void RoundTrip_PreservesState()
        {
            var state = new GameState { Compute = 123.5, Research = 42, LifetimeCompute = 9999, TotalTaps = 77, PlaySeconds = 300 };
            state.SetOwned("hw.pocket_calculator", 12);
            state.SetOwned("rs.grad_student", 3);

            GameState loaded = SaveMapper.FromSaveData(SaveMapper.ToSaveData(state, DateTime.UtcNow), _content);

            Assert.That(loaded.Compute, Is.EqualTo(123.5));
            Assert.That(loaded.Research, Is.EqualTo(42));
            Assert.That(loaded.LifetimeCompute, Is.EqualTo(9999));
            Assert.That(loaded.TotalTaps, Is.EqualTo(77));
            Assert.That(loaded.PlaySeconds, Is.EqualTo(300));
            Assert.That(loaded.GetOwned("hw.pocket_calculator"), Is.EqualTo(12));
            Assert.That(loaded.GetOwned("rs.grad_student"), Is.EqualTo(3));
        }

        [Test]
        public void Load_DropsUnknownGeneratorsAndBadCounts()
        {
            var data = new SaveData
            {
                Owned = new[]
                {
                    new OwnedEntry { Id = "hw.removed_thing", Count = 5 },
                    new OwnedEntry { Id = "hw.beige_desktop", Count = -3 },
                    null,
                    new OwnedEntry { Id = "hw.pocket_calculator", Count = 2 },
                },
            };

            GameState loaded = SaveMapper.FromSaveData(data, _content);

            Assert.That(loaded.Owned.Count, Is.EqualTo(1));
            Assert.That(loaded.GetOwned("hw.pocket_calculator"), Is.EqualTo(2));
        }

        [Test]
        public void Load_ClampsCorruptNumbers()
        {
            var data = new SaveData { Compute = double.NaN, Research = -10, LifetimeCompute = double.PositiveInfinity };

            GameState loaded = SaveMapper.FromSaveData(data, _content);

            Assert.That(loaded.Compute, Is.EqualTo(0));
            Assert.That(loaded.Research, Is.EqualTo(0));
            Assert.That(loaded.LifetimeCompute, Is.EqualTo(0));
        }

        [Test]
        public void Load_RejectsSavesFromNewerBuilds()
        {
            var data = new SaveData { Version = SaveData.CurrentVersion + 1 };

            Assert.Throws<NotSupportedException>(() => SaveMapper.FromSaveData(data, _content));
        }

        [Test]
        public void SecondsSinceSave_IsNeverNegative()
        {
            DateTime now = DateTime.UtcNow;
            SaveData future = SaveMapper.ToSaveData(new GameState(), now.AddHours(1));
            SaveData past = SaveMapper.ToSaveData(new GameState(), now.AddMinutes(-10));

            Assert.That(SaveMapper.SecondsSinceSave(future, now), Is.EqualTo(0));
            Assert.That(SaveMapper.SecondsSinceSave(past, now), Is.EqualTo(600).Within(1e-6));
        }
    }
}
