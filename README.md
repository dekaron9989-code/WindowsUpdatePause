# WindowsUpdatePause(Windows更新暂停器)
## 介绍
此工具可以快速修改Windows更新的最大暂停时间。不用再打开一堆文件夹去修改注册表了！
## 运作原理
修改`计算机\HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\WindowsUpdate\UX\Settings`目录下的`FlightSettingsMaxPauseDays`文件
## 运行库
此程序使用[.NET Framework 4.8](https://dotnet.microsoft.com/zh-cn/download/dotnet-framework/net48)编写；UI部分使用[AntdUI](https://gitee.com/antdui/AntdUI)库开发

## 运行说明
程序需要管理员权限（已在应用清单 `app.manifest` 中声明），启动时会自动弹出 UAC 提权，请选择“是”。

## 更新记录

### Release 1.0.6.0
- 命令行参数改为严格校验，不再“静默做错事”：
  - `/driver abc`、`/days abc`、`/days 99999`、`/pause 2020-01-01`（过去日期）、未知参数、`/resume` 与 `/days` 同时出现，一律按参数错误处理，退出码 2
  - 退出码固定为：0 成功 / 1 执行失败 / 2 参数错误 / 3 需要管理员权限
  - 参数命令行输出会附着到调用方控制台，可直接重定向到文件
  - 新增 `/status`（只读打印状态）、`/help`、`/version`
  - `/silent` 写在哪里都生效，参数错误时也不会弹框卡住批处理
- 状态面板每 5 秒自动从 64 位注册表重读一次，在系统设置里手动改过之后界面不会再停在旧值
- 新增“剩余 7 天内自动续期”复选框：勾选后，程序启动或运行期间若暂停剩余 ≤7 天，会按“暂停上限”自动重新暂停一次；开关状态保存在 `%AppData%\WindowsUpdatePause\settings.ini`
- 新增“备份 / 还原”：把暂停上限、六个时间戳、驱动策略导出成 `*.wupause` 文本文件，还原时只写这些值并逐项回读校验，不会整棵覆盖注册表
- 写入失败且当前没有管理员权限时，直接询问是否以管理员身份重新启动，不用自己去右键
- `Log.log` 超过 1MB 自动轮转为 `Log.old.log`，日志时间戳带日期，长期使用也不会无限增长
- 窗口高度 412 → 456，新增一行“自动续期 / 备份 / 还原”控件；底部命令行提示补全新参数

### Release 1.0.5.0
- 新增“或暂停到：”日期选择器：选日期自动换算成天数，改天数/点年数按钮日期也跟着变，三者联动
- 新增独立的“恢复更新”按钮，不用再把天数手动改成 0
- 启动时若暂停只剩 7 天以内，会弹一次“暂停即将到期”提醒
- 新增只读状态面板：暂停上限、开始时间、结束时间（剩余天数）、驱动更新状态，每次从 64 位注册表视图重新读取，可用来核对是否真的写入成功
- 新增“不通过 Windows 更新安装驱动”开关，写 `HKLM\SOFTWARE\Policies\Microsoft\Windows\WindowsUpdate\ExcludeWUDriversInQualityUpdate`
- 新增命令行参数，适合批处理/计划任务调用：
  - `WindowsUpdatePause.exe /days 730` 按天数暂停
  - `WindowsUpdatePause.exe /pause 2028-12-12` 暂停到指定日期（也支持 `20281212`）
  - `WindowsUpdatePause.exe /resume` 恢复更新
  - `WindowsUpdatePause.exe /driver on|off` 屏蔽/恢复驱动更新
  - 追加 `/silent` 不弹结果框，靠退出码判断（0 成功，1 失败，2 参数错误）

### Release 1.0.4.0
- 新增“1 年 / 2 年 / 3 年”三个快捷按钮，点一下就把天数填成 365 / 730 / 1095
- 快捷按钮与输入框双向联动：天数正好等于某个年数时该按钮自动点亮，手改数字后高亮随之取消
- 输入框里按回车等同于点“一键修改”
- 窗口高度相应加高，按钮风格与“一键修改”一致（同样的圆角、悬停与点击波纹动画）

### Release 1.0.3.0
输入框里的天数一改动，上方提示条实时预览“将暂停至 yyyy-MM-dd”（按当前时间往后推算），填 0 显示“点击后恢复更新”，不用先写入注册表就能看到结果。

### Release 1.0.2.0
“一键修改”现在会真正暂停 Windows 更新，而不只是修改暂停上限：

1. 写入 `FlightSettingsMaxPauseDays`（REG_DWORD），抬高设置界面允许的暂停上限。
2. 写入暂停开始时间（REG_SZ，UTC）：`PauseUpdatesStartTime`、`PauseFeatureUpdatesStartTime`、`PauseQualityUpdatesStartTime`。
3. 写入暂停结束/过期时间（REG_SZ，UTC）：`PauseUpdatesExpiryTime`、`PauseFeatureUpdatesEndTime`、`PauseQualityUpdatesEndTime`。
4. 天数为 **0** 时视为恢复更新：删除上述六个时间戳，清除暂停标记。
5. 主界面改为显示真实的暂停状态（如“已暂停至 2028-06-19”），写入后回读校验。

### Release 1.0.1.0
修复 Windows 11 下修改注册表失败、以及写入后 Windows 更新不生效的问题：

1. **写到了错误的注册表视图**：AnyCPU + Prefer32Bit 的应用默认访问 `WOW6432Node`，而 Windows 更新读取的是 64 位视图。现在统一通过 `RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64)` 读写。
2. **缺少管理员权限**：新增 `app.manifest` 声明 `requireAdministrator`，避免写入 HKLM 时抛 `UnauthorizedAccessException`。
3. **权限不足时直接崩溃**：`WriteRegistryValue` 不再向上抛异常，界面提示“写入失败”而不是闪退。
4. **写入后不校验**：写完后立即回读 64 位视图中的值并比对，只有真正生效才提示“写入成功”。
5. **启动读取失败就中断**：注册表项不存在或值类型异常时不再抛 `int.Parse` 异常，界面给出友好提示。
6. **窗口标题错误**：标题由设计器默认的 `Main_Window` 改为“Windows更新暂停器”。
7. **点穿误写**：窗口刚弹出时落在按钮上的鼠标抬起事件不再触发写入。
8. **未处理异常兜底**：新增全局异常处理，异常时弹窗提示并写入 Log.log。