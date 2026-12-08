using Project.V3.Lib.Models;
using Project.V3.Lib.Storage;

namespace Project.V3.Lib.Services;

/// <summary>
/// Бизнес-логика приложения: загрузка/сохранение, CRUD, фильтрация и сортировка.
/// </summary>
public sealed class UniversityService
{
    private readonly UniversityCsvRepository _repository;
    private UniversityData _data = new();

    public UniversityService(UniversityCsvRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public string DataDirectory { get; private set; } = string.Empty;

    public bool HasAssignedDirectory => !string.IsNullOrWhiteSpace(DataDirectory);

    public IReadOnlyList<Teacher> Teachers => _data.Teachers;
    public IReadOnlyList<Subject> Subjects => _data.Subjects;
    public IReadOnlyList<Department> Departments => _data.Departments;
    public IReadOnlyList<Room> Rooms => _data.Rooms;

    public void Load(string directory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);

        var data = _repository.Load(directory);
        UniversityValidator.ValidateData(data);

        _data = data;
        DataDirectory = Path.GetFullPath(directory);
    }

    public void LoadDemoData()
    {
        var data = DemoDataFactory.Create();
        UniversityValidator.ValidateData(data);
        _data = data;
        DataDirectory = string.Empty;
    }

    public void Save()
    {
        if (!HasAssignedDirectory)
        {
            throw new InvalidOperationException("Папка для сохранения данных не выбрана. Используйте «Сохранить как…».");
        }

        SaveAs(DataDirectory);
    }

    public void SaveAs(string directory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);

