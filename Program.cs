#nullable enable

using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using Ripify.Helpers;

namespace Ripify
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += ExceptionHandler.ThreadExceptionHandler;
            AppDomain.CurrentDomain.UnhandledException += ExceptionHandler.UnhandledExceptionHandler;
            TaskScheduler.UnobservedTaskException += ExceptionHandler.UnobservedTaskExceptionHandler;

            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }
}
