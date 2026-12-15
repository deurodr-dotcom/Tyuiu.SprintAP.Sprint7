using Project.V3.Lib.Services;
using Project.V3.Lib.Storage;

namespace Project.V3.Tests;

[TestClass]
public sealed class UniversityQueryTests
{
    private UniversityService _service = null!;

    [TestInitialize]
    public void SetUp()
    {
        _service = new UniversityService(new UniversityCsvRepository());
        _service.LoadDemoData();
    }

    [TestMethod]
    public void QueryTeachers_SearchMatchesFullNameCaseInsensitive()
    {
        var result = _service.QueryTeachers(search: "иВаНоВ");

        Assert.AreEqual(1, result.Count);
        Assert.AreEqual(1, result[0].Number);
    }

    [TestMethod]
    public void QueryTeachers_SearchMatchesAddressAndSubject()
    {
        Assert.AreEqual(1, _service.QueryTeachers(search: "Широтная").Count);
        Assert.AreEqual(2, _service.QueryTeachers(search: "Базы данных").Count);
    }

    [TestMethod]
    public void QueryTeachers_FilterByDepartmentAndPosition()
    {
        var cs = _service.QueryTeachers(departmentCode: "CS");
        var professors = _service.QueryTeachers(position: "Профессор");
        var csProfessors = _service.QueryTeachers(departmentCode: "CS", position: "Профессор");

        Assert.AreEqual(6, cs.Count);
        Assert.AreEqual(4, professors.Count);
        Assert.AreEqual(2, csProfessors.Count);
        Assert.AreEqual("Иванов Иван Иванович", csProfessors[0].FullName);
    }

    [TestMethod]
    public void QueryTeachers_ContainsPryakhinaElenaNikolaevna()
    {
        var teacher = _service.QueryTeachers(search: "Пряхина").Single();

        Assert.AreEqual(13, teacher.Number);
        Assert.AreEqual("Пряхина Елена Николаевна", teacher.FullName);
        Assert.AreEqual("Профессор", teacher.Position);
        Assert.AreEqual("Кафедра кибернетических систем", teacher.DepartmentName);
        Assert.AreEqual("Проектирование информационных систем", teacher.SubjectTitle);
        Assert.AreEqual("305", teacher.RoomNumber);
    }

    [TestMethod]
    public void QueryTeachers_SortByFullNameDescending()
    {
        var result = _service.QueryTeachers(sortField: TeacherSortField.FullName, ascending: false);
        var expected = result.Select(item => item.FullName)
            .OrderByDescending(name => name, StringComparer.CurrentCultureIgnoreCase)
            .ToList();

        CollectionAssert.AreEqual(expected, result.Select(item => item.FullName).ToList());
    }

    [TestMethod]
    public void QueryTeachers_SortByHoursDescending_PutsLargestFirst()
    {
        var result = _service.QueryTeachers(sortField: TeacherSortField.Hours, ascending: false);

        Assert.AreEqual(180, result[0].SubjectHours);
        Assert.AreEqual(72, result[^1].SubjectHours);
    }

    [TestMethod]
    public void QueryTeachers_ReturnsJoinedReferenceData()
    {
        var result = _service.QueryTeachers(search: "Иванов");
        var teacher = result.Single();

        Assert.AreEqual("Кафедра кибернетических систем", teacher.DepartmentName);
        Assert.AreEqual("Программирование", teacher.SubjectTitle);
        Assert.AreEqual("Экзамен", teacher.ControlType);
        Assert.AreEqual("Корпус № 1, ул. Володарского, 38", teacher.RoomBuilding);
    }

    [TestMethod]
    public void QuerySubjects_FilterByControlTypeAndCountTeachers()
    {
        var exams = _service.QuerySubjects(controlType: "Экзамен");
        var db = _service.QuerySubjects(search: "Базы данных").Single();

        Assert.AreEqual(4, exams.Count);
        Assert.AreEqual("CS201", db.Code);
        Assert.AreEqual(2, db.TeacherCount);
    }

    [TestMethod]
    public void QuerySubjects_SortByHoursAscending()
    {
        var result = _service.QuerySubjects(sortField: SubjectSortField.Hours, ascending: true);

        Assert.AreEqual(72, result[0].Hours);
        Assert.AreEqual(180, result[^1].Hours);
    }

    [TestMethod]
    public void QueryDepartments_ComputesHeadAndTeacherCount()
    {
        var cs = _service.QueryDepartments(search: "кибернетических").Single();

        Assert.AreEqual("CS", cs.Code);
        Assert.AreEqual("Иванов Иван Иванович", cs.HeadTeacherName);
        Assert.AreEqual(6, cs.TeacherCount);
    }

    [TestMethod]
    public void QueryRooms_ComputesTeacherCount()
    {
        var rooms = _service.QueryRooms(sortField: RoomSortField.TeacherCount, ascending: false);
        var room203 = rooms.Single(room => room.Number == "203");
        var room305 = rooms.Single(room => room.Number == "305");

        Assert.AreEqual(3, rooms[0].TeacherCount);
        Assert.AreEqual(2, room203.TeacherCount);
        Assert.AreEqual(3, room305.TeacherCount);
    }

    [TestMethod]
    public void QueryRooms_SearchMatchesBuilding()
    {
        var result = _service.QueryRooms(search: "50 лет Октября");

        Assert.AreEqual(2, result.Count);
    }
}
