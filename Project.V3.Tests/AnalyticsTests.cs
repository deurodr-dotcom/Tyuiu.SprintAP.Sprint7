using Project.V3.Lib.Analytics;
using Project.V3.Lib.Services;

namespace Project.V3.Tests;

[TestClass]
public sealed class AnalyticsTests
{
    [TestMethod]
    public void NumericStatistics_CalculatesCountSumAverageMinMax()
    {
        var statistics = NumericStatistics.Calculate(new double[] { 10, 20, 30, 40 });

        Assert.AreEqual(4, statistics.Count);
        Assert.AreEqual(100, statistics.Sum, 0.001);
        Assert.AreEqual(25, statistics.Average, 0.001);
        Assert.AreEqual(10, statistics.Min, 0.001);
        Assert.AreEqual(40, statistics.Max, 0.001);
    }

    [TestMethod]
    public void NumericStatistics_EmptyInputReturnsZeros()
    {
        var statistics = NumericStatistics.Calculate(Array.Empty<double>());

        Assert.AreEqual(0, statistics.Count);
        Assert.AreEqual(0, statistics.Sum, 0.001);
        Assert.AreEqual(0, statistics.Average, 0.001);
        Assert.AreEqual(0, statistics.Min, 0.001);
        Assert.AreEqual(0, statistics.Max, 0.001);
    }

    [TestMethod]
    public void UniversityStatistics_CalculatesDemoSet()
    {
        var statistics = UniversityStatistics.Calculate(DemoDataFactory.Create());

        Assert.AreEqual(13, statistics.TeacherCount);
        Assert.AreEqual(8, statistics.SubjectCount);
        Assert.AreEqual(4, statistics.DepartmentCount);
        Assert.AreEqual(8, statistics.RoomCount);
        Assert.AreEqual(0, statistics.TeacherWithoutDepartmentCount);
        Assert.AreEqual(0, statistics.DepartmentsWithoutHeadCount);

        Assert.AreEqual(8, statistics.SubjectHours.Count);
        Assert.AreEqual(882, statistics.SubjectHours.Sum, 0.001);
        Assert.AreEqual(110.25, statistics.SubjectHours.Average, 0.001);
        Assert.AreEqual(72, statistics.SubjectHours.Min, 0.001);
        Assert.AreEqual(180, statistics.SubjectHours.Max, 0.001);

        Assert.AreEqual(200, statistics.RoomCapacity.Sum, 0.001);
        Assert.AreEqual(25, statistics.RoomCapacity.Average, 0.001);
        Assert.AreEqual(18, statistics.RoomCapacity.Min, 0.001);
        Assert.AreEqual(32, statistics.RoomCapacity.Max, 0.001);
    }

    [TestMethod]
    public void BuildChartSeries_TeachersByDepartment_IsSortedDescending()
    {
        var series = UniversityAnalytics.BuildChartSeries(
            DemoDataFactory.Create(),
            ChartMetric.TeachersByDepartment);

        Assert.AreEqual(4, series.Count);
        Assert.AreEqual("Кафедра кибернетических систем", series[0].Label);
        Assert.AreEqual(6, series[0].Value, 0.001);
    }

    [TestMethod]
    public void BuildChartSeries_SubjectHours_StartsWithLargestSubject()
    {
        var series = UniversityAnalytics.BuildChartSeries(
            DemoDataFactory.Create(),
            ChartMetric.SubjectHours);

        Assert.AreEqual(8, series.Count);
        Assert.AreEqual("Математический анализ", series[0].Label);
        Assert.AreEqual(180, series[0].Value, 0.001);
    }

    [TestMethod]
    public void BuildChartSeries_TeachersByPosition_GroupsPositions()
    {
        var series = UniversityAnalytics.BuildChartSeries(
            DemoDataFactory.Create(),
            ChartMetric.TeachersByPosition);

        Assert.AreEqual(4, series.Single(point => point.Label == "Профессор").Value, 0.001);
        Assert.AreEqual(4, series.Single(point => point.Label == "Доцент").Value, 0.001);
    }

    [TestMethod]
    public void BuildChartSeries_RoomCapacity_ContainsAllRooms()
    {
        var series = UniversityAnalytics.BuildChartSeries(
            DemoDataFactory.Create(),
            ChartMetric.RoomCapacity);

        Assert.AreEqual(8, series.Count);
        Assert.AreEqual(32, series[0].Value, 0.001);
        StringAssert.Contains(series[0].Label, "112");
    }
}
