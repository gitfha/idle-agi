using IdleAGI.Core.Content;
using IdleAGI.Core.Simulation;

namespace IdleAGI.Core.Presentation
{
    public enum LabFocus { Balanced, Art, Writing, Coding }

    public readonly struct LabState
    {
        private LabState(int era, int hardware, int staff, int discoveries, LabFocus focus)
        {
            Era = era;
            Hardware = hardware;
            Staff = staff;
            Discoveries = discoveries;
            Focus = focus;
        }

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

            return new LabState(sim.CurrentEra, hardware, staff, sim.BreakthroughsOwned(), focus);
        }
    }
}
