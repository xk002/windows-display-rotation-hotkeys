# Windows 屏幕旋转快捷键

一个轻量的 Windows 小工具，用来恢复类似 Windows 10 的屏幕旋转快捷键。程序运行时快捷键生效，完全退出后立即失效，减少误触。

## 快捷键

| 快捷键 | 屏幕方向 |
| --- | --- |
| `Ctrl + Alt + ↑` | 横向（正常） |
| `Ctrl + Alt + →` | 竖向（右转 90°） |
| `Ctrl + Alt + ↓` | 横向（翻转） |
| `Ctrl + Alt + ←` | 竖向（左转 90°） |

## 使用方法

1. 下载 `dist/屏幕旋转快捷键.exe`。
2. 双击运行，快捷键开始生效。
3. 点击窗口的关闭按钮、最小化按钮或“隐藏到系统托盘”，程序会隐藏到任务栏通知区域，快捷键继续有效。
4. 双击托盘图标可以重新显示窗口；右键托盘图标并选择“完全退出”，才会结束程序并注销快捷键。

程序只控制 Windows 的主显示器方向，不联网、不写入自启动项，也不需要管理员权限。

## 系统要求

- Windows 10 或 Windows 11
- 显卡驱动需要支持 Windows 的显示方向切换接口
- 如果显卡控制面板或其他程序占用了相同热键，程序会提示注册失败

## 从源码构建

项目使用系统自带的 .NET Framework C# 编译器，不依赖第三方库：

```powershell
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /nologo /target:winexe /out:"屏幕旋转快捷键.exe" /reference:System.Windows.Forms.dll /reference:System.Drawing.dll src\RotatePrimaryDisplay.cs
```

## 安全提示

发布的可执行文件没有商业代码签名证书。Windows SmartScreen 或杀毒软件可能对新下载、低下载量的程序给出提醒；你可以直接查看源码并自行编译。

## License

[MIT License](LICENSE)
