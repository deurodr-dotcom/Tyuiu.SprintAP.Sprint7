namespace Project.V3.Lib.Models;

/// <summary>Представление преподавателя для таблицы (с расшифровкой связей).</summary>
public sealed record TeacherView(
    int Number,
    string FullName,
    string Address,
    string Position,
    string DepartmentCode,
    string DepartmentName,
    string SubjectCode,
    string SubjectTitle,
    int SubjectHours,
    string ControlType,
    string Section,
    string RoomNumber,
    string RoomBuilding);

/// <summary>Представление дисциплины для таблицы.</summary>
public sealed record SubjectView(
    string Code,
    string Title,
    int Hours,
    string ControlType,
    string Section,
    int TeacherCount);

/// <summary>Представление кафедры для таблицы.</summary>
public sealed record DepartmentView(
    string Code,
    string Name,
    int? HeadTeacherNumber,
    string HeadTeacherName,
    int TeacherCount);

/// <summary>Представление аудитории для таблицы.</summary>
public sealed record RoomView(
    string Number,
    string Building,
    int Capacity,
    int TeacherCount);
