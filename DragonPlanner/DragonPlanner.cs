namespace DragonPlanner
{
    public static class DragonPlanner
    {
        public const int DragonCapacity = 5;
        public const int MaxPerClass = 2;

        public static readonly string[] ClassNames = { "swordsmen", "archers", "mages", "healers" };

        public static List<int[]> Plan(int swordsmen, int archers, int mages, int healers)
        {
            int[] remaining = { swordsmen, archers, mages, healers };
            if (remaining.Any(n => n < 0))
                throw new ArgumentException("Warrior counts cannot be negative.");

            var dragons = new List<int[]>();

            while (remaining.Sum() > 0)
            {
                var team = new int[ClassNames.Length];

                if (remaining.Sum() < DragonCapacity)
                {
                    Array.Copy(remaining, team, remaining.Length);
                    Array.Clear(remaining, 0, remaining.Length);
                    dragons.Add(team);
                    break;
                }

                int seats = DragonCapacity;

                for (int c = 0; c < ClassNames.Length && seats > 0; c++)
                {
                    if (remaining[c] > 0) { team[c]++; remaining[c]--; seats--; }
                }

                for (int c = 0; c < ClassNames.Length && seats > 0; c++)
                {
                    while (seats > 0 && remaining[c] > 0 && team[c] < MaxPerClass)
                    {
                        team[c]++; remaining[c]--; seats--;
                    }
                }

                dragons.Add(team);
            }

            return dragons;
        }

        public static string Format(List<int[]> dragons) =>
            string.Join(Environment.NewLine, dragons.Select((team, i) =>
                $"Dragon {i + 1}: " +
                string.Join(", ", team.Select((n, c) => $"{n} {ClassNames[c]}"))));
    }
}
