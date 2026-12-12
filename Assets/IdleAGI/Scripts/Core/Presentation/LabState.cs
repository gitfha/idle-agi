using IdleAGI.Core.Content;
using IdleAGI.Core.Simulation;

namespace IdleAGI.Core.Presentation
{
    public enum LabFocus { Balanced, Art, Writing, Coding }

    [System.Flags]
    public enum LabEquipment { None = 0, Calculator = 1, Desktop = 2, Perceptron = 4, Gpu = 8, Rig = 16, Rack = 32, Pod = 64 }

    public readonly struct LabState
    {
        private LabState(int era, int hardware, int staff, int discoveries, LabFocus focus, LabEquipment equipment)
        {
            Era = era;
            Hardware = hardware;
            Staff = staff;
            Discoveries = discoveries;
            Focus = focus;
            Equipment = equipment;
        }

        public LabEquipment Equipment { get; }
        public int Era { get; }
        public int Hardware { get; }
        public int Staff { get; }
        public int Discoveries { get; }
        public LabFocus Focus { get; }

        public static LabState Create(GameSimulation sim)
        {
            int hardware = 0, staff = 0;
            foreach (var generator in sim.Content.Generators)
            {
                if (generator.Track == GeneratorTrack.Hardware) hardware += sim.GetOwned(generator);
                else staff += sim.GetOwned(generator);
            }

            LabFocus focus = LabFocus.Balanced;
            int highest = 0;
            if (sim.IsRlActive)
            {
                foreach (var domain in sim.Content.Domains)
                {
                    if (!sim.IsDomainOpen(domain)) continue;
                    int weight = sim.GetFocusWeight(domain);
                    if (weight < highest) continue;
                    focus = weight == highest ? LabFocus.Balanced : domain.Id switch
                    {
                        "dom.vision_art" => LabFocus.Art,
                        "dom.writing" => LabFocus.Writing,
                        "dom.coding" => LabFocus.Coding,
                        _ => LabFocus.Balanced,
                    };
                    highest = weight;
                }
            }

            LabEquipment equipment = LabEquipment.None;
            if (sim.State.GetOwned("hw.pocket_calculator") > 0) equipment |= LabEquipment.Calculator;
            if (sim.State.GetOwned("hw.beige_desktop") > 0) equipment |= LabEquipment.Desktop;
            if (sim.State.GetOwned("hw.gaming_gpu") > 0) equipment |= LabEquipment.Gpu;
            if (sim.State.GetOwned("hw.gpu_rig") > 0) equipment |= LabEquipment.Rig;
            if (sim.State.GetOwned("hw.server_rack") > 0) equipment |= LabEquipment.Rack;
            if (sim.State.GetOwned("hw.tpu_pod") > 0) equipment |= LabEquipment.Pod;
            if (sim.State.HasUpgrade("bt.perceptron")) equipment |= LabEquipment.Perceptron;
            return new LabState(sim.CurrentEra, hardware, staff, sim.BreakthroughsOwned(), focus, equipment);
        }
    }
}