        UniversityValidator.ValidateData(_data);
        var fullDirectory = Path.GetFullPath(directory);
        _repository.Save(fullDirectory, _data);
        DataDirectory = fullDirectory;
    }

    public UniversityData CreateSnapshot() => _data.Clone();

    public int GetNextTeacherNumber() =>
        _data.Teachers.Count == 0 ? 1 : _data.Teachers.Max(teacher => teacher.Number) + 1;

    public IReadOnlyList<string> GetPositions() =>
        _data.Teachers
            .Select(teacher => teacher.Position)
            .Where(position => !string.IsNullOrWhiteSpace(position))
            .Concat(DomainOptions.Positions)
            .Distinct(StringComparer.CurrentCultureIgnoreCase)
            .OrderBy(position => position, StringComparer.CurrentCultureIgnoreCase)
            .ToList();

    public IReadOnlyList<string> GetControlTypes() =>
        _data.Subjects
            .Select(subject => subject.ControlType)
            .Where(type => !string.IsNullOrWhiteSpace(type))
            .Concat(DomainOptions.ControlTypes)
            .Distinct(StringComparer.CurrentCultureIgnoreCase)
            .OrderBy(type => type, StringComparer.CurrentCultureIgnoreCase)
            .ToList();

    public Teacher AddTeacher(Teacher teacher)
    {
        ArgumentNullException.ThrowIfNull(teacher);

        var number = teacher.Number > 0 ? teacher.Number : GetNextTeacherNumber();
        var normalized = UniversityValidator.Normalize(teacher with { Number = number });
        UniversityValidator.ValidateTeacher(normalized, _data);

        _data.Teachers.Add(normalized);
        return normalized;
    }

    public Teacher UpdateTeacher(Teacher teacher, int originalNumber)
    {
        ArgumentNullException.ThrowIfNull(teacher);

        var index = _data.Teachers.FindIndex(item => item.Number == originalNumber);
        if (index < 0)
        {
            throw new UniversityValidationException($"Преподаватель с номером {originalNumber} не найден.");
        }

        var normalized = UniversityValidator.Normalize(teacher);
        UniversityValidator.ValidateTeacher(normalized, _data, originalNumber);

        _data.Teachers[index] = normalized;

        if (normalized.Number != originalNumber)
        {
            for (var departmentIndex = 0; departmentIndex < _data.Departments.Count; departmentIndex++)
            {
                if (_data.Departments[departmentIndex].HeadTeacherNumber == originalNumber)
                {
                    _data.Departments[departmentIndex] = _data.Departments[departmentIndex]
                        with { HeadTeacherNumber = normalized.Number };
                }
            }
        }

        return normalized;
    }

    public void DeleteTeacher(int number)
    {
        var index = _data.Teachers.FindIndex(teacher => teacher.Number == number);
        if (index < 0)
        {
            throw new UniversityValidationException($"Преподаватель с номером {number} не найден.");
        }

        _data.Teachers.RemoveAt(index);

        for (var departmentIndex = 0; departmentIndex < _data.Departments.Count; departmentIndex++)
        {
            if (_data.Departments[departmentIndex].HeadTeacherNumber == number)
            {
                _data.Departments[departmentIndex] = _data.Departments[departmentIndex]
                    with { HeadTeacherNumber = null };
            }
        }
    }

    public Subject AddSubject(Subject subject)
    {
        ArgumentNullException.ThrowIfNull(subject);

        var normalized = UniversityValidator.Normalize(subject);
        UniversityValidator.ValidateSubject(normalized, _data);

        _data.Subjects.Add(normalized);
        return normalized;
    }

    public Subject UpdateSubject(Subject subject, string originalCode)
    {
        ArgumentNullException.ThrowIfNull(subject);

        var index = _data.Subjects.FindIndex(item =>
            string.Equals(item.Code, originalCode, StringComparison.OrdinalIgnoreCase));
        if (index < 0)
        {
            throw new UniversityValidationException($"Дисциплина с кодом «{originalCode}» не найдена.");
        }

        var normalized = UniversityValidator.Normalize(subject);
        UniversityValidator.ValidateSubject(normalized, _data, originalCode);
        _data.Subjects[index] = normalized;

        if (!string.Equals(normalized.Code, originalCode, StringComparison.Ordinal))
        {
            for (var teacherIndex = 0; teacherIndex < _data.Teachers.Count; teacherIndex++)
            {
                if (string.Equals(_data.Teachers[teacherIndex].SubjectCode, originalCode, StringComparison.OrdinalIgnoreCase))
                {
                    _data.Teachers[teacherIndex] = _data.Teachers[teacherIndex]
                        with { SubjectCode = normalized.Code };
                }
            }
        }

        return normalized;
    }

    public void DeleteSubject(string code)
    {
        var index = _data.Subjects.FindIndex(subject =>
            string.Equals(subject.Code, code, StringComparison.OrdinalIgnoreCase));
        if (index < 0)
        {
            throw new UniversityValidationException($"Дисциплина с кодом «{code}» не найдена.");
        }

        var linked = _data.Teachers.Count(teacher =>
            string.Equals(teacher.SubjectCode, code, StringComparison.OrdinalIgnoreCase));
        if (linked > 0)
        {
            throw new UniversityValidationException(
                $"Нельзя удалить дисциплину «{code}»: она назначена преподавателям ({linked} зап.). Сначала переназначьте дисциплину.");
        }

        _data.Subjects.RemoveAt(index);
    }

    public Department AddDepartment(Department department)
    {
        ArgumentNullException.ThrowIfNull(department);

        var normalized = UniversityValidator.Normalize(department);
        UniversityValidator.ValidateDepartment(normalized, _data);

        _data.Departments.Add(normalized);
        return normalized;
    }

    public Department UpdateDepartment(Department department, string originalCode)
    {
        ArgumentNullException.ThrowIfNull(department);

        var index = _data.Departments.FindIndex(item =>
            string.Equals(item.Code, originalCode, StringComparison.OrdinalIgnoreCase));
        if (index < 0)
        {
            throw new UniversityValidationException($"Кафедра с кодом «{originalCode}» не найдена.");
        }

        var normalized = UniversityValidator.Normalize(department);
        UniversityValidator.ValidateDepartment(normalized, _data, originalCode);
        _data.Departments[index] = normalized;

        if (!string.Equals(normalized.Code, originalCode, StringComparison.Ordinal))
        {
            for (var teacherIndex = 0; teacherIndex < _data.Teachers.Count; teacherIndex++)
            {
                if (string.Equals(_data.Teachers[teacherIndex].DepartmentCode, originalCode, StringComparison.OrdinalIgnoreCase))
                {
                    _data.Teachers[teacherIndex] = _data.Teachers[teacherIndex]
                        with { DepartmentCode = normalized.Code };
                }
            }
        }

        return normalized;
    }

    public void DeleteDepartment(string code)
    {
        var index = _data.Departments.FindIndex(department =>
            string.Equals(department.Code, code, StringComparison.OrdinalIgnoreCase));
        if (index < 0)
        {
            throw new UniversityValidationException($"Кафедра с кодом «{code}» не найдена.");
        }

        var linked = _data.Teachers.Count(teacher =>
            string.Equals(teacher.DepartmentCode, code, StringComparison.OrdinalIgnoreCase));
        if (linked > 0)
        {
            throw new UniversityValidationException(
                $"Нельзя удалить кафедру «{code}»: на ней числятся преподаватели ({linked} зап.). Сначала переведите их на другую кафедру.");
        }

        _data.Departments.RemoveAt(index);
    }

    public Room AddRoom(Room room)
    {
        ArgumentNullException.ThrowIfNull(room);

        var normalized = UniversityValidator.Normalize(room);
        UniversityValidator.ValidateRoom(normalized, _data);

        _data.Rooms.Add(normalized);
        return normalized;
    }

    public Room UpdateRoom(Room room, string originalNumber)
    {
        ArgumentNullException.ThrowIfNull(room);

        var index = _data.Rooms.FindIndex(item =>
            string.Equals(item.Number, originalNumber, StringComparison.OrdinalIgnoreCase));
        if (index < 0)
        {
            throw new UniversityValidationException($"Аудитория «{originalNumber}» не найдена.");
        }

        var normalized = UniversityValidator.Normalize(room);
        UniversityValidator.ValidateRoom(normalized, _data, originalNumber);
        _data.Rooms[index] = normalized;

        if (!string.Equals(normalized.Number, originalNumber, StringComparison.Ordinal))
        {
            for (var teacherIndex = 0; teacherIndex < _data.Teachers.Count; teacherIndex++)
            {
                if (string.Equals(_data.Teachers[teacherIndex].RoomNumber, originalNumber, StringComparison.OrdinalIgnoreCase))
                {
                    _data.Teachers[teacherIndex] = _data.Teachers[teacherIndex]
                        with { RoomNumber = normalized.Number };
                }
            }
        }

        return normalized;
    }

    public void DeleteRoom(string number)
    {
        var index = _data.Rooms.FindIndex(room =>
            string.Equals(room.Number, number, StringComparison.OrdinalIgnoreCase));
        if (index < 0)
        {
            throw new UniversityValidationException($"Аудитория «{number}» не найдена.");
        }

        var linked = _data.Teachers.Count(teacher =>
            string.Equals(teacher.RoomNumber, number, StringComparison.OrdinalIgnoreCase));
        if (linked > 0)
        {
            throw new UniversityValidationException(
                $"Нельзя удалить аудиторию «{number}»: в ней проводятся занятия ({linked} зап.). Сначала переназначьте аудиторию.");
        }

        _data.Rooms.RemoveAt(index);
    }

    public IReadOnlyList<TeacherView> QueryTeachers(
        string? search = null,
        string? departmentCode = null,
        string? position = null,
        TeacherSortField sortField = TeacherSortField.Number,
        bool ascending = true)
    {
        var departments = _data.Departments.ToDictionary(
            department => department.Code,
            department => department.Name,
            StringComparer.OrdinalIgnoreCase);
        var subjects = _data.Subjects.ToDictionary(
            subject => subject.Code,
            subject => subject,
            StringComparer.OrdinalIgnoreCase);
        var rooms = _data.Rooms.ToDictionary(
            room => room.Number,
            room => room,
            StringComparer.OrdinalIgnoreCase);

        var views = _data.Teachers.Select(teacher =>
        {
            departments.TryGetValue(teacher.DepartmentCode, out var departmentName);
            subjects.TryGetValue(teacher.SubjectCode, out var subject);
            rooms.TryGetValue(teacher.RoomNumber, out var room);

            return new TeacherView(
                teacher.Number,
                teacher.FullName,
                teacher.Address,
                teacher.Position,
                teacher.DepartmentCode,
                departmentName ?? "—",
                teacher.SubjectCode,
                subject?.Title ?? "—",
                subject?.Hours ?? 0,
                subject?.ControlType ?? "—",
                subject?.Section ?? "—",
                teacher.RoomNumber,
                room?.Building ?? "—");
        });

        var normalizedSearch = search?.Trim();
        if (!string.IsNullOrWhiteSpace(normalizedSearch))
        {
            views = views.Where(view => Matches(view, normalizedSearch));
        }

        if (!string.IsNullOrWhiteSpace(departmentCode))
        {
            views = views.Where(view =>
                string.Equals(view.DepartmentCode, departmentCode, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(position))
        {
            views = views.Where(view =>
                string.Equals(view.Position, position, StringComparison.OrdinalIgnoreCase));
        }

        var ordered = sortField switch
        {
            TeacherSortField.Number => ascending
                ? views.OrderBy(view => view.Number)
                : views.OrderByDescending(view => view.Number),
            TeacherSortField.FullName => ascending
                ? views.OrderBy(view => view.FullName, StringComparer.CurrentCultureIgnoreCase)
                : views.OrderByDescending(view => view.FullName, StringComparer.CurrentCultureIgnoreCase),
            TeacherSortField.Position => ascending
                ? views.OrderBy(view => view.Position, StringComparer.CurrentCultureIgnoreCase)
                : views.OrderByDescending(view => view.Position, StringComparer.CurrentCultureIgnoreCase),
            TeacherSortField.Department => ascending
                ? views.OrderBy(view => view.DepartmentName, StringComparer.CurrentCultureIgnoreCase)
                : views.OrderByDescending(view => view.DepartmentName, StringComparer.CurrentCultureIgnoreCase),
            TeacherSortField.Subject => ascending
                ? views.OrderBy(view => view.SubjectTitle, StringComparer.CurrentCultureIgnoreCase)
                : views.OrderByDescending(view => view.SubjectTitle, StringComparer.CurrentCultureIgnoreCase),
            TeacherSortField.Hours => ascending
                ? views.OrderBy(view => view.SubjectHours)
                : views.OrderByDescending(view => view.SubjectHours),
            TeacherSortField.Room => ascending
                ? views.OrderBy(view => view.RoomNumber, StringComparer.CurrentCultureIgnoreCase)
                : views.OrderByDescending(view => view.RoomNumber, StringComparer.CurrentCultureIgnoreCase),
            TeacherSortField.Address => ascending
                ? views.OrderBy(view => view.Address, StringComparer.CurrentCultureIgnoreCase)
                : views.OrderByDescending(view => view.Address, StringComparer.CurrentCultureIgnoreCase),
            _ => views.OrderBy(view => view.Number)
        };

        return ordered.ThenBy(view => view.Number).ToList();
    }

    public IReadOnlyList<SubjectView> QuerySubjects(
        string? search = null,
        string? controlType = null,
        SubjectSortField sortField = SubjectSortField.Code,
        bool ascending = true)
    {
        var views = _data.Subjects.Select(subject => new SubjectView(
            subject.Code,
            subject.Title,
            subject.Hours,
            subject.ControlType,
            subject.Section,
            _data.Teachers.Count(teacher =>
                string.Equals(teacher.SubjectCode, subject.Code, StringComparison.OrdinalIgnoreCase))));

        var normalizedSearch = search?.Trim();
        if (!string.IsNullOrWhiteSpace(normalizedSearch))
        {
            views = views.Where(view => Matches(view, normalizedSearch));
        }

        if (!string.IsNullOrWhiteSpace(controlType))
        {
            views = views.Where(view =>
                string.Equals(view.ControlType, controlType, StringComparison.OrdinalIgnoreCase));
        }

        var ordered = sortField switch
        {
            SubjectSortField.Code => ascending
                ? views.OrderBy(view => view.Code, StringComparer.CurrentCultureIgnoreCase)
                : views.OrderByDescending(view => view.Code, StringComparer.CurrentCultureIgnoreCase),
            SubjectSortField.Title => ascending
                ? views.OrderBy(view => view.Title, StringComparer.CurrentCultureIgnoreCase)
                : views.OrderByDescending(view => view.Title, StringComparer.CurrentCultureIgnoreCase),
            SubjectSortField.Hours => ascending
                ? views.OrderBy(view => view.Hours)
                : views.OrderByDescending(view => view.Hours),
            SubjectSortField.ControlType => ascending
                ? views.OrderBy(view => view.ControlType, StringComparer.CurrentCultureIgnoreCase)
                : views.OrderByDescending(view => view.ControlType, StringComparer.CurrentCultureIgnoreCase),
            SubjectSortField.Section => ascending
                ? views.OrderBy(view => view.Section, StringComparer.CurrentCultureIgnoreCase)
                : views.OrderByDescending(view => view.Section, StringComparer.CurrentCultureIgnoreCase),
            SubjectSortField.TeacherCount => ascending
                ? views.OrderBy(view => view.TeacherCount)
                : views.OrderByDescending(view => view.TeacherCount),
            _ => views.OrderBy(view => view.Code, StringComparer.CurrentCultureIgnoreCase)
        };

        return ordered.ThenBy(view => view.Code, StringComparer.CurrentCultureIgnoreCase).ToList();
    }

    public IReadOnlyList<DepartmentView> QueryDepartments(
        string? search = null,
        DepartmentSortField sortField = DepartmentSortField.Code,
        bool ascending = true)
    {
        var teacherNames = _data.Teachers.ToDictionary(
            teacher => teacher.Number,
            teacher => teacher.FullName);

        var views = _data.Departments.Select(department => new DepartmentView(
            department.Code,
            department.Name,
            department.HeadTeacherNumber,
            department.HeadTeacherNumber is int number && teacherNames.TryGetValue(number, out var name)
                ? name
                : "— не назначен —",
            _data.Teachers.Count(teacher =>
                string.Equals(teacher.DepartmentCode, department.Code, StringComparison.OrdinalIgnoreCase))));

        var normalizedSearch = search?.Trim();
        if (!string.IsNullOrWhiteSpace(normalizedSearch))
        {
            views = views.Where(view => Matches(view, normalizedSearch));
        }

        var ordered = sortField switch
        {
            DepartmentSortField.Code => ascending
                ? views.OrderBy(view => view.Code, StringComparer.CurrentCultureIgnoreCase)
                : views.OrderByDescending(view => view.Code, StringComparer.CurrentCultureIgnoreCase),
            DepartmentSortField.Name => ascending
                ? views.OrderBy(view => view.Name, StringComparer.CurrentCultureIgnoreCase)
                : views.OrderByDescending(view => view.Name, StringComparer.CurrentCultureIgnoreCase),
            DepartmentSortField.HeadTeacher => ascending
                ? views.OrderBy(view => view.HeadTeacherName, StringComparer.CurrentCultureIgnoreCase)
                : views.OrderByDescending(view => view.HeadTeacherName, StringComparer.CurrentCultureIgnoreCase),
            DepartmentSortField.TeacherCount => ascending
                ? views.OrderBy(view => view.TeacherCount)
                : views.OrderByDescending(view => view.TeacherCount),
            _ => views.OrderBy(view => view.Code, StringComparer.CurrentCultureIgnoreCase)
        };

        return ordered.ThenBy(view => view.Code, StringComparer.CurrentCultureIgnoreCase).ToList();
    }

    public IReadOnlyList<RoomView> QueryRooms(
        string? search = null,
        RoomSortField sortField = RoomSortField.Number,
        bool ascending = true)
    {
        var views = _data.Rooms.Select(room => new RoomView(
            room.Number,
            room.Building,
            room.Capacity,
            _data.Teachers.Count(teacher =>
                string.Equals(teacher.RoomNumber, room.Number, StringComparison.OrdinalIgnoreCase))));

        var normalizedSearch = search?.Trim();
        if (!string.IsNullOrWhiteSpace(normalizedSearch))
        {
            views = views.Where(view => Matches(view, normalizedSearch));
        }

        var ordered = sortField switch
        {
            RoomSortField.Number => ascending
                ? views.OrderBy(view => view.Number, StringComparer.CurrentCultureIgnoreCase)
                : views.OrderByDescending(view => view.Number, StringComparer.CurrentCultureIgnoreCase),
            RoomSortField.Building => ascending
                ? views.OrderBy(view => view.Building, StringComparer.CurrentCultureIgnoreCase)
                : views.OrderByDescending(view => view.Building, StringComparer.CurrentCultureIgnoreCase),
            RoomSortField.Capacity => ascending
                ? views.OrderBy(view => view.Capacity)
                : views.OrderByDescending(view => view.Capacity),
            RoomSortField.TeacherCount => ascending
                ? views.OrderBy(view => view.TeacherCount)
                : views.OrderByDescending(view => view.TeacherCount),
            _ => views.OrderBy(view => view.Number, StringComparer.CurrentCultureIgnoreCase)
        };

        return ordered.ThenBy(view => view.Number, StringComparer.CurrentCultureIgnoreCase).ToList();
    }

    private static bool Matches(TeacherView view, string search) =>
        Contains(view.FullName, search) ||
        Contains(view.Address, search) ||
        Contains(view.Position, search) ||
        Contains(view.DepartmentName, search) ||
        Contains(view.SubjectTitle, search) ||
        Contains(view.RoomNumber, search) ||
        Contains(view.Number.ToString(), search);

    private static bool Matches(SubjectView view, string search) =>
        Contains(view.Code, search) ||
        Contains(view.Title, search) ||
        Contains(view.ControlType, search) ||
        Contains(view.Section, search);

    private static bool Matches(DepartmentView view, string search) =>
        Contains(view.Code, search) ||
        Contains(view.Name, search) ||
        Contains(view.HeadTeacherName, search);

    private static bool Matches(RoomView view, string search) =>
        Contains(view.Number, search) ||
        Contains(view.Building, search);

    private static bool Contains(string? source, string search) =>
        !string.IsNullOrEmpty(source) &&
        source.Contains(search, StringComparison.CurrentCultureIgnoreCase);
}
