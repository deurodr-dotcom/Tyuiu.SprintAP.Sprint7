using System.Text;

namespace Project.V3.Lib.Storage;

/// <summary>Запись CSV-файлов в UTF-8 с BOM (для корректного открытия в Excel).</summary>
public static class CsvWriter
{
    public static void WriteFile(string path, IEnumerable<string[]> rows, char delimiter = ';')
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentNullException.ThrowIfNull(rows);

        var builder = new StringBuilder();
        foreach (var row in rows)
        {
            builder.AppendJoin(delimiter, row.Select(value => Escape(value, delimiter)));
            builder.Append("\r\n");
        }

        var directory = Path.GetDirectoryName(Path.GetFullPath(path));
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var temporaryPath = path + ".tmp";
        try
        {
            File.WriteAllText(temporaryPath, builder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
            File.Move(temporaryPath, path, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporaryPath))
            {
                File.Delete(temporaryPath);
            }
        }
    }

    public static string Escape(string? value, char delimiter)
    {
        value ??= string.Empty;

        if (value.Contains(delimiter) ||
            value.Contains('"') ||
            value.Contains('\r') ||
            value.Contains('\n'))
        {
            return "\"" + value.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"";
        }

        return value;
    }
}
