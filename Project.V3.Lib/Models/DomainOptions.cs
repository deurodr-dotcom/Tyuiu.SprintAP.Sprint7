namespace Project.V3.Lib.Models;

/// <summary>Справочные значения предметной области.</summary>
public static class DomainOptions
{
    public static readonly IReadOnlyList<string> Positions = new[]
    {
        "Профессор",
        "Доцент",
        "Старший преподаватель",
        "Преподаватель",
        "Ассистент"
    };

    public static readonly IReadOnlyList<string> ControlTypes = new[]
    {
        "Экзамен",
        "Зачёт",
        "Дифференцированный зачёт",
        "Курсовая работа"
    };
}
