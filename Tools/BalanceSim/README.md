# Balance simulator

Plays the real `IdleAGI.Core` rules with a greedy bot for three player profiles
(active 2 h sitting, engaged 10 sessions/day, casual 6 sessions/day, with real offline rules)
and reports when eras are reached, Intelligence over time and how much income comes from taps.
The bot catches every paper drop; active and engaged players rotate through Writing, Coding and Art (80% right)
at most every 5 minutes of play, casual players never. The report ends each profile with the benchmarks,
split into skill from RL and from practice (minigames).

```bash
# All profiles, report to the console
dotnet run -c Release --project Tools/BalanceSim

# Write the committed report
dotnet run -c Release --project Tools/BalanceSim -- --report docs/balance/REPORT.md

# Try other numbers without changing the game
dotnet run -c Release --project Tools/BalanceSim -- --k 3 --tap 2 --profile casual
```

Options: `--k` (Intelligence scale), `--growth` (cost growth per unit), `--tap` (compute per tap),
`--investor-base` and `--investor-growth` (investor income: base × growth^Intelligence $/s),
`--rival catchup|debuff` (which rival-event version runs), `--profile active|engaged|casual`, `--report <path>`.
The bot waits for the Upgrades tab and Research section to unlock before buying from them.
The bot answers every message with its first choice; during a rival event it puts all RL focus on the rival's domain
and, in the catch-up version, speeds up recovery. It tries a counter-launch if the challenge is still active after 5 minutes of play. Breakthroughs are bought like other
Research upgrades; each profile's report has a table of when each one was discovered.
