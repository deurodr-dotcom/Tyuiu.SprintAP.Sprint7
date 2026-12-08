namespace Project.V3.Lib.Models;

/// <summary>Кафедра университета.</summary>
public sealed record Department
{
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public int? HeadTeacherNumber { get; init; }
}
