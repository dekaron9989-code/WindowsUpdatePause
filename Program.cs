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

        //退出码约定（1.0.6 起固定，方便批处理判断）
        private const int ExitOk = 0;
        private const int ExitFailed = 1;
        private const int ExitBadArgs = 2;
        private const int ExitNeedAdmin = 3;
        //暂停天数上限，与界面上的输入框保持一致
        private const int MaxDays = 3650;

        [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool AttachConsole(int dwProcessId);

        //命令行模式下把输出接到调用方的控制台，便于重定向到文件
        private static bool consoleReady = false;
        private static void EnsureConsole()
        {
            if (consoleReady) return;
            consoleReady = true;
            try
            {
                AttachConsole(-1);
            }
            catch
            {
                // 没有父控制台（比如双击运行）时忽略，后面统一用弹窗提示
            }
        }

        private static void WriteOut(string text)
        {
            if (!consoleReady) return;
            try
            {
                Console.WriteLine(text);
            }
            catch
            {
                // 输出失败不影响主流程
            }
        }

        private static string UsageText()
        {
            return
                "用法：" + "\r\n" +
                "  WindowsUpdatePause.exe                      打开界面" + "\r\n" +
                "  WindowsUpdatePause.exe /days 730 [参数]     暂停指定天数（0~" + MaxDays + "，0 表示恢复）" + "\r\n" +
                "  WindowsUpdatePause.exe /pause 2028-12-12    暂停到指定日期（不能是过去）" + "\r\n" +
                "  WindowsUpdatePause.exe /resume              恢复更新（清除暂停标记）" + "\r\n" +
                "  WindowsUpdatePause.exe /driver on|off       屏蔽 / 恢复驱动更新" + "\r\n" +
                "  WindowsUpdatePause.exe /status              只读打印当前状态" + "\r\n" +
                "  WindowsUpdatePause.exe /version             打印版本号" + "\r\n" +
                "  WindowsUpdatePause.exe /help                显示本帮助" + "\r\n" +
                "附加参数：/silent 不弹窗，只写日志" + "\r\n" +
                "退出码：0 成功  1 执行失败  2 参数错误  3 需要管理员权限";
        }

        //解析并执行命令行参数；返回 false 表示没有可用参数，应正常启动界面
        //支持：/days 730、/pause 2028-12-12（或 20281212）、/resume、/driver on|off、/status、/help、/version、/silent
        private static bool TryRunCommandLine(string[] args, out int exitCode)
        {
            exitCode = ExitOk;
            if (args == null || args.Length == 0) return false;

            EnsureConsole();

            bool silent = false;
            bool resume = false;

            //先扫一遍 /silent：即使它写在不合法参数后面，也不该因为参数错误弹框卡住批处理
            for (int i = 0; i < args.Length; i++)
            {
                string probe = args[i] == null ? "" : args[i].Trim().ToLowerInvariant();
                if (probe == "/silent" || probe == "-silent") silent = true;
            }
            bool hasAction = false;
            bool hasStatus = false;
            bool hasHelp = false;
            bool hasVersion = false;
            bool daysSet = false;
            int days = -1;
            bool? driverBlock = null;
            string parseError = null;

            for (int i = 0; i < args.Length && parseError == null; i++)
            {
                string raw = args[i] == null ? "" : args[i].Trim();
                if (raw.Length == 0) continue;
                string lower = raw.ToLowerInvariant();

                switch (lower)
                {
                    case "/silent":
                    case "-silent":
                        silent = true;
                        break;

                    case "/resume":
                    case "-resume":
                        if (resume) { parseError = "/resume 重复指定"; break; }
                        resume = true;
                        hasAction = true;
                        break;

                    case "/status":
                    case "-status":
                        hasStatus = true;
                        break;

                    case "/help":
                    case "/?":
                    case "-h":
                    case "-help":
                        hasHelp = true;
                        break;

                    case "/version":
                    case "-version":
                        hasVersion = true;
                        break;

                    case "/days":
                    case "-days":
                        {
                            string value = NextValue(args, ref i);
                            if (value == null) { parseError = "/days 后面缺少天数"; break; }

                            int parsed;
                            if (!int.TryParse(value, out parsed))
                            {
                                parseError = "/days 的天数不是整数：" + value;
                                break;
                            }
                            if (parsed < 0 || parsed > MaxDays)
                            {
                                parseError = "/days 超出范围 0~" + MaxDays + "：" + value;
                                break;
                            }

                            days = parsed;
                            daysSet = true;
                            hasAction = true;
                        }
                        break;

                    case "/pause":
                    case "-pause":
                        {
                            string value = NextValue(args, ref i);
                            if (value == null) { parseError = "/pause 后面缺少日期"; break; }

                            DateTime target;
                            if (!TryParseDate(value, out target))
                            {
                                parseError = "/pause 的日期格式不对：" + value + "（可用 2028-12-12 / 2028/12/12 / 20281212）";
                                break;
                            }

                            int parsed = (int)(target.Date - DateTime.Today).TotalDays;
                            if (parsed < 0)
                            {
                                parseError = "/pause 不能是过去的日期：" + value + "（要恢复更新请用 /resume）";
                                break;
                            }
                            if (parsed > MaxDays)
                            {
                                parseError = "/pause 距今超过 " + MaxDays + " 天：" + value;
                                break;
                            }

                            days = parsed;
                            daysSet = true;
                            hasAction = true;
                        }
                        break;

                    case "/driver":
                    case "-driver":
                        {
                            string value = NextValue(args, ref i);
                            if (value == null) { parseError = "/driver 后面缺少 on/off"; break; }

                            string v = value.ToLowerInvariant();
                            if (v == "on" || v == "1" || v == "true") driverBlock = true;
                            else if (v == "off" || v == "0" || v == "false") driverBlock = false;
                            else
                            {
                                parseError = "/driver 只能是 on 或 off：" + value;
                                break;
                            }

                            hasAction = true;
                        }
                        break;

                    default:
                        parseError = "未知参数：" + raw;
                        break;
                }
            }

            //帮助 / 版本：不执行任何写入，也不需要管理员权限
            if (hasHelp)
            {
                WriteOut(UsageText());
                exitCode = ExitOk;
                return true;
            }
            if (hasVersion)
            {
                WriteOut(Main_Window.Title + " " + Main_Window.Version);
                exitCode = ExitOk;
                return true;
            }

            //参数错误：统一按“参数错误”处理，不再猜用户的意图
            if (parseError == null && resume && daysSet)
            {
                parseError = "/resume 与 /days、/pause 不能同时使用";
            }
            if (parseError != null)
            {
                Main_Window.Log("ERROR", "命令行参数错误：" + parseError + "（原始：" + string.Join(" ", args) + "）");
                WriteOut("参数错误：" + parseError);
                WriteOut(string.Empty);
                WriteOut(UsageText());

                if (!silent)
                {
                    MessageBox.Show("参数错误：" + parseError + "\r\n\r\n" + UsageText(),
                        Main_Window.Title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                exitCode = ExitBadArgs;
                return true;
            }

            //只读状态查询
            if (hasStatus)
            {
                string status = BuildStatusText();
                WriteOut(Main_Window.Title + " " + Main_Window.Version);
                WriteOut(status.TrimEnd());
                Main_Window.Log("INFO", "命令行查询状态：" + status.Replace("\r", " ").Replace("\n", " "));
                exitCode = ExitOk;
                return true;
            }

            //只有 /silent 而没有实际动作时，仍然打开界面
            if (!hasAction) return false;

            string error = null;
            bool ok = true;

            if (resume)
            {
                ok = Main_Window.TryApplyPause(0, out error);
                WriteOut(ok ? "已恢复更新：暂停标记已清除" : ("恢复失败：" + (error == null ? "未知错误" : error)));
            }
            else if (daysSet)
            {
                ok = Main_Window.TryApplyPause(days, out error);
                WriteOut(ok ? ("已暂停 " + days + " 天") : ("暂停失败：" + (error == null ? "未知错误" : error)));
            }

            if (ok && driverBlock.HasValue)
            {
                ok = Main_Window.TrySetDriverUpdateBlocked(driverBlock.Value, out error);
                WriteOut(ok
                    ? (driverBlock.Value ? "已屏蔽驱动更新" : "已恢复驱动更新")
                    : ("驱动策略设置失败：" + (error == null ? "未知错误" : error)));
            }

            if (ok)
            {
                WriteOut(BuildStatusText().TrimEnd());
            }

            Main_Window.Log(ok ? "INFO" : "ERROR",
                "命令行执行完成：" + string.Join(" ", args) + (ok ? " → 成功" : " → 失败：" + error));

            if (ok)
            {
                exitCode = ExitOk;
            }
            else if (!Main_Window.IsAdministrator())
            {
                exitCode = ExitNeedAdmin;
            }
            else
            {
                exitCode = ExitFailed;
            }

            if (!silent)
            {
                MessageBox.Show(
                    ok ? "命令行执行成功。" : ("命令行执行失败：" + (string.IsNullOrEmpty(error) ? "未知错误" : error)),
                    Main_Window.Title,
                    MessageBoxButtons.OK,
                    ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
            }

            return true;
        }

        //取参数值：下一个是另一个参数（以 / 或 - 开头）时视为缺值
        private static string NextValue(string[] args, ref int index)
        {
            if (index + 1 >= args.Length) return null;

            string value = args[index + 1] == null ? "" : args[index + 1].Trim();
            if (value.Length == 0) return null;
            if (value.StartsWith("/") || value.StartsWith("-")) return null;

            index++;
            return value;
        }

        //只读状态文本（命令行 /status 使用）
        private static string BuildStatusText()
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();

            int? maxDays = Main_Window.ReadMaxPauseDays();
            DateTime? start = Main_Window.ReadPauseStart();
            DateTime? expiry = Main_Window.ReadPauseExpiry();
            int? remaining = Main_Window.ReadPauseRemainingDays();

            sb.AppendLine("暂停上限：" + (maxDays.HasValue ? maxDays.Value + " 天" : "未设置"));
            sb.AppendLine("开始时间：" + (start.HasValue ? start.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") : "—"));

            if (expiry.HasValue)
            {
                sb.AppendLine("结束时间：" + expiry.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") +
                              (remaining.HasValue ? "（剩 " + remaining.Value + " 天）" : "（已到期）"));
            }
            else
            {
                sb.AppendLine("结束时间：—（当前未暂停）");
            }

            sb.AppendLine("驱动更新：" + (Main_Window.IsDriverUpdateBlocked() ? "已屏蔽" : "正常接收"));

            return sb.ToString();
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