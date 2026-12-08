using System.Text;

namespace Project.V3.Lib.Storage;

/// <summary>
/// Минимальный CSV-парсер с поддержкой кавычек, экранированных кавычек,
/// переводов строк внутри полей и автоопределением разделителя.
/// </summary>
public static class CsvParser
{
    public static char DetectDelimiter(string content)
    {
        ArgumentNullException.ThrowIfNull(content);

        var inQuotes = false;
        var commas = 0;
        var semicolons = 0;

        foreach (var ch in content)
        {
            if (ch == '"')
            {
                inQuotes = !inQuotes;
                continue;
            }

            if (inQuotes)
            {
                continue;
            }

            if (ch is '\r' or '\n')
            {
                break;
            }

            if (ch == ',')
            {
                commas++;
            }
            else if (ch == ';')
            {
                semicolons++;
            }
        }

        return commas > semicolons ? ',' : ';';
    }

    public static IReadOnlyList<string[]> Parse(string content, char delimiter)
    {
        ArgumentNullException.ThrowIfNull(content);

        var rows = new List<string[]>();
        var fields = new List<string>();
        var field = new StringBuilder();
        var inQuotes = false;

        for (var index = 0; index < content.Length; index++)
        {
            var ch = content[index];

            if (inQuotes)
            {
                if (ch == '"')
                {
                    if (index + 1 < content.Length && content[index + 1] == '"')
                    {
                        field.Append('"');
                        index++;
                    }
                    else
                    {
                        inQuotes = false;
                    }
                }
                else
                {
                    field.Append(ch);
                }

                continue;
            }

            if (ch == '"' && field.Length == 0)
            {
                inQuotes = true;
            }
            else if (ch == delimiter)
            {
                fields.Add(field.ToString());
                field.Clear();
            }
            else if (ch is '\r' or '\n')
            {
                if (ch == '\r' && index + 1 < content.Length && content[index + 1] == '\n')
                {
                    index++;
                }

                fields.Add(field.ToString());
                AddRow(rows, fields);
                fields.Clear();
                field.Clear();
            }
            else
            {
                field.Append(ch);
            }
        }

        if (field.Length > 0 || fields.Count > 0)
        {
            fields.Add(field.ToString());
            AddRow(rows, fields);
        }

        return rows;
    }

    private static void AddRow(List<string[]> rows, List<string> fields)
    {
        if (fields.Count == 0)
        {
            return;
        }

        // Полностью пустые строки пропускаем, но строку, состоящую из разделителей,
        // считаем данными с пустыми значениями.
        if (fields.Count == 1 && string.IsNullOrWhiteSpace(fields[0]))
        {
            return;
        }

        rows.Add(fields.ToArray());
    }
}
