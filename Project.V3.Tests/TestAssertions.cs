namespace Project.V3.Tests;

internal static class TestAssertions
{
    public static TException Throws<TException>(Action action) where TException : Exception
    {
        try
        {
            action();
        }
        catch (TException exception)
        {
            return exception;
        }
        catch (Exception exception)
        {
            Assert.Fail($"Ожидалось исключение {typeof(TException).Name}, получено {exception.GetType().Name}: {exception.Message}");
        }

        Assert.Fail($"Ожидалось исключение {typeof(TException).Name}, но исключение не было выброшено.");
        throw new InvalidOperationException();
    }
}
