namespace Project.V3.Lib.Models;

/// <summary>Полный набор данных предметной области.</summary>
public sealed class UniversityData
{
    public List<Teacher> Teachers { get; init; } = new();
    public List<Subject> Subjects { get; init; } = new();
    public List<Department> Departments { get; init; } = new();
    public List<Room> Rooms { get; init; } = new();

    public UniversityData Clone() => new()
    {
        Teachers = new List<Teacher>(Teachers),
        Subjects = new List<Subject>(Subjects),
        Departments = new List<Department>(Departments),
        Rooms = new List<Room>(Rooms)
    };
}
