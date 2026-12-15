using Project.V3.Lib.Services;
using Project.V3.Lib.Storage;

namespace Project.V3.Tests;

[TestClass]
public sealed class UniversityCsvRepositoryTests
{
    private string _directory = string.Empty;

    [TestInitialize]
    public void SetUp()
    {
        _directory = Path.Combine(Path.GetTempPath(), "TyuiuSprint7Tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_directory);
    }

    [TestCleanup]
    public void TearDown()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    [TestMethod]
    public void Save_WritesAllRequiredFiles()
    {
        var repository = new UniversityCsvRepository();

        repository.Save(_directory, DemoDataFactory.Create());

        Assert.IsTrue(File.Exists(Path.Combine(_directory, UniversityCsvRepository.TeachersFileName)));
        Assert.IsTrue(File.Exists(Path.Combine(_directory, UniversityCsvRepository.SubjectsFileName)));
        Assert.IsTrue(File.Exists(Path.Combine(_directory, UniversityCsvRepository.DepartmentsFileName)));
        Assert.IsTrue(File.Exists(Path.Combine(_directory, UniversityCsvRepository.RoomsFileName)));
    }

    [TestMethod]
    public void SaveAndLoad_RoundTripsAllEntities()
    {
        var repository = new UniversityCsvRepository();
        var original = DemoDataFactory.Create();

        repository.Save(_directory, original);
        var loaded = repository.Load(_directory);

        Assert.AreEqual(original.Teachers.Count, loaded.Teachers.Count);
        Assert.AreEqual(original.Subjects.Count, loaded.Subjects.Count);
        Assert.AreEqual(original.Departments.Count, loaded.Departments.Count);
        Assert.AreEqual(original.Rooms.Count, loaded.Rooms.Count);

        var teacher = loaded.Teachers.Single(item => item.Number == 1);
        Assert.AreEqual("Иванов Иван Иванович", teacher.FullName);
        Assert.AreEqual("г. Тюмень, ул. Ленина, д. 10, кв. 4", teacher.Address);
        Assert.AreEqual("CS", teacher.DepartmentCode);

        var department = loaded.Departments.Single(item => item.Code == "CS");
        Assert.AreEqual(1, department.HeadTeacherNumber);
    }

    [TestMethod]
    public void Load_ThrowsWhenDataFolderIsEmpty()
    {
        var exception = TestAssertions.Throws<FileNotFoundException>(() =>
            new UniversityCsvRepository().Load(_directory));

        StringAssert.Contains(exception.Message, UniversityCsvRepository.TeachersFileName);
    }

    [TestMethod]
    public void Load_ThrowsWhenRequiredColumnIsMissing()
    {
        var repository = new UniversityCsvRepository();
        repository.Save(_directory, DemoDataFactory.Create());
        File.WriteAllText(
            Path.Combine(_directory, UniversityCsvRepository.TeachersFileName),
            "Number;FullName\r\n1;Иванов Иван\r\n");

        var exception = TestAssertions.Throws<DataFileException>(() =>
            repository.Load(_directory));

        StringAssert.Contains(exception.Message, "DepartmentCode");
    }

    [TestMethod]
    public void Load_ThrowsDataFileExceptionForInvalidNumber()
    {
        var repository = new UniversityCsvRepository();
        repository.Save(_directory, DemoDataFactory.Create());
        File.WriteAllText(
            Path.Combine(_directory, UniversityCsvRepository.RoomsFileName),
            "Number;Building;Capacity\r\n101;Корпус № 1, ул. Володарского, 38;много\r\n");

        var exception = TestAssertions.Throws<DataFileException>(() =>
            repository.Load(_directory));

        StringAssert.Contains(exception.Message, "Capacity");
    }
}
