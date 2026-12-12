using IdleAGI.Core.Content;
using IdleAGI.Core.Economy;
using IdleAGI.Core.Numbers;
using IdleAGI.Core.Presentation;
using IdleAGI.Core.Simulation;
using NUnit.Framework;

namespace IdleAGI.Core.Tests
{
    public class PresentationTests
    {
        [Test]
        public void LabTracksStaffHardwareAndDiscoveries()
        {
            var sim = TestFactory.CreateSimulation();
            sim.State.SetOwned("hw.pocket_calculator", 3);
            sim.State.SetOwned("hw.beige_desktop", 2);
            sim.State.SetOwned("rs.grad_student", 1);
            sim.Grant(Currency.Research, 5);
            Assert.That(sim.TryBuyUpgrade(sim.Content.GetUpgrade("bt.perceptron")), Is.True);
            var lab = LabState.Create(sim);
            Assert.That(lab.Equipment, Is.EqualTo(LabEquipment.Calculator | LabEquipment.Desktop | LabEquipment.Perceptron));
            Assert.That(lab.Era, Is.Zero);
            Assert.That(lab.Hardware, Is.EqualTo(5));
            Assert.That(lab.Staff, Is.EqualTo(1));
            Assert.That(lab.Discoveries, Is.EqualTo(1));
            Assert.That(sim.State.Research, Is.Zero);
            Assert.That(sim.ComputePerTap, Is.EqualTo(2));
            var entries = BreakthroughText.Entries(sim);
            Assert.That(entries[0].IconId, Is.EqualTo("bt.perceptron"));
            Assert.That(entries[1].IconId, Is.Null);
        }

        [Test]
        public void LabShowsSpecificHardwareFromExistingSaves()
        {
            var sim = TestFactory.CreateSimulation();
            Assert.That(LabState.Create(sim).Equipment, Is.EqualTo(LabEquipment.None));
            sim.State.SetOwned("hw.pocket_calculator", 100);
            Assert.That(LabState.Create(sim).Equipment, Is.EqualTo(LabEquipment.Calculator));
            sim.State.SetOwned("hw.gaming_gpu", 1);
            sim.State.SetOwned("hw.gpu_rig", 1);
            sim.State.SetOwned("hw.server_rack", 1);
            sim.State.SetOwned("hw.tpu_pod", 1);
            var save = IdleAGI.Core.Persistence.SaveMapper.ToSaveData(sim.State, System.DateTime.UtcNow);
            var loaded = TestFactory.CreateSimulation(IdleAGI.Core.Persistence.SaveMapper.FromSaveData(save, sim.Content));
            Assert.That(LabState.Create(loaded).Equipment, Is.EqualTo(LabEquipment.Calculator | LabEquipment.Gpu
                | LabEquipment.Rig | LabEquipment.Rack | LabEquipment.Pod));
        }

        [Test]
        public void LabFocus_RequiresUniqueLeaderAndOpenDomain()
        {
            var sim = TestFactory.CreateSimulation();
            sim.Grant(Currency.Compute, sim.LifetimeComputeForIntelligence(26));
            sim.Content.TryGetDomain("dom.writing", out var writing);
            sim.Content.TryGetDomain("dom.coding", out var coding);
            sim.Content.TryGetDomain("dom.maths", out var maths);
            sim.SetFocusWeight(maths, 5);
            Assert.That(LabState.Create(sim).Focus, Is.EqualTo(LabFocus.Balanced));
            sim.SetFocusWeight(writing, 4);
            Assert.That(LabState.Create(sim).Focus, Is.EqualTo(LabFocus.Writing));
            Assert.That(TrainingRowState.Create(sim, writing).Benefit, Contains.Substring("Chat product"));
            Assert.That(TrainingRowState.Create(sim, maths).Benefit, Is.Empty);
            sim.SetFocusWeight(coding, 4);
            Assert.That(LabState.Create(sim).Focus, Is.EqualTo(LabFocus.Balanced));
            sim.SetFocusWeight(coding, 5);
            Assert.That(LabState.Create(sim).Focus, Is.EqualTo(LabFocus.Coding));
        }

