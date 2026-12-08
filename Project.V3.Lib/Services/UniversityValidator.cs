using Project.V3.Lib.Models;

namespace Project.V3.Lib.Services;

/// <summary>Проверка обязательных полей, уникальности ключей и ссылочной целостности.</summary>
public static class UniversityValidator
{
    public static Teacher Normalize(Teacher teacher) => teacher with
    {
        FullName = teacher.FullName?.Trim() ?? string.Empty,
        Address = teacher.Address?.Trim() ?? string.Empty,
        Position = teacher.Position?.Trim() ?? string.Empty,
        DepartmentCode = teacher.DepartmentCode?.Trim() ?? string.Empty,
        SubjectCode = teacher.SubjectCode?.Trim() ?? string.Empty,
        RoomNumber = teacher.RoomNumber?.Trim() ?? string.Empty
    };

    public static Subject Normalize(Subject subject) => subject with
    {
        Code = subject.Code?.Trim() ?? string.Empty,
        Title = subject.Title?.Trim() ?? string.Empty,
        ControlType = subject.ControlType?.Trim() ?? string.Empty,
        Section = subject.Section?.Trim() ?? string.Empty
    };

    public static Department Normalize(Department department) => department with
    {
        Code = department.Code?.Trim() ?? string.Empty,
        Name = department.Name?.Trim() ?? string.Empty
    };

    public static Room Normalize(Room room) => room with
    {
        Number = room.Number?.Trim() ?? string.Empty,
        Building = room.Building?.Trim() ?? string.Empty
    };

    public static void ValidateTeacher(Teacher teacher, UniversityData data, int? originalNumber = null)
    {
        ArgumentNullException.ThrowIfNull(teacher);
        ArgumentNullException.ThrowIfNull(data);

        if (teacher.Number <= 0)
        {
            throw new UniversityValidationException("Номер преподавателя должен быть положительным целым числом.");
        }

        if (string.IsNullOrWhiteSpace(teacher.FullName))
        {
            throw new UniversityValidationException("Укажите ФИО преподавателя.");
        }

        if (string.IsNullOrWhiteSpace(teacher.Address))
        {
            throw new UniversityValidationException("Укажите адрес преподавателя.");
        }

        if (string.IsNullOrWhiteSpace(teacher.Position))
        {
            throw new UniversityValidationException("Укажите должность преподавателя.");
        }

        if (string.IsNullOrWhiteSpace(teacher.DepartmentCode))
        {
            throw new UniversityValidationException("Выберите кафедру преподавателя.");
        }

        if (string.IsNullOrWhiteSpace(teacher.SubjectCode))
        {
            throw new UniversityValidationException("Выберите дисциплину преподавателя.");
        }

        if (string.IsNullOrWhiteSpace(teacher.RoomNumber))
        {
            throw new UniversityValidationException("Выберите аудиторию преподавателя.");
        }

        var duplicate = data.Teachers.Any(other =>
            other.Number == teacher.Number && other.Number != originalNumber);
        if (duplicate)
        {
            throw new UniversityValidationException($"Преподаватель с номером {teacher.Number} уже существует.");
        }

        if (!data.Departments.Any(department =>
                string.Equals(department.Code, teacher.DepartmentCode, StringComparison.OrdinalIgnoreCase)))
        {
            throw new UniversityValidationException($"Кафедра с кодом «{teacher.DepartmentCode}» не найдена.");
        }

        if (!data.Subjects.Any(subject =>
                string.Equals(subject.Code, teacher.SubjectCode, StringComparison.OrdinalIgnoreCase)))
        {
            throw new UniversityValidationException($"Дисциплина с кодом «{teacher.SubjectCode}» не найдена.");
        }

        if (!data.Rooms.Any(room =>
                string.Equals(room.Number, teacher.RoomNumber, StringComparison.OrdinalIgnoreCase)))
        {
            throw new UniversityValidationException($"Аудитория «{teacher.RoomNumber}» не найдена.");
        }
    }

