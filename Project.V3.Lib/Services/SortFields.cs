namespace Project.V3.Lib.Services;

public enum TeacherSortField
{
    Number,
    FullName,
    Position,
    Department,
    Subject,
    Hours,
    Room,
    Address
}

public enum SubjectSortField
{
    Code,
    Title,
    Hours,
    ControlType,
    Section,
    TeacherCount
}

public enum DepartmentSortField
{
    Code,
    Name,
    HeadTeacher,
    TeacherCount
}

public enum RoomSortField
{
    Number,
    Building,
    Capacity,
    TeacherCount
}
