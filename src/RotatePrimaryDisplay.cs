using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new RotationHotkeyForm());
    }
}

internal sealed class RotationHotkeyForm : Form
{
    private const int WmHotkey = 0x0312;
    private const uint ModAlt = 0x0001;
    private const uint ModControl = 0x0002;
    private const uint ModNoRepeat = 0x4000;
    private const int HotkeyLandscape = 1;
    private const int HotkeyPortrait = 2;
    private const int HotkeyLandscapeFlipped = 3;
    private const int HotkeyPortraitFlipped = 4;
    private const uint VkLeft = 0x25;
    private const uint VkUp = 0x26;
    private const uint VkRight = 0x27;
    private const uint VkDown = 0x28;
    private readonly Label statusLabel;

    public RotationHotkeyForm()
    {
        Text = "\u5c4f\u5e55\u65cb\u8f6c\u5feb\u6377\u952e";
        ClientSize = new Size(430, 245);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = true;

        var title = new Label
        {
            AutoSize = true,
            Font = new Font(Font.FontFamily, 12F, FontStyle.Bold),
            Location = new Point(24, 20),
            Text = "\u7a0b\u5e8f\u8fd0\u884c\u671f\u95f4\uff0c\u4ee5\u4e0b\u5feb\u6377\u952e\u6709\u6548\uff1a"
        };

        var instructions = new Label
        {
            AutoSize = true,
            Font = new Font(Font.FontFamily, 10F),
            Location = new Point(38, 62),
            Text =
                "Ctrl + Alt + \u2191   \u6a2a\u5411\uff08\u6b63\u5e38\uff09\r\n" +
                "Ctrl + Alt + \u2192   \u7ad6\u5411\uff08\u53f3\u8f6c 90\u00b0\uff09\r\n" +
                "Ctrl + Alt + \u2193   \u6a2a\u5411\uff08\u7ffb\u8f6c\uff09\r\n" +
                "Ctrl + Alt + \u2190   \u7ad6\u5411\uff08\u5de6\u8f6c 90\u00b0\uff09"
        };

        statusLabel = new Label
        {
            AutoSize = true,
            ForeColor = Color.DarkGreen,
            Location = new Point(25, 165),
            Text = "\u6b63\u5728\u542f\u7528\u5feb\u6377\u952e\u2026\u2026"
        };

        var exitButton = new Button
        {
            Location = new Point(270, 195),
            Size = new Size(135, 32),
            Text = "\u5173\u95ed\u5e76\u7981\u7528\u5feb\u6377\u952e"
        };
        exitButton.Click += delegate { Close(); };
        Controls.Add(title);
        Controls.Add(instructions);
        Controls.Add(statusLabel);
        Controls.Add(exitButton);
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        uint modifiers = ModAlt | ModControl | ModNoRepeat;
        bool success =
            NativeMethods.RegisterHotKey(Handle, HotkeyLandscape, modifiers, VkUp) &&
            NativeMethods.RegisterHotKey(Handle, HotkeyPortrait, modifiers, VkRight) &&
            NativeMethods.RegisterHotKey(Handle, HotkeyLandscapeFlipped, modifiers, VkDown) &&
            NativeMethods.RegisterHotKey(Handle, HotkeyPortraitFlipped, modifiers, VkLeft);

        if (!success)
        {
            UnregisterHotkeys();
            MessageBox.Show(
                this,
                "\u81f3\u5c11\u6709\u4e00\u4e2a\u5feb\u6377\u952e\u5df2\u88ab\u5176\u4ed6\u7a0b\u5e8f\u5360\u7528\u3002",
                "\u65e0\u6cd5\u542f\u7528\u5feb\u6377\u952e",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            Close();
            return;
        }

        statusLabel.Text = "\u5feb\u6377\u952e\u5df2\u542f\u7528\u3002\u5173\u95ed\u672c\u7a97\u53e3\u540e\u7acb\u5373\u5931\u6548\u3002";
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        UnregisterHotkeys();
        base.OnFormClosed(e);
    }

    protected override void WndProc(ref Message message)
    {
        if (message.Msg == WmHotkey)
        {
            int target;
            switch (message.WParam.ToInt32())
            {
                case HotkeyLandscape: target = 0; break;
                case HotkeyPortrait: target = 1; break;
                case HotkeyLandscapeFlipped: target = 2; break;
                case HotkeyPortraitFlipped: target = 3; break;
                default:
                    base.WndProc(ref message);
                    return;
            }

            int result = DisplayRotation.SetPrimaryOrientation(target);
            statusLabel.Text = result == 0
                ? "\u65b9\u5411\u5207\u6362\u6210\u529f\u3002\u5173\u95ed\u672c\u7a97\u53e3\u540e\u5feb\u6377\u952e\u7acb\u5373\u5931\u6548\u3002"
                : "\u65b9\u5411\u5207\u6362\u5931\u8d25\uff0cWindows \u8fd4\u56de\u4ee3\u7801\uff1a" + result;
            return;
        }
        base.WndProc(ref message);
    }

    private void UnregisterHotkeys()
    {
        NativeMethods.UnregisterHotKey(Handle, HotkeyLandscape);
        NativeMethods.UnregisterHotKey(Handle, HotkeyPortrait);
        NativeMethods.UnregisterHotKey(Handle, HotkeyLandscapeFlipped);
        NativeMethods.UnregisterHotKey(Handle, HotkeyPortraitFlipped);
    }

    private static class NativeMethods
    {
        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool RegisterHotKey(IntPtr window, int id, uint modifiers, uint key);
        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool UnregisterHotKey(IntPtr window, int id);
    }
}

internal static class DisplayRotation
{
    private const int EnumCurrentSettings = -1;
    private const int DmDisplayOrientation = 0x00000080;
    private const int DmPelsWidth = 0x00080000;
    private const int DmPelsHeight = 0x00100000;
    private const int CdsUpdateRegistry = 0x00000001;

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct DevMode
    {
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string DeviceName;
        public short SpecVersion;
        public short DriverVersion;
        public short Size;
        public short DriverExtra;
        public int Fields;
        public int PositionX;
        public int PositionY;
        public int DisplayOrientation;
        public int DisplayFixedOutput;
        public short Color;
        public short Duplex;
        public short YResolution;
        public short TTOption;
        public short Collate;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string FormName;
        public short LogPixels;
        public int BitsPerPel;
        public int PelsWidth;
        public int PelsHeight;
        public int DisplayFlags;
        public int DisplayFrequency;
        public int ICMMethod;
        public int ICMIntent;
        public int MediaType;
        public int DitherType;
        public int Reserved1;
        public int Reserved2;
        public int PanningWidth;
        public int PanningHeight;
    }

