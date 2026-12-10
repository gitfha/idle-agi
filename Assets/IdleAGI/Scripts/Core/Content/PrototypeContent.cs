using IdleAGI.Core.Economy;

namespace IdleAGI.Core.Content
{
    /// <summary>
    /// Content for Milestone 1 (Prototype): 6 hardware tiers and 3 researchers.
    /// Hardware numbers come straight from the GDD tables. Researcher costs and outputs are
    /// not in the GDD yet: they are placeholders (paid in Compute) to be balanced.
    /// Display names avoid real brands (see the roadmap's naming rule); ids never change once
    /// shipped, which is why "Tensor Pod" keeps the id hw.tpu_pod.
    /// </summary>
    public static class PrototypeContent
    {
        public static ContentCatalog Create()
        {
            return new ContentCatalog(CreateGenerators(), CreateEras());
        }

        private static GeneratorDefinition[] CreateGenerators()
        {
            return new[]
            {
                Hardware("hw.pocket_calculator", "Pocket Calculator", "Hand-tuned weights, one at a time.", 0, 15, 0.1),
                Hardware("hw.beige_desktop", "Beige Desktop", "Runs backprop overnight. Loudly.", 0, 100, 1),
                Hardware("hw.gaming_gpu", "Gaming GPU", "Built for games, perfect for matrix math.", 1, 1_100, 8),
                Hardware("hw.gpu_rig", "GPU Rig", "Two cards, one dorm room, AlexNet vibes.", 1, 12_000, 47),
                Hardware("hw.server_rack", "Server Rack", "Now with fast interconnects and a real cooling bill.", 2, 130_000, 260),
                Hardware("hw.tpu_pod", "Tensor Pod", "Chips designed only for neural nets.", 2, 1_400_000, 1_400),

                Researcher("rs.grad_student", "Grad Student", "Paid in pizza and citations.", 0, 50, 0.2),
                Researcher("rs.postdoc", "Postdoc", "Has read every paper. Twice.", 1, 3_000, 2),
                Researcher("rs.research_engineer", "Research Engineer", "Makes the idea actually run.", 2, 200_000, 15),
            };
        }

        private static EraDefinition[] CreateEras()
        {
            return new[]
            {
                new EraDefinition(0, "Perceptron Garage", 0),
                new EraDefinition(1, "Deep Learning Spark", 10),
                new EraDefinition(2, "Transformer Era", 25),
                new EraDefinition(3, "Assistant Era", 45),
                new EraDefinition(4, "Agent Era", 70),
                new EraDefinition(5, "Takeoff", 100),
                new EraDefinition(6, "Superintelligence", 150),
            };
        }

        private static GeneratorDefinition Hardware(string id, string name, string flavor, int era, double cost, double output)
        {
            return new GeneratorDefinition(id, name, flavor, GeneratorTrack.Hardware, era, Currency.Compute, cost, Currency.Compute, output);
        }

        private static GeneratorDefinition Researcher(string id, string name, string flavor, int era, double cost, double output)
        {
            return new GeneratorDefinition(id, name, flavor, GeneratorTrack.Researcher, era, Currency.Compute, cost, Currency.Research, output);
        }
    }
}
