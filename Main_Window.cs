using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;
using System.Windows.Forms.VisualStyles;

namespace WindowsUpdatePause
{
    public partial class Main_Window: AntdUI.Window
    {
        //函数========================================================================================
        //写配置项
        public void Legacy_WriteConfig(string filePath, string key, string value)
        {
            // 检查文件是否存在，如果不存在则创建
            if (!File.Exists(filePath))
            {
                File.Create(filePath).Close();
            }

            // 读取所有行
            var lines = File.ReadAllLines(filePath);
            var newLines = new List<string>();

            bool keyExists = false;
            foreach (var line in lines)
            {
                // 如果键存在，则更新值
                if (line.StartsWith(key + "="))
                {
                    newLines.Add(key + "=" + value);
                    keyExists = true;
                }
                else
                {
                    newLines.Add(line);
                }
            }

            // 如果键不存在，则添加新键值对
            if (!keyExists)
            {
                newLines.Add(key + "=" + value);
            }

            // 写回文件
            File.WriteAllLines(filePath, newLines);
        }

        //读配置项
        public string Legacy_ReadConfig(string filePath, string key)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("配置文件未找到", filePath);
            }

            var lines = File.ReadAllLines(filePath);
            foreach (var line in lines)
            {
                if (line.StartsWith(key + "="))
                {
                    return line.Substring(key.Length + 1);
                }
            }

