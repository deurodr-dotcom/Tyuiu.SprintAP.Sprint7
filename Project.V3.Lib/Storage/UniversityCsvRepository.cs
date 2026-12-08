using System.Globalization;
using System.Text;
using Project.V3.Lib.Models;

namespace Project.V3.Lib.Storage;

/// <summary>Репозиторий CSV-файлов предметной области «Университет».</summary>
public sealed class UniversityCsvRepository
{
    public const string TeachersFileName = "teachers.csv";
    public const string SubjectsFileName = "subjects.csv";
    public const string DepartmentsFileName = "departments.csv";
    public const string RoomsFileName = "rooms.csv";

    private const char Delimiter = ';';

    public UniversityData Load(string directory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);

        var fullDirectory = Path.GetFullPath(directory);
        if (!Directory.Exists(fullDirectory))
        {
            throw new DirectoryNotFoundException($"Папка с данными не найдена: {fullDirectory}");
        }

        var teachersPath = Path.Combine(fullDirectory, TeachersFileName);
        var subjectsPath = Path.Combine(fullDirectory, SubjectsFileName);
        var departmentsPath = Path.Combine(fullDirectory, DepartmentsFileName);
        var roomsPath = Path.Combine(fullDirectory, RoomsFileName);

        EnsureFileExists(teachersPath);
        EnsureFileExists(subjectsPath);
        EnsureFileExists(departmentsPath);
        EnsureFileExists(roomsPath);

