using IdleAGI.Core.Economy;

namespace IdleAGI.Core.Content
{
    /// <summary>
    /// Content for Milestone 1 (Prototype): 6 hardware tiers, 3 researchers and the first upgrades.
    /// Hardware numbers come from the GDD tables; since Design v2 hardware and researchers cost Funding.
    /// Researcher costs and outputs are not in the GDD: they are placeholders to be balanced.
    /// Display names avoid real brands (see the roadmap's naming rule); ids never change once
    /// shipped, which is why "Tensor Pod" keeps the id hw.tpu_pod.
    /// </summary>
    public static class PrototypeContent
    {
        public static ContentCatalog Create()
        {
            return new ContentCatalog(CreateGenerators(), CreateEras(), CreateUpgrades(), CreateFeatures(), CreateDomains(), CreatePaperOutcomes(), CreateStory(), RivalNames);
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

        /// <summary>The paper-drop table (GDD: arXiv drops). Mostly good, sometimes great, rarely bad.</summary>
        /// <summary>Generic rivals for rival events: no real company names.</summary>
        private static readonly string[] RivalNames =
        {
            "A rival lab",
            "A big tech giant",
            "A well-funded startup",
            "An open-weights collective",
        };

        // Story beats for Eras 0-2 (Design v2, section 8). Effects are modest; Risk choices come with Safety.
        private static StoryEventDefinition[] CreateStory()
        {
            return new[]
            {
                new StoryEventDefinition("story.noodles", "Co-founder",
                    "We're down to our last pack of instant noodles. An angel investor is in town on Friday. Pitch?",
                    StoryTriggerKind.Intelligence, 3, null,
                    new StoryChoice("Pitch the investor", "They wrote the cheque on a napkin.", StoryEffect.Funding(240)),
                    new StoryChoice("Keep building", "Two all-nighters later, the model is faster.",
                        StoryEffect.Timed(new BuffDefinition("buff.story.focus", "All-nighter", BuffTarget.ComputeOutput, 2, 60)))),
                new StoryEventDefinition("story.blog", "Press",
                    "A tech blog calls our model \"surprisingly not terrible\". That's a compliment, right?",
                    StoryTriggerKind.Era, 1, null,
                    new StoryChoice("Share it everywhere", "Investors are calling back.",
                        StoryEffect.Timed(new BuffDefinition("buff.story.hype", "Hype", BuffTarget.Funding, 2, 60))),
                    new StoryChoice("Back to work", "Heads down. The training run speeds up.", StoryEffect.Compute(120))),
                new StoryEventDefinition("story.first_benchmark", "The board",
                    "Our model saturated its first benchmark! Press release, or a proper paper?",
                    StoryTriggerKind.BenchmarksSaturated, 1, null,
                    new StoryChoice("Press release", "Customers are signing up.", StoryEffect.Funding(300)),
                    new StoryChoice("Publish the paper", "Researchers want to work with us.", StoryEffect.Research(300))),
                new StoryEventDefinition("story.citations", "Research intern",
                    "I caught the model inventing citations. Should we spend the week fixing it before launch?",
                    StoryTriggerKind.Intelligence, 18, null,
                    new StoryChoice("Fix it first", "Slower launch, but the team learned a lot.",
                        StoryEffect.Funding(-60),
                        StoryEffect.Timed(new BuffDefinition("buff.story.careful", "Careful work", BuffTarget.Research, 1.5, 300))),
                    new StoryChoice("Ship anyway", "Launch day went fine. Probably.", StoryEffect.Funding(180))),
                new StoryEventDefinition("story.crunch", "The board",
                    "The big demo is next week. Do we crunch?",
                    StoryTriggerKind.Intelligence, 22, null,
                    new StoryChoice("Crunch week", "Everyone is tapping keyboards at 3 a.m. Overtime isn't cheap.",
                        StoryEffect.Timed(new BuffDefinition("buff.story.crunch", "Crunch", BuffTarget.Taps, 3, 60)),
                        StoryEffect.Funding(-120)),
                    new StoryChoice("No crunch", "A rested team does better research.",
                        StoryEffect.Timed(new BuffDefinition("buff.story.rested", "Rested team", BuffTarget.Research, 1.5, 300)))),
                new StoryEventDefinition("story.attention", "Research lead",
                    "A new architecture paper is everywhere. Attention might be all we need. Bet the lab on it?",
                    StoryTriggerKind.Era, 2, null,
                    new StoryChoice("All in", "The new models train much faster.",
                        StoryEffect.Timed(new BuffDefinition("buff.story.all_in", "All in", BuffTarget.ComputeOutput, 3, 60))),
                    new StoryChoice("Wait and see", "We studied it carefully first.", StoryEffect.Research(300))),
                new StoryEventDefinition("story.homework", "School board",
                    "Teachers say students use your model to write their homework. What will you do?",
                    StoryTriggerKind.DomainLevel, 1, "dom.writing",
                    new StoryChoice("Add a homework mode", "It explains instead of answering. Schools love it.",
                        StoryEffect.Research(-180),
                        StoryEffect.Timed(new BuffDefinition("buff.story.schools", "Schools on board", BuffTarget.Funding, 1.5, 300))),
                    new StoryChoice("Not our problem", "Sign-ups spike during exam season.", StoryEffect.Funding(240))),
                new StoryEventDefinition("story.dogfood", "Engineering lead",
                    "The model now fixes bugs in our own code. Use it inside the lab, or sell it?",
                    StoryTriggerKind.DomainLevel, 1, "dom.coding",
                    new StoryChoice("Use it in the lab", "Our researchers ship twice as fast.",
                        StoryEffect.Timed(new BuffDefinition("buff.story.dogfood", "Model in the loop", BuffTarget.Research, 2, 300))),
                    new StoryChoice("Sell it", "Developers pay well for it.", StoryEffect.Funding(300))),
            };
        }

        private static PaperOutcomeDefinition[] CreatePaperOutcomes()
        {
            return new[]
            {
                new PaperOutcomeDefinition("paper.scaling_insight", "Scaling Insight", PaperOutcomeKind.Buff, 30,
                    new BuffDefinition("buff.scaling_insight", "Scaling Insight", BuffTarget.ComputeOutput, 3, 30)),
                new PaperOutcomeDefinition("paper.viral_demo", "Viral Demo", PaperOutcomeKind.FundingLump, 25, seconds: 120),
                new PaperOutcomeDefinition("paper.clever_trick", "Clever Trick", PaperOutcomeKind.ResearchLump, 15, seconds: 120),
                new PaperOutcomeDefinition("paper.training_frenzy", "Training Frenzy", PaperOutcomeKind.Buff, 15,
                    new BuffDefinition("buff.training_frenzy", "Training Frenzy", BuffTarget.Taps, 7, 15)),
                new PaperOutcomeDefinition("paper.lucky_seed", "Lucky Seed", PaperOutcomeKind.ComputeLump, 10, seconds: 600, bankShare: 0.15),
                new PaperOutcomeDefinition("paper.ai_winter", "AI Winter", PaperOutcomeKind.Buff, 5,
                    new BuffDefinition("buff.ai_winter", "AI Winter", BuffTarget.Funding, 0.5, 30)),
            };
        }

        /// <summary>
        /// Benchmark domains (Design v2, section 4), in radar order. Benchmark names are generic on purpose
        /// (no real benchmark or product names). Ladder steps are shared so domains differ by aptitude.
        /// Ids are stored in saves once RL exists: never rename them.
        /// </summary>
        private static DomainDefinition[] CreateDomains()
        {
            return new[]
            {
                new DomainDefinition("dom.vision_art", "Vision & Art", "Art", 1, 1.0, DomainEffectKind.FundingBoost, 0.2, "Image product",
                    Ladder("Digit Recognition", "Object Recognition", "Image Captioning", "Image Generation", "Photorealism")),
                new DomainDefinition("dom.writing", "Writing", "Writing", 2, 1.2, DomainEffectKind.FundingBoost, 0.4, "Chat product",
                    Ladder("Sentence Completion", "Reading Comprehension", "Essay Writing", "Expert Exams", "Novel Writing")),
                new DomainDefinition("dom.coding", "Coding", "Coding", 2, 0.9, DomainEffectKind.ResearchBoost, 0.25, "Coding assistant",
                    Ladder("Autocomplete", "Small Functions", "Contest Problems", "Real Bug Fixes", "Whole Projects")),
                new DomainDefinition("dom.maths", "Maths", "Maths", 3, 0.7, DomainEffectKind.ResearchBoost, 0.15, "Maths assistant",
                    Ladder("Grade-School Maths", "High-School Contests", "Olympiad Problems", "Research Proofs", "Open Problems")),
                new DomainDefinition("dom.science", "Science", "Science", 3, 0.6, DomainEffectKind.ResearchBoost, 0.15, "Science assistant",
                    Ladder("Science Quiz", "Graduate Questions", "Lab Protocols", "Paper Replication", "New Discoveries")),
                new DomainDefinition("dom.agents", "Agents", "Agents", 4, 0.5, DomainEffectKind.FundingBoost, 0.5, "Automation",
                    Ladder("Web Tasks", "Office Tasks", "Multi-Day Projects", "Run a Business", "Autonomous Research")),
            };
        }

        // Capability needed to saturate each rung: 4, 10, 20, 35, 55.
        private static BenchmarkDefinition[] Ladder(params string[] names)
        {
            double[] steps = { 4, 10, 20, 35, 55 };
            var ladder = new BenchmarkDefinition[names.Length];
            for (int i = 0; i < names.Length; i++)
            {
                ladder[i] = new BenchmarkDefinition(names[i], steps[i]);
            }

            return ladder;
        }

        /// <summary>
        /// When each system opens (Design v2, section 9), in order. Only the next locked one is teased.
        /// </summary>
        private static FeatureDefinition[] CreateFeatures()
        {
            return new[]
            {
                new FeatureDefinition(Feature.UpgradesTab, FeatureUnlockKind.TotalTaps, 5,
                    "Investors noticed your model! Spend Funding on hardware in Upgrades."),
                new FeatureDefinition(Feature.ResearchSection, FeatureUnlockKind.Intelligence, 8,
                    "Hire researchers in Upgrades: their ideas unlock new techniques."),
                new FeatureDefinition(Feature.ArchiveTab, FeatureUnlockKind.BreakthroughsOwned, 1,
                    "Eureka! Your first breakthrough. Its card is kept in the Archive."),
                new FeatureDefinition(Feature.BulkBuy, FeatureUnlockKind.HardwareOwned, 10,
                    "Buy in bulk: x10 and Max are now available."),
                new FeatureDefinition(Feature.BenchmarksTab, FeatureUnlockKind.Era, 1,
                    "Benchmarks open: see all your resources at a glance."),
                new FeatureDefinition(Feature.PaperDrops, FeatureUnlockKind.Era, 1,
                    "Papers are coming out! Tap a floating paper before it is gone."),
                new FeatureDefinition(Feature.TrainingTab, FeatureUnlockKind.Era, 2,
                    "Training opens: RL now uses part of your compute. Choose a focus, and rate answers to train Writing."),
                new FeatureDefinition(Feature.SafetySection, FeatureUnlockKind.Era, 3,
                    "Safety research is now available in Upgrades."),
            };
        }

        /// <summary>
        /// Hardware upgrades cost Compute and unlock at owned-count thresholds (1, 10, 25), each doubling one tier.
        /// Technique upgrades cost Research ("ideas") and are the GDD's named techniques.
        /// Ids are stored in saves: never rename them.
        /// </summary>
        private static UpgradeDefinition[] CreateUpgrades()
        {
            return new[]
            {
                // Pocket Calculator (base 15)
                Tier("up.lookup_tables", "Lookup Tables", "Precompute answers once and just look them up: trading memory for speed.", "hw.pocket_calculator", 1, 15),
                Tier("up.batch_processing", "Batch Processing", "Feed many examples through at once instead of one by one.", "hw.pocket_calculator", 10, 15),
                Tier("up.fixed_point_math", "Fixed-Point Math", "Cheap integer arithmetic stands in for slow floating point.", "hw.pocket_calculator", 25, 15),

                // Beige Desktop (base 100)
                Tier("up.overclocking", "Overclocking", "Run the chip faster than it is rated for, and hope the fan keeps up.", "hw.beige_desktop", 1, 100),
                Tier("up.ram_upgrade", "RAM Upgrade", "More memory means bigger batches and fewer trips to the disk.", "hw.beige_desktop", 10, 100),
                Tier("up.vectorized_loops", "Vectorized Loops", "One instruction processes several numbers at once (SIMD).", "hw.beige_desktop", 25, 100),

                // Gaming GPU (base 1,100)
                Tier("up.parallel_kernels", "Parallel Kernels", "Thousands of tiny cores each compute one piece of a matrix product.", "hw.gaming_gpu", 1, 1_100),
                Tier("up.memory_coalescing", "Memory Coalescing", "Neighbouring threads read neighbouring memory, so loads merge into one.", "hw.gaming_gpu", 10, 1_100),
                Tier("up.shared_memory_tiling", "Shared Memory Tiling", "Load a tile of the matrix into fast on-chip memory and reuse it many times.", "hw.gaming_gpu", 25, 1_100),

                // GPU Rig (base 12,000)
                Tier("up.data_parallelism", "Data Parallelism", "Every card trains a copy of the model on different data, then they average gradients.", "hw.gpu_rig", 1, 12_000),
                Tier("up.gradient_checkpointing", "Gradient Checkpointing", "Forget some activations and recompute them later, fitting bigger models in memory.", "hw.gpu_rig", 10, 12_000),
                Tier("up.gradient_accumulation", "Gradient Accumulation", "Add up gradients over several small batches to act like one huge batch.", "hw.gpu_rig", 25, 12_000),

                // Server Rack (base 130,000)
                Tier("up.model_parallelism", "Model Parallelism", "Split one model too big for any single chip across many of them.", "hw.server_rack", 1, 130_000),
                Tier("up.fast_interconnects", "Fast Interconnects", "Dedicated links let chips swap data far faster than the normal bus.", "hw.server_rack", 10, 130_000),
                Tier("up.pipeline_parallelism", "Pipeline Parallelism", "Each machine runs a few layers and passes the result along, like an assembly line.", "hw.server_rack", 25, 130_000),

                // Tensor Pod (base 1,400,000)
                Tier("up.systolic_arrays", "Systolic Arrays", "A grid of multipliers that pumps data through like a heartbeat.", "hw.tpu_pod", 1, 1_400_000),
                Tier("up.compiler_fusion", "Compiler Fusion", "The compiler merges many small operations into one, skipping round trips to memory.", "hw.tpu_pod", 10, 1_400_000),
                Tier("up.liquid_cooling", "Liquid Cooling", "Water carries heat away so the chips can run flat out all day.", "hw.tpu_pod", 25, 1_400_000),

                // Techniques (Research)
                new UpgradeDefinition("up.backpropagation", "Backpropagation", "Send the error backwards through the network to learn how to fix every weight.",
                    Currency.Research, 15, UnlockCondition.Owned("rs.grad_student", 1), UpgradeEffect.Taps(2)),
                new UpgradeDefinition("up.data_pipeline", "Data Pipeline", "Prepare the next batch while the current one trains, so the hardware never waits.",
                    Currency.Research, 60, UnlockCondition.Owned("rs.grad_student", 3), UpgradeEffect.TapShare(0.02)),
                new UpgradeDefinition("up.peer_review", "Peer Review", "Other researchers find the bugs in your ideas before reality does.",
                    Currency.Research, 150, UnlockCondition.Owned("rs.grad_student", 5), UpgradeEffect.Generator("rs.grad_student", 2)),
                new UpgradeDefinition("up.mixed_precision", "Mixed Precision", "Do most math in 16-bit numbers and keep 32 bits only where it matters.",
                    Currency.Research, 400, UnlockCondition.Era(1), UpgradeEffect.AllOf(GeneratorTrack.Hardware, 1.5)),
                new UpgradeDefinition("up.gpu_programming", "GPU Programming", "Write general-purpose code for graphics chips, not just games.",
                    Currency.Research, 1_500, UnlockCondition.Owned("hw.gaming_gpu", 1), UpgradeEffect.Generator("hw.gaming_gpu", 2), UpgradeEffect.Generator("hw.gpu_rig", 2)),
                new UpgradeDefinition("up.lab_mentorship", "Lab Mentorship", "Postdocs teach grad students the tricks that never make it into papers.",
                    Currency.Research, 4_000, UnlockCondition.Owned("rs.postdoc", 3), UpgradeEffect.AllOf(GeneratorTrack.Researcher, 2)),
                new UpgradeDefinition("up.matrix_units", "Matrix Units", "Hardware blocks that multiply whole small matrices in a single step.",
                    Currency.Research, 15_000, UnlockCondition.Owned("hw.gpu_rig", 1), UpgradeEffect.Generator("hw.gpu_rig", 2), UpgradeEffect.Generator("hw.server_rack", 2)),
                new UpgradeDefinition("up.flash_attention", "FlashAttention", "Compute attention in tiles that fit on-chip, never writing the huge matrix to memory.",
                    Currency.Research, 150_000, UnlockCondition.Owned("hw.server_rack", 1), UpgradeEffect.Generator("hw.server_rack", 2), UpgradeEffect.Generator("hw.tpu_pod", 2)),

                // Breakthroughs (GDD: "Eras and breakthroughs"): each era's short tech tree, bought with Research
                // in a fixed order. Backpropagation and FlashAttention are technique upgrades above, so Era 0
                // uses Universal Approximation and LSTM instead.
                Breakthrough("bt.perceptron", "Perceptron", 0, "1958",
                    "A machine that learns to sort inputs by adjusting its weights: the first artificial neuron that learned.",
                    25, null, UpgradeEffect.Taps(2)),
                Breakthrough("bt.universal_approximation", "Universal Approximation", 0, "1989",
                    "A proof that one hidden layer of neurons can approximate almost any function, given enough of them.",
                    150, "bt.perceptron", UpgradeEffect.AllOf(GeneratorTrack.Hardware, 2)),
                Breakthrough("bt.convolutional_nets", "Convolutional Nets", 0, "1989",
                    "Networks that scan images in small patches. Early versions read handwritten postcodes.",
                    600, "bt.universal_approximation", UpgradeEffect.Generator("hw.beige_desktop", 3)),
                Breakthrough("bt.lstm", "Long Short-Term Memory", 0, "1997",
                    "A network with a memory cell that keeps information over long sequences, like a sentence.",
                    2_500, "bt.convolutional_nets", UpgradeEffect.AllOf(GeneratorTrack.Researcher, 2)),

                Breakthrough("bt.alexnet", "AlexNet", 1, "2012",
                    "A deep network trained on two gaming graphics cards crushed an image contest. Deep learning took off overnight.",
                    25_000, null, UpgradeEffect.Generator("hw.gaming_gpu", 4)),
                Breakthrough("bt.word_embeddings", "Word Embeddings", 1, "2013",
                    "Words become points in space, where similar meanings sit close together.",
                    150_000, "bt.alexnet", UpgradeEffect.AllOf(GeneratorTrack.Researcher, 2)),
                Breakthrough("bt.residual_networks", "Residual Networks", 1, "2015",
                    "Shortcut connections let networks grow hundreds of layers deep.",
                    1_000_000, "bt.word_embeddings", UpgradeEffect.Intelligence(1.05)),
                Breakthrough("bt.superhuman_go", "Superhuman Go", 1, "2016",
                    "A system learned Go well enough to beat a world champion, with moves experts called creative.",
                    5_000_000, "bt.residual_networks", UpgradeEffect.PaperFrequency(2)),

                Breakthrough("bt.transformer", "Attention Is All You Need", 2, "2017",
                    "The transformer: every word looks at every other word. Nearly every modern language model is built on it.",
                    100_000_000, null, UpgradeEffect.AllOf(GeneratorTrack.Hardware, 3)),
                Breakthrough("bt.pretraining", "Pretraining", 2, "2018",
                    "Read a huge amount of text first, specialise later.",
                    1_000_000_000, "bt.transformer", UpgradeEffect.AllOf(GeneratorTrack.Researcher, 2)),
                Breakthrough("bt.scaling_laws", "Scaling Laws", 2, "2020",
                    "Performance improves predictably with more compute, data and parameters. Labs started betting on size.",
                    5_000_000_000, "bt.pretraining", UpgradeEffect.Intelligence(1.1), UpgradeEffect.AllOf(GeneratorTrack.Hardware, 2)),
                Breakthrough("bt.protein_folding", "Protein Folding", 2, "2020",
                    "Predicting a protein's shape from its sequence: a 50-year-old biology problem, largely cracked.",
                    50_000_000_000, "bt.scaling_laws", UpgradeEffect.Intelligence(1.05)),
            };
        }

        private static UpgradeDefinition Breakthrough(string id, string name, int era, string year, string text, double cost, string requires, params UpgradeEffect[] effects)
        {
            return UpgradeDefinition.CreateBreakthrough(id, name, new BreakthroughCard(era, BreakthroughTag.Real, year, text), cost, requires, effects);
        }

        /// <summary>A hardware upgrade that doubles one tier. Price scales with the tier's base cost and the threshold.</summary>
        private static UpgradeDefinition Tier(string id, string name, string concept, string generatorId, int ownedThreshold, double baseCost)
        {
            double multiplier = ownedThreshold >= 25 ? 250 : ownedThreshold >= 10 ? 40 : 10;
            return new UpgradeDefinition(id, name, concept, Currency.Compute, baseCost * multiplier,
                UnlockCondition.Owned(generatorId, ownedThreshold), UpgradeEffect.Generator(generatorId, 2));
        }

        private static GeneratorDefinition Hardware(string id, string name, string flavor, int era, double cost, double output)
        {
            return new GeneratorDefinition(id, name, flavor, GeneratorTrack.Hardware, era, Currency.Funding, cost, Currency.Compute, output);
        }

        private static GeneratorDefinition Researcher(string id, string name, string flavor, int era, double cost, double output)
        {
            return new GeneratorDefinition(id, name, flavor, GeneratorTrack.Researcher, era, Currency.Funding, cost, Currency.Research, output);
        }
    }
}