            throw new KeyNotFoundException(string.Format("键 {0} 未找到", key));
        }

        //HTTP读取文件
        public static string HttpReadFile(string url)
        {
            try
            {
                // 设置安全协议类型（支持TLS 1.2/1.1/1.0）
                ServicePointManager.SecurityProtocol =
                    SecurityProtocolType.Tls12 |
                    SecurityProtocolType.Tls11 |
                    SecurityProtocolType.Tls;

                // 创建带自定义验证的HttpClient
                using (var handler = new HttpClientHandler())
                using (var client = new HttpClient(handler))
                {
                    // 忽略SSL证书验证
                    handler.ServerCertificateCustomValidationCallback =
                        (sender, cert, chain, sslPolicyErrors) => true;

                    // 设置超时时间（10秒）
                    client.Timeout = TimeSpan.FromSeconds(10);

                    // 添加浏览器User-Agent
                    client.DefaultRequestHeaders.UserAgent.ParseAdd(
                        "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 " +
                        "(KHTML, like Gecko) Chrome/91.0.4472.124 Safari/537.36");

                    // 发送GET请求
                    var response = client.GetAsync(url).Result;
                    response.EnsureSuccessStatusCode();

                    // 读取字节内容
                    var bytes = response.Content.ReadAsByteArrayAsync().Result;

                    // 检测编码
                    var encoding = HttpReadFile_DetectEncoding(response, bytes);

                    // 转换为字符串
                    return encoding.GetString(bytes);
                }
            }
            catch
            {
                return string.Empty;
            }
        }

        //HTTPS读文件(检测编码)
        private static Encoding HttpReadFile_DetectEncoding(HttpResponseMessage response, byte[] bytes)
        {
            try
            {
                // 从Content-Type头获取编码
                var contentType = response.Content.Headers.ContentType;
                if (contentType != null && contentType.CharSet != null)
                {
                    return Encoding.GetEncoding(contentType.CharSet);
                }
            }
            catch
            {
                // 忽略编码解析错误
            }

            // 尝试通过BOM检测编码
            if (bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF)
                return Encoding.UTF8;
            if (bytes.Length >= 2 && bytes[0] == 0xFE && bytes[1] == 0xFF)
                return Encoding.BigEndianUnicode;
            if (bytes.Length >= 2 && bytes[0] == 0xFF && bytes[1] == 0xFE)
                return Encoding.Unicode;

            // 默认使用UTF-8
            return Encoding.UTF8;
        }

        //写日志
        public static void Log(string level, string message)
        {
            try
            {
                // 获取当前时间并格式化（跨天也能区分先后）
                string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                // 构造完整日志条目
                string logContent = "[" + timestamp + "][" + level + "]: " + message;

                // 拼接完整文件路径
                string logPath = Path.Combine(Application.StartupPath, "Log.log");

                // 日志超过 1MB 时轮转一次，只保留上一份，避免长期使用后无限增长
                try
                {
                    FileInfo logInfo = new FileInfo(logPath);
                    if (logInfo.Exists && logInfo.Length > 1024 * 1024)
                    {
                        string oldPath = Path.Combine(Application.StartupPath, "Log.old.log");
                        if (File.Exists(oldPath))
                            File.Delete(oldPath);
                        File.Move(logPath, oldPath);
                    }
                }
                catch
                {
                    // 轮转失败不影响这次写入
                }

                // 使用追加模式写入文件（无 BOM，避免某些编辑器显示乱码）
                using (StreamWriter sw = new StreamWriter(logPath, true, new UTF8Encoding(false)))
                {
                    sw.WriteLine(logContent);
                }
            }
            catch
            {
                // 日志写入失败时不影响主流程
            }
        }

        //文件写一行
        public static void FileAddLine(string content, string filePath)
        {
            using (StreamWriter sw = File.AppendText(filePath))
            {
                sw.WriteLine(content);
            }
        }

        //连通性测试
        public static object CheckUrlConnection(string url)
        {
            // 验证URL格式有效性
            try
            {
                var uri = new Uri(url);
            }
            catch (UriFormatException)
            {
                return "unconnect";
            }

            HttpWebRequest request = null;
            Stopwatch sw = new Stopwatch();

            try
            {
                request = (HttpWebRequest)WebRequest.Create(url);
                request.Timeout = 5000;     // 设置5秒超时
                request.Method = "HEAD";     // 使用HEAD方法减少数据量

                sw.Start();
                using (var response = (HttpWebResponse)request.GetResponse())
                {
                    sw.Stop();
                    return sw.ElapsedMilliseconds;
                }
            }
            catch (WebException ex)
            {
                sw.Stop();
                /* 服务器响应但返回错误状态（如404）的情况
                   仍视为连接成功，返回延迟时间 */
                if (ex.Response != null)
                {
                    return sw.ElapsedMilliseconds;
                }
                return "unconnect"; // 真正无法连接的情况
            }
            catch (Exception)
            {
                return "unconnect";
            }
            finally
            {
                if (request != null)
                {
                    request.Abort(); // 确保释放网络资源
                }
            }
        }

        //执行控制台命令
        public string ExecuteCommand(string command)
        {
            try
            {
                var processInfo = new ProcessStartInfo("cmd.exe", "/c " + command)
                {
                    CreateNoWindow = false,          // 不创建新窗口
                    UseShellExecute = false,        // 不使用系统外壳程序执行
                    RedirectStandardError = true,   // 重定向标准错误
                    RedirectStandardOutput = true   // 重定向标准输出
                };

                using (var process = new Process())
                {
                    process.StartInfo = processInfo;
                    process.Start();

                    // 异步读取输出流和错误流
                    string output = process.StandardOutput.ReadToEnd();
                    string error = process.StandardError.ReadToEnd();

                    process.WaitForExit();  // 等待程序执行完成

                    // 组合输出结果
                    string result = string.IsNullOrEmpty(output) ? "" : output;
                    string errorResult = string.IsNullOrEmpty(error) ? "" : "\n[Error]\n" + error;

                    return string.Format("{0}{1} (ExitCode: {2})", result, errorResult, process.ExitCode);
                }
            }
            catch (Exception ex)
            {
                return "执行命令时发生异常：" + ex.Message;
            }
        }

        //搜索文件内容
        public bool FileSearchText(string filePath, string searchText)
        {
            try
            {
                // 检查搜索文本是否有效
                if (string.IsNullOrEmpty(searchText))
                    return false;

                // 读取文件全部内容
                string fileContent = File.ReadAllText(filePath);

                // 检查内容是否包含目标文本
                return fileContent.Contains(searchText);
            }
            catch (Exception ex)
            {
                // 处理常见文件异常：文件不存在、无法访问或IO错误
                if (ex is FileNotFoundException ||
                    ex is IOException ||
                    ex is UnauthorizedAccessException)
                {
                    return false;
                }
                return false;
            }
        }

        //弹出系统通知
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool DestroyIcon(IntPtr hIcon);

        public static void ShowNotification(string title, string content)
        {
            NotifyIcon notifyIcon = new NotifyIcon();

            // 创建透明图标
            using (Bitmap bmp = new Bitmap(1, 1))
            {
                bmp.SetPixel(0, 0, Color.Transparent);
                IntPtr hIcon = bmp.GetHicon();
                try
                {
                    notifyIcon.Icon = Icon.FromHandle(hIcon);
                }
                finally
                {
                    DestroyIcon(hIcon);
                }
            }

            notifyIcon.Visible = true;

            // 设置通知关闭后的清理操作
            notifyIcon.BalloonTipClosed += (sender, e) =>
            {
                notifyIcon.Visible = false;
                notifyIcon.Dispose();
            };

            // 显示通知（3000ms=3秒显示时间）
            notifyIcon.ShowBalloonTip(3000, title, content, ToolTipIcon.None);
        }

        // 写入配置（无返回值）
        public static void WriteConfig(string filePath, string key, string value)
        {
            Dictionary<string, string> config = new Dictionary<string, string>();

            // 如果文件存在，先读取现有配置
            if (File.Exists(filePath))
            {
                foreach (string line in File.ReadAllLines(filePath))
                {
                    string[] parts = line.Split(new[] { '=' }, 2);
                    if (parts.Length == 2 && !string.IsNullOrWhiteSpace(parts[0]))
                    {
                        config[parts[0].Trim()] = parts[1].Trim();
                    }
                }
            }

            // 添加/更新键值
            config[key] = value;

            // 写入所有配置项
            File.WriteAllLines(filePath,
                config.Select(kvp => kvp.Key + "=" + kvp.Value),
                Encoding.UTF8);
        }

        // 读取配置（返回字符串）
        public static string ReadConfig(string filePath, string key)
        {
            if (!File.Exists(filePath)) return null;

            foreach (string line in File.ReadAllLines(filePath))
            {
                string[] parts = line.Split(new[] { '=' }, 2);
                if (parts.Length == 2 &&
                    parts[0].Trim().Equals(key, StringComparison.OrdinalIgnoreCase))
                {
                    return parts[1].Trim();
                }
            }
            return null;
        }

        //=========================================注册表操作=========================================
        //Windows更新“暂停天数”设置所在的注册表路径（HKLM）
        public const string UpdateSettingsKeyPath = @"SOFTWARE\Microsoft\WindowsUpdate\UX\Settings";
        //暂停天数上限的键名
        public const string MaxPauseDaysValueName = "FlightSettingsMaxPauseDays";
        //暂停更新的“开始时间”键名（UTC，REG_SZ）
        public static readonly string[] PauseStartValueNames = new string[]
        {
            "PauseUpdatesStartTime",
            "PauseFeatureUpdatesStartTime",
            "PauseQualityUpdatesStartTime"
        };
        //暂停更新的“结束/过期时间”键名（UTC，REG_SZ）
        public static readonly string[] PauseEndValueNames = new string[]
        {
            "PauseUpdatesExpiryTime",
            "PauseFeatureUpdatesEndTime",
            "PauseQualityUpdatesEndTime"
        };
        //判断是否处于暂停状态时使用的过期时间键名
        public const string PauseExpiryValueName = "PauseUpdatesExpiryTime";

        //打开64位视图的HKEY_LOCAL_MACHINE
        //【问题1修复】AnyCPU + Prefer32Bit 的进程默认访问的是 WOW6432Node，
        //而Windows更新读取的是64位视图，必须显式指定 RegistryView.Registry64。
        public static RegistryKey OpenLocalMachine64()
        {
            RegistryView view = Environment.Is64BitOperatingSystem
                ? RegistryView.Registry64
                : RegistryView.Default;
            return RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view);
        }

        //判断当前进程是否以管理员身份运行
        public static bool IsAdministrator()
        {
            try
            {
                WindowsIdentity identity = WindowsIdentity.GetCurrent();
                if (identity == null) return false;
                WindowsPrincipal principal = new WindowsPrincipal(identity);
                return principal.IsInRole(WindowsBuiltInRole.Administrator);
            }
            catch
            {
                return false;
            }
        }

        //写注册表项
        //rootKey常用常量
        //Registry.CurrentUser (HKEY_CURRENT_USER)
        //Registry.LocalMachine (HKEY_LOCAL_MACHINE)
        //Registry.ClassesRoot (HKEY_CLASSES_ROOT)

        /*valueKind：支持的类型包括：
        String：字符串值
        DWord：32位整数
        QWord：64位整数
        Binary：二进制数据
        MultiString：字符串数组*/
        public static bool WriteRegistryValue(RegistryKey rootKey, string subKeyPath, string valueName, object value, RegistryValueKind valueKind)
        {
            try
            {
                if (rootKey == null)
                    throw new ArgumentNullException("rootKey");

                if (string.IsNullOrEmpty(subKeyPath))
                    throw new ArgumentException("子项路径不能为空", "subKeyPath");

                //【问题2修复】以可写权限打开子项；失败时返回 false 而不是抛异常导致程序崩溃
                using (RegistryKey subKey = rootKey.CreateSubKey(subKeyPath, RegistryKeyPermissionCheck.ReadWriteSubTree))
                {
                    if (subKey == null) return false;

                    subKey.SetValue(valueName, value, valueKind);
                    return true;
                }
            }
            catch (UnauthorizedAccessException)
            {
                // 权限不足（没有以管理员身份运行）
                Log("ERROR", "写入注册表被拒绝：权限不足，请以管理员身份运行程序");
                return false;
            }
            catch (Exception ex)
            {
                Log("ERROR", "写入注册表失败：" + ex.Message);
                return false;
            }
        }

        //读注册表项
        public static object ReadRegistryValue(RegistryKey rootKey, string subKeyPath, string valueName, object defaultValue = null)
        {
            try
            {
                if (rootKey == null)
                    throw new ArgumentNullException("rootKey");

                if (string.IsNullOrEmpty(subKeyPath))
                    throw new ArgumentException("子项路径不能为空", "subKeyPath");

                using (RegistryKey subKey = rootKey.OpenSubKey(subKeyPath, false))
                {
                    // 子项不存在时返回默认值
                    if (subKey == null) return defaultValue;

                    // 获取值（值不存在时返回默认值）
                    return subKey.GetValue(valueName, defaultValue);
                }
            }
            catch (UnauthorizedAccessException)
            {
                // 读取一般不需要写权限，但被安全策略限制时仍可能抛异常
                Log("ERROR", "读取注册表被拒绝：权限不足");
                return defaultValue;
            }
            catch (Exception ex)
            {
                Log("ERROR", "读取注册表失败：" + ex.Message);
                return defaultValue;
            }
        }

        //读取“暂停天数上限”（64位视图），不存在返回 null
        public static int? ReadMaxPauseDays()
        {
            using (RegistryKey baseKey = OpenLocalMachine64())
            {
                object value = ReadRegistryValue(baseKey, UpdateSettingsKeyPath, MaxPauseDaysValueName, null);
                if (value == null) return null;

                //注册表值可能是 int / long / string，统一做容错转换
                if (value is int) return (int)value;
                if (value is long) return (int)(long)value;

                int result;
                if (int.TryParse(Convert.ToString(value), out result)) return result;
                return null;
            }
        }

        //写入“暂停天数上限”（64位视图），写入后回读校验
        public static bool TryWriteMaxPauseDays(decimal days, out string errorMessage)
        {
            errorMessage = null;

            if (days < 0)
            {
                errorMessage = "暂停天数不能为负数";
                return false;
            }

            if (days > 3650)
            {
                errorMessage = "暂停天数过大，请设置为 0 ~ 3650 之间的值";
                return false;
            }

            int target = (int)decimal.Round(days, 0);

            try
            {
                using (RegistryKey baseKey = OpenLocalMachine64())
                {
                    bool ok = WriteRegistryValue(
                        baseKey,
                        UpdateSettingsKeyPath,
                        MaxPauseDaysValueName,
                        target,
                        RegistryValueKind.DWord);

                    if (!ok)
                    {
                        errorMessage = "写入注册表失败，请确认已以管理员身份运行程序";
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = "写入注册表异常：" + ex.Message;
                return false;
            }

            //回读校验：确认Windows更新实际读取的64位视图中的值已经改变
            int? check = ReadMaxPauseDays();
            if (check == null || check.Value != target)
            {
                errorMessage = "写入后回读校验失败（当前值：" +
                    (check.HasValue ? check.Value.ToString() : "空") + "）";
                return false;
            }

            return true;
        }

        //删除注册表值（不存在时视作成功）
        public static bool DeleteRegistryValue(RegistryKey rootKey, string subKeyPath, string valueName)
        {
            try
            {
                using (RegistryKey subKey = rootKey.OpenSubKey(subKeyPath, true))
                {
                    if (subKey == null) return true;
                    subKey.DeleteValue(valueName, false);
                    return true;
                }
            }
            catch (Exception ex)
            {
                Log("ERROR", "删除注册表值 " + valueName + " 失败：" + ex.Message);
                return false;
            }
        }

        //把时间格式化为Windows更新使用的UTC字符串（yyyy-MM-ddTHH:mm:ssZ）
        public static string FormatUtc(DateTime utcTime)
        {
            return utcTime.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
        }

        //读取暂停更新的过期时间（UTC），未暂停返回 null
        public static DateTime? ReadPauseExpiry()
        {
            using (RegistryKey baseKey = OpenLocalMachine64())
            {
                object value = ReadRegistryValue(baseKey, UpdateSettingsKeyPath, PauseExpiryValueName, null);
                if (value == null) return null;

                string text = Convert.ToString(value);
                if (string.IsNullOrEmpty(text)) return null;

                DateTime parsed;
                if (DateTime.TryParseExact(text, "yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture,
                        DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out parsed))
                {
                    return parsed;
                }

                if (DateTime.TryParse(text, CultureInfo.InvariantCulture,
                        DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out parsed))
                {
                    return parsed;
                }

                return null;
            }
        }

        //剩余暂停天数，未暂停或已过期返回 null
        public static int? ReadPauseRemainingDays()
        {
            DateTime? expiry = ReadPauseExpiry();
            if (!expiry.HasValue) return null;

            double days = (expiry.Value - DateTime.UtcNow).TotalDays;
            if (days <= 0) return null;

            return (int)Math.Ceiling(days);
        }

        //设置暂停更新：写入暂停上限 + 开始时间 + 结束时间
        //days = 0 表示恢复更新（删除暂停时间戳）
        public static bool TryApplyPause(decimal days, out string errorMessage)
        {
            errorMessage = null;

            if (days < 0)
            {
                errorMessage = "暂停天数不能为负数";
                return false;
            }

            if (days > 3650)
            {
                errorMessage = "暂停天数过大，请设置为 0 ~ 3650 之间的值";
                return false;
            }

            int target = (int)decimal.Round(days, 0);
            DateTime nowUtc = DateTime.UtcNow;
            DateTime endUtc = nowUtc.AddDays(target);

            try
            {
                using (RegistryKey baseKey = OpenLocalMachine64())
                {
                    //恢复更新：删除暂停时间戳即可
                    if (target == 0)
                    {
                        bool ok = true;
                        foreach (string name in PauseStartValueNames)
                        {
                            if (!DeleteRegistryValue(baseKey, UpdateSettingsKeyPath, name)) ok = false;
                        }
                        foreach (string name in PauseEndValueNames)
                        {
                            if (!DeleteRegistryValue(baseKey, UpdateSettingsKeyPath, name)) ok = false;
                        }

                        if (!ok)
                        {
                            errorMessage = "恢复更新失败，请确认已以管理员身份运行程序";
                            return false;
                        }
                        return true;
                    }

                    //1. 抬高“暂停上限”，否则设置界面暂停不了这么久
                    bool okMax = WriteRegistryValue(baseKey, UpdateSettingsKeyPath, MaxPauseDaysValueName,
                        target, RegistryValueKind.DWord);
                    if (!okMax)
                    {
                        errorMessage = "写入暂停上限失败，请确认已以管理员身份运行程序";
                        return false;
                    }

                    //2. 写入开始时间
                    string startText = FormatUtc(nowUtc);
                    foreach (string name in PauseStartValueNames)
                    {
                        if (!WriteRegistryValue(baseKey, UpdateSettingsKeyPath, name, startText, RegistryValueKind.String))
                        {
                            errorMessage = "写入 " + name + " 失败";
                            return false;
                        }
                    }

                    //3. 写入结束/过期时间
                    string endText = FormatUtc(endUtc);
                    foreach (string name in PauseEndValueNames)
                    {
                        if (!WriteRegistryValue(baseKey, UpdateSettingsKeyPath, name, endText, RegistryValueKind.String))
                        {
                            errorMessage = "写入 " + name + " 失败";
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = "写入注册表异常：" + ex.Message;
                return false;
            }

            //回读校验：确认64位视图里的值和预期一致
            int? checkDays = ReadMaxPauseDays();
            if (checkDays == null || checkDays.Value != target)
            {
                errorMessage = "回读校验失败：暂停上限不是 " + target + " 天";
                return false;
            }

            DateTime? checkEnd = ReadPauseExpiry();
            if (checkEnd == null || Math.Abs((checkEnd.Value - endUtc).TotalMinutes) > 2)
            {
                errorMessage = "回读校验失败：暂停结束时间与预期不一致";
                return false;
            }

            return true;
        }

        //=========================================驱动更新策略=========================================
        //Windows 更新的“策略”键：驱动更新开关写在这里（64 位视图）
        public const string UpdatePolicyKeyPath = @"SOFTWARE\Policies\Microsoft\Windows\WindowsUpdate";
        //1 = 不通过 Windows 更新提供驱动
        public const string ExcludeDriversValueName = "ExcludeWUDriversInQualityUpdate";

        //读取暂停开始时间（UTC），取不到返回 null
        public static DateTime? ReadPauseStart()
        {
            using (RegistryKey baseKey = OpenLocalMachine64())
            {
                object value = ReadRegistryValue(baseKey, UpdateSettingsKeyPath, "PauseUpdatesStartTime", null);
                return ParseUtcValue(value);
            }
        }

        //把注册表里的 UTC 字符串解析成 DateTime（容错）
        private static DateTime? ParseUtcValue(object value)
        {
            if (value == null) return null;

            string text = Convert.ToString(value);
            if (string.IsNullOrEmpty(text)) return null;

            DateTime parsed;
            if (DateTime.TryParseExact(text, "yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture,
                    DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out parsed))
            {
                return parsed;
            }

            if (DateTime.TryParse(text, CultureInfo.InvariantCulture,
                    DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out parsed))
            {
                return parsed;
            }

            return null;
        }

        //当前是否已屏蔽“通过 Windows 更新安装驱动”
        public static bool IsDriverUpdateBlocked()
        {
            using (RegistryKey baseKey = OpenLocalMachine64())
            {
                object value = ReadRegistryValue(baseKey, UpdatePolicyKeyPath, ExcludeDriversValueName, null);
                if (value == null) return false;

                int result;
                if (value is int) return (int)value == 1;
                if (int.TryParse(Convert.ToString(value), out result)) return result == 1;
                return false;
            }
        }

        //设置驱动更新开关，写入后回读校验
        public static bool TrySetDriverUpdateBlocked(bool blocked, out string errorMessage)
        {
            errorMessage = null;

            try
            {
                using (RegistryKey baseKey = OpenLocalMachine64())
                {
                    if (blocked)
                    {
                        bool ok = WriteRegistryValue(baseKey, UpdatePolicyKeyPath, ExcludeDriversValueName,
                            1, RegistryValueKind.DWord);
                        if (!ok)
                        {
                            errorMessage = "写入驱动更新策略失败，请确认已以管理员身份运行程序";
                            return false;
                        }
                    }
                    else
                    {
                        //恢复驱动更新：删除策略值即可（不动的其它策略保持原样）
                        if (!DeleteRegistryValue(baseKey, UpdatePolicyKeyPath, ExcludeDriversValueName))
                        {
                            errorMessage = "清除驱动更新策略失败，请确认已以管理员身份运行程序";
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = "写入驱动更新策略异常：" + ex.Message;
                return false;
            }

            if (IsDriverUpdateBlocked() != blocked)
            {
                errorMessage = "回读校验失败：驱动更新策略没有按预期生效";
                return false;
            }

            return true;
        }

        //变量========================================================================================
        public static string Title = "Windows更新暂停器";
        public static string Version = "Release 1.0.6.0";
        //标记“一键修改”按钮是否被真实按下过（用于过滤点穿产生的点击）
        private bool setButtonPressed = false;
        //输入框的提示气泡
        private ToolTip inputToolTip;
        //界面内部同步标记：天数↔日期↔开关互相回填时，避免事件被当成用户操作
        private bool syncingUi = false;
        //【1.0.6】状态面板定时刷新（在系统设置里改过之后，界面能自己跟上）
        private Timer statusTimer;
        //【1.0.6】自动续期本次运行中是否已提示过，避免反复弹窗
        private bool autoRenewNotified = false;
        //构造========================================================================================
        public Main_Window()
        {
            InitializeComponent();

            //标题
            pageHeader.Text = Title + " " + Version;
            //【修复】窗口标题原来一直是设计器默认的 "Main_Window"
            this.Text = Title;

            //【修复】记录按钮是否被真实按下，配合 button_Set_Click 过滤“点穿”
            this.button_Set.MouseDown += delegate { setButtonPressed = true; };
            this.button_Set.KeyDown += delegate { setButtonPressed = true; };

            //输入框允许的取值区间（AntdUI 默认不限制，这里给出合理上限）
            inputNumber_Days.Minimum = 0;
            inputNumber_Days.Maximum = 3650;
            inputNumber_Days.DecimalPlaces = 0;

            //填写 0 表示恢复更新
            inputToolTip = new ToolTip();
            inputToolTip.SetToolTip(inputNumber_Days, "填写要暂停的天数；填 0 表示恢复更新（清除暂停标记）");
            inputToolTip.SetToolTip(button_1Year, "快捷设为 365 天（1 年）");
            inputToolTip.SetToolTip(button_2Year, "快捷设为 730 天（2 年）");
            inputToolTip.SetToolTip(button_3Year, "快捷设为 1095 天（3 年）");
            inputToolTip.SetToolTip(datePicker_PauseDate, "直接选一个结束日期，会自动换算成天数");
            inputToolTip.SetToolTip(button_Resume, "立即清除暂停标记，Windows 更新恢复正常（等同把天数改为 0）");
            inputToolTip.SetToolTip(switch_Driver, "开启后，Windows 更新不再自动安装硬件驱动（写入系统策略键）");
            inputToolTip.SetToolTip(label_Status, "数据每次都从 64 位注册表视图重新读取，可用来核对是否真的写进去了");
            //【1.0.6】新增控件的提示
            inputToolTip.SetToolTip(checkBox_AutoRenew, "勾选后：暂停剩余 ≤7 天时，程序启动或运行期间会自动按“暂停上限”重新暂停一次");
            inputToolTip.SetToolTip(button_Backup, "把当前的暂停天数、开始/结束时间、驱动策略导出为备份文件");
            inputToolTip.SetToolTip(button_Restore, "从备份文件恢复上面的几项设置（只动本程序写的那几个值）");

            //日期选择器：只能选今天 ~ 3650 天后
            datePicker_PauseDate.MinDate = DateTime.Today;
            datePicker_PauseDate.MaxDate = DateTime.Today.AddDays(3650);
            datePicker_PauseDate.Format = "yyyy-MM-dd";

            //输入框里按回车，等同于点“一键修改”
            inputNumber_Days.KeyDown += inputNumber_Days_KeyDown;

            //按钮初始状态与输入框保持一致
            UpdatePresetHighlight();

            //【1.0.6】自动续期开关按上次保存的状态恢复（内部同步时不写回文件）
            syncingUi = true;
            try
            {
                checkBox_AutoRenew.Checked = ReadAutoRenewSetting();
            }
            finally
            {
                syncingUi = false;
            }

            //【1.0.6】每 5 秒重读一次注册表状态：在系统设置里手动恢复或修改后，面板不会一直显示旧值
            statusTimer = new Timer();
            statusTimer.Interval = 5000;
            statusTimer.Tick += delegate { OnStatusTick(); };
            statusTimer.Start();
        }
        //事件========================================================================================
        private void button_About_Click(object sender, EventArgs e)
        {
            AntdUI.Modal.open(new AntdUI.Modal.Config(this, "Title", "Content")
            {
                Title = "关于程序",
                Content = "Windows更新暂停器(WindowsUpdatePause)\n\nHuaZi-华子 版权所有 © 2024~2025  盗版必究\n\n使用.NET Framework框架开发，UI使用AntdUI框架",
                CancelText = null,
                OkText = "我已知晓"
            });
        }

        private void button_EULA_Click(object sender, EventArgs e)
        {
            AntdUI.Modal.open(new AntdUI.Modal.Config(this, "Title", "Content")
            {
                Title = "最终用户协议(EULA)",
                Content = "=====[WindowsUpdatePause] 最终用户许可协议(EULA)=====\r\n欢迎使用本软件！本软件由HuaZi-华子(以下简称“开发者”）独立开发，未隶属于任何组织和公司。请仔细阅读本最终用户许可协议（以下简称“本协议”），在使用本软件之前，您应充分理解并同意本协议的所有条款。若您使用本软件，即表示您已接受本协议的约束。\r\n\r\n 一、授权许可\r\n1. 开发者授予用户一项非排他性、不可转让、有限的许可，允许用户在符合本协议条款的前提下，在个人设备上安装、使用本软件。\r\n2. 用户仅可将软件用于个人非商业用途。不可将软件用于商业目的。\r\n\r\n 三、软件使用限制\r\n1. 用户不得对软件进行反向工程、反编译、拆卸或以其他方式试图获取软件的源代码，除非适用法律明确允许且无法通过其他合法手段实现特定目的。\r\n2. 用户不得对软件进行修改、改编、翻译，不得创作软件的衍生作品，不得删除、隐匿软件中的任何版权声明或其他权利声明。\r\n3. 用户不得将软件出租、租赁、出借、分发或以其他方式转让给任何第三方，不得将软件用于分时共享服务或其他类似的商业服务模式。\r\n4. 用户不得利用软件从事任何违法、侵权或损害开发者合法权益的活动，包括但不限于传播恶意软件、侵犯知识产权、进行网络攻击等。\r\n\r\n 四、知识产权\r\n1. 软件及其所有组成部分的知识产权，包括但不限于版权、专利权、商标权等，均归开发者所有。本协议仅授予用户软件的使用许可，未转让任何知识产权。\r\n2. 用户承认软件中包含的开发者的知识产权，并同意在使用软件过程中遵守相关法律法规，尊重开发者的知识产权。\r\n\r\n 五、责任限制与免责声明\r\n1. 软件按“现状”提供，开发者不提供任何形式的明示或默示的保证，包括但不限于适销性、特定用途适用性、非侵权性的保证。软件可能存在缺陷、错误或故障，使用软件的风险由用户自行承担。\r\n2. 在任何情况下，开发者对因使用软件或无法使用软件而导致的任何直接、间接、偶然、特殊、示范或后果性的损害（包括但不限于数据丢失、业务中断、利润损失等）不承担责任，即使开发者已被告知可能发生此类损害。\r\n3. 若因软件使用导致用户对第三方承担任何责任，用户应自行承担全部责任，并使开发者免受任何损失和索赔。\r\n\r\n 六、协议的变更与终止\r\n1. 开发者有权随时修改本协议的条款。修改后的协议将在软件中或以其他适当方式公布。若用户在协议修改后继续使用软件，即表示用户接受修改后的协议。\r\n2. 若用户违反本协议的任何条款，开发者有权随时终止本协议，收回软件的使用许可。协议终止后，用户应立即停止使用软件，并删除软件的所有副本。\r\n\r\n 七、法律适用与争议解决\r\n1. 本协议的签订、履行、解释及争议解决均适用[具体法律适用地区]法律。\r\n2. 若双方在本协议的履行过程中发生争议，应首先通过友好协商解决；协商不成的，任何一方均有权向有管辖权的人民法院提起诉讼。\r\n\r\n 八、其他条款\r\n1. 本协议构成双方就软件使用的全部协议，取代双方之前关于软件使用的所有口头或书面协议。\r\n2. 若本协议的任何条款被认定为无效或不可执行，不影响其他条款的有效性和可执行性。无效或不可执行的条款应被解释为尽可能接近双方原本意图的有效条款。\r\n3. 开发者未行使或延迟行使本协议项下的任何权利，不应视为对该权利的放弃；开发者对用户违反本协议的任何违约行为的豁免，不应被视为对后续违约行为的豁免。\r\n",
                CancelText = null,
                OkText = "我已知晓",
                Width = 1000
            });
        }

        private void inputNumber_Days_ValueChanged(object sender, AntdUI.DecimalEventArgs e)
        {
            //【新增】输入框里的数字一变，上面的提示条就跟着预览“将会暂停到哪天”
            PreviewDisplay(inputNumber_Days.Value);
            //快捷按钮高亮跟随当前值
            UpdatePresetHighlight();

            //【1.0.5】天数变了，日期选择器跟着走（内部同步时不再反向触发）
            if (!syncingUi)
            {
                SyncDateFromDays();
            }

            UpdateStatusPanel();
        }

        //天数 → 日期：把“今天 + 天数”写进日期选择器
        private void SyncDateFromDays()
        {
            int days = (int)decimal.Round(inputNumber_Days.Value, 0);
            if (days < 0) days = 0;
            if (days > 3650) days = 3650;

            syncingUi = true;
            try
            {
                datePicker_PauseDate.Value = DateTime.Today.AddDays(days);
            }
            finally
            {
                syncingUi = false;
            }
        }

        //日期 → 天数：用户选了日期后，反算成天数填回输入框
        private void datePicker_PauseDate_ValueChanged(object sender, AntdUI.DateTimeNEventArgs e)
        {
            if (syncingUi) return;
            if (!e.Value.HasValue) return;

            int days = (int)(e.Value.Value.Date - DateTime.Today).TotalDays;
            if (days < 0) days = 0;
            if (days > 3650) days = 3650;

            Log("INFO", "选择日期 " + e.Value.Value.ToString("yyyy-MM-dd") + "，换算天数 " + days);

            syncingUi = true;
            try
            {
                inputNumber_Days.Value = days;
            }
            finally
            {
                syncingUi = false;
            }

            //上面的 ValueChanged 已经刷新过预览和高亮，这里只需要同步状态面板
            UpdateStatusPanel();
        }

        //【1.0.5】驱动更新开关：勾选即写策略键，取消即删除策略值
        private void switch_Driver_CheckedChanged(object sender, AntdUI.BoolEventArgs e)
        {
            if (syncingUi) return;

            bool want = e.Value;
            string error;
            bool ok = TrySetDriverUpdateBlocked(want, out error);

            if (!ok)
            {
                //写失败要把开关拨回去，避免界面骗人
                syncingUi = true;
                try
                {
                    switch_Driver.Checked = !want;
                }
                finally
                {
                    syncingUi = false;
                }
            }

            AntdUI.Notification.open(new AntdUI.Notification.Config(this, "", "", AntdUI.TType.None, AntdUI.TAlignFrom.TR)
            {
                Title = ok ? "设置成功" : "设置失败",
                Text = ok
                    ? (want ? "已屏蔽驱动更新：Windows 更新不再自动安装硬件驱动" : "已恢复驱动更新：Windows 更新可正常提供驱动")
                    : (string.IsNullOrEmpty(error) ? "请检查是否使用管理员权限运行程序" : error),
                Icon = ok ? AntdUI.TType.Success : AntdUI.TType.Error
            });

            UpdateStatusPanel();
        }

        //【1.0.5】独立的“恢复更新”按钮：把天数归零后立即写入
        private void button_Resume_Click(object sender, EventArgs e)
        {
            Log("INFO", "点击“恢复更新”");

            syncingUi = true;
            try
            {
                inputNumber_Days.Value = 0;
            }
            finally
            {
                syncingUi = false;
            }

            PreviewDisplay(0);
            UpdatePresetHighlight();
            ApplyCurrent();
        }

        //【1.0.5】只读状态面板：每次从 64 位注册表视图重新读，方便核对
        private void UpdateStatusPanel()
        {
            if (label_Status == null) return;

            int? maxDays = ReadMaxPauseDays();
            DateTime? start = ReadPauseStart();
            DateTime? expiry = ReadPauseExpiry();
            int? remaining = ReadPauseRemainingDays();

            int previewDays = (int)decimal.Round(inputNumber_Days.Value, 0);
            if (previewDays < 0) previewDays = 0;

            StringBuilder sb = new StringBuilder();

            sb.Append("暂停上限：");
            sb.Append(maxDays.HasValue ? maxDays.Value.ToString() + " 天" : "未设置");
            sb.Append("　　预览结束：");
            sb.Append(DateTime.Today.AddDays(previewDays).ToString("yyyy-MM-dd"));
            sb.AppendLine();

            sb.Append("开始时间：");
            sb.Append(start.HasValue ? start.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm") : "—");
            sb.AppendLine();

            sb.Append("结束时间：");
            if (expiry.HasValue)
            {
                sb.Append(expiry.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm"));
                sb.Append(remaining.HasValue
                    ? "（剩 " + remaining.Value.ToString() + " 天）"
                    : "（已到期）");
            }
            else
            {
                sb.Append("—（当前未暂停）");
            }
            sb.AppendLine();

            sb.Append("驱动更新：");
            sb.Append(IsDriverUpdateBlocked() ? "已屏蔽" : "正常接收");
            sb.Append("　　HKLM 64 位视图");

            label_Status.Text = sb.ToString();
        }

        //三个快捷按钮对应的天数（1年 / 2年 / 3年）
        private static readonly int[] PresetDays = new int[] { 365, 730, 1095 };

        //点击“1 年 / 2 年 / 3 年”：只把天数填进输入框，是否真的写入由“一键修改”决定
        private void button_Preset_Click(object sender, EventArgs e)
        {
            AntdUI.Button btn = sender as AntdUI.Button;
            if (btn == null) return;

            int days = 0;
            if (btn == button_1Year) days = PresetDays[0];
            else if (btn == button_2Year) days = PresetDays[1];
            else if (btn == button_3Year) days = PresetDays[2];
            if (days <= 0) return;

            Log("INFO", "点击快捷按钮“" + btn.Text + "”，天数设为 " + days);
            inputNumber_Days.Value = days;   //触发 ValueChanged → 预览 + 高亮
        }

        //当前天数正好等于某个快捷按钮时，把它点亮（主色），其余保持默认样式
        private void UpdatePresetHighlight()
        {
            int current = (int)decimal.Round(inputNumber_Days.Value, 0);
            button_1Year.Type = current == PresetDays[0] ? AntdUI.TTypeMini.Primary : AntdUI.TTypeMini.Default;
            button_2Year.Type = current == PresetDays[1] ? AntdUI.TTypeMini.Primary : AntdUI.TTypeMini.Default;
            button_3Year.Type = current == PresetDays[2] ? AntdUI.TTypeMini.Primary : AntdUI.TTypeMini.Default;
        }

        //输入框里按回车 = 直接执行“一键修改”
        private void inputNumber_Days_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Return)
            {
                e.SuppressKeyPress = true;
                ApplyCurrent();
            }
        }

        //预览：根据输入的天数，显示按“现在”计算出来的暂停结束日期
        private void PreviewDisplay(decimal days)
        {
            int target = (int)decimal.Round(days, 0);

            if (target <= 0)
            {
                label_Display.Text = "点击后恢复更新";
                label_Display.BackColor = Color.FromArgb(46, 160, 67);
                return;
            }

            DateTime endLocal = DateTime.Now.AddDays(target);
            label_Display.Text = string.Format("将暂停至 {0:yyyy-MM-dd}", endLocal);
            label_Display.BackColor = GetDisplayColor(target);
        }

        //根据天数计算显示条颜色（0天为绿色，天数越大越偏红）
        private Color GetDisplayColor(decimal days)
        {
            int r = 255;
            int g = 0;
            g = g + (int)days;
            if (g > 255)
            {
                r = r - (g - 255);
                if (r < 0) { r = 0; }
                g = 255;
            }
            return Color.FromArgb(r, g, 50);
        }

        //刷新界面显示（统一从注册表读取，避免显示与实际值不一致）
        private void RefreshDisplay()
        {
            int? remaining = ReadPauseRemainingDays();
            if (remaining.HasValue)
            {
                DateTime? expiry = ReadPauseExpiry();
                label_Display.Text = expiry.HasValue
                    ? string.Format("已暂停至 {0:yyyy-MM-dd}", expiry.Value.ToLocalTime())
                    : "更新已暂停";
                label_Display.BackColor = GetDisplayColor(remaining.Value);
            }
            else
            {
                label_Display.Text = "更新未暂停";
                label_Display.BackColor = Color.FromArgb(46, 160, 67);
            }
        }

        private void Main_Window_Load(object sender, EventArgs e)
        {
            //【修复】注册表项不存在或值类型异常时不再抛 int.Parse 异常
            int initial = 365;

            int? remaining = ReadPauseRemainingDays();
            if (remaining.HasValue && remaining.Value > 0)
            {
                //已经暂停中：输入框默认填“剩余天数”
                initial = remaining.Value > 3650 ? 3650 : remaining.Value;
            }
            else
            {
                int? maxDays = ReadMaxPauseDays();
                if (maxDays.HasValue && maxDays.Value > 0 && maxDays.Value <= 3650)
                {
                    initial = maxDays.Value;
                }
            }

            inputNumber_Days.Value = initial;

            RefreshDisplay();
            UpdatePresetHighlight();

            //【1.0.5】日期选择器与驱动开关按注册表真实状态初始化（同步期间不触发写注册表）
            syncingUi = true;
            try
            {
                datePicker_PauseDate.Value = DateTime.Today.AddDays(initial > 3650 ? 3650 : initial);
                switch_Driver.Checked = IsDriverUpdateBlocked();
            }
            finally
            {
                syncingUi = false;
            }

            UpdateStatusPanel();

            //【1.0.5】到期提醒：暂停即将结束（≤7 天）时提醒一次
            int? remainingDays = ReadPauseRemainingDays();
            if (remainingDays.HasValue && remainingDays.Value <= 7)
            {
                DateTime? expiryNotice = ReadPauseExpiry();
                AntdUI.Notification.open(new AntdUI.Notification.Config(this, "Title", "Text", AntdUI.TType.Info, AntdUI.TAlignFrom.TR)
                {
                    Title = "暂停即将到期",
                    Text = string.Format("更新暂停将在 {0} 到期（还剩 {1} 天），需要的话改个天数再点“一键修改”",
                        expiryNotice.HasValue ? expiryNotice.Value.ToLocalTime().ToString("yyyy-MM-dd") : "近期",
                        remainingDays.Value),
                    Icon = AntdUI.TType.Warn
                });
            }

            //非管理员运行时提前提示（正常情况下清单已强制要求管理员权限）
            if (!IsAdministrator())
            {
                AntdUI.Notification.open(new AntdUI.Notification.Config(this, "Title", "Text", AntdUI.TType.Info, AntdUI.TAlignFrom.TR)
                {
                    Title = "权限不足",
                    Text = "当前没有管理员权限，写入注册表会失败，请右键“以管理员身份运行”",
                    Icon = AntdUI.TType.Warn
                });
            }

            //【1.0.6】开了自动续期且已经快到期时，启动就顺手续上
            CheckAutoRenew();
        }

        private void button_Set_Click(object sender, EventArgs e)
        {
            //【修复】防止“点穿”：窗口刚弹出时如果鼠标抬起事件落在按钮上，
            //按钮并没有真正被按下过，此时不应修改注册表。
            if (!setButtonPressed)
            {
                Log("INFO", "忽略了一次非真实点击（窗口刚显示时的鼠标抬起事件）");
                return;
            }
            setButtonPressed = false;

            ApplyCurrent();
        }

        //把输入框里的天数写入注册表（“一键修改”按钮与回车键共用）
        private void ApplyCurrent()
        {
            Log("INFO", "执行修改，目标值=" + inputNumber_Days.Value);

            string error;
            bool ok = TryApplyPause(inputNumber_Days.Value, out error);

            if (ok)
            {
                int target = (int)decimal.Round(inputNumber_Days.Value, 0);
                DateTime? expiry = ReadPauseExpiry();

                AntdUI.Notification.open(new AntdUI.Notification.Config(this, "", "", AntdUI.TType.None, AntdUI.TAlignFrom.TR)
                {
                    Title = target == 0 ? "已恢复更新" : "写入成功！",
                    Text = target == 0
                        ? "暂停标记已清除，Windows 更新恢复正常"
                        : string.Format("已暂停更新至 {0:yyyy-MM-dd}（{1} 天）",
                            expiry.HasValue ? expiry.Value.ToLocalTime() : DateTime.Now.AddDays(target), target),
                    Icon = AntdUI.TType.Success
                });
            }
            else
            {
                AntdUI.Notification.open(new AntdUI.Notification.Config(this, "", "", AntdUI.TType.None, AntdUI.TAlignFrom.TR)
                {
                    Title = "写入失败！",
                    Text = string.IsNullOrEmpty(error) ? "请检查是否使用管理员权限运行程序" : error,
                    Icon = AntdUI.TType.Error
                });

                //【1.0.6】权限不足时不再只丢一句“用管理员运行”，直接引导重新以管理员启动
                if (!IsAdministrator())
                {
                    DialogResult answer = MessageBox.Show(this,
                        "当前没有管理员权限，写入注册表会失败。\r\n是否立即以管理员身份重新启动本程序？",
                        Title, MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (answer == DialogResult.Yes && TryRestartElevated())
                    {
                        Application.Exit();
                        return;
                    }
                }
            }

            RefreshDisplay();
            UpdatePresetHighlight();
            UpdateStatusPanel();
        }

        //===================================1.0.6 新增：状态刷新 / 自动续期 / 备份还原===================================
        //统一的通知封装
        private void ShowTip(bool ok, string title, string text)
        {
            AntdUI.Notification.open(new AntdUI.Notification.Config(this, "", "", AntdUI.TType.None, AntdUI.TAlignFrom.TR)
            {
                Title = title,
                Text = text,
                Icon = ok ? AntdUI.TType.Success : AntdUI.TType.Error
            });
        }

        //每 5 秒触发一次：刷新只读状态面板 + 检查是否需要自动续期
        private void OnStatusTick()
        {
            if (this.IsDisposed || !this.Visible) return;

            UpdateStatusPanel();
            CheckAutoRenew();
        }

        //自动续期设置文件：%AppData%\WindowsUpdatePause\settings.ini
        private static string SettingsFilePath()
        {
            string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "WindowsUpdatePause");
            return Path.Combine(dir, "settings.ini");
        }

        private static bool ReadAutoRenewSetting()
        {
            try
            {
                string path = SettingsFilePath();
                if (!File.Exists(path)) return false;

                string[] lines = File.ReadAllLines(path);
                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i].Trim();
                    if (line.StartsWith("AutoRenew=", StringComparison.OrdinalIgnoreCase))
                        return line.Substring("AutoRenew=".Length).Trim() == "1";
                }
            }
            catch (Exception ex)
            {
                Log("ERROR", "读取自动续期设置失败：" + ex.Message);
            }
            return false;
        }

        private static void SaveAutoRenewSetting(bool enabled)
        {
            try
            {
                string path = SettingsFilePath();
                string dir = Path.GetDirectoryName(path);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

                File.WriteAllText(path, "AutoRenew=" + (enabled ? "1" : "0") + "\r\n", new UTF8Encoding(false));
            }
            catch (Exception ex)
            {
                Log("ERROR", "保存自动续期设置失败：" + ex.Message);
            }
        }

        private void checkBox_AutoRenew_CheckedChanged(object sender, AntdUI.BoolEventArgs e)
        {
            if (syncingUi) return;

            SaveAutoRenewSetting(e.Value);
            Log("INFO", "自动续期：" + (e.Value ? "已开启" : "已关闭"));

            if (e.Value) CheckAutoRenew();
        }

        //剩余 ≤7 天时，按“暂停上限”自动再续一次
        private void CheckAutoRenew()
        {
            if (checkBox_AutoRenew == null || !checkBox_AutoRenew.Checked) return;
            if (!IsAdministrator()) return;

            int? remaining = ReadPauseRemainingDays();
            if (!remaining.HasValue || remaining.Value > 7)
            {
                autoRenewNotified = false;
                return;
            }
            if (autoRenewNotified) return;

            int renewDays = 365;
            int? maxDays = ReadMaxPauseDays();
            if (maxDays.HasValue && maxDays.Value > 0 && maxDays.Value <= 3650) renewDays = maxDays.Value;

            string error;
            if (!TryApplyPause(renewDays, out error))
            {
                autoRenewNotified = true;
                Log("ERROR", "自动续期失败：" + error);
                ShowTip(false, "自动续期失败", string.IsNullOrEmpty(error) ? "请以管理员身份运行程序" : error);
                return;
            }

            autoRenewNotified = true;
            Log("INFO", "自动续期：原剩余 " + remaining.Value + " 天，已按 " + renewDays + " 天重新暂停");

            syncingUi = true;
            try
            {
                inputNumber_Days.Value = renewDays;
                datePicker_PauseDate.Value = DateTime.Today.AddDays(renewDays);
            }
            finally
            {
                syncingUi = false;
            }

            RefreshDisplay();
            UpdatePresetHighlight();
            UpdateStatusPanel();

            ShowTip(true, "已自动续期", string.Format("剩余不足 7 天，已按 {0} 天重新暂停更新", renewDays));
        }

        //读某个时间戳值的原始字符串（不存在返回 null）
        private static string ReadRawTimestamp(string valueName)
        {
            using (RegistryKey baseKey = OpenLocalMachine64())
            {
                object value = ReadRegistryValue(baseKey, UpdateSettingsKeyPath, valueName, null);
                return value == null ? null : Convert.ToString(value);
            }
        }

        private const string BackupFileHeader = "WindowsUpdatePauseBackup 1";

        //备份：把本程序会写的那几个值导成文本文件（不导出整棵注册表，避免误覆盖别的设置）
        private void button_Backup_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Title = "备份当前暂停设置";
                dlg.Filter = "暂停设置备份 (*.wupause)|*.wupause|所有文件 (*.*)|*.*";
                dlg.FileName = "WU-Pause-" + DateTime.Now.ToString("yyyyMMdd-HHmm") + ".wupause";
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    File.WriteAllText(dlg.FileName, BuildBackupText(), new UTF8Encoding(false));
                    Log("INFO", "已备份暂停设置到 " + dlg.FileName);
                    ShowTip(true, "备份成功", "已保存到：" + dlg.FileName);
                }
                catch (Exception ex)
                {
                    Log("ERROR", "备份失败：" + ex.Message);
                    ShowTip(false, "备份失败", ex.Message);
                }
            }
        }

        //生成备份文件正文（只包含本程序会写的那几个值）
        private string BuildBackupText()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(BackupFileHeader);

            int? maxDays = ReadMaxPauseDays();
            sb.AppendLine(MaxPauseDaysValueName + "=" + (maxDays.HasValue ? maxDays.Value.ToString() : ""));

            for (int i = 0; i < PauseStartValueNames.Length; i++)
            {
                string raw = ReadRawTimestamp(PauseStartValueNames[i]);
                sb.AppendLine(PauseStartValueNames[i] + "=" + (raw == null ? "" : raw));
            }
            for (int i = 0; i < PauseEndValueNames.Length; i++)
            {
                string raw = ReadRawTimestamp(PauseEndValueNames[i]);
                sb.AppendLine(PauseEndValueNames[i] + "=" + (raw == null ? "" : raw));
            }

            sb.AppendLine("DriverBlocked=" + (IsDriverUpdateBlocked() ? "1" : "0"));

            return sb.ToString();
        }

        //还原：只写备份文件里出现的值，逐项回读校验
        private void button_Restore_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = "选择暂停设置备份";
                dlg.Filter = "暂停设置备份 (*.wupause)|*.wupause|所有文件 (*.*)|*.*";
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                string detail;
                bool allOk = ApplyBackupFile(dlg.FileName, out detail);

                SyncUiFromRegistry();

                Log("INFO", "从备份还原：" + dlg.FileName + "，结果=" + allOk + (allOk ? "" : "：" + detail));
                ShowTip(allOk, allOk ? "还原成功" : "还原部分失败",
                    allOk
                        ? "已按备份文件恢复暂停设置（" + Path.GetFileName(dlg.FileName) + "）"
                        : detail);
            }
        }

        //把备份文件的内容写回注册表；成功返回 true，否则 detail 里给出原因
        private bool ApplyBackupFile(string path, out string detail)
        {
            detail = "";
            Dictionary<string, string> map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            string[] lines;
            try
            {
                lines = File.ReadAllLines(path);
            }
            catch (Exception ex)
            {
                detail = "读取备份失败：" + ex.Message;
                return false;
            }

            if (lines.Length == 0 || lines[0].Trim() != BackupFileHeader)
            {
                detail = "这不是本程序生成的备份文件（首行缺少标识）";
                return false;
            }

            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.Length == 0) continue;

                int idx = line.IndexOf('=');
                if (idx <= 0) continue;

                map[line.Substring(0, idx).Trim()] = line.Substring(idx + 1).Trim();
            }

            bool allOk = true;
            StringBuilder failDetail = new StringBuilder();

            //1. 暂停天数上限
            string maxText;
            if (map.TryGetValue(MaxPauseDaysValueName, out maxText))
            {
                int maxValue;
                using (RegistryKey baseKey = OpenLocalMachine64())
                {
                    if (maxText.Length == 0)
                    {
                        DeleteRegistryValue(baseKey, UpdateSettingsKeyPath, MaxPauseDaysValueName);
                    }
                    else if (int.TryParse(maxText, out maxValue))
                    {
                        if (!WriteRegistryValue(baseKey, UpdateSettingsKeyPath, MaxPauseDaysValueName, maxValue, RegistryValueKind.DWord))
                        {
                            allOk = false;
                            failDetail.AppendLine("暂停上限写入失败");
                        }
                    }
                }
            }

            //2. 六个时间戳：备份里为空表示删除（回到“未暂停”）
            List<string> timestampNames = new List<string>();
            timestampNames.AddRange(PauseStartValueNames);
            timestampNames.AddRange(PauseEndValueNames);

            using (RegistryKey baseKey = OpenLocalMachine64())
            {
                for (int i = 0; i < timestampNames.Count; i++)
                {
                    string name = timestampNames[i];
                    string value;
                    if (!map.TryGetValue(name, out value)) continue;

                    if (value.Length == 0)
                    {
                        DeleteRegistryValue(baseKey, UpdateSettingsKeyPath, name);
                        continue;
                    }

                    if (!WriteRegistryValue(baseKey, UpdateSettingsKeyPath, name, value, RegistryValueKind.String))
                    {
                        allOk = false;
                        failDetail.AppendLine(name + " 写入失败");
                        continue;
                    }

                    string readBack = ReadRawTimestamp(name);
                    if (!string.Equals(readBack, value, StringComparison.OrdinalIgnoreCase))
                    {
                        allOk = false;
                        failDetail.AppendLine(name + " 回读不一致");
                    }
                }
            }

            //3. 驱动更新策略
            string driverText;
            if (map.TryGetValue("DriverBlocked", out driverText))
            {
                string driverError;
                if (!TrySetDriverUpdateBlocked(driverText == "1", out driverError))
                {
                    allOk = false;
                    failDetail.AppendLine("驱动策略：" + driverError);
                }
            }

            detail = failDetail.ToString();
            return allOk;
        }

        //把界面上的天数/日期/开关/自动续期，统一按注册表真实状态重新对齐
        private void SyncUiFromRegistry()
        {
            int days = 365;
            int? remaining = ReadPauseRemainingDays();
            if (remaining.HasValue && remaining.Value > 0)
            {
                days = remaining.Value > 3650 ? 3650 : remaining.Value;
            }
            else
            {
                int? maxDays = ReadMaxPauseDays();
                if (maxDays.HasValue && maxDays.Value > 0 && maxDays.Value <= 3650) days = maxDays.Value;
            }

            syncingUi = true;
            try
            {
                inputNumber_Days.Value = days;
                datePicker_PauseDate.Value = DateTime.Today.AddDays(days > 3650 ? 3650 : days);
                switch_Driver.Checked = IsDriverUpdateBlocked();
                checkBox_AutoRenew.Checked = ReadAutoRenewSetting();
            }
            finally
            {
                syncingUi = false;
            }

            RefreshDisplay();
            UpdatePresetHighlight();
            UpdateStatusPanel();
        }

        //以管理员身份重新启动自己（仅在确认缺少权限时调用）
        public static bool TryRestartElevated()
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = Application.ExecutablePath;
                psi.UseShellExecute = true;
                psi.Verb = "runas";
                Process.Start(psi);
                return true;
            }
            catch (Exception ex)
            {
                Log("ERROR", "提权启动失败：" + ex.Message);
                return false;
            }
        }
    }
}