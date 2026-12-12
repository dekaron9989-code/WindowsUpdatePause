using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsUpdatePause
{
    static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            //【修复】兜底异常处理：未捕获的异常不再直接崩溃，而是给出可读提示
            Application.ThreadException += new ThreadExceptionEventHandler(Application_ThreadException);
            AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler(CurrentDomain_UnhandledException);

            try
            {
                Application.Run(new Main_Window());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "程序启动时发生异常：\n" + ex.Message +
                    "\n\n请尝试右键“以管理员身份运行”。",
                    "Windows更新暂停器",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
        {
            ShowError(e.Exception);
        }

        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            ShowError(e.ExceptionObject as Exception);
        }

        private static void ShowError(Exception ex)
        {
            try
            {
                Main_Window.Log("ERROR", ex == null ? "未知异常" : ex.ToString());
            }
            catch
            {
                // 忽略日志写入失败
            }

            MessageBox.Show(
                "发生未处理的异常：\n" + (ex == null ? "未知错误" : ex.Message),
                "Windows更新暂停器",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
