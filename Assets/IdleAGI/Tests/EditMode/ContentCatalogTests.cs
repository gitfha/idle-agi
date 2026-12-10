using System;
using IdleAGI.Core.Content;
using IdleAGI.Core.Economy;
using NUnit.Framework;

namespace IdleAGI.Core.Tests
{
    public class ContentCatalogTests
    {
        [Test]
        public void PrototypeContent_IsValid()
        {
            ContentCatalog content = PrototypeContent.Create();

            Assert.That(content.Eras.Count, Is.EqualTo(7));
            Assert.That(content.Generators.Count, Is.EqualTo(9));
        }

        [Test]
        public void DuplicateIds_AreRejected()
        {
            var a = new GeneratorDefinition("x", "A", "", GeneratorTrack.Hardware, 0, Currency.Compute, 1, Currency.Compute, 1);
            var b = new GeneratorDefinition("x", "B", "", GeneratorTrack.Hardware, 0, Currency.Compute, 1, Currency.Compute, 1);

            Assert.Throws<ArgumentException>(() => new ContentCatalog(new[] { a, b }, new[] { new EraDefinition(0, "E", 0) }));
        }

        [Test]
        public void UnknownEra_IsRejected()
        {
            var a = new GeneratorDefinition("x", "A", "", GeneratorTrack.Hardware, 3, Currency.Compute, 1, Currency.Compute, 1);

            Assert.Throws<ArgumentException>(() => new ContentCatalog(new[] { a }, new[] { new EraDefinition(0, "E", 0) }));
        }
    }
}
