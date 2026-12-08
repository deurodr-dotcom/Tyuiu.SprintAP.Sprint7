using Project.V3.Lib.Storage;

namespace Project.V3.Tests;

[TestClass]
public sealed class CsvParserTests
{
    [TestMethod]
    public void Parse_HandlesQuotedDelimiterAndEscapedQuotes()
    {
        const string content = "Number;Name\r\n1;\"Иванов, Иван\"\r\n2;\"Он сказал \"\"привет\"\"\"";

        var rows = CsvParser.Parse(content, ';');

        Assert.AreEqual(3, rows.Count);
        CollectionAssert.AreEqual(new[] { "Number", "Name" }, rows[0]);
        CollectionAssert.AreEqual(new[] { "1", "Иванов, Иван" }, rows[1]);
        CollectionAssert.AreEqual(new[] { "2", "Он сказал \"привет\"" }, rows[2]);
    }

    [TestMethod]
    public void Parse_HandlesNewLineInsideQuotedField()
    {
        const string content = "A;B\r\n1;\"первая строка\r\nвторая строка\"\r\n2;значение";

        var rows = CsvParser.Parse(content, ';');

        Assert.AreEqual(3, rows.Count);
        Assert.AreEqual("первая строка\r\nвторая строка", rows[1][1]);
        Assert.AreEqual("значение", rows[2][1]);
    }

    [TestMethod]
    public void DetectDelimiter_SelectsCommaWhenPresent()
    {
        const string content = "Code,Title,Hours\r\nCS101,Программирование,144\r\n";

        Assert.AreEqual(',', CsvParser.DetectDelimiter(content));
    }

    [TestMethod]
    public void DetectDelimiter_SelectsSemicolonByDefault()
    {
        Assert.AreEqual(';', CsvParser.DetectDelimiter("A;B;C\r\n1;2;3"));
    }

    [TestMethod]
    public void Escape_QuotesWhenValueContainsDelimiterOrQuotes()
    {
        Assert.AreEqual("обычное значение", CsvWriter.Escape("обычное значение", ';'));
        Assert.AreEqual("\"Москва, ул. Мира\"", CsvWriter.Escape("Москва, ул. Мира", ','));
        Assert.AreEqual("\"Он сказал \"\"да\"\"\"", CsvWriter.Escape("Он сказал \"да\"", ';'));
    }
}
