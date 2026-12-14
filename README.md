# WindowsUpdatePause(Windows更新暂停器)
## 介绍
<img width="431" height="409" alt="ScreenShot_2026-12-14_113154_423" src="https://github.com/user-attachments/assets/092575c2-df78-4151-994b-a6fdb838f303" />

此工具可以快速修改Windows更新的最大暂停时间。不用再打开一堆文件夹去修改注册表了！
## 运作原理
修改`计算机\HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\WindowsUpdate\UX\Settings`目录下的`FlightSettingsMaxPauseDays`文件
## 运行库
此程序使用[.NET Framework 4.8](https://dotnet.microsoft.com/zh-cn/download/dotnet-framework/net48)编写；UI部分使用[AntdUI](https://gitee.com/antdui/AntdUI)库开发
## 1.0.4 更新内容
新增「1 年（365 天）/ 2 年（730 天）/ 3 年（1095 天）」三个快捷按钮，与输入框双向联动
天数正好等于某个年数时该按钮自动点亮，手改数字后高亮自动取消
输入框内按回车等同于点「一键修改」
窗口高度调整，快捷按钮与「一键修改」使用相同的圆角、悬停与点击波纹动画
历史更新
1.0.3：输入天数时上方提示条实时预览「将暂停至 yyyy-MM-dd」
1.0.2：真正暂停更新，写入暂停上限与 6 个开始/结束时间戳，填 0 恢复更新
1.0.1：修复 Win11 下注册表写入落到 WOW6432Node 不生效、缺少管理员清单、写入后不校验等问题
运行说明
Windows 10/11，需要 .NET Framework 4.8。解压后运行 WindowsUpdatePause.exe，请在 UAC 弹窗中选择「是」，AntdUI.dll 必须与 exe 放在同一目录。
