using IdleAGI.Core.Content;
using IdleAGI.Core.Simulation;
using IdleAGI.Core.State;

namespace IdleAGI.Core.Tests
{
    internal static class TestFactory
    {
        public static GameSimulation CreateSimulation(GameState state = null)
        {
            return new GameSimulation(PrototypeContent.Create(), BalanceConfig.CreateDefault(), state);
        }
    }
}
