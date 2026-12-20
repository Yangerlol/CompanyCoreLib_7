namespace CompanyCoreLib;

public class Analytics
{
    public List<DateTime> PopularMonths(List<DateTime> dates)
    {
        int previousYear = DateTime.Now.Year - 1;

        return dates
            .Where(d => d.Year == previousYear)
            .GroupBy(d => new DateTime(d.Year, d.Month, 1, 0, 0, 0))
            .OrderByDescending(g => g.Count())
            .ThenBy(g => g.Key)
            .Select(g => g.Key)
            .ToList();
    }
}
