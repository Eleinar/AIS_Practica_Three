using System.Text;
using ConsoleApp;
using Shared;
using WinForms;

namespace Presenter
{
    /// <summary>
    /// Единая точка запуска приложения. Пользователь выбирает, какую View запустить (консоль или WinForms),
    /// а связывание выбранной View с Model выполняет <see cref="AppComposer"/>.
    /// Сами проекты View самостоятельно не запускаются
    /// </summary>
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Корректный вывод кириллицы в Windows-консоли
            Console.OutputEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
            Console.InputEncoding = Encoding.UTF8;

            switch (ChooseView())
            {
                case "1":
                    RunConsole();
                    break;
                case "2":
                    RunWinForms();
                    break;
            }
        }

        /// <summary>
        /// Спрашивает, какое представление запустить
        /// </summary>
        /// <returns>«1» — консоль, «2» — WinForms, «0» (или конец ввода) — выход</returns>
        private static string ChooseView()
        {
            while (true)
            {
                Console.WriteLine("========== АВТОПАРК ==========\n");
                Console.WriteLine("Выберите интерфейс:");
                Console.WriteLine("1. Консоль");
                Console.WriteLine("2. Windows Forms");
                Console.WriteLine("0. Выход");
                Console.Write("\nВаш выбор: ");

                string? choice = Console.ReadLine()?.Trim();
                if (choice == null)
                    return "0";
                if (choice is "0" or "1" or "2")
                    return choice;

                Console.WriteLine("\nНеизвестная команда.\n");
            }
        }

        /// <summary>
        /// Запускает консольную View
        /// </summary>
        private static void RunConsole()
        {
            ConsoleMainView view = new();
            using IDisposable? presenter = TryCompose(view);
            if (presenter == null)
                return;

            view.Run();
        }

        /// <summary>
        /// Запускает View на Windows Forms
        /// </summary>
        private static void RunWinForms()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            MainForm view = new();
            using IDisposable? presenter = TryCompose(view);
            if (presenter == null)
                return;

            Console.WriteLine("Приложение запущено. Закройте окно, чтобы завершить работу.");
            Application.Run(view);
        }

        /// <summary>
        /// Связывает View и Model; при ошибке выводит причину и возвращает null
        /// </summary>
        private static IDisposable? TryCompose(IMainView view)
        {
            try
            {
                return AppComposer.Compose(view);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Не удалось запустить приложение.");
                Console.WriteLine(ex.InnerException?.Message ?? ex.Message);
                Console.WriteLine("\nНажмите Enter, чтобы выйти...");
                Console.ReadLine();
                return null;
            }
        }
    }
}
