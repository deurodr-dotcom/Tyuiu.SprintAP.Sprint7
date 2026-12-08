using Project.V3.Lib.Models;

namespace Project.V3.Lib.Services;

/// <summary>Демонстрационный набор данных, используемый при первом запуске.</summary>
public static class DemoDataFactory
{
    public static UniversityData Create() => new()
    {
        Departments = new List<Department>
        {
            new() { Code = "CS", Name = "Кафедра информационных систем", HeadTeacherNumber = 1 },
            new() { Code = "MATH", Name = "Кафедра высшей математики", HeadTeacherNumber = 3 },
            new() { Code = "LANG", Name = "Кафедра иностранных языков", HeadTeacherNumber = 5 },
            new() { Code = "ECON", Name = "Кафедра экономики", HeadTeacherNumber = 7 }
        },
        Subjects = new List<Subject>
        {
            new() { Code = "CS101", Title = "Программирование", Hours = 144, ControlType = "Экзамен", Section = "Информатика" },
            new() { Code = "CS201", Title = "Базы данных", Hours = 108, ControlType = "Экзамен", Section = "Информатика" },
            new() { Code = "CS301", Title = "Проектирование информационных систем", Hours = 108, ControlType = "Курсовая работа", Section = "Информационные системы" },
            new() { Code = "CS401", Title = "Машинное обучение", Hours = 72, ControlType = "Экзамен", Section = "Информатика" },
            new() { Code = "MATH101", Title = "Математический анализ", Hours = 180, ControlType = "Экзамен", Section = "Математика" },
            new() { Code = "MATH201", Title = "Дискретная математика", Hours = 72, ControlType = "Зачёт", Section = "Математика" },
            new() { Code = "LANG101", Title = "Иностранный язык", Hours = 108, ControlType = "Зачёт", Section = "Гуманитарные дисциплины" },
            new() { Code = "ECON101", Title = "Экономика предприятия", Hours = 90, ControlType = "Дифференцированный зачёт", Section = "Экономика" }
        },
        Rooms = new List<Room>
        {
            new() { Number = "101", Building = "Главный корпус", Capacity = 30 },
            new() { Number = "102", Building = "Главный корпус", Capacity = 28 },
            new() { Number = "112", Building = "Главный корпус", Capacity = 32 },
            new() { Number = "203", Building = "Учебный корпус № 2", Capacity = 24 },
            new() { Number = "214", Building = "Учебный корпус № 2", Capacity = 22 },
            new() { Number = "305", Building = "Учебный корпус № 2", Capacity = 26 },
            new() { Number = "410", Building = "Лабораторный корпус", Capacity = 20 },
            new() { Number = "501", Building = "Лабораторный корпус", Capacity = 18 }
        },
        Teachers = new List<Teacher>
        {
            new()
            {
                Number = 1, FullName = "Иванов Иван Иванович",
                Address = "г. Москва, ул. Ленина, д. 10, кв. 4", Position = "Профессор",
                DepartmentCode = "CS", SubjectCode = "CS101", RoomNumber = "101"
            },
            new()
            {
                Number = 2, FullName = "Петрова Анна Сергеевна",
                Address = "г. Москва, ул. Гагарина, д. 5, кв. 12", Position = "Доцент",
                DepartmentCode = "CS", SubjectCode = "CS201", RoomNumber = "203"
            },
            new()
            {
                Number = 3, FullName = "Сидоров Михаил Павлович",
                Address = "г. Москва, пр-т Мира, д. 22, кв. 8", Position = "Профессор",
                DepartmentCode = "MATH", SubjectCode = "MATH101", RoomNumber = "410"
            },
            new()
            {
                Number = 4, FullName = "Кузнецова Ольга Викторовна",
                Address = "г. Москва, ул. Чехова, д. 7, кв. 3", Position = "Доцент",
                DepartmentCode = "MATH", SubjectCode = "MATH201", RoomNumber = "102"
            },
            new()
            {
                Number = 5, FullName = "Смирнов Алексей Николаевич",
                Address = "г. Москва, ул. Пушкина, д. 14, кв. 21", Position = "Старший преподаватель",
                DepartmentCode = "LANG", SubjectCode = "LANG101", RoomNumber = "112"
            },
            new()
            {
                Number = 6, FullName = "Волкова Мария Дмитриевна",
                Address = "г. Москва, ул. Тверская, д. 8, кв. 15", Position = "Доцент",
                DepartmentCode = "CS", SubjectCode = "CS301", RoomNumber = "305"
            },
            new()
            {
                Number = 7, FullName = "Морозов Сергей Александрович",
                Address = "г. Москва, ул. Садовая, д. 3, кв. 7", Position = "Профессор",
                DepartmentCode = "ECON", SubjectCode = "ECON101", RoomNumber = "214"
            },
            new()
            {
                Number = 8, FullName = "Новикова Елена Андреевна",
                Address = "г. Москва, ул. Лесная, д. 12, кв. 9", Position = "Преподаватель",
                DepartmentCode = "CS", SubjectCode = "CS401", RoomNumber = "501"
            },
            new()
            {
                Number = 9, FullName = "Фёдоров Павел Олегович",
                Address = "г. Москва, ул. Космонавтов, д. 18, кв. 2", Position = "Ассистент",
                DepartmentCode = "MATH", SubjectCode = "MATH201", RoomNumber = "305"
            },
            new()
            {
                Number = 10, FullName = "Романова Ирина Викторовна",
                Address = "г. Москва, ул. Арбат, д. 26, кв. 6", Position = "Старший преподаватель",
                DepartmentCode = "LANG", SubjectCode = "LANG101", RoomNumber = "203"
            },
            new()
            {
                Number = 11, FullName = "Григорьев Денис Сергеевич",
                Address = "г. Москва, ул. Новая, д. 4, кв. 11", Position = "Доцент",
                DepartmentCode = "CS", SubjectCode = "CS201", RoomNumber = "410"
            },
            new()
            {
                Number = 12, FullName = "Захарова Анна Павловна",
                Address = "г. Москва, ул. Юбилейная, д. 9, кв. 5", Position = "Преподаватель",
                DepartmentCode = "ECON", SubjectCode = "ECON101", RoomNumber = "112"
            },
            new()
            {
                Number = 13, FullName = "Пряхина Елена Николаевна",
                Address = "Адрес не указан", Position = "Профессор",
                DepartmentCode = "CS", SubjectCode = "CS301", RoomNumber = "305"
            }
        }
    };
}
