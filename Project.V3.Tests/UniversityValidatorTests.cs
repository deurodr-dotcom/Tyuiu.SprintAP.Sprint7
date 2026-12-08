using Project.V3.Lib.Models;
using Project.V3.Lib.Services;

namespace Project.V3.Tests;

[TestClass]
public sealed class UniversityValidatorTests
{
    [TestMethod]
    public void ValidateData_DemoSetIsValid()
    {
        UniversityValidator.ValidateData(DemoDataFactory.Create());
    }

    [TestMethod]
    public void ValidateTeacher_RejectsEmptyFullName()
    {
        var data = DemoDataFactory.Create();
        var teacher = data.Teachers[0] with { FullName = "  " };

        var exception = TestAssertions.Throws<UniversityValidationException>(() =>
            UniversityValidator.ValidateTeacher(teacher, data, teacher.Number));

        StringAssert.Contains(exception.Message, "ФИО");
    }

    [TestMethod]
    public void ValidateTeacher_RejectsUnknownDepartment()
    {
        var data = DemoDataFactory.Create();
        var teacher = data.Teachers[0] with { DepartmentCode = "UNKNOWN" };

        var exception = TestAssertions.Throws<UniversityValidationException>(() =>
            UniversityValidator.ValidateTeacher(teacher, data, teacher.Number));

        StringAssert.Contains(exception.Message, "Кафедра");
    }

    [TestMethod]
    public void ValidateTeacher_RejectsDuplicateNumber()
    {
        var data = DemoDataFactory.Create();
        var teacher = data.Teachers[0];

        var exception = TestAssertions.Throws<UniversityValidationException>(() =>
            UniversityValidator.ValidateTeacher(teacher, data));

        StringAssert.Contains(exception.Message, "уже существует");
    }

    [TestMethod]
    public void ValidateSubject_RejectsInvalidControlType()
    {
        var data = DemoDataFactory.Create();
        var subject = data.Subjects[0] with { ControlType = "Собеседование" };

        var exception = TestAssertions.Throws<UniversityValidationException>(() =>
            UniversityValidator.ValidateSubject(subject, data, subject.Code));

        StringAssert.Contains(exception.Message, "тип контроля");
    }

    [TestMethod]
    public void ValidateSubject_RejectsZeroHours()
    {
        var data = DemoDataFactory.Create();
        var subject = data.Subjects[0] with { Hours = 0 };

        var exception = TestAssertions.Throws<UniversityValidationException>(() =>
            UniversityValidator.ValidateSubject(subject, data, subject.Code));

        StringAssert.Contains(exception.Message, "больше нуля");
    }

    [TestMethod]
    public void ValidateDepartment_RejectsUnknownHead()
    {
        var data = DemoDataFactory.Create();
        var department = data.Departments[0] with { HeadTeacherNumber = 999 };

        var exception = TestAssertions.Throws<UniversityValidationException>(() =>
            UniversityValidator.ValidateDepartment(department, data, department.Code));

        StringAssert.Contains(exception.Message, "999");
    }

    [TestMethod]
    public void ValidateData_RejectsBrokenReference()
    {
        var data = DemoDataFactory.Create();
        data.Teachers[0] = data.Teachers[0] with { RoomNumber = "999" };

        var exception = TestAssertions.Throws<UniversityValidationException>(() =>
            UniversityValidator.ValidateData(data));

        StringAssert.Contains(exception.Message, "999");
    }

    [TestMethod]
    public void ValidateRoom_RejectsNonPositiveCapacity()
    {
        var data = DemoDataFactory.Create();
        var room = data.Rooms[0] with { Capacity = 0 };

        var exception = TestAssertions.Throws<UniversityValidationException>(() =>
            UniversityValidator.ValidateRoom(room, data, room.Number));

        StringAssert.Contains(exception.Message, "Вместимость");
    }

    [TestMethod]
    public void Normalize_TrimsAllStringFields()
    {
        var teacher = UniversityValidator.Normalize(new Teacher
        {
            Number = 1,
            FullName = "  Иванов Иван Иванович ",
            Address = " Москва ",
            Position = " Доцент ",
            DepartmentCode = " CS ",
            SubjectCode = " CS101 ",
            RoomNumber = " 101 "
        });

        Assert.AreEqual("Иванов Иван Иванович", teacher.FullName);
        Assert.AreEqual("Москва", teacher.Address);
        Assert.AreEqual("CS101", teacher.SubjectCode);
    }
}