    [DllImport("user32.dll", EntryPoint = "EnumDisplaySettingsW", CharSet = CharSet.Unicode)]
    private static extern bool EnumDisplaySettings(string deviceName, int modeNumber, ref DevMode mode);

    [DllImport("user32.dll", EntryPoint = "ChangeDisplaySettingsExW", CharSet = CharSet.Unicode)]
    private static extern int ChangeDisplaySettingsEx(string deviceName, ref DevMode mode, IntPtr window, int flags, IntPtr parameter);

    public static int SetPrimaryOrientation(int target)
    {
        string deviceName = Screen.PrimaryScreen.DeviceName;
        var mode = new DevMode { Size = (short)Marshal.SizeOf(typeof(DevMode)) };
        if (!EnumDisplaySettings(deviceName, EnumCurrentSettings, ref mode)) return -100;

        int current = mode.DisplayOrientation;
        if ((current % 2) != (target % 2))
        {
            int width = mode.PelsWidth;
            mode.PelsWidth = mode.PelsHeight;
            mode.PelsHeight = width;
        }

        mode.DisplayOrientation = target;
        mode.Fields |= DmDisplayOrientation | DmPelsWidth | DmPelsHeight;
        return ChangeDisplaySettingsEx(deviceName, ref mode, IntPtr.Zero, CdsUpdateRegistry, IntPtr.Zero);
    }
}
