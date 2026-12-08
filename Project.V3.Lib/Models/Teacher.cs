namespace Project.V3.Lib.Models;

/// <summary>Преподаватель университета.</summary>
public sealed record Teacher
{
    public int Number { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string Address { get; init; } = string.Empty;
    public string Position { get; init; } = string.Empty;
    public string DepartmentCode { get; init; } = string.Empty;
    public string SubjectCode { get; init; } = string.Empty;
    public string RoomNumber { get; init; } = string.Empty;
}
