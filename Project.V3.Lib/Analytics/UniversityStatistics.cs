using Project.V3.Lib.Models;

namespace Project.V3.Lib.Analytics;

/// <summary>Числовые характеристики набора значений.</summary>
public sealed record NumericStatistics(int Count, double Sum, double Average, double Min, double Max)
{
    public static NumericStatistics Empty { get; } = new(0, 0, 0, 0, 0);

    public static NumericStatistics Calculate(IEnumerable<double> values)
    {
        ArgumentNullException.ThrowIfNull(values);

        var materialized = values.ToList();
        if (materialized.Count == 0)
        {
            return Empty;
        }

        return new NumericStatistics(
            materialized.Count,
            materialized.Sum(),
            materialized.Average(),
            materialized.Min(),
            materialized.Max());
    }
}

/// <summary>Сводная статистика по всем сущностям университета.</summary>
public sealed record UniversityStatistics(
    int TeacherCount,
    int SubjectCount,
    int DepartmentCount,
    int RoomCount,
    int TeacherWithoutDepartmentCount,
    int DepartmentsWithoutHeadCount,
    NumericStatistics SubjectHours,
    NumericStatistics RoomCapacity)
{
    public static UniversityStatistics Calculate(UniversityData data)
    {
        ArgumentNullException.ThrowIfNull(data);

        var departmentCodes = data.Departments
            .Select(department => department.Code)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var teachersWithoutDepartment = data.Teachers.Count(teacher =>
            string.IsNullOrWhiteSpace(teacher.DepartmentCode) ||
            !departmentCodes.Contains(teacher.DepartmentCode));
        var departmentsWithoutHead = data.Departments.Count(department =>
            department.HeadTeacherNumber is null);

        return new UniversityStatistics(
            data.Teachers.Count,
            data.Subjects.Count,
            data.Departments.Count,
            data.Rooms.Count,
            teachersWithoutDepartment,
            departmentsWithoutHead,
            NumericStatistics.Calculate(data.Subjects.Select(subject => (double)subject.Hours)),
            NumericStatistics.Calculate(data.Rooms.Select(room => (double)room.Capacity)));
    }
}

/// <summary>Тип диаграммы.</summary>
public enum ChartMetric
{
    TeachersByDepartment,
    SubjectHours,
    TeachersByPosition,
    RoomCapacity
}

/// <summary>Точка диаграммы «подпись — значение».</summary>
public sealed record ChartPoint(string Label, double Value);

public static class UniversityAnalytics
{
    public static IReadOnlyList<ChartPoint> BuildChartSeries(UniversityData data, ChartMetric metric)
    {
        ArgumentNullException.ThrowIfNull(data);

        return metric switch
        {
            ChartMetric.TeachersByDepartment => BuildTeachersByDepartment(data),
            ChartMetric.SubjectHours => BuildSubjectHours(data),
            ChartMetric.TeachersByPosition => BuildTeachersByPosition(data),
            ChartMetric.RoomCapacity => BuildRoomCapacity(data),
            _ => throw new ArgumentOutOfRangeException(nameof(metric), metric, "Неизвестный тип диаграммы.")
        };
    }

    private static IReadOnlyList<ChartPoint> BuildTeachersByDepartment(UniversityData data)
    {
        var departments = data.Departments.ToDictionary(
            department => department.Code,
            department => department.Name,
            StringComparer.OrdinalIgnoreCase);

        var points = data.Teachers
            .GroupBy(teacher => teacher.DepartmentCode, StringComparer.OrdinalIgnoreCase)
            .Select(group => new ChartPoint(
                departments.TryGetValue(group.Key, out var name) ? name : $"Без кафедры ({group.Key})",
                group.Count()));

        return Sort(points);
    }

    private static IReadOnlyList<ChartPoint> BuildSubjectHours(UniversityData data) =>
        Sort(data.Subjects.Select(subject => new ChartPoint(subject.Title, subject.Hours)));

    private static IReadOnlyList<ChartPoint> BuildTeachersByPosition(UniversityData data) =>
        Sort(data.Teachers
            .GroupBy(teacher => teacher.Position, StringComparer.OrdinalIgnoreCase)
            .Select(group => new ChartPoint(group.Key, group.Count())));

    private static IReadOnlyList<ChartPoint> BuildRoomCapacity(UniversityData data) =>
        Sort(data.Rooms.Select(room => new ChartPoint($"Ауд. {room.Number} ({room.Building})", room.Capacity)));

    private static IReadOnlyList<ChartPoint> Sort(IEnumerable<ChartPoint> points) =>
        points
            .Where(point => point.Value > 0)
            .OrderByDescending(point => point.Value)
            .ThenBy(point => point.Label, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
}
