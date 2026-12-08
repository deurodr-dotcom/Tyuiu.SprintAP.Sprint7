namespace Project.V3.Lib.Storage;

/// <summary>Ошибка чтения или записи CSV-файла.</summary>
public sealed class DataFileException : Exception
{
    public DataFileException(string message) : base(message)
    {
    }

    public DataFileException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
