namespace Project.V3.Lib.Services;

/// <summary>Нарушение бизнес-правил или целостности данных.</summary>
public sealed class UniversityValidationException : Exception
{
    public UniversityValidationException(string message) : base(message)
    {
    }
}
