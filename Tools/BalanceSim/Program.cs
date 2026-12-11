using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using IdleAGI.Core.Content;

namespace IdleAGI.BalanceSim
{
    public static class Program
    {
        public static int Main(string[] args)
        {
            BalanceConfig balance = BalanceConfig.CreateDefault();
            string profileFilter = null;
            string reportPath = null;

            for (int i = 0; i < args.Length; i++)
            {
                string value = i + 1 < args.Length ? args[i + 1] : null;
                switch (args[i])
                {
                    case "--k":
                        balance.IntelligenceScale = double.Parse(value, CultureInfo.InvariantCulture);
                        i++;
                        break;
                    case "--growth":
                        balance.CostGrowth = double.Parse(value, CultureInfo.InvariantCulture);
                        i++;
                        break;
                    case "--tap":
                        balance.BaseComputePerTap = double.Parse(value, CultureInfo.InvariantCulture);
                        i++;
                        break;
                    case "--investor-base":
                        balance.InvestorBasePerSecond = double.Parse(value, CultureInfo.InvariantCulture);
                        i++;
                        break;
                    case "--investor-growth":
                        balance.InvestorGrowthPerIntelligence = double.Parse(value, CultureInfo.InvariantCulture);
                        i++;
                        break;
                    case "--rival":
                        balance.RivalMode = value == "debuff" ? RivalMode.Debuff : RivalMode.CatchUp;
                        i++;
                        break;
                    case "--profile":
                        profileFilter = value;
                        i++;
                        break;
                    case "--report":
                        reportPath = value;
                        i++;
                        break;
                    default:
                        Console.Error.WriteLine("Unknown argument: " + args[i]);
                        Console.Error.WriteLine("Usage: [--k 2.5] [--growth 1.15] [--tap 1] [--investor-base 1] [--investor-growth 1.4] [--rival catchup|debuff] [--profile active|engaged|casual] [--report path.md]");
                        return 1;
                }
            }

            var runs = new List<SimulationRun>();
            foreach (PlayerProfile profile in PlayerProfile.All().Where(p => profileFilter == null || p.Name == profileFilter))
            {
                var run = new SimulationRun(profile, balance);
                run.Run();
                runs.Add(run);
            }

            string report = Report.Build(balance, runs);
            if (reportPath != null)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(reportPath)));
                File.WriteAllText(reportPath, report);
                Console.WriteLine("Report written to " + reportPath);
            }
            else
            {
                Console.WriteLine(report);
            }

            return 0;
        }
    }
}
