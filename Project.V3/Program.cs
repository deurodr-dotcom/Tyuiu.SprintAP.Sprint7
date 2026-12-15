using Project.V3.Forms;

namespace Project.V3;

internal static class Program
{
    private static readonly string LogPath = Path.Combine(Path.GetTempPath(), "TyuiuSprint7-error.log");

    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.ThreadException += (_, args) =>
        {
            LogException("UI thread exception", args.Exception);
            MessageBox.Show(
                "Произошла непредвиденная ошибка:\n\n" + args.Exception.Message,
                "АИС «Тюменский индустриальный университет» (ТИУ)",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        };
        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            if (args.ExceptionObject is Exception exception)
            {
                LogException("Unhandled exception", exception);
                MessageBox.Show(
                    "Критическая ошибка:\n\n" + exception.Message,
                    "АИС «Тюменский индустриальный университет» (ТИУ)",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        };

        try
        {
            Application.Run(new MainForm_AP());
        }
        catch (Exception exception)
        {
            LogException("Fatal startup exception", exception);
            MessageBox.Show(
                "Не удалось запустить приложение:\n\n" + exception.Message +
                "\n\nПодробности записаны в файл:\n" + LogPath,
                "АИС «Тюменский индустриальный университет» (ТИУ)",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            throw;
        }
    }

    private static void LogException(string caption, Exception exception)
    {
        try
        {
            File.AppendAllText(
                LogPath,
                $"[{DateTime.Now:dd.MM.yyyy HH:mm:ss}] {caption}{Environment.NewLine}{exception}{Environment.NewLine}{Environment.NewLine}");
        }
        catch
        {
            // Запись журнала не должна скрывать исходную ошибку.
        }
    }
}

