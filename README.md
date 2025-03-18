# WindowsUpdatePause(Windows更新暂停器)
## 介绍
此工具可以快速修改Windows更新的最大暂停时间。不用再打开一堆文件夹去修改注册表了！
## 运作原理
修改`计算机\HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\WindowsUpdate\UX\Settings`目录下的`FlightSettingsMaxPauseDays`文件
## 运行库
此程序使用[.NET Framework 4.8](https://dotnet.microsoft.com/zh-cn/download/dotnet-framework/net48)编写；UI部分使用[AntdUI](https://gitee.com/antdui/AntdUI)库开发