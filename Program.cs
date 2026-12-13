using System;
using System.Collections.Generic;
using System.Globalization;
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
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            //【修复】兜底异常处理：未捕获的异常不再直接崩溃，而是给出可读提示
            Application.ThreadException += new ThreadExceptionEventHandler(Application_ThreadException);
            AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler(CurrentDomain_UnhandledException);

            //【1.0.5】命令行模式：带参数时不弹界面，适合批处理 / 计划任务调用
            int exitCode;
            if (TryRunCommandLine(args, out exitCode))
            {
                Environment.Exit(exitCode);
                return;
            }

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

        //解析并执行命令行参数；返回 false 表示没有可用参数，应正常启动界面
        //支持：/days 730、/pause 2028-12-12（或 20281212）、/resume、/driver on|off、/silent
        private static bool TryRunCommandLine(string[] args, out int exitCode)
        {
            exitCode = 0;
            if (args == null || args.Length == 0) return false;

            bool silent = false;
            bool resume = false;
            bool hasAction = false;
            int days = -1;
            bool? driverBlock = null;

            for (int i = 0; i < args.Length; i++)
            {
                string arg = args[i] == null ? "" : args[i].Trim();
                if (arg.Length == 0) continue;
                string lower = arg.ToLowerInvariant();

                if (lower == "/silent" || lower == "-silent")
                {
                    silent = true;
                }
                else if (lower == "/resume" || lower == "-resume")
                {
                    resume = true;
                    hasAction = true;
                }
                else if ((lower == "/days" || lower == "-days") && i + 1 < args.Length)
                {
                    int parsed;
                    if (int.TryParse((args[++i] == null ? "" : args[i].Trim()), out parsed))
                    {
                        days = parsed;
                        hasAction = true;
                    }
                }
                else if ((lower == "/pause" || lower == "-pause") && i + 1 < args.Length)
                {
                    DateTime target;
                    if (TryParseDate(args[++i], out target))
                    {
                        days = (int)(target.Date - DateTime.Today).TotalDays;
                        hasAction = true;
                    }
                    else
                    {
                        exitCode = 2;
                        return true;
                    }
                }
                else if ((lower == "/driver" || lower == "-driver") && i + 1 < args.Length)
                {
                    string value = (args[++i] == null ? "" : args[i].Trim()).ToLowerInvariant();
                    driverBlock = (value == "on" || value == "1" || value == "true");
                    hasAction = true;
                }
            }

            //只有 /silent 而没有实际动作时，仍然打开界面
            if (!hasAction) return false;

            string error = null;
            bool ok = true;

            if (resume)
            {
                ok = Main_Window.TryApplyPause(0, out error);
            }
            else if (days >= 0)
            {
                ok = Main_Window.TryApplyPause(days, out error);
            }

            if (ok && driverBlock.HasValue)
            {
                ok = Main_Window.TrySetDriverUpdateBlocked(driverBlock.Value, out error);
            }

            Main_Window.Log(ok ? "INFO" : "ERROR",
                "命令行执行完成：" + string.Join(" ", args) + (ok ? " → 成功" : " → 失败：" + error));

            exitCode = ok ? 0 : 1;

            if (!silent)
            {
                MessageBox.Show(
                    ok ? "命令行执行成功。" : ("命令行执行失败：" + (string.IsNullOrEmpty(error) ? "未知错误" : error)),
                    "Windows更新暂停器",
                    MessageBoxButtons.OK,
                    ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
            }

            return true;
        }

        //支持 2028-12-12 / 2028/12/12 / 20281212 三种写法
        private static bool TryParseDate(string text, out DateTime result)
        {
            result = DateTime.MinValue;
            if (text == null) return false;

            string value = text.Trim();
            string[] formats = new string[] { "yyyy-MM-dd", "yyyy/MM/dd", "yyyyMMdd", "yyyy-M-d" };
            return DateTime.TryParseExact(value, formats, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out result);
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