using Project.V3.Lib.Models;
using Project.V3.Lib.Services;
using Project.V3.Lib.Storage;

namespace Project.V3.Tests;

[TestClass]
public sealed class UniversityServiceCrudTests
{
    private UniversityService CreateService()
    {
        var service = new UniversityService(new UniversityCsvRepository());
        service.LoadDemoData();
        return service;
    }

    [TestMethod]
    public void AddTeacher_AssignsNextNumberAndTrimsValues()
    {
        var service = CreateService();
        var teacher = new Teacher
        {
            FullName = "  Тестов Тест Тестович ",
            Address = "  г. Москва, ул. Тестовая, д. 1 ",
            Position = " Ассистент ",
            DepartmentCode = " CS ",
            SubjectCode = " CS101 ",
            RoomNumber = " 101 "
        };

        var added = service.AddTeacher(teacher);

        Assert.AreEqual(14, added.Number);
        Assert.AreEqual("Тестов Тест Тестович", added.FullName);
        Assert.AreEqual(14, service.Teachers.Count);
    }

    [TestMethod]
    public void AddSubject_RejectsDuplicateCodeIgnoringCase()
    {
        var service = CreateService();
        var duplicate = new Subject
        {
            Code = "cs101",
            Title = "Дубликат",
            Hours = 10,
            ControlType = "Зачёт",
            Section = "Тест"
        };

        var exception = TestAssertions.Throws<UniversityValidationException>(() =>
            service.AddSubject(duplicate));

        StringAssert.Contains(exception.Message, "уже существует");
    }

    [TestMethod]
    public void UpdateSubject_CodeCascadeUpdatesTeachers()
    {
        var service = CreateService();
        var subject = service.Subjects.Single(item => item.Code == "CS101");

        var updated = service.UpdateSubject(subject with { Code = "CS102" }, "CS101");

        Assert.AreEqual("CS102", updated.Code);
        Assert.IsTrue(service.Teachers.All(teacher => teacher.SubjectCode != "CS101"));
        Assert.AreEqual("CS102", service.Teachers.Single(teacher => teacher.Number == 1).SubjectCode);
    }

    [TestMethod]
    public void UpdateDepartment_CodeCascadeUpdatesTeachers()
    {
        var service = CreateService();
        var department = service.Departments.Single(item => item.Code == "CS");

        service.UpdateDepartment(department with { Code = "IS" }, "CS");

        Assert.IsTrue(service.Teachers.All(teacher => teacher.DepartmentCode != "CS"));
        Assert.AreEqual(6, service.Teachers.Count(teacher => teacher.DepartmentCode == "IS"));
    }

    [TestMethod]
    public void UpdateRoom_NumberCascadeUpdatesTeachers()
    {
        var service = CreateService();
        var room = service.Rooms.Single(item => item.Number == "101");

        service.UpdateRoom(room with { Number = "101A" }, "101");

        Assert.AreEqual("101A", service.Teachers.Single(teacher => teacher.Number == 1).RoomNumber);
        Assert.IsTrue(service.Teachers.All(teacher => teacher.RoomNumber != "101"));
    }

    [TestMethod]
    public void DeleteSubject_WhenAssignedToTeacher_IsRejected()
    {
        var service = CreateService();

        var exception = TestAssertions.Throws<UniversityValidationException>(() =>
            service.DeleteSubject("CS101"));

        StringAssert.Contains(exception.Message, "Нельзя удалить");
        Assert.AreEqual(8, service.Subjects.Count);
    }

    [TestMethod]
    public void DeleteDepartment_WhenStaffed_IsRejected()
    {
        var service = CreateService();

        var exception = TestAssertions.Throws<UniversityValidationException>(() =>
            service.DeleteDepartment("CS"));

        StringAssert.Contains(exception.Message, "Нельзя удалить");
    }

    [TestMethod]
    public void DeleteRoom_WhenUsedByTeacher_IsRejected()
    {
        var service = CreateService();

        var exception = TestAssertions.Throws<UniversityValidationException>(() =>
            service.DeleteRoom("101"));

        StringAssert.Contains(exception.Message, "Нельзя удалить");
    }

    [TestMethod]
    public void DeleteTeacher_ClearsDepartmentHeadReference()
    {
        var service = CreateService();

        service.DeleteTeacher(1);

        var department = service.Departments.Single(item => item.Code == "CS");
        Assert.IsNull(department.HeadTeacherNumber);
        Assert.AreEqual(12, service.Teachers.Count);
    }

    [TestMethod]
    public void UpdateTeacher_NumberCascadeUpdatesDepartmentHead()
    {
        var service = CreateService();
        var teacher = service.Teachers.Single(item => item.Number == 1);

        service.UpdateTeacher(teacher with { Number = 77 }, 1);

        var department = service.Departments.Single(item => item.Code == "CS");
        Assert.AreEqual(77, department.HeadTeacherNumber);
    }

    [TestMethod]
    public void SaveAs_AndLoad_RoundTripsModifiedData()
    {
        var directory = Path.Combine(Path.GetTempPath(), "TyuiuSprint7ServiceTests", Guid.NewGuid().ToString("N"));
        try
        {
            var service = CreateService();
            service.AddTeacher(new Teacher
            {
                FullName = "Новый Преподаватель",
                Address = "Адрес",
                Position = "Преподаватель",
                DepartmentCode = "CS",
                SubjectCode = "CS401",
                RoomNumber = "501"
            });

            service.SaveAs(directory);
            var loaded = new UniversityService(new UniversityCsvRepository());
            loaded.Load(directory);

            Assert.AreEqual(14, loaded.Teachers.Count);
            Assert.AreEqual("Новый Преподаватель", loaded.Teachers.Single(item => item.Number == 14).FullName);
            Assert.AreEqual(Path.GetFullPath(directory), loaded.DataDirectory);
        }
        finally
        {
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, recursive: true);
            }
        }
    }

    [TestMethod]
    public void AddDepartment_AllowsEmptyHead()
    {
        var service = CreateService();

        var added = service.AddDepartment(new Department
        {
            Code = "PHYS",
            Name = "Кафедра физики",
            HeadTeacherNumber = null
        });

        Assert.AreEqual("PHYS", added.Code);
        Assert.AreEqual(5, service.Departments.Count);
    }
}
