using CompanyCoreLib;

namespace CompanyCoreLib.Tests;

[TestClass]
public class AnalyticsTests
{
    private static Analytics? _service;

    [ClassInitialize]
    public static void Setup(TestContext context) => _service = new Analytics();

    [ClassCleanup]
    public static void Teardown() => _service = null;

    [TestMethod]
    public void PopularMonths_FrequencySorting_ReturnsMostFrequentFirst()
    {
        var input = new List<DateTime>
        {
            new(2025, 12, 12, 14, 43, 0),
            new(2025, 12, 1, 15, 5, 0),
            new(2025, 11, 4, 9, 1, 0)
        };
        var expected = new List<DateTime> { new(2025, 12, 1), new(2025, 11, 1) };

        var result = _service!.PopularMonths(input);

        CollectionAssert.AreEqual(expected, result);
    }

    [TestMethod]
    public void PopularMonths_EqualCounts_ReturnsChronologicalOrder()
    {
        var input = new List<DateTime>
        {
            new(2025, 12, 10, 10, 0, 0),
            new(2025, 11, 11, 12, 30, 0)
        };
        var expected = new List<DateTime> { new(2025, 11, 1), new(2025, 12, 1) };

        var result = _service!.PopularMonths(input);

        CollectionAssert.AreEqual(expected, result);
    }

    [TestMethod]
    public void PopularMonths_MixedYears_FiltersOnlyPreviousYear()
    {
        var input = new List<DateTime>
        {
            new(2024, 12, 15, 11, 0, 0),
            new(2025, 5, 20, 14, 20, 0),
            new(2026, 1, 10, 9, 0, 0)
        };
        var expected = new List<DateTime> { new(2025, 5, 1) };

        var result = _service!.PopularMonths(input);

        CollectionAssert.AreEqual(expected, result);
    }

    [TestMethod]
    public void PopularMonths_EmptyInput_ReturnsEmptyList()
    {
        var result = _service!.PopularMonths(new List<DateTime>());

        Assert.IsEmpty(result);
    }

    [TestMethod]
    public void PopularMonths_NoMatchingYear_ReturnsEmptyList()
    {
        var input = new List<DateTime>
        {
            new(2026, 3, 14, 16, 0, 0),
            new(2023, 8, 1, 8, 15, 0)
        };

        var result = _service!.PopularMonths(input);

        Assert.IsEmpty(result);
    }