        return new UniversityData
        {
            Teachers = ReadTeachers(teachersPath),
            Subjects = ReadSubjects(subjectsPath),
            Departments = ReadDepartments(departmentsPath),
            Rooms = ReadRooms(roomsPath)
        };
    }

    public void Save(string directory, UniversityData data)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        ArgumentNullException.ThrowIfNull(data);

        var fullDirectory = Path.GetFullPath(directory);
        Directory.CreateDirectory(fullDirectory);

        CsvWriter.WriteFile(Path.Combine(fullDirectory, TeachersFileName), BuildTeacherRows(data.Teachers), Delimiter);
        CsvWriter.WriteFile(Path.Combine(fullDirectory, SubjectsFileName), BuildSubjectRows(data.Subjects), Delimiter);
        CsvWriter.WriteFile(Path.Combine(fullDirectory, DepartmentsFileName), BuildDepartmentRows(data.Departments), Delimiter);
        CsvWriter.WriteFile(Path.Combine(fullDirectory, RoomsFileName), BuildRoomRows(data.Rooms), Delimiter);
    }

    private static List<Teacher> ReadTeachers(string path)
    {
        var table = CsvTable.Read(path);
        table.RequireColumns("Number", "FullName", "Address", "Position", "DepartmentCode", "SubjectCode", "RoomNumber");

        var result = new List<Teacher>();
        foreach (var row in table.Rows)
        {
            result.Add(new Teacher
            {
                Number = table.GetInt32(row, "Number"),
                FullName = table.GetString(row, "FullName"),
                Address = table.GetString(row, "Address"),
                Position = table.GetString(row, "Position"),
                DepartmentCode = table.GetString(row, "DepartmentCode"),
                SubjectCode = table.GetString(row, "SubjectCode"),
                RoomNumber = table.GetString(row, "RoomNumber")
            });
        }

        return result;
    }

    private static List<Subject> ReadSubjects(string path)
    {
        var table = CsvTable.Read(path);
        table.RequireColumns("Code", "Title", "Hours", "ControlType", "Section");

        var result = new List<Subject>();
        foreach (var row in table.Rows)
        {
            result.Add(new Subject
            {
                Code = table.GetString(row, "Code"),
                Title = table.GetString(row, "Title"),
                Hours = table.GetInt32(row, "Hours"),
                ControlType = table.GetString(row, "ControlType"),
                Section = table.GetString(row, "Section")
            });
        }

        return result;
    }

    private static List<Department> ReadDepartments(string path)
    {
        var table = CsvTable.Read(path);
        table.RequireColumns("Code", "Name", "HeadTeacherNumber");

        var result = new List<Department>();
        foreach (var row in table.Rows)
        {
            result.Add(new Department
            {
                Code = table.GetString(row, "Code"),
                Name = table.GetString(row, "Name"),
                HeadTeacherNumber = table.GetNullableInt32(row, "HeadTeacherNumber")
            });
        }

        return result;
    }

    private static List<Room> ReadRooms(string path)
    {
        var table = CsvTable.Read(path);
        table.RequireColumns("Number", "Building", "Capacity");

        var result = new List<Room>();
        foreach (var row in table.Rows)
        {
            result.Add(new Room
            {
                Number = table.GetString(row, "Number"),
                Building = table.GetString(row, "Building"),
                Capacity = table.GetInt32(row, "Capacity")
            });
        }

        return result;
    }

    private static IEnumerable<string[]> BuildTeacherRows(IEnumerable<Teacher> teachers)
    {
        yield return new[]
        {
            "Number", "FullName", "Address", "Position", "DepartmentCode", "SubjectCode", "RoomNumber"
        };

        foreach (var teacher in teachers)
        {
            yield return new[]
            {
                teacher.Number.ToString(CultureInfo.InvariantCulture),
                teacher.FullName,
                teacher.Address,
                teacher.Position,
                teacher.DepartmentCode,
                teacher.SubjectCode,
                teacher.RoomNumber
            };
        }
    }

    private static IEnumerable<string[]> BuildSubjectRows(IEnumerable<Subject> subjects)
    {
        yield return new[] { "Code", "Title", "Hours", "ControlType", "Section" };

        foreach (var subject in subjects)
        {
            yield return new[]
            {
                subject.Code,
                subject.Title,
                subject.Hours.ToString(CultureInfo.InvariantCulture),
                subject.ControlType,
                subject.Section
            };
        }
    }

    private static IEnumerable<string[]> BuildDepartmentRows(IEnumerable<Department> departments)
    {
        yield return new[] { "Code", "Name", "HeadTeacherNumber" };

        foreach (var department in departments)
        {
            yield return new[]
            {
                department.Code,
                department.Name,
                department.HeadTeacherNumber?.ToString(CultureInfo.InvariantCulture) ?? string.Empty
            };
        }
    }

    private static IEnumerable<string[]> BuildRoomRows(IEnumerable<Room> rooms)
    {
        yield return new[] { "Number", "Building", "Capacity" };

        foreach (var room in rooms)
        {
            yield return new[]
            {
                room.Number,
                room.Building,
                room.Capacity.ToString(CultureInfo.InvariantCulture)
            };
        }
    }

    private static void EnsureFileExists(string path)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Файл данных не найден: {Path.GetFileName(path)}", path);
        }
    }

    private sealed class CsvTable
    {
        private readonly string _path;
        private readonly string[] _headers;
        private readonly List<string[]> _rows;
        private readonly Dictionary<string, int> _indexes;

        private CsvTable(string path, string[] headers, List<string[]> rows)
        {
            _path = path;
            _headers = headers;
            _rows = rows;
            _indexes = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            for (var i = 0; i < headers.Length; i++)
            {
                var header = headers[i].Trim();
                if (header.Length > 0)
                {
                    _indexes.TryAdd(header, i);
                }
            }
        }

        public IReadOnlyList<string[]> Rows => _rows;

        public static CsvTable Read(string path)
        {
            string content;
            try
            {
                content = File.ReadAllText(path, Encoding.UTF8);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                throw new DataFileException($"Не удалось прочитать файл «{Path.GetFileName(path)}»: {exception.Message}", exception);
            }

            if (string.IsNullOrWhiteSpace(content))
            {
                throw new DataFileException($"Файл «{Path.GetFileName(path)}» пуст.");
            }

            var delimiter = CsvParser.DetectDelimiter(content);
            var parsed = CsvParser.Parse(content, delimiter);
            if (parsed.Count == 0)
            {
                throw new DataFileException($"Файл «{Path.GetFileName(path)}» не содержит данных.");
            }

            var headers = parsed[0]
                .Select(header => header.Trim().TrimStart('﻿'))
                .ToArray();
            var rows = parsed.Skip(1).ToList();
            return new CsvTable(path, headers, rows);
        }

        public void RequireColumns(params string[] required)
        {
            var missing = required.Where(column => !_indexes.ContainsKey(column)).ToArray();
            if (missing.Length > 0)
            {
                throw new DataFileException(
                    $"В файле «{Path.GetFileName(_path)}» отсутствуют обязательные столбцы: {string.Join(", ", missing)}.");
            }
        }

        public string GetString(string[] row, string column)
        {
            var value = GetRaw(row, column, out _);
            return value.Trim();
        }

        public int GetInt32(string[] row, string column)
        {
            var value = GetRaw(row, column, out var lineNumber);
            if (!int.TryParse(value.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
            {
                throw new DataFileException(
                    $"Файл «{Path.GetFileName(_path)}», строка {lineNumber}: значение «{value}» в столбце {column} не является целым числом.");
            }

            return result;
        }

        public int? GetNullableInt32(string[] row, string column)
        {
            var value = GetRaw(row, column, out var lineNumber);
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            if (!int.TryParse(value.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
            {
                throw new DataFileException(
                    $"Файл «{Path.GetFileName(_path)}», строка {lineNumber}: значение «{value}» в столбце {column} не является целым числом.");
            }

            return result;
        }

        private string GetRaw(string[] row, string column, out int lineNumber)
        {
            var index = _indexes[column];
            var rowIndex = _rows.IndexOf(row);
            lineNumber = rowIndex + 2;

            if (index >= row.Length)
            {
                throw new DataFileException(
                    $"Файл «{Path.GetFileName(_path)}», строка {lineNumber}: недостаточно значений (нет столбца {column}).");
            }

            return row[index];
        }
    }
}
