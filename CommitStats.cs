static class CommitStats
{
    // Условие: README.md, пункт 3.
    public static Dictionary<string, int> ByAuthor(List<Commit> commits)
    {
        Dictionary<string, int> counts = new Dictionary<string, int>();
        foreach (Commit commit in commits)
        {
            if (counts.ContainsKey(commit.Author))
                counts[commit.Author]++;
            else
                counts[commit.Author] = 1;
        }
        return counts;
    }

    // Условие: README.md, пункт 4.
    public static int BusiestHour(List<Commit> commits)
    {
        int bestHour = -1;
        int bestCount = 0;
        for (int hour = 0; hour <= 23; hour++)
        {
            int count = 0;
            foreach (Commit commit in commits)
            {
                if (commit.Hour == hour)
                    count++;
            }
            if (count > bestCount)
            {
                bestCount = count;
                bestHour = hour;
            }
        }
        return bestHour;
    }
}
