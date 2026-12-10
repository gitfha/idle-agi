using System;
using System.Collections.Generic;
using System.Linq;

namespace IdleAGI.Core.Content
{
    /// <summary>All static game content for a run, validated once on construction.</summary>
    public sealed class ContentCatalog
    {
        private readonly Dictionary<string, GeneratorDefinition> _generatorsById;

        public ContentCatalog(IEnumerable<GeneratorDefinition> generators, IEnumerable<EraDefinition> eras)
        {
            Generators = generators.ToList().AsReadOnly();
            Eras = eras.OrderBy(e => e.Index).ToList().AsReadOnly();
            _generatorsById = new Dictionary<string, GeneratorDefinition>(StringComparer.Ordinal);

            foreach (GeneratorDefinition generator in Generators)
            {
                if (_generatorsById.ContainsKey(generator.Id))
                {
                    throw new ArgumentException("Duplicate generator id: " + generator.Id);
                }

                if (generator.BaseCost <= 0d || generator.BaseOutputPerSecond <= 0d)
                {
                    throw new ArgumentException("Generator " + generator.Id + " needs a positive cost and output.");
                }

                _generatorsById.Add(generator.Id, generator);
            }

            if (Eras.Count == 0 || Eras[0].IntelligenceThreshold > 0d)
            {
                throw new ArgumentException("The first era must exist and start at Intelligence 0.");
            }

            for (int i = 0; i < Eras.Count; i++)
            {
                if (Eras[i].Index != i)
                {
                    throw new ArgumentException("Era indices must be contiguous from 0.");
                }

                if (i > 0 && Eras[i].IntelligenceThreshold <= Eras[i - 1].IntelligenceThreshold)
                {
                    throw new ArgumentException("Era thresholds must strictly increase.");
                }
            }

            foreach (GeneratorDefinition generator in Generators)
            {
                if (generator.Era < 0 || generator.Era >= Eras.Count)
                {
                    throw new ArgumentException("Generator " + generator.Id + " references unknown era " + generator.Era);
                }
            }
        }

        public IReadOnlyList<GeneratorDefinition> Generators { get; }

        public IReadOnlyList<EraDefinition> Eras { get; }

        public bool TryGetGenerator(string id, out GeneratorDefinition generator)
        {
            return _generatorsById.TryGetValue(id, out generator);
        }

        public GeneratorDefinition GetGenerator(string id)
        {
            if (!_generatorsById.TryGetValue(id, out GeneratorDefinition generator))
            {
                throw new KeyNotFoundException("Unknown generator id: " + id);
            }

            return generator;
        }
    }
}