        [Test]
        public void ShopPreview_IncludesBulkOutputBuffsAndEstimatedFundingWait()
        {
            var sim = TestFactory.CreateSimulation();
            var desktop = sim.Content.GetGenerator("hw.beige_desktop");
            var row = GeneratorRowState.Create(sim, desktop, BuyMode.One, false);
            Assert.That(row.Preview, Is.EqualTo("+1 FLOP/s  ·  ~1m 25s"));
            sim.State.Funding = 100000;
            sim.Buffs.Add(new BuffDefinition("test", "Boost", BuffTarget.ComputeOutput, 2, 60));
            row = GeneratorRowState.Create(sim, desktop, BuyMode.Ten, false);
            Assert.That(row.Preview, Is.EqualTo("+20 FLOP/s"));
            Assert.That(GeneratorRowState.Create(sim, sim.Content.GetGenerator("hw.gaming_gpu"), BuyMode.One, false).Preview, Is.Empty);
        }

        [Test]
        public void CurrencyFormatter_UsesUnitPerCurrency()
        {
            Assert.That(CurrencyFormatter.Format(Currency.Compute, 1500), Is.EqualTo("1.50 kFLOP"));
            Assert.That(CurrencyFormatter.Format(Currency.Research, 1500), Is.EqualTo("1.50K RP"));
            Assert.That(CurrencyFormatter.FormatRate(Currency.Research, 2), Is.EqualTo("2 RP/s"));
        }

        [Test]
        public void Row_ForLockedGenerator_HidesDetails()
        {
            var sim = TestFactory.CreateSimulation();

            var row = GeneratorRowState.Create(sim, sim.Content.GetGenerator("hw.gaming_gpu"), BuyMode.One, false);

            Assert.That(row.IsLocked, Is.True);
            Assert.That(row.Title, Is.EqualTo("???"));
            Assert.That(row.Detail, Is.EqualTo("Unlocks in Deep Learning Spark"));
            Assert.That(row.CanBuy, Is.False);
        }

        [Test]
        public void Row_ShowsOutputEachBeforeFirstPurchase()
        {
            var sim = TestFactory.CreateSimulation();

            var row = GeneratorRowState.Create(sim, sim.Content.GetGenerator("hw.beige_desktop"), BuyMode.One, false);

            Assert.That(row.IsLocked, Is.False);
            Assert.That(row.Title, Is.EqualTo("Beige Desktop"));
            Assert.That(row.Detail, Is.EqualTo("1 FLOP/s each"));
            Assert.That(row.BuyLabel, Is.EqualTo("Buy 1"));
            Assert.That(row.CostLabel, Is.EqualTo("$100"));
            Assert.That(row.CanBuy, Is.False);
        }

        [Test]
        public void Row_ShowsOwnedTotalsAndAffordability()
        {
            var sim = TestFactory.CreateSimulation();
            GeneratorDefinition desktop = sim.Content.GetGenerator("hw.beige_desktop");
            sim.State.SetOwned(desktop.Id, 3);
            sim.State.Funding = 1e6;

            var row = GeneratorRowState.Create(sim, desktop, BuyMode.Ten, false);

            Assert.That(row.Detail, Is.EqualTo("Owned 3 · 3 FLOP/s"));
            Assert.That(row.BuyLabel, Is.EqualTo("Buy 10"));
            Assert.That(row.BuyAmount, Is.EqualTo(10));
            Assert.That(row.CanBuy, Is.True);
        }

        [Test]
        public void Grant_AddsCurrencyAndCountsTowardLifetime()
        {
            var sim = TestFactory.CreateSimulation();

            sim.Grant(Currency.Compute, 500);
            sim.Grant(Currency.Research, 20);

            Assert.That(sim.State.Compute, Is.EqualTo(500));
            Assert.That(sim.State.LifetimeCompute, Is.EqualTo(500));
            Assert.That(sim.State.Research, Is.EqualTo(20));
        }
    }
}
