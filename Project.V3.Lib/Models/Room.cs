namespace Project.V3.Lib.Models;

/// <summary>Аудитория университета.</summary>
public sealed record Room
{
    public string Number { get; init; } = string.Empty;
    public string Building { get; init; } = string.Empty;
    public int Capacity { get; init; }
}