    public static void ValidateSubject(Subject subject, UniversityData data, string? originalCode = null)
    {
        ArgumentNullException.ThrowIfNull(subject);
        ArgumentNullException.ThrowIfNull(data);

        if (string.IsNullOrWhiteSpace(subject.Code))
        {
            throw new UniversityValidationException("Укажите код дисциплины.");
        }

        if (string.IsNullOrWhiteSpace(subject.Title))
        {
            throw new UniversityValidationException("Укажите название дисциплины.");
        }

        if (subject.Hours <= 0)
        {
            throw new UniversityValidationException("Количество часов должно быть больше нуля.");
        }

        if (subject.Hours > 1000)
        {
            throw new UniversityValidationException("Количество часов не должно превышать 1000.");
        }

        if (string.IsNullOrWhiteSpace(subject.ControlType))
        {
            throw new UniversityValidationException("Укажите тип контроля по дисциплине.");
        }

        if (!DomainOptions.ControlTypes.Contains(subject.ControlType, StringComparer.OrdinalIgnoreCase))
        {
            throw new UniversityValidationException(
                $"Недопустимый тип контроля «{subject.ControlType}». Допустимые значения: {string.Join(", ", DomainOptions.ControlTypes)}.");
        }

        if (string.IsNullOrWhiteSpace(subject.Section))
        {
            throw new UniversityValidationException("Укажите раздел дисциплины.");
        }

        var duplicate = data.Subjects.Any(other =>
            string.Equals(other.Code, subject.Code, StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(other.Code, originalCode, StringComparison.OrdinalIgnoreCase));
        if (duplicate)
        {
            throw new UniversityValidationException($"Дисциплина с кодом «{subject.Code}» уже существует.");
        }
    }

    public static void ValidateDepartment(Department department, UniversityData data, string? originalCode = null)
    {
        ArgumentNullException.ThrowIfNull(department);
        ArgumentNullException.ThrowIfNull(data);

        if (string.IsNullOrWhiteSpace(department.Code))
        {
            throw new UniversityValidationException("Укажите код кафедры.");
        }

        if (string.IsNullOrWhiteSpace(department.Name))
        {
            throw new UniversityValidationException("Укажите название кафедры.");
        }

        var duplicate = data.Departments.Any(other =>
            string.Equals(other.Code, department.Code, StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(other.Code, originalCode, StringComparison.OrdinalIgnoreCase));
        if (duplicate)
        {
            throw new UniversityValidationException($"Кафедра с кодом «{department.Code}» уже существует.");
        }

        if (department.HeadTeacherNumber is int headNumber &&
            !data.Teachers.Any(teacher => teacher.Number == headNumber))
        {
            throw new UniversityValidationException($"Преподаватель с номером {headNumber} не найден.");
        }
    }

    public static void ValidateRoom(Room room, UniversityData data, string? originalNumber = null)
    {
        ArgumentNullException.ThrowIfNull(room);
        ArgumentNullException.ThrowIfNull(data);

        if (string.IsNullOrWhiteSpace(room.Number))
        {
            throw new UniversityValidationException("Укажите номер аудитории.");
        }

        if (string.IsNullOrWhiteSpace(room.Building))
        {
            throw new UniversityValidationException("Укажите корпус аудитории.");
        }

        if (room.Capacity <= 0)
        {
            throw new UniversityValidationException("Вместимость аудитории должна быть больше нуля.");
        }

        if (room.Capacity > 10000)
        {
            throw new UniversityValidationException("Вместимость аудитории не должна превышать 10 000.");
        }

        var duplicate = data.Rooms.Any(other =>
            string.Equals(other.Number, room.Number, StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(other.Number, originalNumber, StringComparison.OrdinalIgnoreCase));
        if (duplicate)
        {
            throw new UniversityValidationException($"Аудитория «{room.Number}» уже существует.");
        }
    }

    public static void ValidateData(UniversityData data)
    {
        ArgumentNullException.ThrowIfNull(data);

        var duplicateTeacher = data.Teachers
            .GroupBy(teacher => teacher.Number)
            .FirstOrDefault(group => group.Count() > 1);
        if (duplicateTeacher is not null)
        {
            throw new UniversityValidationException($"В файле преподавателей повторяется номер {duplicateTeacher.Key}.");
        }

        var duplicateSubject = data.Subjects
            .GroupBy(subject => subject.Code, StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault(group => group.Count() > 1);
        if (duplicateSubject is not null)
        {
            throw new UniversityValidationException($"В файле дисциплин повторяется код «{duplicateSubject.Key}».");
        }

        var duplicateDepartment = data.Departments
            .GroupBy(department => department.Code, StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault(group => group.Count() > 1);
        if (duplicateDepartment is not null)
        {
            throw new UniversityValidationException($"В файле кафедр повторяется код «{duplicateDepartment.Key}».");
        }

        var duplicateRoom = data.Rooms
            .GroupBy(room => room.Number, StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault(group => group.Count() > 1);
        if (duplicateRoom is not null)
        {
            throw new UniversityValidationException($"В файле аудиторий повторяется номер «{duplicateRoom.Key}».");
        }

        foreach (var subject in data.Subjects)
        {
            ValidateSubject(subject, data, subject.Code);
        }

        foreach (var department in data.Departments)
        {
            ValidateDepartment(department, data, department.Code);
        }

        foreach (var room in data.Rooms)
        {
            ValidateRoom(room, data, room.Number);
        }

        foreach (var teacher in data.Teachers)
        {
            ValidateTeacher(teacher, data, teacher.Number);
        }
    }
}
