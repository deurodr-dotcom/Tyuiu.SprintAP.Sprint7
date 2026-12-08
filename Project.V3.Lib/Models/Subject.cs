namespace Project.V3.Lib.Models;

/// <summary>Учебная дисциплина.</summary>
public sealed record Subject
{
    public string Code { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public int Hours { get; init; }
    public string ControlType { get; init; } = string.Empty;
    public string Section { get; init; } = string.Empty;
}
