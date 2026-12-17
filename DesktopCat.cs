using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Media;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

namespace MarmaladeDesktopCat
{
    static class Program
    {
        private static Mutex appMutex;

        [STAThread]
        static void Main()
        {
            bool createdNew;
            appMutex = new Mutex(true, "Local\\MarmaladeDesktopCat_SingleInstance_v1", out createdNew);
            if (!createdNew)
            {
                MessageBox.Show(
                    "Marmalade is already wandering around your desktop!\nLook for the little orange cat icon in your system tray.",
                    "Marmalade Desktop Cat",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            NativeMethods.SetDpiAware();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new CatForm());

            try { appMutex.ReleaseMutex(); } catch { }
        }
    }

    internal static class NativeMethods
    {
        public const int GWL_EXSTYLE = -20;
        public const int WS_EX_TRANSPARENT = 0x00000020;
        public const int WS_EX_TOOLWINDOW = 0x00000080;
        public const int WS_EX_APPWINDOW = 0x00040000;
        public const int WS_EX_LAYERED = 0x00080000;
        public const int WS_EX_NOACTIVATE = 0x08000000;
        public const int WS_EX_TOPMOST = 0x00000008;

        public const byte AC_SRC_OVER = 0x00;
        public const byte AC_SRC_ALPHA = 0x01;
        public const int ULW_ALPHA = 0x00000002;

        public const int DWMWA_EXTENDED_FRAME_BOUNDS = 9;
        public const int DWMWA_CLOAKED = 14;

        public const int LVM_GETITEMCOUNT = 0x1004;
        public const int LVM_SETITEMPOSITION = 0x100F;
        public const int LVM_GETITEMPOSITION = 0x1010;

        public const uint PROCESS_VM_OPERATION = 0x0008;
        public const uint PROCESS_VM_READ = 0x0010;
        public const uint PROCESS_VM_WRITE = 0x0020;
        public const uint MEM_COMMIT = 0x1000;
        public const uint MEM_RELEASE = 0x8000;
        public const uint PAGE_READWRITE = 0x04;

        public const uint INPUT_KEYBOARD = 1;
        public const uint KEYEVENTF_KEYUP = 0x0002;
        public const ushort VK_LWIN = 0x5B;
        public const ushort VK_N = 0x4E;

        public static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        public const uint SWP_NOSIZE = 0x0001;
        public const uint SWP_NOMOVE = 0x0002;
        public const uint SWP_NOACTIVATE = 0x0010;

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int X;
            public int Y;
            public POINT(int x, int y) { X = x; Y = y; }
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct SIZE
        {
            public int cx;
            public int cy;
            public SIZE(int w, int h) { cx = w; cy = h; }
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
            public int Width { get { return Right - Left; } }
            public int Height { get { return Bottom - Top; } }
            public Rectangle ToRectangle() { return new Rectangle(Left, Top, Right - Left, Bottom - Top); }
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct BLENDFUNCTION
        {
            public byte BlendOp;
            public byte BlendFlags;
            public byte SourceConstantAlpha;
            public byte AlphaFormat;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MOUSEINPUT
        {
            public int dx;
            public int dy;
            public uint mouseData;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct KEYBDINPUT
        {
            public ushort wVk;
            public ushort wScan;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Explicit)]
        public struct InputUnion
        {
            [FieldOffset(0)] public MOUSEINPUT mi;
            [FieldOffset(0)] public KEYBDINPUT ki;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct INPUT
        {
            public uint type;
            public InputUnion U;
        }

        public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool SetProcessDpiAwarenessContext(IntPtr value);

        [DllImport("user32.dll")]
        public static extern bool SetProcessDPIAware();

        [DllImport("user32.dll")]
        public static extern bool GetCursorPos(out POINT lpPoint);

        [DllImport("user32.dll")]
        public static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern bool IsWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool IsIconic(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern int GetWindowTextLength(IntPtr hWnd);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

        [DllImport("user32.dll")]
        public static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll")]
        public static extern bool GetClientRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll")]
        public static extern bool ClientToScreen(IntPtr hWnd, ref POINT lpPoint);

        [DllImport("user32.dll")]
        public static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        public static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern IntPtr FindWindowEx(IntPtr hwndParent, IntPtr hwndChildAfter, string lpszClass, string lpszWindow);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern IntPtr SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

        [DllImport("user32.dll", ExactSpelling = true, SetLastError = true)]
        public static extern bool UpdateLayeredWindow(
            IntPtr hwnd,
            IntPtr hdcDst,
            ref POINT pptDst,
            ref SIZE psize,
            IntPtr hdcSrc,
            ref POINT pprSrc,
            int crKey,
            ref BLENDFUNCTION pblend,
            int dwFlags);

        [DllImport("user32.dll", ExactSpelling = true, SetLastError = true)]
        public static extern IntPtr GetDC(IntPtr hWnd);

        [DllImport("user32.dll", ExactSpelling = true)]
        public static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

        [DllImport("gdi32.dll", ExactSpelling = true, SetLastError = true)]
        public static extern IntPtr CreateCompatibleDC(IntPtr hDC);

        [DllImport("gdi32.dll", ExactSpelling = true, SetLastError = true)]
        public static extern bool DeleteDC(IntPtr hdc);

        [DllImport("gdi32.dll", ExactSpelling = true)]
        public static extern IntPtr SelectObject(IntPtr hDC, IntPtr hObject);

        [DllImport("gdi32.dll", ExactSpelling = true, SetLastError = true)]
        public static extern bool DeleteObject(IntPtr hObject);

        [DllImport("dwmapi.dll")]
        public static extern int DwmGetWindowAttribute(IntPtr hwnd, int dwAttribute, out RECT pvAttribute, int cbAttribute);

        [DllImport("dwmapi.dll")]
        public static extern int DwmGetWindowAttribute(IntPtr hwnd, int dwAttribute, out int pvAttribute, int cbAttribute);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr OpenProcess(uint dwDesiredAccess, bool bInheritHandle, uint dwProcessId);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr VirtualAllocEx(IntPtr hProcess, IntPtr lpAddress, IntPtr dwSize, uint flAllocationType, uint flProtect);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool VirtualFreeEx(IntPtr hProcess, IntPtr lpAddress, IntPtr dwSize, uint dwFreeType);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, int dwSize, out IntPtr lpNumberOfBytesRead);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool CloseHandle(IntPtr hObject);

        public static void SetDpiAware()
        {
            try
            {
                // DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 = -4
                if (SetProcessDpiAwarenessContext(new IntPtr(-4))) return;
            }
            catch { }
            try
            {
                SetProcessDPIAware();
            }
            catch { }
        }

        public static bool GetWindowBounds(IntPtr hwnd, out RECT rect)
        {
            rect = new RECT();
            if (!IsWindow(hwnd) || !IsWindowVisible(hwnd) || IsIconic(hwnd)) return false;

            int cloaked = 0;
            try
            {
                if (DwmGetWindowAttribute(hwnd, DWMWA_CLOAKED, out cloaked, Marshal.SizeOf(typeof(int))) == 0 && cloaked != 0)
                    return false;
            }
            catch { }

            try
            {
                if (DwmGetWindowAttribute(hwnd, DWMWA_EXTENDED_FRAME_BOUNDS, out rect, Marshal.SizeOf(typeof(RECT))) == 0)
                    return rect.Width > 0 && rect.Height > 0;
            }
            catch { }

            if (GetWindowRect(hwnd, out rect))
                return rect.Width > 0 && rect.Height > 0;

            return false;
        }

        public static string GetWindowClass(IntPtr hwnd)
        {
            StringBuilder sb = new StringBuilder(128);
            GetClassName(hwnd, sb, sb.Capacity);
            return sb.ToString();
        }

        public static bool IsIgnoredShellClass(string cls)
        {
            return cls == "Progman" ||
                   cls == "WorkerW" ||
                   cls == "Shell_TrayWnd" ||
                   cls == "Shell_SecondaryTrayWnd" ||
                   cls == "Windows.UI.Core.CoreWindow" ||
                   cls == "DV2ControlHost" ||
                   cls == "NotifyIconOverflowWindow" ||
                   cls == "XamlExplorerHostIslandWindow" ||
                   cls == "TopLevelWindowForOverflowXamlIsland";
        }

        public static List<WindowRoom> GetRoomWindows(IntPtr ignore1, IntPtr ignore2)
        {
            List<WindowRoom> list = new List<WindowRoom>();
            Rectangle primary = Screen.PrimaryScreen.Bounds;
            int myPid = Process.GetCurrentProcess().Id;

            EnumWindows(delegate(IntPtr hWnd, IntPtr lParam)
            {
                if (hWnd == ignore1 || hWnd == ignore2) return true;
                uint pid;
                GetWindowThreadProcessId(hWnd, out pid);
                if (pid == (uint)myPid) return true;

                if (!IsWindowVisible(hWnd) || IsIconic(hWnd)) return true;

                int exStyle = GetWindowLong(hWnd, GWL_EXSTYLE);
                if ((exStyle & WS_EX_TOOLWINDOW) != 0 && (exStyle & WS_EX_APPWINDOW) == 0) return true;

                if (GetWindowTextLength(hWnd) <= 0) return true;

                string cls = GetWindowClass(hWnd);
                if (IsIgnoredShellClass(cls)) return true;

                RECT r;
                if (!GetWindowBounds(hWnd, out r)) return true;

                if (r.Width < 160 || r.Height < 100) return true;

                // Skip full-screen or maximized desktop covers as stand-on ledges,
                // because the screen edges already serve as edges for those.
                bool coversScreen = (r.Width >= primary.Width - 16 && r.Height >= primary.Height - 70);
                if (coversScreen) return true;

                list.Add(new WindowRoom(hWnd, r.ToRectangle()));
                return true;
            }, IntPtr.Zero);

            return list;
        }

        public static bool GetNotificationBellArea(out Rectangle bellRect)
        {
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            Rectangle b = Screen.PrimaryScreen.Bounds;
            IntPtr tray = FindWindow("Shell_TrayWnd", null);
            if (tray != IntPtr.Zero)
            {
                IntPtr notify = FindWindowEx(tray, IntPtr.Zero, "TrayNotifyWnd", null);
                if (notify != IntPtr.Zero)
                {
                    RECT r;
                    if (GetWindowRect(notify, out r) && r.Width > 20 && r.Height > 10)
                    {
                        bellRect = r.ToRectangle();
                        return true;
                    }
                }
            }
            bellRect = new Rectangle(b.Right - 96, wa.Bottom, 96, Math.Max(40, b.Bottom - wa.Bottom));
            return true;
        }

        public static bool IsFullscreenAppActive(IntPtr ignore1, IntPtr ignore2)
        {
            IntPtr fg = GetForegroundWindow();
            if (fg == IntPtr.Zero || fg == ignore1 || fg == ignore2) return false;
            string cls = GetWindowClass(fg);
            if (cls == "Progman" || cls == "WorkerW" || cls == "Shell_TrayWnd" || cls == "Shell_SecondaryTrayWnd")
                return false;

            RECT r;
            if (!GetWindowBounds(fg, out r)) return false;
            Rectangle mon = Screen.FromHandle(fg).Bounds;
            return (r.Left <= mon.Left + 2 && r.Top <= mon.Top + 2 &&
                    r.Right >= mon.Right - 2 && r.Bottom >= mon.Bottom - 2);
        }

        public static void SendWinN()
        {
            try
            {
                INPUT[] inputs = new INPUT[4];
                inputs[0].type = INPUT_KEYBOARD;
                inputs[0].U.ki.wVk = VK_LWIN;
                inputs[0].U.ki.dwFlags = 0;

                inputs[1].type = INPUT_KEYBOARD;
                inputs[1].U.ki.wVk = VK_N;
                inputs[1].U.ki.dwFlags = 0;

                inputs[2].type = INPUT_KEYBOARD;
                inputs[2].U.ki.wVk = VK_N;
                inputs[2].U.ki.dwFlags = KEYEVENTF_KEYUP;

                inputs[3].type = INPUT_KEYBOARD;
                inputs[3].U.ki.wVk = VK_LWIN;
                inputs[3].U.ki.dwFlags = KEYEVENTF_KEYUP;

                SendInput((uint)inputs.Length, inputs, Marshal.SizeOf(typeof(INPUT)));
            }
            catch { }
        }

        public static IntPtr MakeLParam(int loWord, int hiWord)
        {
            return new IntPtr((loWord & 0xFFFF) | ((hiWord & 0xFFFF) << 16));
        }
    }

    internal class WindowRoom
    {
        public IntPtr Hwnd;
        public Rectangle Rect;
        public WindowRoom(IntPtr hwnd, Rectangle rect)
        {
            Hwnd = hwnd;
            Rect = rect;
        }
    }

    internal class DesktopIconInfo
    {
        public int Index;
        public Point ClientPos;
        public Point ScreenPos;
    }

    internal class DesktopIconHelper
    {
        private readonly Dictionary<int, Point> originalClientPositions = new Dictionary<int, Point>();

        public int NudgedCount { get { return originalClientPositions.Count; } }

        public IntPtr FindDesktopListView()
        {
            IntPtr progman = NativeMethods.FindWindow("Progman", null);
            if (progman != IntPtr.Zero)
            {
                IntPtr defView = NativeMethods.FindWindowEx(progman, IntPtr.Zero, "SHELLDLL_DefView", null);
                if (defView != IntPtr.Zero)
                {
                    IntPtr lv = NativeMethods.FindWindowEx(defView, IntPtr.Zero, "SysListView32", null);
                    if (lv != IntPtr.Zero) return lv;
                }
            }

            // Windows 11 24H2/25H2 and wallpaper-shifted hierarchy fallback
            IntPtr found = IntPtr.Zero;
            NativeMethods.EnumWindows(delegate(IntPtr hWnd, IntPtr lParam)
            {
                string cls = NativeMethods.GetWindowClass(hWnd);
                if (cls == "WorkerW" || cls == "Progman")
                {
                    IntPtr defView = NativeMethods.FindWindowEx(hWnd, IntPtr.Zero, "SHELLDLL_DefView", null);
                    if (defView != IntPtr.Zero)
                    {
                        IntPtr lv = NativeMethods.FindWindowEx(defView, IntPtr.Zero, "SysListView32", null);
                        if (lv != IntPtr.Zero)
                        {
                            found = lv;
                            return false;
                        }
                    }
                }
                return true;
            }, IntPtr.Zero);

            return found;
        }

        public List<DesktopIconInfo> GetIcons()
        {
            List<DesktopIconInfo> icons = new List<DesktopIconInfo>();
            IntPtr lv = FindDesktopListView();
            if (lv == IntPtr.Zero) return icons;

            int count = NativeMethods.SendMessage(lv, NativeMethods.LVM_GETITEMCOUNT, IntPtr.Zero, IntPtr.Zero).ToInt32();
            if (count <= 0) return icons;
            if (count > 80) count = 80;

            uint pid;
            NativeMethods.GetWindowThreadProcessId(lv, out pid);
            if (pid == 0) return icons;

            IntPtr hProc = IntPtr.Zero;
            IntPtr remoteMem = IntPtr.Zero;
            try
            {
                hProc = NativeMethods.OpenProcess(
                    NativeMethods.PROCESS_VM_OPERATION | NativeMethods.PROCESS_VM_READ | NativeMethods.PROCESS_VM_WRITE,
                    false, pid);
                if (hProc == IntPtr.Zero) return icons;

                remoteMem = NativeMethods.VirtualAllocEx(hProc, IntPtr.Zero, new IntPtr(8), NativeMethods.MEM_COMMIT, NativeMethods.PAGE_READWRITE);
                if (remoteMem == IntPtr.Zero) return icons;

                byte[] buf = new byte[8];
                Rectangle wa = Screen.PrimaryScreen.WorkingArea;

                for (int i = 0; i < count; i++)
                {
                    NativeMethods.SendMessage(lv, NativeMethods.LVM_GETITEMPOSITION, new IntPtr(i), remoteMem);
                    IntPtr read;
                    if (NativeMethods.ReadProcessMemory(hProc, remoteMem, buf, 8, out read) && read.ToInt32() >= 8)
                    {
                        int cx = BitConverter.ToInt32(buf, 0);
                        int cy = BitConverter.ToInt32(buf, 4);
                        NativeMethods.POINT pt = new NativeMethods.POINT(cx, cy);
                        NativeMethods.ClientToScreen(lv, ref pt);

                        if (pt.X >= wa.Left - 20 && pt.X <= wa.Right + 20 && pt.Y >= wa.Top - 20 && pt.Y <= wa.Bottom + 20)
                        {
                            DesktopIconInfo info = new DesktopIconInfo();
                            info.Index = i;
                            info.ClientPos = new Point(cx, cy);
                            info.ScreenPos = new Point(pt.X, pt.Y);
                            icons.Add(info);
                        }
                    }
                }
            }
            catch { }
            finally
            {
                if (remoteMem != IntPtr.Zero && hProc != IntPtr.Zero)
                    NativeMethods.VirtualFreeEx(hProc, remoteMem, IntPtr.Zero, NativeMethods.MEM_RELEASE);
                if (hProc != IntPtr.Zero)
                    NativeMethods.CloseHandle(hProc);
            }

            return icons;
        }

        public bool NudgeIcon(DesktopIconInfo icon, int dx, int dy)
        {
            IntPtr lv = FindDesktopListView();
            if (lv == IntPtr.Zero) return false;

            NativeMethods.RECT clientRect;
            if (!NativeMethods.GetClientRect(lv, out clientRect)) return false;

            if (!originalClientPositions.ContainsKey(icon.Index))
                originalClientPositions[icon.Index] = icon.ClientPos;

            int nx = icon.ClientPos.X + dx;
            int ny = icon.ClientPos.Y + dy;
            int maxW = Math.Max(100, clientRect.Width - 76);
            int maxH = Math.Max(100, clientRect.Height - 96);
            if (nx < 8) nx = 8;
            if (nx > maxW) nx = maxW;
            if (ny < 8) ny = 8;
            if (ny > maxH) ny = maxH;

            try
            {
                NativeMethods.SendMessage(lv, NativeMethods.LVM_SETITEMPOSITION, new IntPtr(icon.Index), NativeMethods.MakeLParam(nx, ny));
                return true;
            }
            catch { return false; }
        }

        public int TidyUpIcons()
        {
            if (originalClientPositions.Count == 0) return 0;
            IntPtr lv = FindDesktopListView();
            if (lv == IntPtr.Zero) return 0;

            int restored = 0;
            foreach (KeyValuePair<int, Point> kv in originalClientPositions)
            {
                try
                {
                    NativeMethods.SendMessage(lv, NativeMethods.LVM_SETITEMPOSITION, new IntPtr(kv.Key), NativeMethods.MakeLParam(kv.Value.X, kv.Value.Y));
                    restored++;
                }
                catch { }
            }
            originalClientPositions.Clear();
            return restored;
        }
    }

    internal class CatSettings
    {
        private const string RunKeyPath = "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run";
        private const string RunValueName = "MarmaladeDesktopCat";

        public bool MischiefMode = true;
        public bool ElusiveMode = true;
        public bool SoundEnabled = false;
        public bool PauseInFullscreen = true;
        public bool StartWithWindows = true;
        public float Scale = 1.0f;

        private readonly string configPath;

        public CatSettings()
        {
            string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MarmaladeCat");
            configPath = Path.Combine(dir, "settings.ini");
        }

        public void Load()
        {
            bool exists = File.Exists(configPath);
            if (exists)
            {
                try
                {
                    string[] lines = File.ReadAllLines(configPath);
                    for (int i = 0; i < lines.Length; i++)
                    {
                        string line = lines[i].Trim();
                        int eq = line.IndexOf('=');
                        if (eq <= 0) continue;
                        string key = line.Substring(0, eq).Trim().ToLowerInvariant();
                        string val = line.Substring(eq + 1).Trim();

                        if (key == "mischief") MischiefMode = ParseBool(val, MischiefMode);
                        else if (key == "elusive") ElusiveMode = ParseBool(val, ElusiveMode);
                        else if (key == "sound") SoundEnabled = ParseBool(val, SoundEnabled);
                        else if (key == "pausefullscreen") PauseInFullscreen = ParseBool(val, PauseInFullscreen);
                        else if (key == "startup") StartWithWindows = ParseBool(val, StartWithWindows);
                        else if (key == "scale")
                        {
                            float s;
                            if (float.TryParse(val, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out s))
                            {
                                if (s >= 0.65f && s <= 1.5f) Scale = s;
                            }
                        }
                    }
                }
                catch { }
            }
            else
            {
                Save();
            }

            ApplyStartup(StartWithWindows);
        }

        public void Save()
        {
            try
            {
                string dir = Path.GetDirectoryName(configPath);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("mischief=" + (MischiefMode ? "1" : "0"));
                sb.AppendLine("elusive=" + (ElusiveMode ? "1" : "0"));
                sb.AppendLine("sound=" + (SoundEnabled ? "1" : "0"));
                sb.AppendLine("pausefullscreen=" + (PauseInFullscreen ? "1" : "0"));
                sb.AppendLine("startup=" + (StartWithWindows ? "1" : "0"));
                sb.AppendLine("scale=" + Scale.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture));
                File.WriteAllText(configPath, sb.ToString());
            }
            catch { }
        }

        public void ApplyStartup(bool enable)
        {
            StartWithWindows = enable;
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RunKeyPath, true))
                {
                    if (key == null) return;
                    if (enable)
                    {
                        string exe = "\"" + Application.ExecutablePath + "\"";
                        key.SetValue(RunValueName, exe, RegistryValueKind.String);
                    }
                    else
                    {
                        key.DeleteValue(RunValueName, false);
                    }
                }
            }
            catch { }
        }

        private static bool ParseBool(string s, bool fallback)
        {
            if (s == "1" || s.Equals("true", StringComparison.OrdinalIgnoreCase)) return true;
            if (s == "0" || s.Equals("false", StringComparison.OrdinalIgnoreCase)) return false;
            return fallback;
        }
    }

    internal static class CatAudio
    {
        private static byte[] meowWav;
        private static byte[] squeakWav;
        private static byte[] purrWav;

        public static void PlayMeow() { PlayAsync(ref meowWav, BuildMeow); }
        public static void PlaySqueak() { PlayAsync(ref squeakWav, BuildSqueak); }
        public static void PlayPurr() { PlayAsync(ref purrWav, BuildPurr); }

        private delegate byte[] WavBuilder();

        private static void PlayAsync(ref byte[] cache, WavBuilder builder)
        {
            try
            {
                if (cache == null) cache = builder();
                byte[] copy = cache;
                ThreadPool.QueueUserWorkItem(delegate(object s)
                {
                    try
                    {
                        using (MemoryStream ms = new MemoryStream(copy))
                        using (SoundPlayer sp = new SoundPlayer(ms))
                        {
                            sp.PlaySync();
                        }
                    }
                    catch { }
                });
            }
            catch { }
        }

        private static byte[] WrapWav(short[] samples, int sampleRate)
        {
            using (MemoryStream ms = new MemoryStream())
            using (BinaryWriter bw = new BinaryWriter(ms))
            {
                int dataBytes = samples.Length * 2;
                bw.Write(Encoding.ASCII.GetBytes("RIFF"));
                bw.Write(36 + dataBytes);
                bw.Write(Encoding.ASCII.GetBytes("WAVE"));
                bw.Write(Encoding.ASCII.GetBytes("fmt "));
                bw.Write(16);
                bw.Write((short)1);
                bw.Write((short)1);
                bw.Write(sampleRate);
                bw.Write(sampleRate * 2);
                bw.Write((short)2);
                bw.Write((short)16);
                bw.Write(Encoding.ASCII.GetBytes("data"));
                bw.Write(dataBytes);
                for (int i = 0; i < samples.Length; i++) bw.Write(samples[i]);
                return ms.ToArray();
            }
        }

        private static byte[] BuildMeow()
        {
            int sr = 16000;
            int n = (int)(sr * 0.34);
            short[] buf = new short[n];
            double phase = 0;
            for (int i = 0; i < n; i++)
            {
                double t = (double)i / n;
                double freq = (t < 0.35) ? (520 + 460 * (t / 0.35)) : (980 - 380 * ((t - 0.35) / 0.65));
                phase += 2.0 * Math.PI * freq / sr;
                double env = Math.Sin(Math.PI * t);
                env = Math.Pow(env, 0.75);
                double sig = 0.65 * Math.Sin(phase) + 0.25 * Math.Sin(phase * 2.0) + 0.1 * Math.Sin(phase * 3.0);
                buf[i] = (short)(sig * env * 6500);
            }
            return WrapWav(buf, sr);
        }

        private static byte[] BuildSqueak()
        {
            int sr = 16000;
            int n = (int)(sr * 0.14);
            short[] buf = new short[n];
            double phase = 0;
            for (int i = 0; i < n; i++)
            {
                double t = (double)i / n;
                double freq = 760 + 520 * Math.Sin(Math.PI * t);
                phase += 2.0 * Math.PI * freq / sr;
                double env = Math.Sin(Math.PI * t);
                buf[i] = (short)(Math.Sin(phase) * env * 5500);
            }
            return WrapWav(buf, sr);
        }

        private static byte[] BuildPurr()
        {
            int sr = 16000;
            int n = (int)(sr * 0.48);
            short[] buf = new short[n];
            for (int i = 0; i < n; i++)
            {
                double t = (double)i / sr;
                double u = (double)i / n;
                double env = Math.Sin(Math.PI * u);
                double mod = 0.5 + 0.5 * Math.Sin(2.0 * Math.PI * 24.0 * t);
                double wave = 0.7 * Math.Sin(2.0 * Math.PI * 68.0 * t) + 0.3 * Math.Sin(2.0 * Math.PI * 136.0 * t);
                buf[i] = (short)(wave * mod * env * 4800);
            }
            return WrapWav(buf, sr);
        }
    }

    internal enum ParticleKind { Heart, Zzz, Exclaim, Question, Note, Shard, Splash, Ring }

    internal class FxParticle
    {
        public ParticleKind Kind;
        public float X, Y, Vx, Vy, Life, MaxLife, Size;
        public Color Color;
    }

    internal class ScratchMark
    {
        public float X, Y, Life, MaxLife;
        public bool Vertical;
        public int Side; // -1 left, +1 right
    }

    internal class PawPrint
    {
        public float X, Y, Angle, Life, MaxLife;
    }

    internal class YarnBall
    {
        public bool Active;
        public float X, Y, Vx, Vy, Angle;
    }

    internal class FishTreat
    {
        public bool Active;
        public float X, Y, Vy;
        public bool Landed;
    }

    internal class CoffeeMug
    {
        public bool Active;
        public float X, Y, Vx, Vy, Angle, VAngle;
        public bool Falling;
        public float FloorY;
    }

    internal class FxOverlay : Form
    {
        private readonly Rectangle screenBounds;
        private Bitmap canvas;
        private Graphics g;
        private Rectangle prevDirty = Rectangle.Empty;
        private bool wasEmpty = true;
        private int frameTick = 0;

        public readonly List<FxParticle> Particles = new List<FxParticle>();
        public readonly List<ScratchMark> Scratches = new List<ScratchMark>();
        public readonly List<PawPrint> PawPrints = new List<PawPrint>();
        public readonly YarnBall Yarn = new YarnBall();
        public readonly FishTreat Fish = new FishTreat();
        public readonly CoffeeMug Mug = new CoffeeMug();
        public bool LaserActive;
        public float LaserX, LaserY;

        public FxOverlay()
        {
            screenBounds = Screen.PrimaryScreen.Bounds;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            Bounds = screenBounds;

            canvas = new Bitmap(screenBounds.Width, screenBounds.Height, PixelFormat.Format32bppPArgb);
            g = Graphics.FromImage(canvas);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.CompositingMode = CompositingMode.SourceCopy;
            g.Clear(Color.Transparent);
            g.CompositingMode = CompositingMode.SourceOver;
        }

        protected override bool ShowWithoutActivation { get { return true; } }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= NativeMethods.WS_EX_LAYERED | NativeMethods.WS_EX_TRANSPARENT |
                              NativeMethods.WS_EX_TOOLWINDOW | NativeMethods.WS_EX_NOACTIVATE |
                              NativeMethods.WS_EX_TOPMOST;
                return cp;
            }
        }

        public bool HasAnyFx
        {
            get
            {
                return Particles.Count > 0 || Scratches.Count > 0 || PawPrints.Count > 0 ||
                       Yarn.Active || Fish.Active || Mug.Active || LaserActive;
            }
        }

        public void AddParticle(ParticleKind kind, float x, float y, float vx, float vy, float life, float size, Color color)
        {
            if (Particles.Count > 28) Particles.RemoveAt(0);
            FxParticle p = new FxParticle();
            p.Kind = kind;
            p.X = x; p.Y = y; p.Vx = vx; p.Vy = vy;
            p.Life = life; p.MaxLife = life;
            p.Size = size; p.Color = color;
            Particles.Add(p);
        }

        public void AddScratch(float x, float y, bool vertical, int side)
        {
            if (Scratches.Count > 10) Scratches.RemoveAt(0);
            ScratchMark s = new ScratchMark();
            s.X = x; s.Y = y; s.Vertical = vertical; s.Side = side;
            s.Life = 7.5f; s.MaxLife = 7.5f;
            Scratches.Add(s);
        }

        public void AddPawPrint(float x, float y, float angle)
        {
            if (PawPrints.Count > 14) PawPrints.RemoveAt(0);
            PawPrint p = new PawPrint();
            p.X = x; p.Y = y; p.Angle = angle;
            p.Life = 4.2f; p.MaxLife = 4.2f;
            PawPrints.Add(p);
        }

        public void Step(float dt, float floorY, List<WindowRoom> rooms)
        {
            for (int i = Particles.Count - 1; i >= 0; i--)
            {
                FxParticle p = Particles[i];
                p.Life -= dt;
                if (p.Life <= 0) { Particles.RemoveAt(i); continue; }
                p.X += p.Vx * dt;
                p.Y += p.Vy * dt;
                if (p.Kind == ParticleKind.Shard || p.Kind == ParticleKind.Splash)
                    p.Vy += 520f * dt;
                else if (p.Kind == ParticleKind.Zzz)
                    p.X += (float)Math.Sin(p.Life * 4.0f) * 14f * dt;
            }

            for (int i = Scratches.Count - 1; i >= 0; i--)
            {
                Scratches[i].Life -= dt;
                if (Scratches[i].Life <= 0) Scratches.RemoveAt(i);
            }

            for (int i = PawPrints.Count - 1; i >= 0; i--)
            {
                PawPrints[i].Life -= dt;
                if (PawPrints[i].Life <= 0) PawPrints.RemoveAt(i);
            }

            if (Yarn.Active)
            {
                Yarn.Vy += 720f * dt;
                Yarn.X += Yarn.Vx * dt;
                Yarn.Y += Yarn.Vy * dt;
                Yarn.Angle += Yarn.Vx * 0.045f * dt;

                if (Yarn.X < screenBounds.Left + 16) { Yarn.X = screenBounds.Left + 16; Yarn.Vx = Math.Abs(Yarn.Vx) * 0.8f; }
                if (Yarn.X > screenBounds.Right - 16) { Yarn.X = screenBounds.Right - 16; Yarn.Vx = -Math.Abs(Yarn.Vx) * 0.8f; }

                float bestGround = floorY - 14f;
                for (int i = 0; i < rooms.Count; i++)
                {
                    Rectangle r = rooms[i].Rect;
                    if (Yarn.X >= r.Left && Yarn.X <= r.Right && Yarn.Y <= r.Top + 12 && Yarn.Y + Yarn.Vy * dt >= r.Top - 20 && r.Top - 14f < bestGround)
                    {
                        if (Yarn.Y >= r.Top - 26f) bestGround = r.Top - 14f;
                    }
                }
                if (Yarn.Y >= bestGround)
                {
                    Yarn.Y = bestGround;
                    if (Math.Abs(Yarn.Vy) > 70f) Yarn.Vy = -Yarn.Vy * 0.52f;
                    else Yarn.Vy = 0;
                    Yarn.Vx *= 0.96f;
                }
            }

            if (Fish.Active && !Fish.Landed)
            {
                Fish.Vy += 640f * dt;
                Fish.Y += Fish.Vy * dt;
                float bestGround = floorY - 9f;
                if (Fish.Y >= bestGround)
                {
                    Fish.Y = bestGround;
                    Fish.Vy = 0;
                    Fish.Landed = true;
                }
            }

            if (Mug.Active && Mug.Falling)
            {
                Mug.Vy += 860f * dt;
                Mug.X += Mug.Vx * dt;
                Mug.Y += Mug.Vy * dt;
                Mug.Angle += Mug.VAngle * dt;
                if (Mug.Y >= Mug.FloorY - 10f)
                {
                    Mug.Active = false;
                    // Shatter into cute harmless cartoon shards + coffee droplets
                    Random rnd = new Random();
                    for (int i = 0; i < 6; i++)
                    {
                        float vx = (float)(rnd.NextDouble() * 180 - 90);
                        float vy = (float)(-rnd.NextDouble() * 180 - 60);
                        AddParticle(ParticleKind.Shard, Mug.X, Mug.FloorY - 12f, vx, vy, 0.95f, 6f, Color.FromArgb(245, 240, 232));
                    }
                    for (int i = 0; i < 5; i++)
                    {
                        float vx = (float)(rnd.NextDouble() * 150 - 75);
                        float vy = (float)(-rnd.NextDouble() * 130 - 30);
                        AddParticle(ParticleKind.Splash, Mug.X, Mug.FloorY - 12f, vx, vy, 0.7f, 4.5f, Color.FromArgb(130, 82, 48));
                    }
                }
            }
        }

        public void RenderIfNeeded()
        {
            frameTick++;
            bool empty = !HasAnyFx;
            if (empty)
            {
                if (!wasEmpty)
                {
                    if (!prevDirty.IsEmpty)
                    {
                        g.SetClip(prevDirty);
                        g.CompositingMode = CompositingMode.SourceCopy;
                        g.Clear(Color.Transparent);
                        g.CompositingMode = CompositingMode.SourceOver;
                        g.ResetClip();
                        prevDirty = Rectangle.Empty;
                    }
                    Push();
                    wasEmpty = true;
                }
                return;
            }

            // Cap FX redraw rate lightly for low CPU
            if (!wasEmpty && (frameTick % 2 == 1) && !LaserActive) return;
            wasEmpty = false;

            if (!prevDirty.IsEmpty)
            {
                g.SetClip(prevDirty);
                g.CompositingMode = CompositingMode.SourceCopy;
                g.Clear(Color.Transparent);
                g.CompositingMode = CompositingMode.SourceOver;
                g.ResetClip();
            }

            Rectangle dirty = Rectangle.Empty;
            int ox = screenBounds.Left;
            int oy = screenBounds.Top;

            // Paw prints
            for (int i = 0; i < PawPrints.Count; i++)
            {
                PawPrint p = PawPrints[i];
                float a = Math.Max(0, Math.Min(1, p.Life / p.MaxLife));
                int alpha = (int)(a * 115);
                if (alpha <= 2) continue;
                float lx = p.X - ox, ly = p.Y - oy;
                dirty = Union(dirty, new Rectangle((int)lx - 14, (int)ly - 14, 28, 28));
                GraphicsState st = g.Save();
                g.TranslateTransform(lx, ly);
                g.RotateTransform(p.Angle);
                using (SolidBrush br = new SolidBrush(Color.FromArgb(alpha, 165, 118, 78)))
                {
                    g.FillEllipse(br, -4.5f, -3.5f, 9f, 7f);
                    g.FillEllipse(br, -5.5f, -7.5f, 3.2f, 3.2f);
                    g.FillEllipse(br, -1.6f, -8.8f, 3.2f, 3.2f);
                    g.FillEllipse(br, 2.3f, -7.5f, 3.2f, 3.2f);
                }
                g.Restore(st);
            }

            // Scratch marks
            for (int i = 0; i < Scratches.Count; i++)
            {
                ScratchMark s = Scratches[i];
                float a = Math.Max(0, Math.Min(1, s.Life / 2.2f));
                int alpha = (int)(a * 215);
                if (alpha <= 2) continue;
                float lx = s.X - ox, ly = s.Y - oy;
                dirty = Union(dirty, new Rectangle((int)lx - 32, (int)ly - 32, 64, 64));
                using (Pen dark = new Pen(Color.FromArgb(alpha / 2, 40, 20, 12), 4.0f))
                using (Pen light = new Pen(Color.FromArgb(alpha, 255, 250, 240), 2.1f))
                {
                    dark.StartCap = LineCap.Round; dark.EndCap = LineCap.Round;
                    light.StartCap = LineCap.Round; light.EndCap = LineCap.Round;
                    for (int k = -1; k <= 1; k++)
                    {
                        float off = k * 7f;
                        float dx = s.Side < 0 ? 18f : -18f;
                        float dy = 24f;
                        float sx = lx + off * 0.5f;
                        float sy = ly + off * 0.9f - 10f;
                        g.DrawLine(dark, sx, sy, sx + dx, sy + dy);
                        g.DrawLine(light, sx, sy, sx + dx, sy + dy);
                    }
                }
            }

            // Coffee mug
            if (Mug.Active)
            {
                float lx = Mug.X - ox, ly = Mug.Y - oy;
                dirty = Union(dirty, new Rectangle((int)lx - 28, (int)ly - 28, 56, 56));
                GraphicsState st = g.Save();
                g.TranslateTransform(lx, ly);
                g.RotateTransform(Mug.Angle);
                using (Pen outline = new Pen(Color.FromArgb(74, 38, 20), 2f))
                using (SolidBrush body = new SolidBrush(Color.FromArgb(250, 244, 234)))
                using (SolidBrush coffee = new SolidBrush(Color.FromArgb(110, 62, 32)))
                {
                    g.DrawArc(outline, 6, -7, 10, 12, -90, 180);
                    g.FillRectangle(body, -10, -10, 20, 20);
                    g.DrawRectangle(outline, -10, -10, 20, 20);
                    g.FillEllipse(coffee, -9, -12, 18, 5);
                    using (SolidBrush band = new SolidBrush(Color.FromArgb(236, 120, 56)))
                        g.FillRectangle(band, -9, -2, 18, 5);
                }
                g.Restore(st);
            }

            // Yarn ball
            if (Yarn.Active)
            {
                float lx = Yarn.X - ox, ly = Yarn.Y - oy;
                dirty = Union(dirty, new Rectangle((int)lx - 34, (int)ly - 30, 68, 60));
                using (Pen tailPen = new Pen(Color.FromArgb(228, 78, 102), 2.2f))
                {
                    tailPen.StartCap = LineCap.Round; tailPen.EndCap = LineCap.Round;
                    g.DrawBezier(tailPen, lx - 10, ly + 8, lx - 22, ly + 2, lx - 26, ly + 15, lx - 32, ly + 10);
                }
                GraphicsState st = g.Save();
                g.TranslateTransform(lx, ly);
                g.RotateTransform(Yarn.Angle * 57.3f);
                using (SolidBrush yarnBr = new SolidBrush(Color.FromArgb(236, 92, 114)))
                using (Pen strand = new Pen(Color.FromArgb(182, 48, 70), 1.8f))
                using (Pen outline = new Pen(Color.FromArgb(95, 25, 38), 1.8f))
                {
                    g.FillEllipse(yarnBr, -13, -13, 26, 26);
                    g.DrawArc(strand, -11, -10, 22, 12, 0, 180);
                    g.DrawArc(strand, -12, -2, 24, 10, 180, 180);
                    g.DrawLine(strand, -8, -10, 9, 9);
                    g.DrawLine(strand, -10, 4, 8, -9);
                    g.DrawEllipse(outline, -13, -13, 26, 26);
                }
                g.Restore(st);
            }

            // Fish treat
            if (Fish.Active)
            {
                float lx = Fish.X - ox, ly = Fish.Y - oy;
                dirty = Union(dirty, new Rectangle((int)lx - 24, (int)ly - 18, 48, 36));
                using (SolidBrush fb = new SolidBrush(Color.FromArgb(118, 188, 228)))
                using (Pen ol = new Pen(Color.FromArgb(40, 74, 104), 1.8f))
                using (SolidBrush eye = new SolidBrush(Color.FromArgb(30, 35, 45)))
                {
                    PointF[] tail = new PointF[] { new PointF(lx + 10, ly), new PointF(lx + 18, ly - 6), new PointF(lx + 18, ly + 6) };
                    g.FillPolygon(fb, tail);
                    g.DrawPolygon(ol, tail);
                    g.FillEllipse(fb, lx - 14, ly - 7, 26, 14);
                    g.DrawEllipse(ol, lx - 14, ly - 7, 26, 14);
                    g.FillEllipse(eye, lx - 9, ly - 2.5f, 3.5f, 3.5f);
                }
            }

            // Red laser dot
            if (LaserActive)
            {
                float lx = LaserX - ox, ly = LaserY - oy;
                dirty = Union(dirty, new Rectangle((int)lx - 18, (int)ly - 18, 36, 36));
                using (SolidBrush halo = new SolidBrush(Color.FromArgb(75, 255, 30, 30)))
                using (SolidBrush mid = new SolidBrush(Color.FromArgb(180, 255, 45, 45)))
                using (SolidBrush core = new SolidBrush(Color.FromArgb(255, 255, 235, 235)))
                {
                    g.FillEllipse(halo, lx - 13, ly - 13, 26, 26);
                    g.FillEllipse(mid, lx - 6.5f, ly - 6.5f, 13, 13);
                    g.FillEllipse(core, lx - 2.5f, ly - 2.5f, 5, 5);
                }
            }

            // Particles
            using (Font zFont = new Font("Segoe UI", 11f, FontStyle.Bold))
            using (Font sFont = new Font("Segoe UI", 13f, FontStyle.Bold))
            {
                for (int i = 0; i < Particles.Count; i++)
                {
                    FxParticle p = Particles[i];
                    float a = Math.Max(0, Math.Min(1, p.Life / p.MaxLife));
                    int alpha = (int)(a * 255);
                    if (alpha <= 4) continue;
                    float lx = p.X - ox, ly = p.Y - oy;
                    int pad = (int)p.Size + 24;
                    dirty = Union(dirty, new Rectangle((int)lx - pad, (int)ly - pad, pad * 2, pad * 2));

                    if (p.Kind == ParticleKind.Heart)
                    {
                        DrawHeart(g, lx, ly, p.Size, Color.FromArgb(alpha, p.Color));
                    }
                    else if (p.Kind == ParticleKind.Zzz)
                    {
                        using (SolidBrush sh = new SolidBrush(Color.FromArgb(alpha / 2, 40, 28, 18)))
                        using (SolidBrush br = new SolidBrush(Color.FromArgb(alpha, p.Color)))
                        {
                            g.DrawString("z", zFont, sh, lx + 1, ly + 1);
                            g.DrawString("z", zFont, br, lx, ly);
                        }
                    }
                    else if (p.Kind == ParticleKind.Exclaim || p.Kind == ParticleKind.Question)
                    {
                        string txt = p.Kind == ParticleKind.Exclaim ? "!" : "?";
                        using (SolidBrush sh = new SolidBrush(Color.FromArgb(alpha, 74, 38, 20)))
                        using (SolidBrush br = new SolidBrush(Color.FromArgb(alpha, p.Color)))
                        {
                            g.DrawString(txt, sFont, sh, lx + 1.5f, ly + 1.5f);
                            g.DrawString(txt, sFont, br, lx, ly);
                        }
                    }
                    else if (p.Kind == ParticleKind.Note)
                    {
                        using (SolidBrush br = new SolidBrush(Color.FromArgb(alpha, p.Color)))
                        using (Pen pn = new Pen(Color.FromArgb(alpha, p.Color), 1.8f))
                        {
                            g.FillEllipse(br, lx - 4, ly, 6, 4.5f);
                            g.DrawLine(pn, lx + 2, ly + 2, lx + 2, ly - 9);
                            g.DrawLine(pn, lx + 2, ly - 9, lx + 7, ly - 6);
                        }
                    }
                    else if (p.Kind == ParticleKind.Ring)
                    {
                        float rad = p.Size * (1.8f - a);
                        using (Pen pn = new Pen(Color.FromArgb(alpha, p.Color), 2.5f))
                            g.DrawEllipse(pn, lx - rad, ly - rad, rad * 2, rad * 2);
                    }
                    else
                    {
                        using (SolidBrush br = new SolidBrush(Color.FromArgb(alpha, p.Color)))
                            g.FillRectangle(br, lx - p.Size / 2, ly - p.Size / 2, p.Size, p.Size);
                    }
                }
            }

            if (!dirty.IsEmpty)
            {
                dirty.Intersect(new Rectangle(0, 0, screenBounds.Width, screenBounds.Height));
            }
            prevDirty = dirty;
            Push();
        }

        private static Rectangle Union(Rectangle a, Rectangle b)
        {
            if (a.IsEmpty) return b;
            return Rectangle.Union(a, b);
        }

        private static void DrawHeart(Graphics gr, float cx, float cy, float size, Color color)
        {
            using (GraphicsPath path = new GraphicsPath())
            using (SolidBrush br = new SolidBrush(color))
            using (Pen ol = new Pen(Color.FromArgb(color.A, 130, 34, 52), 1.2f))
            {
                float s = size * 0.55f;
                path.AddBezier(cx, cy + s * 0.9f, cx - s * 1.4f, cy, cx - s * 1.3f, cy - s * 1.2f, cx, cy - s * 0.35f);
                path.AddBezier(cx, cy - s * 0.35f, cx + s * 1.3f, cy - s * 1.2f, cx + s * 1.4f, cy, cx, cy + s * 0.9f);
                gr.FillPath(br, path);
                gr.DrawPath(ol, path);
            }
        }

        private void Push()
        {
            IntPtr screenDc = NativeMethods.GetDC(IntPtr.Zero);
            IntPtr memDc = NativeMethods.CreateCompatibleDC(screenDc);
            IntPtr hBmp = IntPtr.Zero;
            IntPtr oldBmp = IntPtr.Zero;
            try
            {
                hBmp = canvas.GetHbitmap(Color.FromArgb(0));
                oldBmp = NativeMethods.SelectObject(memDc, hBmp);
                NativeMethods.SIZE size = new NativeMethods.SIZE(canvas.Width, canvas.Height);
                NativeMethods.POINT ptSrc = new NativeMethods.POINT(0, 0);
                NativeMethods.POINT ptDst = new NativeMethods.POINT(screenBounds.Left, screenBounds.Top);
                NativeMethods.BLENDFUNCTION blend = new NativeMethods.BLENDFUNCTION();
                blend.BlendOp = NativeMethods.AC_SRC_OVER;
                blend.SourceConstantAlpha = 255;
                blend.AlphaFormat = NativeMethods.AC_SRC_ALPHA;
                NativeMethods.UpdateLayeredWindow(Handle, screenDc, ref ptDst, ref size, memDc, ref ptSrc, 0, ref blend, NativeMethods.ULW_ALPHA);
            }
            finally
            {
                if (oldBmp != IntPtr.Zero) NativeMethods.SelectObject(memDc, oldBmp);
                if (hBmp != IntPtr.Zero) NativeMethods.DeleteObject(hBmp);
                if (memDc != IntPtr.Zero) NativeMethods.DeleteDC(memDc);
                if (screenDc != IntPtr.Zero) NativeMethods.ReleaseDC(IntPtr.Zero, screenDc);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (g != null) g.Dispose();
                if (canvas != null) canvas.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    internal enum CatState
    {
        Idle,
        Walk,
        Run,
        Sit,
        Loaf,
        Sleep,
        Groom,
        Stretch,
        Climb,
        Scratch,
        Jump,
        Fall,
        Dragged,
        EnterEdge,
        Hidden,
        Peek,
        ChaseMouse,
        BatIcon,
        PressBell,
        PushMug,
        PlayYarn,
        ChaseLaser,
        EatTreat,
        Startled
    }

    internal class CatForm : Form
    {
        private const int BaseCanvas = 156;
        private int canvasSize = BaseCanvas;
        private Bitmap canvas;
        private Graphics g;

        private readonly CatSettings settings = new CatSettings();
        private readonly DesktopIconHelper iconHelper = new DesktopIconHelper();
        private readonly FxOverlay fx = new FxOverlay();
        private readonly Random rng = new Random();
        private readonly System.Windows.Forms.Timer tickTimer = new System.Windows.Forms.Timer();
        private NotifyIcon trayIcon;
        private ContextMenuStrip trayMenu;
        private ToolStripMenuItem miMischief, miElusive, miSound, miFullscreen, miStartup, miSmall, miMed, miBig, miTidy;

        private List<WindowRoom> rooms = new List<WindowRoom>();
        private float roomScanTimer = 0f;
        private float topmostTimer = 0f;
        private float fullscreenTimer = 0f;
        private bool isPausedFullscreen = false;

        // Cat physics & world
        private float catX, catY;      // bottom-center feet coordinate on screen
        private float vx, vy;
        private int facing = 1;        // +1 right, -1 left
        private CatState state = CatState.Walk;
        private float stateTimer = 3.0f;
        private float animTime = 0f;
        private float walkDist = 0f;
        private float energy = 85f;
        private float mood = 80f;

        // Riding an open window ("room roof")
        private IntPtr ridingHwnd = IntPtr.Zero;
        private Rectangle ridingRect = Rectangle.Empty;
        private float targetX, targetY;
        private float climbEdgeX, climbTargetY;
        private int climbSide = -1; // -1 on left side of window, +1 on right side

        // Room-edge clip illusion (entering / peeking)
        private bool clipActive = false;
        private int clipSide = 0; // 1: hide X > clipEdge, 2: hide X < clipEdge, 3: hide Y > clipEdge
        private float clipEdge = 0f;
        private int peekPhase = 0;
        private IntPtr portalHwnd = IntPtr.Zero;

        // Jump / pounce / special state memory
        private float jumpStartX, jumpStartY, jumpEndX, jumpEndY, jumpT, jumpDur;
        private bool jumpToWindow = false;
        private IntPtr jumpTargetHwnd = IntPtr.Zero;
        private bool chaseWiggling = false;
        private float pawCooldown = 0f;
        private DesktopIconInfo targetIcon = null;
        private float bellActionDone = 0f;
        private float mugPushProgress = 0f;
        private float sleepBubbleTimer = 0f;
        private float blinkTimer = 2.5f;
        private bool isBlinking = false;
        private float happyBlinkTimer = 0f;
        private float scratchFxTimer = 0f;
        private float pawPrintTimer = 0f;
        private float mischiefCooldown = 28f;
        private float bellOsCooldown = 160f;
        private float laserTimer = 0f;
        private float laserTargetX, laserTargetY;
        private bool sleepyMode = false;
        private int sleepTickSkip = 0;
        private float runAfterStartleTimer = 0f;
        private float squashX = 1f, squashY = 1f;
        private float petHoverAccum = 0f;

        // Mouse interaction
        private Point prevCursor;
        private bool hasPrevCursor = false;
        private bool isDragging = false;
        private bool didMoveWhileDrag = false;
        private Point dragStartCursor;
        private float dragOffX, dragOffY;
        private DateTime lastTick = DateTime.UtcNow;

        // Cached brushes & pens for crisp, zero-leak rendering
        private readonly Color cFur = Color.FromArgb(245, 148, 52);
        private readonly Color cFurDark = Color.FromArgb(228, 122, 34);
        private readonly Color cStripe = Color.FromArgb(192, 82, 24);
        private readonly Color cCream = Color.FromArgb(255, 242, 220);
        private readonly Color cPink = Color.FromArgb(246, 162, 170);
        private readonly Color cOutline = Color.FromArgb(74, 38, 20);
        private readonly Color cEyeIris = Color.FromArgb(244, 198, 48);

        public CatForm()
        {
            settings.Load();
            ApplyCanvasScale(settings.Scale);

            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;

            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            catX = wa.Left + wa.Width * 0.35f;
            catY = wa.Bottom;
            Bounds = new Rectangle((int)catX - canvasSize / 2, (int)catY - canvasSize, canvasSize, canvasSize);

            SetupTray();

            MouseDown += OnCatMouseDown;
            MouseMove += OnCatMouseMove;
            MouseUp += OnCatMouseUp;

            rooms = NativeMethods.GetRoomWindows(Handle, fx.Handle);
            fx.Show();
            Show();

            // Gentle welcome arrival
            fx.AddParticle(ParticleKind.Heart, catX + 18, catY - 58 * settings.Scale, 12, -32, 1.3f, 12, Color.FromArgb(255, 106, 134));
            SwitchState(CatState.Walk, 4.0f);
            PickWalkTargetOnCurrentSurface();

            lastTick = DateTime.UtcNow;
            tickTimer.Interval = 33;
            tickTimer.Tick += OnTick;
            tickTimer.Start();

            RenderCat();
        }

        protected override bool ShowWithoutActivation { get { return true; } }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= NativeMethods.WS_EX_LAYERED | NativeMethods.WS_EX_TOOLWINDOW |
                              NativeMethods.WS_EX_NOACTIVATE | NativeMethods.WS_EX_TOPMOST;
                return cp;
            }
        }

        private void ApplyCanvasScale(float s)
        {
            settings.Scale = s;
            int newSize = (int)Math.Round(BaseCanvas * s);
            if (newSize < 104) newSize = 104;
            if (newSize > 240) newSize = 240;
            canvasSize = newSize;

            if (g != null) g.Dispose();
            if (canvas != null) canvas.Dispose();
            canvas = new Bitmap(canvasSize, canvasSize, PixelFormat.Format32bppPArgb);
            g = Graphics.FromImage(canvas);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        }

        private Icon BuildTrayIcon()
        {
            using (Bitmap bmp = new Bitmap(32, 32, PixelFormat.Format32bppArgb))
            using (Graphics gr = Graphics.FromImage(bmp))
            {
                gr.SmoothingMode = SmoothingMode.AntiAlias;
                gr.Clear(Color.Transparent);
                using (SolidBrush fur = new SolidBrush(cFur))
                using (SolidBrush pink = new SolidBrush(cPink))
                using (SolidBrush cream = new SolidBrush(cCream))
                using (Pen ol = new Pen(cOutline, 2f))
                using (SolidBrush eye = new SolidBrush(Color.FromArgb(40, 24, 16)))
                {
                    PointF[] le = new PointF[] { new PointF(4, 14), new PointF(6, 2), new PointF(14, 9) };
                    PointF[] re = new PointF[] { new PointF(28, 14), new PointF(26, 2), new PointF(18, 9) };
                    gr.FillPolygon(fur, le); gr.DrawPolygon(ol, le);
                    gr.FillPolygon(fur, re); gr.DrawPolygon(ol, re);
                    gr.FillPolygon(pink, new PointF[] { new PointF(6.5f, 11), new PointF(7.5f, 5.5f), new PointF(12, 9.5f) });
                    gr.FillPolygon(pink, new PointF[] { new PointF(25.5f, 11), new PointF(24.5f, 5.5f), new PointF(20, 9.5f) });
                    gr.FillEllipse(fur, 3, 7, 26, 22);
                    gr.DrawEllipse(ol, 3, 7, 26, 22);
                    gr.FillEllipse(cream, 9, 17, 14, 10);
                    gr.FillEllipse(eye, 9.5f, 14, 3.6f, 4.6f);
                    gr.FillEllipse(eye, 19f, 14, 3.6f, 4.6f);
                    gr.FillPolygon(pink, new PointF[] { new PointF(14, 19), new PointF(18, 19), new PointF(16, 22) });
                }
                IntPtr hIcon = bmp.GetHicon();
                return (Icon)Icon.FromHandle(hIcon).Clone();
            }
        }

        private void SetupTray()
        {
            trayMenu = new ContextMenuStrip();

            trayMenu.Items.Add("Call Marmalade Here", null, delegate { CallCatToCursor(); });
            trayMenu.Items.Add("Drop Fish Treat", null, delegate { DropFishTreat(); });
            trayMenu.Items.Add("Toss Yarn Ball", null, delegate { TossYarnBall(); });
            trayMenu.Items.Add("Laser Dot Play (12s)", null, delegate { StartLaserPlay(); });
            trayMenu.Items.Add("Take a Nap", null, delegate { ForceNap(); });
            trayMenu.Items.Add("Zoomies!", null, delegate { TriggerZoomies(); });
            trayMenu.Items.Add(new ToolStripSeparator());

            miMischief = new ToolStripMenuItem("Mischief Mode (Icons & Bell)");
            miMischief.Checked = settings.MischiefMode;
            miMischief.Click += delegate { settings.MischiefMode = !settings.MischiefMode; miMischief.Checked = settings.MischiefMode; settings.Save(); };
            trayMenu.Items.Add(miMischief);

            miElusive = new ToolStripMenuItem("Elusive Mode (Runs from fast mouse)");
            miElusive.Checked = settings.ElusiveMode;
            miElusive.Click += delegate { settings.ElusiveMode = !settings.ElusiveMode; miElusive.Checked = settings.ElusiveMode; settings.Save(); };
            trayMenu.Items.Add(miElusive);

            miSound = new ToolStripMenuItem("Meow & Purr Sounds");
            miSound.Checked = settings.SoundEnabled;
            miSound.Click += delegate { settings.SoundEnabled = !settings.SoundEnabled; miSound.Checked = settings.SoundEnabled; settings.Save(); if (settings.SoundEnabled) CatAudio.PlayMeow(); };
            trayMenu.Items.Add(miSound);

            miFullscreen = new ToolStripMenuItem("Pause in Fullscreen Apps");
            miFullscreen.Checked = settings.PauseInFullscreen;
            miFullscreen.Click += delegate { settings.PauseInFullscreen = !settings.PauseInFullscreen; miFullscreen.Checked = settings.PauseInFullscreen; settings.Save(); };
            trayMenu.Items.Add(miFullscreen);

            miStartup = new ToolStripMenuItem("Start with Windows");
            miStartup.Checked = settings.StartWithWindows;
            miStartup.Click += delegate { settings.ApplyStartup(!settings.StartWithWindows); miStartup.Checked = settings.StartWithWindows; settings.Save(); };
            trayMenu.Items.Add(miStartup);

            ToolStripMenuItem sizeRoot = new ToolStripMenuItem("Cat Size");
            miSmall = new ToolStripMenuItem("Small (75%)", null, delegate { SetCatSize(0.75f); });
            miMed = new ToolStripMenuItem("Medium (100%)", null, delegate { SetCatSize(1.0f); });
            miBig = new ToolStripMenuItem("Large (130%)", null, delegate { SetCatSize(1.30f); });
            sizeRoot.DropDownItems.Add(miSmall);
            sizeRoot.DropDownItems.Add(miMed);
            sizeRoot.DropDownItems.Add(miBig);
            UpdateSizeChecks();
            trayMenu.Items.Add(sizeRoot);

            miTidy = new ToolStripMenuItem("Tidy Up Nudged Icons", null, delegate
            {
                int count = iconHelper.TidyUpIcons();
                trayIcon.ShowBalloonTip(2000, "Marmalade", count > 0 ? ("Put " + count + " icon(s) back neatly!") : "No icons need tidying right now.", ToolTipIcon.Info);
            });
            trayMenu.Items.Add(miTidy);

            trayMenu.Items.Add(new ToolStripSeparator());
            trayMenu.Items.Add("Exit Marmalade", null, delegate { ExitCleanly(); });

            trayIcon = new NotifyIcon();
            trayIcon.Icon = BuildTrayIcon();
            trayIcon.Text = "Marmalade - Desktop Cat";
            trayIcon.ContextMenuStrip = trayMenu;
            trayIcon.Visible = true;
            trayIcon.DoubleClick += delegate { CallCatToCursor(); };
        }

        private void UpdateSizeChecks()
        {
            if (miSmall == null) return;
            miSmall.Checked = settings.Scale < 0.85f;
            miMed.Checked = settings.Scale >= 0.85f && settings.Scale <= 1.15f;
            miBig.Checked = settings.Scale > 1.15f;
        }

        private void SetCatSize(float s)
        {
            ApplyCanvasScale(s);
            UpdateSizeChecks();
            settings.Save();
            RenderCat();
        }

        private void CallCatToCursor()
        {
            NativeMethods.POINT cp;
            NativeMethods.GetCursorPos(out cp);
            clipActive = false;
            ridingHwnd = IntPtr.Zero;
            catX = cp.X;
            catY = cp.Y - 40;
            facing = 1;
            SwitchState(CatState.Fall, 3f);
            fx.AddParticle(ParticleKind.Heart, cp.X, cp.Y - 30, 0, -35, 1.0f, 11, Color.FromArgb(255, 112, 142));
            if (settings.SoundEnabled) CatAudio.PlayMeow();
        }

        private void DropFishTreat()
        {
            NativeMethods.POINT cp;
            NativeMethods.GetCursorPos(out cp);
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            fx.Fish.Active = true;
            fx.Fish.Landed = false;
            fx.Fish.X = Clamp(cp.X, wa.Left + 40, wa.Right - 40);
            fx.Fish.Y = Math.Min(cp.Y, wa.Bottom - 160);
            fx.Fish.Vy = 20f;
            if (clipActive) { clipActive = false; catY = wa.Bottom; }
            ridingHwnd = IntPtr.Zero;
            SwitchState(CatState.EatTreat, 12f);
            if (settings.SoundEnabled) CatAudio.PlaySqueak();
        }

        private void TossYarnBall()
        {
            NativeMethods.POINT cp;
            NativeMethods.GetCursorPos(out cp);
            fx.Yarn.Active = true;
            fx.Yarn.X = cp.X;
            fx.Yarn.Y = cp.Y;
            fx.Yarn.Vx = (rng.Next(2) == 0 ? 1 : -1) * rng.Next(180, 290);
            fx.Yarn.Vy = -190f;
            clipActive = false;
            SwitchState(CatState.PlayYarn, 14f);
        }

        private void StartLaserPlay()
        {
            NativeMethods.POINT cp;
            NativeMethods.GetCursorPos(out cp);
            fx.LaserX = cp.X;
            fx.LaserY = cp.Y;
            fx.LaserActive = true;
            laserTimer = 12f;
            PickNextLaserSpot();
            clipActive = false;
            SwitchState(CatState.ChaseLaser, 12f);
            if (settings.SoundEnabled) CatAudio.PlaySqueak();
        }

        private void PickNextLaserSpot()
        {
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            laserTargetX = wa.Left + rng.Next(70, Math.Max(120, wa.Width - 70));
            laserTargetY = wa.Bottom - rng.Next(10, Math.Min(260, wa.Height / 3));
        }

        private void ForceNap()
        {
            clipActive = false;
            fx.LaserActive = false;
            SwitchState(CatState.Sleep, 25f);
        }

        private void TriggerZoomies()
        {
            clipActive = false;
            fx.LaserActive = false;
            energy = Math.Min(100, energy + 25);
            facing = rng.Next(2) == 0 ? 1 : -1;
            SwitchState(CatState.Run, 4.5f);
            fx.AddParticle(ParticleKind.Exclaim, catX, catY - 62 * settings.Scale, 0, -20, 0.8f, 14, Color.FromArgb(255, 200, 30));
            if (settings.SoundEnabled) CatAudio.PlaySqueak();
        }

        private void ExitCleanly()
        {
            tickTimer.Stop();
            if (trayIcon != null) { trayIcon.Visible = false; trayIcon.Dispose(); }
            fx.Close();
            Close();
        }

        private void OnCatMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                NativeMethods.SetForegroundWindow(Handle);
                trayMenu.Show(Cursor.Position);
                return;
            }
            if (e.Button == MouseButtons.Left)
            {
                if (state == CatState.Hidden) return;
                // In elusive mode when wide awake, occasionally dodge right before grab
                if (settings.ElusiveMode && (state == CatState.Walk || state == CatState.Run || state == CatState.Idle) && rng.NextDouble() < 0.35)
                {
                    TriggerStartleAndFlee();
                    return;
                }
                isDragging = true;
                didMoveWhileDrag = false;
                dragStartCursor = Cursor.Position;
                dragOffX = catX - dragStartCursor.X;
                dragOffY = catY - dragStartCursor.Y;
                clipActive = false;
                ridingHwnd = IntPtr.Zero;
                SwitchState(CatState.Dragged, 999f);
                if (settings.SoundEnabled) CatAudio.PlaySqueak();
            }
        }

        private void OnCatMouseMove(object sender, MouseEventArgs e)
        {
            if (!isDragging) return;
            Point cp = Cursor.Position;
            if (Math.Abs(cp.X - dragStartCursor.X) > 6 || Math.Abs(cp.Y - dragStartCursor.Y) > 6)
                didMoveWhileDrag = true;
            catX = cp.X + dragOffX;
            catY = cp.Y + dragOffY;
        }

        private void OnCatMouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || !isDragging) return;
            isDragging = false;
            if (!didMoveWhileDrag)
            {
                // Quick click = affectionate pet!
                happyBlinkTimer = 1.6f;
                mood = Math.Min(100, mood + 10);
                fx.AddParticle(ParticleKind.Heart, catX + rng.Next(-12, 13), catY - 58 * settings.Scale, rng.Next(-14, 15), -38, 1.2f, 11, Color.FromArgb(255, 98, 132));
                if (settings.SoundEnabled) CatAudio.PlayPurr();
                // Land back onto nearest ground if not on ground
                if (state == CatState.Dragged) SwitchState(CatState.Fall, 5f);
            }
            else
            {
                // Dropped after drag - check if near a window ledge, else fall!
                WindowRoom ledge = FindWindowLedgeBelow(catX, catY - 12);
                if (ledge != null && Math.Abs(ledge.Rect.Top - catY) < 16)
                {
                    catY = ledge.Rect.Top;
                    ridingHwnd = ledge.Hwnd;
                    ridingRect = ledge.Rect;
                    SwitchState(CatState.Sit, 2.5f);
                }
                else
                {
                    SwitchState(CatState.Fall, 6f);
                }
            }
        }

        private void OnTick(object sender, EventArgs e)
        {
            DateTime now = DateTime.UtcNow;
            float dt = (float)(now - lastTick).TotalSeconds;
            lastTick = now;
            if (dt > 0.1f) dt = 0.033f;
            if (dt < 0.005f) dt = 0.005f;

            // Check fullscreen pause politely every 1s
            fullscreenTimer -= dt;
            if (fullscreenTimer <= 0f)
            {
                fullscreenTimer = 1.0f;
                bool pauseNow = settings.PauseInFullscreen && NativeMethods.IsFullscreenAppActive(Handle, fx.Handle);
                if (pauseNow != isPausedFullscreen)
                {
                    isPausedFullscreen = pauseNow;
                    if (isPausedFullscreen)
                    {
                        Visible = false;
                        fx.Visible = false;
                    }
                    else
                    {
                        fx.Visible = true;
                        Visible = true;
                        RenderCat();
                    }
                }
            }
            if (isPausedFullscreen) return;

            // Refresh open "room" windows ~3x/sec
            roomScanTimer -= dt;
            if (roomScanTimer <= 0f)
            {
                roomScanTimer = 0.35f;
                rooms = NativeMethods.GetRoomWindows(Handle, fx.Handle);
            }

            // Reassert topmost occasionally so taskbar doesn't cover the cat
            topmostTimer -= dt;
            if (topmostTimer <= 0f)
            {
                topmostTimer = 2.0f;
                NativeMethods.SetWindowPos(fx.Handle, NativeMethods.HWND_TOPMOST, 0, 0, 0, 0,
                    NativeMethods.SWP_NOMOVE | NativeMethods.SWP_NOSIZE | NativeMethods.SWP_NOACTIVATE);
                NativeMethods.SetWindowPos(Handle, NativeMethods.HWND_TOPMOST, 0, 0, 0, 0,
                    NativeMethods.SWP_NOMOVE | NativeMethods.SWP_NOSIZE | NativeMethods.SWP_NOACTIVATE);
            }

            // Track ridden window movement live every tick for buttery smooth riding
            if (ridingHwnd != IntPtr.Zero && state != CatState.Fall && state != CatState.Jump && state != CatState.Dragged && state != CatState.Hidden)
            {
                NativeMethods.RECT r;
                if (NativeMethods.GetWindowBounds(ridingHwnd, out r))
                {
                    int dx = r.Left - ridingRect.Left;
                    int dy = r.Top - ridingRect.Top;
                    int dw = r.Width - ridingRect.Width;
                    ridingRect = r.ToRectangle();

                    if (dx != 0 || dy != 0)
                    {
                        catX += dx;
                        catY += dy;
                        targetX += dx;
                        if (Math.Abs(dx) > 28 || Math.Abs(dy) > 28)
                        {
                            // User shook/flung the window fast!
                            ridingHwnd = IntPtr.Zero;
                            clipActive = false;
                            TriggerStartleAndFall();
                        }
                    }
                    if (dw != 0 && (state != CatState.Climb && state != CatState.Scratch && state != CatState.EnterEdge && state != CatState.Peek))
                    {
                        if (catX > ridingRect.Right - 14) catX = ridingRect.Right - 14;
                    }
                    // Update clip edge if peeking/entering window border
                    if (clipActive && portalHwnd == ridingHwnd)
                    {
                        if (clipSide == 1) clipEdge = ridingRect.Left;
                        else if (clipSide == 2) clipEdge = ridingRect.Right;
                        else if (clipSide == 3) clipEdge = ridingRect.Top;
                    }
                }
                else
                {
                    // Window closed/minimized/cloaked!
                    ridingHwnd = IntPtr.Zero;
                    clipActive = false;
                    SwitchState(CatState.Fall, 5f);
                }
            }

            // Cursor physics
            NativeMethods.POINT cp;
            NativeMethods.GetCursorPos(out cp);
            float cursorSpeed = 0f;
            if (hasPrevCursor)
            {
                float cdx = cp.X - prevCursor.X;
                float cdy = cp.Y - prevCursor.Y;
                cursorSpeed = (float)Math.Sqrt(cdx * cdx + cdy * cdy) / dt;
            }
            prevCursor = new Point(cp.X, cp.Y);
            hasPrevCursor = true;

            // Update timers
            animTime += dt;
            stateTimer -= dt;
            mischiefCooldown -= dt;
            bellOsCooldown -= dt;
            pawCooldown -= dt;
            if (happyBlinkTimer > 0) happyBlinkTimer -= dt;

            // Squash & stretch elastic recovery
            squashX += (1f - squashX) * Math.Min(1f, dt * 12f);
            squashY += (1f - squashY) * Math.Min(1f, dt * 12f);

            // Blinking
            blinkTimer -= dt;
            if (blinkTimer <= 0f)
            {
                isBlinking = !isBlinking;
                blinkTimer = isBlinking ? 0.14f : (float)(2.0 + rng.NextDouble() * 3.8);
            }

            // Update laser target
            if (fx.LaserActive)
            {
                laserTimer -= dt;
                float ldx = laserTargetX - fx.LaserX;
                float ldy = laserTargetY - fx.LaserY;
                float ldist = (float)Math.Sqrt(ldx * ldx + ldy * ldy);
                if (ldist < 14f) PickNextLaserSpot();
                else
                {
                    fx.LaserX += (ldx / ldist) * 320f * dt;
                    fx.LaserY += (ldy / ldist) * 320f * dt;
                }
                if (laserTimer <= 0f) fx.LaserActive = false;
            }

            // Mouse hover interaction (Elusive flee vs gentle petting!)
            if (state != CatState.Dragged && state != CatState.Hidden && state != CatState.Fall && state != CatState.Jump && state != CatState.EnterEdge)
            {
                float distToMouse = Dist(cp.X, cp.Y, catX, catY - 26 * settings.Scale);
                if (settings.ElusiveMode && distToMouse < 88f && cursorSpeed > 280f &&
                    state != CatState.Sleep && state != CatState.Startled && state != CatState.ChaseLaser && state != CatState.ChaseMouse)
                {
                    TriggerStartleAndFlee();
                }
                else if (distToMouse < 44f && cursorSpeed < 150f && state != CatState.Run && state != CatState.Scratch)
                {
                    petHoverAccum += dt;
                    if (petHoverAccum > 0.45f)
                    {
                        petHoverAccum = 0f;
                        happyBlinkTimer = 1.0f;
                        mood = Math.Min(100, mood + 2);
                        fx.AddParticle(ParticleKind.Heart, catX + rng.Next(-14, 15), catY - 56 * settings.Scale, rng.Next(-10, 11), -30, 1.0f, 9f, Color.FromArgb(255, 110, 140));
                    }
                }
                else
                {
                    petHoverAccum = Math.Max(0f, petHoverAccum - dt);
                }
            }

            // Energy balance
            if (state == CatState.Sleep || state == CatState.Loaf)
                energy = Math.Min(100f, energy + dt * 5.2f);
            else if (state == CatState.Run || state == CatState.Climb || state == CatState.Jump || state == CatState.ChaseLaser)
                energy = Math.Max(0f, energy - dt * 2.8f);
            else
                energy = Math.Max(0f, energy - dt * 0.45f);

            // Step cat AI state machine
            StepStateMachine(dt, cp);

            // Step FX overlay
            float floorY = Screen.PrimaryScreen.WorkingArea.Bottom;
            fx.Step(dt, floorY, rooms);
            fx.RenderIfNeeded();

            // Lower render cadence while sleeping for ultra-low CPU
            sleepyMode = (state == CatState.Sleep);
            if (sleepyMode)
            {
                sleepTickSkip = (sleepTickSkip + 1) % 3;
                if (sleepTickSkip != 0) return;
            }
            else if (state == CatState.Hidden)
            {
                return;
            }

            RenderCat();
        }

        private void StepStateMachine(float dt, NativeMethods.POINT cp)
        {
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            Rectangle vScreen = SystemInformation.VirtualScreen;
            float floorY = wa.Bottom;

            switch (state)
            {
                case CatState.Idle:
                    if (stateTimer <= 0f) ChooseNextBehavior();
                    break;

                case CatState.Sit:
                case CatState.Loaf:
                case CatState.Groom:
                case CatState.Stretch:
                    if (stateTimer <= 0f) ChooseNextBehavior();
                    break;

                case CatState.Sleep:
                    sleepBubbleTimer -= dt;
                    if (sleepBubbleTimer <= 0f)
                    {
                        sleepBubbleTimer = 1.65f;
                        fx.AddParticle(ParticleKind.Zzz, catX + 16 * facing * settings.Scale, catY - 38 * settings.Scale, 12f, -22f, 2.1f, 12f, Color.FromArgb(145, 195, 255));
                    }
                    if (stateTimer <= 0f || energy >= 99f)
                    {
                        SwitchState(CatState.Stretch, 2.2f);
                    }
                    break;

                case CatState.Walk:
                    {
                        float speed = 64f * settings.Scale;
                        float dx = targetX - catX;
                        if (Math.Abs(dx) < 8f)
                        {
                            // Reached edge of surface: maybe climb, enter room edge, scratch, or sit!
                            if (ridingHwnd != IntPtr.Zero && Math.Abs(catX - ridingRect.Left) < 28 && rng.NextDouble() < 0.35)
                            {
                                BeginEnterWindowEdge(ridingHwnd, ridingRect, 1);
                                break;
                            }
                            if (ridingHwnd != IntPtr.Zero && Math.Abs(catX - ridingRect.Right) < 28 && rng.NextDouble() < 0.35)
                            {
                                BeginEnterWindowEdge(ridingHwnd, ridingRect, 2);
                                break;
                            }
                            ChooseNextBehavior();
                            break;
                        }
                        facing = dx >= 0 ? 1 : -1;
                        catX += facing * speed * dt;
                        walkDist += speed * dt;
                        pawPrintTimer -= dt;
                        if (pawPrintTimer <= 0f && rng.NextDouble() < 0.35)
                        {
                            pawPrintTimer = 0.55f;
                            fx.AddPawPrint(catX, catY - 2f, facing > 0 ? 90f : -90f);
                        }
                        // Screen edge wrap (walks out one edge, peeks from the other!)
                        if (catX < wa.Left - 8 && ridingHwnd == IntPtr.Zero)
                        {
                            BeginEnterScreenEdge(2);
                            break;
                        }
                        if (catX > wa.Right + 8 && ridingHwnd == IntPtr.Zero)
                        {
                            BeginEnterScreenEdge(1);
                            break;
                        }
                        if (stateTimer <= 0f) ChooseNextBehavior();
                    }
                    break;

                case CatState.Run:
                    {
                        float speed = 225f * settings.Scale;
                        catX += facing * speed * dt;
                        walkDist += speed * dt * 1.4f;
                        pawPrintTimer -= dt;
                        if (pawPrintTimer <= 0f)
                        {
                            pawPrintTimer = 0.2f;
                            fx.AddPawPrint(catX, catY - 2f, facing > 0 ? 90f : -90f);
                        }

                        // If running on a window and hits edge, leap off or dive in!
                        if (ridingHwnd != IntPtr.Zero)
                        {
                            if (catX < ridingRect.Left + 8 || catX > ridingRect.Right - 8)
                            {
                                if (rng.NextDouble() < 0.45)
                                {
                                    BeginEnterWindowEdge(ridingHwnd, ridingRect, catX < ridingRect.Left + 8 ? 1 : 2);
                                }
                                else
                                {
                                    ridingHwnd = IntPtr.Zero;
                                    vx = facing * 130f;
                                    vy = -240f;
                                    SwitchState(CatState.Fall, 4f);
                                }
                                break;
                            }
                        }
                        else
                        {
                            // Escaping into a window edge along the way!
                            if (rooms.Count > 0 && rng.NextDouble() < 0.04)
                            {
                                WindowRoom r = rooms[rng.Next(rooms.Count)];
                                if (Math.Abs(catX - r.Rect.Left) < 35 && catY >= r.Rect.Top && catY <= r.Rect.Bottom)
                                {
                                    BeginEnterWindowEdge(r.Hwnd, r.Rect, 1);
                                    break;
                                }
                                if (Math.Abs(catX - r.Rect.Right) < 35 && catY >= r.Rect.Top && catY <= r.Rect.Bottom)
                                {
                                    BeginEnterWindowEdge(r.Hwnd, r.Rect, 2);
                                    break;
                                }
                            }
                            if (catX < wa.Left + 10) { BeginEnterScreenEdge(2); break; }
                            if (catX > wa.Right - 10) { BeginEnterScreenEdge(1); break; }
                        }

                        if (stateTimer <= 0f)
                        {
                            squashX = 1.15f; squashY = 0.88f;
                            SwitchState(CatState.Sit, 2.2f);
                        }
                    }
                    break;

                case CatState.Startled:
                    runAfterStartleTimer -= dt;
                    catY += vy * dt;
                    vy += 650f * dt;
                    if (runAfterStartleTimer <= 0f)
                    {
                        // Flee opposite to cursor!
                        facing = (cp.X > catX) ? -1 : 1;
                        // Try to leap onto an open window or bolt through a window room!
                        if (rooms.Count > 0 && rng.NextDouble() < 0.45 && ridingHwnd == IntPtr.Zero)
                        {
                            WindowRoom wr = rooms[rng.Next(rooms.Count)];
                            BeginJumpTo(wr.Rect.Left + rng.Next(40, Math.Max(45, wr.Rect.Width - 40)), wr.Rect.Top, true, wr.Hwnd);
                        }
                        else
                        {
                            SwitchState(CatState.Run, 1.8f);
                        }
                    }
                    break;

                case CatState.Jump:
                    jumpT += dt / Math.Max(0.18f, jumpDur);
                    if (jumpT >= 1f)
                    {
                        catX = jumpEndX;
                        catY = jumpEndY;
                        squashX = 1.24f; squashY = 0.78f;
                        clipActive = false;
                        if (jumpToWindow && jumpTargetHwnd != IntPtr.Zero)
                        {
                            NativeMethods.RECT jr;
                            if (NativeMethods.GetWindowBounds(jumpTargetHwnd, out jr))
                            {
                                ridingHwnd = jumpTargetHwnd;
                                ridingRect = jr.ToRectangle();
                                catY = ridingRect.Top;
                                SwitchState(CatState.Sit, 2.0f);
                                break;
                            }
                        }
                        ridingHwnd = IntPtr.Zero;
                        SwitchState(CatState.Sit, 1.6f);
                    }
                    else
                    {
                        float t = jumpT;
                        catX = jumpStartX + (jumpEndX - jumpStartX) * t;
                        float baseLine = jumpStartY + (jumpEndY - jumpStartY) * t;
                        float arcHeight = Math.Max(75f, Math.Abs(jumpStartY - jumpEndY) * 0.45f + Math.Abs(jumpEndX - jumpStartX) * 0.25f);
                        catY = baseLine - (float)(4.0 * arcHeight * t * (1.0 - t));
                        facing = (jumpEndX >= jumpStartX) ? 1 : -1;
                    }
                    break;

                case CatState.Fall:
                    vy += 900f * dt;
                    catX += vx * dt;
                    catY += vy * dt;
                    vx *= 0.985f;
                    if (catX < vScreen.Left + 24) { catX = vScreen.Left + 24; vx = Math.Abs(vx) * 0.5f; }
                    if (catX > vScreen.Right - 24) { catX = vScreen.Right - 24; vx = -Math.Abs(vx) * 0.5f; }

                    // Catch a window ledge on the way down?
                    if (vy > 0)
                    {
                        WindowRoom ledge = FindWindowLedgeBelow(catX, catY);
                        if (ledge != null && catY >= ledge.Rect.Top && catY - vy * dt <= ledge.Rect.Top + 18)
                        {
                            catY = ledge.Rect.Top;
                            vy = 0; vx = 0;
                            ridingHwnd = ledge.Hwnd;
                            ridingRect = ledge.Rect;
                            squashX = 1.28f; squashY = 0.74f;
                            SwitchState(CatState.Sit, 2.0f);
                            break;
                        }
                    }

                    if (catY >= floorY)
                    {
                        catY = floorY;
                        vy = 0; vx = 0;
                        ridingHwnd = IntPtr.Zero;
                        squashX = 1.3f; squashY = 0.72f;
                        SwitchState(CatState.Sit, 1.8f);
                    }
                    break;

                case CatState.Climb:
                    {
                        float speed = 95f * settings.Scale;
                        catX = climbEdgeX;
                        catY -= speed * dt;
                        walkDist += speed * dt;
                        if (catY <= climbTargetY)
                        {
                            catY = climbTargetY;
                            // Step cleanly onto top of window!
                            catX = climbSide < 0 ? (ridingRect.Left + 34) : (ridingRect.Right - 34);
                            facing = climbSide < 0 ? 1 : -1;
                            squashX = 1.16f; squashY = 0.86f;
                            SwitchState(CatState.Walk, 3.0f);
                            PickWalkTargetOnCurrentSurface();
                        }
                    }
                    break;

                case CatState.Scratch:
                    scratchFxTimer -= dt;
                    if (scratchFxTimer <= 0f)
                    {
                        scratchFxTimer = 0.55f;
                        int side = facing > 0 ? 1 : -1;
                        float sx = catX + side * 24f * settings.Scale;
                        float sy = catY - 38f * settings.Scale;
                        fx.AddScratch(sx, sy, true, side);
                    }
                    if (stateTimer <= 0f)
                    {
                        squashX = 1.12f; squashY = 0.9f;
                        ChooseNextBehavior();
                    }
                    break;

                case CatState.EnterEdge:
                    {
                        float enterSpeed = 88f * settings.Scale;
                        if (clipSide == 1)
                        {
                            catX += enterSpeed * dt;
                            if (catX > clipEdge + 48f * settings.Scale) EnterHiddenRoom();
                        }
                        else
                        {
                            catX -= enterSpeed * dt;
                            if (catX < clipEdge - 48f * settings.Scale) EnterHiddenRoom();
                        }
                    }
                    break;

                case CatState.Hidden:
                    if (stateTimer <= 0f) BeginPeekFromAnotherRoom();
                    break;

                case CatState.Peek:
                    {
                        float peekDist = 4f * settings.Scale;
                        if (peekPhase == 0)
                        {
                            // Slide head out from edge
                            if (clipSide == 2) catX += (clipEdge + peekDist - catX) * Math.Min(1f, dt * 6f);
                            else if (clipSide == 1) catX += (clipEdge - peekDist - catX) * Math.Min(1f, dt * 6f);
                            else if (clipSide == 3) catY += (clipEdge + 18f * settings.Scale - catY) * Math.Min(1f, dt * 6f);
                            if (stateTimer <= 0f)
                            {
                                peekPhase = 1;
                                stateTimer = (float)(1.8 + rng.NextDouble() * 2.2);
                            }
                        }
                        else
                        {
                            // Pop out cleanly into the room!
                            clipActive = false;
                            if (clipSide == 3)
                            {
                                catY = clipEdge;
                                SwitchState(CatState.Walk, 3.5f);
                                PickWalkTargetOnCurrentSurface();
                            }
                            else if (portalHwnd != IntPtr.Zero)
                            {
                                NativeMethods.RECT pr;
                                if (NativeMethods.GetWindowBounds(portalHwnd, out pr))
                                {
                                    ridingHwnd = portalHwnd;
                                    ridingRect = pr.ToRectangle();
                                    catX = clipSide == 2 ? pr.Right - 36 : pr.Left + 36;
                                    facing = clipSide == 2 ? -1 : 1;
                                    catY = pr.Top;
                                    squashX = 1.15f; squashY = 0.85f;
                                    SwitchState(CatState.Sit, 1.8f);
                                }
                                else
                                {
                                    SwitchState(CatState.Fall, 4f);
                                }
                            }
                            else
                            {
                                catX = clipSide == 2 ? wa.Left + 36 : wa.Right - 36;
                                facing = clipSide == 2 ? 1 : -1;
                                catY = floorY;
                                SwitchState(CatState.Walk, 3.5f);
                                PickWalkTargetOnCurrentSurface();
                            }
                        }
                    }
                    break;

                case CatState.ChaseMouse:
                    {
                        if (chaseWiggling)
                        {
                            facing = cp.X >= catX ? 1 : -1;
                            if (stateTimer <= 0f)
                            {
                                chaseWiggling = false;
                                stateTimer = 3.8f;
                            }
                            break;
                        }
                        float dx = cp.X - catX;
                        facing = dx >= 0 ? 1 : -1;
                        float dist = Math.Abs(dx);
                        if (dist > 28f)
                        {
                            float spd = 250f * settings.Scale;
                            catX += facing * spd * dt;
                            walkDist += spd * dt * 1.4f;
                        }
                        else if (Math.Abs(cp.Y - (catY - 24f)) < 50f && pawCooldown <= 0f)
                        {
                            pawCooldown = 0.85f;
                            squashX = 1.18f; squashY = 0.85f;
                            fx.AddParticle(ParticleKind.Exclaim, cp.X, cp.Y - 14, rng.Next(-20, 21), -40, 0.5f, 10, Color.FromArgb(255, 200, 50));
                            if (settings.SoundEnabled) CatAudio.PlaySqueak();
                        }
                        catX = Clamp(catX, wa.Left + 24, wa.Right - 24);
                        if (stateTimer <= 0f) SwitchState(CatState.Sit, 2.0f);
                    }
                    break;

                case CatState.BatIcon:
                    {
                        if (targetIcon == null) { ChooseNextBehavior(); break; }
                        float dx = (targetIcon.ScreenPos.X + 28) - catX;
                        facing = dx >= 0 ? 1 : -1;
                        if (Math.Abs(dx) > 22f)
                        {
                            float spd = 110f * settings.Scale;
                            catX += facing * spd * dt;
                            walkDist += spd * dt;
                            if (Math.Abs(catY - (targetIcon.ScreenPos.Y + 56)) > 40)
                                catY += ((targetIcon.ScreenPos.Y + 56) - catY) * Math.Min(1f, dt * 4f);
                        }
                        else
                        {
                            // Swat the desktop icon playfully!
                            int pushDir = rng.Next(2) == 0 ? -1 : 1;
                            if (settings.MischiefMode)
                            {
                                iconHelper.NudgeIcon(targetIcon, pushDir * rng.Next(10, 22), rng.Next(-6, 8));
                            }
                            fx.AddParticle(ParticleKind.Question, targetIcon.ScreenPos.X + 32, targetIcon.ScreenPos.Y, pushDir * 14, -30, 0.85f, 11, Color.FromArgb(255, 205, 80));
                            squashX = 1.2f; squashY = 0.82f;
                            if (settings.SoundEnabled) CatAudio.PlaySqueak();
                            targetIcon = null;
                            SwitchState(CatState.Fall, 3f);
                        }
                        if (stateTimer <= 0f)
                        {
                            targetIcon = null;
                            SwitchState(CatState.Fall, 3f);
                        }
                    }
                    break;

                case CatState.PressBell:
                    {
                        Rectangle bell;
                        NativeMethods.GetNotificationBellArea(out bell);
                        float goalX = bell.Left + bell.Width * 0.42f;
                        catY = floorY;
                        ridingHwnd = IntPtr.Zero;
                        float dx = goalX - catX;
                        if (Math.Abs(dx) > 12f && bellActionDone == 0f)
                        {
                            facing = dx >= 0 ? 1 : -1;
                            float spd = 105f * settings.Scale;
                            catX += facing * spd * dt;
                            walkDist += spd * dt;
                        }
                        else if (bellActionDone == 0f)
                        {
                            bellActionDone = 1f;
                            stateTimer = 1.4f;
                            facing = 1;
                            fx.AddParticle(ParticleKind.Ring, bell.Left + bell.Width * 0.48f, bell.Top + 14, 0, 0, 0.9f, 22, Color.FromArgb(255, 210, 60));
                            fx.AddParticle(ParticleKind.Note, goalX - 10, floorY - 58 * settings.Scale, -16, -28, 1.2f, 10, Color.FromArgb(255, 160, 60));
                            if (settings.MischiefMode && bellOsCooldown <= 0f)
                            {
                                bellOsCooldown = (float)rng.Next(240, 420);
                                NativeMethods.SendWinN();
                            }
                            if (settings.SoundEnabled) CatAudio.PlayMeow();
                        }
                        else if (stateTimer <= 0f)
                        {
                            bellActionDone = 0f;
                            facing = -1;
                            SwitchState(CatState.Run, 1.4f); // Sneaky run away after ringing the bell!
                        }
                    }
                    break;

                case CatState.PushMug:
                    {
                        if (!fx.Mug.Active || ridingHwnd == IntPtr.Zero)
                        {
                            ChooseNextBehavior();
                            break;
                        }
                        float edgeX = ridingRect.Right - 14;
                        float dx = (edgeX - 38) - catX;
                        if (mugPushProgress == 0f && Math.Abs(dx) > 10f)
                        {
                            facing = dx >= 0 ? 1 : -1;
                            catX += facing * 85f * settings.Scale * dt;
                            walkDist += 85f * settings.Scale * dt;
                        }
                        else
                        {
                            facing = 1;
                            mugPushProgress += dt;
                            if (mugPushProgress > 0.6f && !fx.Mug.Falling)
                            {
                                fx.Mug.X += 38f * dt;
                                if (fx.Mug.X > ridingRect.Right + 4)
                                {
                                    fx.Mug.Falling = true;
                                    fx.Mug.Vx = 42f;
                                    fx.Mug.Vy = -30f;
                                    fx.Mug.VAngle = 210f;
                                    fx.Mug.FloorY = floorY;
                                    fx.AddParticle(ParticleKind.Exclaim, catX + 12, catY - 60 * settings.Scale, 8, -28, 0.9f, 12, Color.FromArgb(255, 200, 50));
                                    if (settings.SoundEnabled) CatAudio.PlayPurr();
                                }
                            }
                            if (fx.Mug.Falling || stateTimer <= 0f)
                            {
                                mugPushProgress = 0f;
                                SwitchState(CatState.Sit, 2.0f);
                            }
                        }
                    }
                    break;

                case CatState.PlayYarn:
                    {
                        if (!fx.Yarn.Active) { ChooseNextBehavior(); break; }
                        float dx = fx.Yarn.X - catX;
                        facing = dx >= 0 ? 1 : -1;
                        if (Math.Abs(dx) > 28f)
                        {
                            float spd = 210f * settings.Scale;
                            catX += facing * spd * dt;
                            walkDist += spd * dt * 1.3f;
                        }
                        else if (Math.Abs(fx.Yarn.Y - (catY - 12)) < 45f && pawCooldown <= 0f)
                        {
                            pawCooldown = 0.65f;
                            fx.Yarn.Vx = facing * rng.Next(200, 320);
                            fx.Yarn.Vy = -rng.Next(180, 260);
                            squashX = 1.2f; squashY = 0.82f;
                            if (settings.SoundEnabled) CatAudio.PlaySqueak();
                        }
                        if (stateTimer <= 0f)
                        {
                            fx.Yarn.Active = false;
                            SwitchState(CatState.Sit, 2.2f);
                        }
                    }
                    break;

                case CatState.ChaseLaser:
                    {
                        if (!fx.LaserActive) { SwitchState(CatState.Sit, 2.0f); break; }
                        float dx = fx.LaserX - catX;
                        facing = dx >= 0 ? 1 : -1;
                        float spd = 290f * settings.Scale;
                        if (Math.Abs(dx) > 12f)
                        {
                            catX += facing * spd * dt;
                            walkDist += spd * dt * 1.7f;
                        }
                        if (fx.LaserY < catY - 70 && Math.Abs(dx) < 85 && stateTimer > 0.5f)
                        {
                            BeginJumpTo(fx.LaserX, Math.Min(floorY, fx.LaserY + 24), false, IntPtr.Zero);
                            stateTimer = 0.4f;
                        }
                    }
                    break;

                case CatState.EatTreat:
                    {
                        if (!fx.Fish.Active) { ChooseNextBehavior(); break; }
                        float dx = fx.Fish.X - catX;
                        facing = dx >= 0 ? 1 : -1;
                        catY = floorY;
                        if (Math.Abs(dx) > 18f)
                        {
                            float spd = 190f * settings.Scale;
                            catX += facing * spd * dt;
                            walkDist += spd * dt * 1.3f;
                        }
                        else if (fx.Fish.Landed)
                        {
                            fx.Fish.Active = false;
                            mood = Math.Min(100, mood + 20);
                            energy = Math.Min(100, energy + 15);
                            happyBlinkTimer = 2.0f;
                            fx.AddParticle(ParticleKind.Heart, catX, catY - 56 * settings.Scale, 0, -34, 1.3f, 12, Color.FromArgb(255, 96, 134));
                            fx.AddParticle(ParticleKind.Heart, catX + 14, catY - 46 * settings.Scale, 14, -26, 1.1f, 9, Color.FromArgb(255, 130, 160));
                            if (settings.SoundEnabled) CatAudio.PlayPurr();
                            SwitchState(CatState.Groom, 3.2f);
                        }
                        if (stateTimer <= 0f) { fx.Fish.Active = false; ChooseNextBehavior(); }
                    }
                    break;
            }
        }

        private void SwitchState(CatState next, float duration)
        {
            state = next;
            stateTimer = duration;
        }

        private void TriggerStartleAndFlee()
        {
            clipActive = false;
            ridingHwnd = IntPtr.Zero;
            vy = -120f;
            runAfterStartleTimer = 0.25f;
            squashX = 0.85f; squashY = 1.24f;
            fx.AddParticle(ParticleKind.Exclaim, catX, catY - 62 * settings.Scale, 0, -25, 0.85f, 15, Color.FromArgb(255, 198, 42));
            if (settings.SoundEnabled) CatAudio.PlaySqueak();
            SwitchState(CatState.Startled, 0.3f);
        }

        private void TriggerStartleAndFall()
        {
            fx.AddParticle(ParticleKind.Exclaim, catX, catY - 60 * settings.Scale, 0, -30, 0.9f, 14, Color.FromArgb(255, 198, 42));
            vy = -150f;
            vx = rng.Next(-110, 111);
            if (settings.SoundEnabled) CatAudio.PlaySqueak();
            SwitchState(CatState.Fall, 4f);
        }

        private void BeginJumpTo(float ex, float ey, bool toWin, IntPtr targetWin)
        {
            clipActive = false;
            ridingHwnd = IntPtr.Zero;
            jumpStartX = catX;
            jumpStartY = catY;
            jumpEndX = ex;
            jumpEndY = ey;
            jumpT = 0f;
            float dist = Dist(catX, catY, ex, ey);
            jumpDur = Clamp(dist / 360f, 0.38f, 0.92f);
            jumpToWindow = toWin;
            jumpTargetHwnd = targetWin;
            squashX = 1.18f; squashY = 0.82f;
            SwitchState(CatState.Jump, jumpDur + 0.2f);
        }

        private void BeginEnterWindowEdge(IntPtr hwnd, Rectangle rect, int side)
        {
            portalHwnd = hwnd;
            ridingHwnd = hwnd;
            ridingRect = rect;
            clipActive = true;
            clipSide = side; // 1 = left edge, 2 = right edge
            clipEdge = (side == 1) ? rect.Left : rect.Right;
            facing = (side == 1) ? 1 : -1;
            catX = (side == 1) ? rect.Left - 38 * settings.Scale : rect.Right + 38 * settings.Scale;
            catY = Clamp(catY, rect.Top + 60, rect.Bottom - 8);
            SwitchState(CatState.EnterEdge, 2.5f);
        }

        private void BeginEnterScreenEdge(int side)
        {
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            portalHwnd = IntPtr.Zero;
            ridingHwnd = IntPtr.Zero;
            clipActive = true;
            clipSide = side;
            clipEdge = (side == 1) ? wa.Right : wa.Left;
            facing = (side == 1) ? 1 : -1;
            SwitchState(CatState.EnterEdge, 2.5f);
        }

        private void EnterHiddenRoom()
        {
            clipActive = false;
            SwitchState(CatState.Hidden, (float)(1.8 + rng.NextDouble() * 3.0));
        }

        private void BeginPeekFromAnotherRoom()
        {
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            peekPhase = 0;

            if (rooms.Count > 0 && rng.NextDouble() < 0.72)
            {
                WindowRoom target = rooms[rng.Next(rooms.Count)];
                portalHwnd = target.Hwnd;
                ridingHwnd = target.Hwnd;
                ridingRect = target.Rect;
                int choice = rng.Next(3);
                if (choice == 0 && target.Rect.Left > wa.Left + 50)
                {
                    // Peek out from LEFT edge facing left
                    clipActive = true; clipSide = 1; clipEdge = target.Rect.Left;
                    facing = -1;
                    catX = target.Rect.Left + 34f * settings.Scale;
                    catY = target.Rect.Top + rng.Next(56, Math.Max(66, target.Rect.Height - 20));
                }
                else if (choice == 1 && target.Rect.Right < wa.Right - 50)
                {
                    // Peek out from RIGHT edge facing right
                    clipActive = true; clipSide = 2; clipEdge = target.Rect.Right;
                    facing = 1;
                    catX = target.Rect.Right - 34f * settings.Scale;
                    catY = target.Rect.Top + rng.Next(56, Math.Max(66, target.Rect.Height - 20));
                }
                else
                {
                    // Peek up over the TOP roof ledge!
                    clipActive = true; clipSide = 3; clipEdge = target.Rect.Top;
                    facing = rng.Next(2) == 0 ? 1 : -1;
                    catX = target.Rect.Left + rng.Next(45, Math.Max(55, target.Rect.Width - 45));
                    catY = target.Rect.Top + 56f * settings.Scale;
                }
                SwitchState(CatState.Peek, 2.0f);
            }
            else
            {
                // Peek from screen side!
                portalHwnd = IntPtr.Zero;
                ridingHwnd = IntPtr.Zero;
                int side = rng.Next(2) == 0 ? 1 : 2;
                clipActive = true;
                if (side == 1)
                {
                    clipSide = 2; clipEdge = wa.Left; facing = 1;
                    catX = wa.Left - 24 * settings.Scale;
                }
                else
                {
                    clipSide = 1; clipEdge = wa.Right; facing = -1;
                    catX = wa.Right + 24 * settings.Scale;
                }
                catY = wa.Bottom - rng.Next(0, Math.Min(180, wa.Height / 3));
                SwitchState(CatState.Peek, 2.0f);
            }
        }

        private void PickWalkTargetOnCurrentSurface()
        {
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            if (ridingHwnd != IntPtr.Zero)
            {
                targetX = ridingRect.Left + rng.Next(28, Math.Max(36, ridingRect.Width - 28));
            }
            else
            {
                targetX = wa.Left + rng.Next(36, Math.Max(48, wa.Width - 36));
            }
        }

        private WindowRoom FindWindowLedgeBelow(float x, float y)
        {
            WindowRoom best = null;
            int bestTop = int.MaxValue;
            for (int i = 0; i < rooms.Count; i++)
            {
                Rectangle r = rooms[i].Rect;
                if (x >= r.Left + 10 && x <= r.Right - 10 && r.Top >= y - 24 && r.Top < bestTop)
                {
                    bestTop = r.Top;
                    best = rooms[i];
                }
            }
            return best;
        }

        private void ChooseNextBehavior()
        {
            clipActive = false;
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            bool onWindow = (ridingHwnd != IntPtr.Zero);

            // Tired? Nap!
            if (energy < 24f)
            {
                SwitchState(CatState.Sleep, (float)rng.Next(12, 24));
                return;
            }

            // Mischief event when cooldown expires!
            if (mischiefCooldown <= 0f)
            {
                mischiefCooldown = (float)rng.Next(42, 95);
                double m = rng.NextDouble();
                if (m < 0.34 && !onWindow)
                {
                    // Ring the Windows 11 notification bell!
                    bellActionDone = 0f;
                    SwitchState(CatState.PressBell, 9f);
                    return;
                }
                else if (m < 0.67 && onWindow && ridingRect.Width > 220 && !fx.Mug.Active)
                {
                    // Spawn mini coffee mug near right corner and knock it off!
                    fx.Mug.Active = true;
                    fx.Mug.Falling = false;
                    fx.Mug.X = ridingRect.Right - 28;
                    fx.Mug.Y = ridingRect.Top - 10;
                    fx.Mug.Angle = 0f;
                    mugPushProgress = 0f;
                    SwitchState(CatState.PushMug, 9f);
                    return;
                }
                else if (!onWindow)
                {
                    // Play with a real desktop icon!
                    List<DesktopIconInfo> icons = iconHelper.GetIcons();
                    if (icons.Count > 0)
                    {
                        targetIcon = icons[rng.Next(icons.Count)];
                        SwitchState(CatState.BatIcon, 8f);
                        return;
                    }
                }
            }

            double roll = rng.NextDouble();

            if (roll < 0.24)
            {
                PickWalkTargetOnCurrentSurface();
                SwitchState(CatState.Walk, (float)(2.5 + rng.NextDouble() * 4.0));
            }
            else if (roll < 0.36 && rooms.Count > 0)
            {
                // Move to another "room" (jump onto, climb, or enter edge!)
                WindowRoom wr = rooms[rng.Next(rooms.Count)];
                if (wr.Hwnd != ridingHwnd)
                {
                    int act = rng.Next(3);
                    if (act == 0)
                    {
                        // Climb its side edge if reachable
                        climbSide = Math.Abs(catX - wr.Rect.Left) < Math.Abs(catX - wr.Rect.Right) ? -1 : 1;
                        climbEdgeX = climbSide < 0 ? wr.Rect.Left - 8 : wr.Rect.Right + 8;
                        climbTargetY = wr.Rect.Top;
                        ridingHwnd = wr.Hwnd;
                        ridingRect = wr.Rect;
                        facing = climbSide < 0 ? 1 : -1;
                        catX = climbEdgeX;
                        catY = Math.Min(wr.Rect.Bottom - 20, Math.Max(wr.Rect.Top + 40, catY));
                        SwitchState(CatState.Climb, 6f);
                    }
                    else if (act == 1)
                    {
                        BeginEnterWindowEdge(wr.Hwnd, wr.Rect, rng.Next(2) == 0 ? 1 : 2);
                    }
                    else
                    {
                        float tx = wr.Rect.Left + rng.Next(32, Math.Max(40, wr.Rect.Width - 32));
                        BeginJumpTo(tx, wr.Rect.Top, true, wr.Hwnd);
                    }
                    return;
                }
                else
                {
                    // Walk off the window onto taskbar or another spot
                    BeginJumpTo(Clamp(catX + rng.Next(-180, 181), wa.Left + 40, wa.Right - 40), wa.Bottom, false, IntPtr.Zero);
                    return;
                }
            }
            else if (roll < 0.45)
            {
                // Scratch window/screen edge!
                scratchFxTimer = 0.25f;
                if (onWindow)
                {
                    facing = Math.Abs(catX - ridingRect.Left) < Math.Abs(catX - ridingRect.Right) ? -1 : 1;
                }
                else
                {
                    facing = rng.Next(2) == 0 ? -1 : 1;
                }
                SwitchState(CatState.Scratch, (float)(2.2 + rng.NextDouble() * 1.8));
            }
            else if (roll < 0.54)
            {
                // Chase the user's mouse playfully!
                chaseWiggling = true;
                SwitchState(CatState.ChaseMouse, 0.48f);
            }
            else if (roll < 0.65)
            {
                SwitchState(CatState.Loaf, (float)(4.5 + rng.NextDouble() * 5.0));
            }
            else if (roll < 0.74)
            {
                SwitchState(CatState.Sit, (float)(3.0 + rng.NextDouble() * 3.5));
            }
            else if (roll < 0.82)
            {
                SwitchState(CatState.Groom, (float)(2.8 + rng.NextDouble() * 2.5));
            }
            else if (roll < 0.89)
            {
                SwitchState(CatState.Stretch, 2.4f);
            }
            else if (roll < 0.94 && energy > 50f)
            {
                // Spontaneous zoomies!
                facing = rng.Next(2) == 0 ? 1 : -1;
                SwitchState(CatState.Run, (float)(1.4 + rng.NextDouble() * 1.4));
            }
            else
            {
                SwitchState(CatState.Sleep, (float)rng.Next(9, 18));
            }
        }

        private void RenderCat()
        {
            float s = settings.Scale;
            // Position window around feet (catX, catY)
            int winLeft = (int)Math.Round(catX - canvasSize / 2f);
            int winTop = (int)Math.Round(catY - canvasSize + 18f * s);
            if (state == CatState.Climb)
            {
                winTop = (int)Math.Round(catY - canvasSize / 2f);
            }

            g.CompositingMode = CompositingMode.SourceCopy;
            g.Clear(Color.Transparent);
            g.CompositingMode = CompositingMode.SourceOver;
            g.ResetClip();
            g.ResetTransform();

            // Apply crisp pixel clipping if stepping behind/out of a window or screen edge!
            if (clipActive)
            {
                if (clipSide == 1)
                {
                    float w = clipEdge - winLeft;
                    if (w <= 0) { PushCanvas(winLeft, winTop); return; }
                    g.SetClip(new RectangleF(0, 0, w, canvasSize));
                }
                else if (clipSide == 2)
                {
                    float lx = clipEdge - winLeft;
                    if (lx >= canvasSize) { PushCanvas(winLeft, winTop); return; }
                    g.SetClip(new RectangleF(lx, 0, canvasSize - lx, canvasSize));
                }
                else if (clipSide == 3)
                {
                    float h = clipEdge - winTop;
                    if (h <= 0) { PushCanvas(winLeft, winTop); return; }
                    g.SetClip(new RectangleF(0, 0, canvasSize, h));
                }
            }

            // Pivot at cat feet inside canvas
            float footX = catX - winLeft;
            float footY = catY - winTop;

            g.TranslateTransform(footX, footY);
            g.ScaleTransform(facing * s * squashX, s * squashY);

            if (state == CatState.Climb)
            {
                g.TranslateTransform(0, -18f);
                g.RotateTransform(-90f);
            }
            else if (state == CatState.Jump)
            {
                float pitch = (float)(-24f + jumpT * 46f);
                g.TranslateTransform(0, -20f);
                g.RotateTransform(pitch);
                g.TranslateTransform(0, 20f);
            }
            else if (state == CatState.Fall)
            {
                float wobble = (float)Math.Sin(animTime * 16f) * 8f;
                g.TranslateTransform(0, -20f);
                g.RotateTransform(wobble);
                g.TranslateTransform(0, 20f);
            }

            // Soft ground shadow (skip while mid-air / climbing / peeking behind edge)
            if (state != CatState.Jump && state != CatState.Fall && state != CatState.Dragged &&
                state != CatState.Climb && state != CatState.Peek && state != CatState.EnterEdge)
            {
                using (SolidBrush sh = new SolidBrush(Color.FromArgb(62, 20, 10, 4)))
                    g.FillEllipse(sh, -25, -5, 50, 9);
            }

            if (state == CatState.Sleep)
                DrawSleepingCat();
            else if (state == CatState.Loaf)
                DrawLoafCat();
            else if (state == CatState.Sit || state == CatState.Groom || state == CatState.Peek || state == CatState.PressBell)
                DrawSittingCat();
            else if (state == CatState.Scratch)
                DrawScratchingCat();
            else if (state == CatState.Stretch)
                DrawStretchingCat();
            else if (state == CatState.Dragged)
                DrawDraggedCat();
            else
                DrawWalkingCat();

            g.ResetTransform();
            g.ResetClip();
            PushCanvas(winLeft, winTop);
        }

        private void PushCanvas(int x, int y)
        {
            IntPtr screenDc = NativeMethods.GetDC(IntPtr.Zero);
            IntPtr memDc = NativeMethods.CreateCompatibleDC(screenDc);
            IntPtr hBmp = IntPtr.Zero;
            IntPtr oldBmp = IntPtr.Zero;
            try
            {
                hBmp = canvas.GetHbitmap(Color.FromArgb(0));
                oldBmp = NativeMethods.SelectObject(memDc, hBmp);
                NativeMethods.SIZE sz = new NativeMethods.SIZE(canvasSize, canvasSize);
                NativeMethods.POINT ptSrc = new NativeMethods.POINT(0, 0);
                NativeMethods.POINT ptDst = new NativeMethods.POINT(x, y);
                NativeMethods.BLENDFUNCTION blend = new NativeMethods.BLENDFUNCTION();
                blend.BlendOp = NativeMethods.AC_SRC_OVER;
                blend.SourceConstantAlpha = 255;
                blend.AlphaFormat = NativeMethods.AC_SRC_ALPHA;
                NativeMethods.UpdateLayeredWindow(Handle, screenDc, ref ptDst, ref sz, memDc, ref ptSrc, 0, ref blend, NativeMethods.ULW_ALPHA);
            }
            finally
            {
                if (oldBmp != IntPtr.Zero) NativeMethods.SelectObject(memDc, oldBmp);
                if (hBmp != IntPtr.Zero) NativeMethods.DeleteObject(hBmp);
                if (memDc != IntPtr.Zero) NativeMethods.DeleteDC(memDc);
                if (screenDc != IntPtr.Zero) NativeMethods.ReleaseDC(IntPtr.Zero, screenDc);
            }
        }

        private void DrawTabbyTail(float bx, float by, float tipX, float tipY, float c1x, float c1y, float c2x, float c2y, bool puffed)
        {
            float w = puffed ? 11.5f : 7.5f;
            using (Pen ol = new Pen(cOutline, w + 3.6f))
            using (Pen baseTail = new Pen(cFur, w))
            using (Pen stripe = new Pen(cStripe, w * 0.42f))
            using (SolidBrush tip = new SolidBrush(cCream))
            {
                ol.StartCap = LineCap.Round; ol.EndCap = LineCap.Round;
                baseTail.StartCap = LineCap.Round; baseTail.EndCap = LineCap.Round;
                g.DrawBezier(ol, bx, by, c1x, c1y, c2x, c2y, tipX, tipY);
                g.DrawBezier(baseTail, bx, by, c1x, c1y, c2x, c2y, tipX, tipY);

                // Subtle tabby rings along tail
                for (int i = 1; i <= 3; i++)
                {
                    float t = i * 0.22f;
                    PointF p = CubicBezier(bx, by, c1x, c1y, c2x, c2y, tipX, tipY, t);
                    g.DrawLine(stripe, p.X - 2.5f, p.Y - 1.5f, p.X + 2.5f, p.Y + 1.5f);
                }
                g.FillEllipse(tip, tipX - w * 0.5f, tipY - w * 0.5f, w, w);
            }
        }

        private static PointF CubicBezier(float x0, float y0, float x1, float y1, float x2, float y2, float x3, float y3, float t)
        {
            float u = 1f - t;
            float tt = t * t, uu = u * u;
            float uuu = uu * u, ttt = tt * t;
            return new PointF(
                uuu * x0 + 3 * uu * t * x1 + 3 * u * tt * x2 + ttt * x3,
                uuu * y0 + 3 * uu * t * y1 + 3 * u * tt * y2 + ttt * y3);
        }

        private void DrawCatHead(float hx, float hy, bool lookingDown, bool excited, bool closedEyes, bool sleepyEyes, bool earsPinned)
        {
            float earBack = earsPinned ? -5f : 0f;
            float earTwitch = (float)Math.Sin(animTime * 2.5f) > 0.96f ? 2.5f : 0f;

            using (SolidBrush fur = new SolidBrush(cFur))
            using (SolidBrush cream = new SolidBrush(cCream))
            using (SolidBrush pink = new SolidBrush(cPink))
            using (Pen ol = new Pen(cOutline, 2.0f))
            using (Pen stripe = new Pen(cStripe, 2.2f))
            using (SolidBrush iris = new SolidBrush(cEyeIris))
            using (SolidBrush pupil = new SolidBrush(Color.FromArgb(30, 18, 12)))
            using (SolidBrush white = new SolidBrush(Color.White))
            {
                ol.LineJoin = LineJoin.Round;
                stripe.StartCap = LineCap.Round; stripe.EndCap = LineCap.Round;

                // Back ear
                PointF[] backEar = new PointF[]
                {
                    new PointF(hx + 2, hy - 12),
                    new PointF(hx + 10 + earBack, hy - 25 + earTwitch),
                    new PointF(hx + 14, hy - 9)
                };
                g.FillPolygon(fur, backEar);
                g.DrawPolygon(ol, backEar);
                g.FillPolygon(pink, new PointF[] { new PointF(hx + 5, hy - 13), new PointF(hx + 9.5f + earBack, hy - 21 + earTwitch), new PointF(hx + 12, hy - 11) });

                // Front ear
                PointF[] frontEar = new PointF[]
                {
                    new PointF(hx - 14, hy - 9),
                    new PointF(hx - 12 + earBack, hy - 26 - earTwitch),
                    new PointF(hx - 2, hy - 12)
                };
                g.FillPolygon(fur, frontEar);
                g.DrawPolygon(ol, frontEar);
                g.FillPolygon(pink, new PointF[] { new PointF(hx - 11, hy - 11), new PointF(hx - 10 + earBack, hy - 21 - earTwitch), new PointF(hx - 4.5f, hy - 13) });

                // Rounded head
                g.FillEllipse(fur, hx - 16, hy - 15, 32, 26);
                // Tabby forehead "M" mark
                g.DrawLine(stripe, hx - 2, hy - 13, hx - 1, hy - 7);
                g.DrawLine(stripe, hx + 3, hy - 12, hx + 2, hy - 6);
                g.DrawLine(stripe, hx + 7, hy - 11, hx + 5.5f, hy - 6);
                // Cheek stripes
                g.DrawLine(stripe, hx - 14, hy - 2, hx - 8, hy - 1);
                g.DrawLine(stripe, hx - 13, hy + 2, hx - 7, hy + 2.5f);

                // Cream muzzle
                g.FillEllipse(cream, hx - 2, hy - 1, 17, 11);
                g.DrawEllipse(ol, hx - 16, hy - 15, 32, 26);

                // Eyes
                float eyeY = hy - 3 + (lookingDown ? 2f : 0f);
                if (closedEyes)
                {
                    // Happy purr ^ ^
                    using (Pen ep = new Pen(cOutline, 2.0f))
                    {
                        ep.StartCap = LineCap.Round; ep.EndCap = LineCap.Round;
                        g.DrawArc(ep, hx - 4, eyeY - 2, 7, 6, 190, 160);
                        g.DrawArc(ep, hx + 6, eyeY - 2, 7, 6, 190, 160);
                    }
                }
                else if (sleepyEyes)
                {
                    // Peaceful closed u u
                    using (Pen ep = new Pen(cOutline, 2.0f))
                    {
                        ep.StartCap = LineCap.Round; ep.EndCap = LineCap.Round;
                        g.DrawArc(ep, hx - 4, eyeY - 1, 7, 5, 10, 160);
                        g.DrawArc(ep, hx + 6, eyeY - 1, 7, 5, 10, 160);
                    }
                }
                else
                {
                    float eh = excited ? 8.2f : 7.0f;
                    float ew = excited ? 7.0f : 6.0f;
                    float pw = excited ? 4.4f : 2.6f;

                    g.FillEllipse(iris, hx - 3, eyeY - eh / 2, ew, eh);
                    g.DrawEllipse(ol, hx - 3, eyeY - eh / 2, ew, eh);
                    g.FillEllipse(pupil, hx - 3 + (ew - pw) / 2 + 0.6f, eyeY - eh / 2 + 0.9f, pw, eh - 1.8f);
                    g.FillEllipse(white, hx - 1.5f, eyeY - eh / 2 + 1.2f, 2.2f, 2.2f);

                    g.FillEllipse(iris, hx + 6.5f, eyeY - eh / 2, ew, eh);
                    g.DrawEllipse(ol, hx + 6.5f, eyeY - eh / 2, ew, eh);
                    g.FillEllipse(pupil, hx + 6.5f + (ew - pw) / 2 + 0.6f, eyeY - eh / 2 + 0.9f, pw, eh - 1.8f);
                    g.FillEllipse(white, hx + 8.0f, eyeY - eh / 2 + 1.2f, 2.2f, 2.2f);
                }

                // Nose + little smile
                g.FillPolygon(pink, new PointF[] { new PointF(hx + 5, hy + 1.5f), new PointF(hx + 9.5f, hy + 1.5f), new PointF(hx + 7.2f, hy + 4.5f) });
                using (Pen mouth = new Pen(cOutline, 1.3f))
                {
                    mouth.StartCap = LineCap.Round; mouth.EndCap = LineCap.Round;
                    g.DrawArc(mouth, hx + 3, hy + 3, 4.5f, 3.8f, 0, 180);
                    g.DrawArc(mouth, hx + 7.2f, hy + 3, 4.5f, 3.8f, 0, 180);
                }

                // Crisp whiskers (with faint bright edge so readable on dark mode)
                using (Pen wBg = new Pen(Color.FromArgb(140, 255, 250, 240), 2.1f))
                using (Pen wFg = new Pen(Color.FromArgb(200, 74, 38, 20), 1.0f))
                {
                    g.DrawLine(wBg, hx + 11, hy + 2, hx + 21, hy);
                    g.DrawLine(wBg, hx + 11, hy + 4.5f, hx + 21, hy + 5.5f);
                    g.DrawLine(wFg, hx + 11, hy + 2, hx + 21, hy);
                    g.DrawLine(wFg, hx + 11, hy + 4.5f, hx + 21, hy + 5.5f);
                }
            }
        }

        private void DrawLeg(float x, float yTop, float dxFoot, float yFoot, bool back)
        {
            using (Pen ol = new Pen(cOutline, 9.5f))
            using (Pen fur = new Pen(back ? cFurDark : cFur, 6.2f))
            using (SolidBrush sock = new SolidBrush(cCream))
            {
                ol.StartCap = LineCap.Round; ol.EndCap = LineCap.Round;
                fur.StartCap = LineCap.Round; fur.EndCap = LineCap.Round;
                g.DrawLine(ol, x, yTop, x + dxFoot, yFoot);
                g.DrawLine(fur, x, yTop, x + dxFoot, yFoot);
                g.FillEllipse(sock, x + dxFoot - 4.2f, yFoot - 2.6f, 8.4f, 5.2f);
            }
        }

        private void DrawWalkingCat()
        {
            bool running = (state == CatState.Run || state == CatState.ChaseMouse || state == CatState.ChaseLaser || state == CatState.PlayYarn || state == CatState.Jump || state == CatState.Climb);
            bool startled = (state == CatState.Startled);
            bool wiggling = (state == CatState.ChaseMouse && chaseWiggling);
            float phase = (state == CatState.Idle) ? 0f : walkDist * (running ? 0.2f : 0.17f);
            float bob = (state == CatState.Idle) ? (float)Math.Sin(animTime * 2.5f) * 1.1f : (float)Math.Abs(Math.Sin(phase)) * (running ? -5.0f : -2.6f);
            float wag = (float)Math.Sin(animTime * (running || wiggling ? 9f : 3.2f)) * (running ? 14f : 8f);
            float buttWiggle = wiggling ? (float)Math.Sin(animTime * 28f) * 3.5f : 0f;

            // Back legs
            float s1 = (float)Math.Sin(phase) * (running ? 10f : 6.5f);
            float s2 = (float)Math.Sin(phase + Math.PI) * (running ? 10f : 6.5f);
            if (state == CatState.Jump) { s1 = -11f; s2 = 11f; }
            else if (state == CatState.Fall) { s1 = -4f; s2 = 4f; }
            DrawLeg(-14, -18 + bob, s2, -3, true);
            DrawLeg(11, -18 + bob, s1, -3, true);

            // Tail
            float arch = startled ? -18f : 0f;
            DrawTabbyTail(-18, -22 + bob + buttWiggle, -28 + wag, -46 + bob + arch, -34, -22 + bob, -38 + wag * 0.5f, -40 + bob, startled);

            // Body
            using (SolidBrush fur = new SolidBrush(cFur))
            using (SolidBrush cream = new SolidBrush(cCream))
            using (Pen stripe = new Pen(cStripe, 2.8f))
            using (Pen ol = new Pen(cOutline, 2.0f))
            {
                stripe.StartCap = LineCap.Round; stripe.EndCap = LineCap.Round;
                float bodyH = startled ? 26f : 21f;
                float bodyY = startled ? -37f : -31f;
                g.FillEllipse(fur, -21, bodyY + bob + buttWiggle * 0.3f, 40, bodyH);
                // Cream belly
                g.FillEllipse(cream, -11, bodyY + bodyH - 8f + bob, 24, 7.5f);
                // Tabby back stripes
                g.DrawLine(stripe, -10, bodyY + 2 + bob, -8, bodyY + 11 + bob);
                g.DrawLine(stripe, -2, bodyY + 1 + bob, 0, bodyY + 10 + bob);
                g.DrawLine(stripe, 6, bodyY + 2 + bob, 7, bodyY + 10 + bob);
                g.DrawEllipse(ol, -21, bodyY + bob + buttWiggle * 0.3f, 40, bodyH);
            }

            // Front legs
            DrawLeg(-12, -16 + bob, s1, -2.5f, false);
            DrawLeg(12, -16 + bob, s2, -2.5f, false);

            // Head
            bool excited = running || startled || state == CatState.ChaseLaser || state == CatState.ChaseMouse || state == CatState.PlayYarn;
            DrawCatHead(17, -33 + bob + (wiggling ? 4f : 0f), wiggling, excited, happyBlinkTimer > 0, isBlinking, startled || running);
        }

        private void DrawSittingCat()
        {
            float breathe = (float)Math.Sin(animTime * 2.5f) * 1.1f;
            float wag = (float)Math.Sin(animTime * 2.4f) * 9f;

            if (state != CatState.Peek)
            {
                DrawTabbyTail(-12, -11, -30 + wag * 0.5f, -34, -26, -6, -32 + wag, -22, false);
                using (SolidBrush fur = new SolidBrush(cFur))
                using (SolidBrush cream = new SolidBrush(cCream))
                using (Pen stripe = new Pen(cStripe, 2.5f))
                using (Pen ol = new Pen(cOutline, 2.0f))
                {
                    stripe.StartCap = LineCap.Round; stripe.EndCap = LineCap.Round;
                    g.FillEllipse(fur, -16, -32 + breathe, 30, 31 - breathe);
                    g.FillEllipse(cream, -1, -26 + breathe, 13, 21);
                    g.DrawLine(stripe, -12, -22 + breathe, -6, -19 + breathe);
                    g.DrawLine(stripe, -13, -15 + breathe, -7, -13 + breathe);
                    g.DrawEllipse(ol, -16, -32 + breathe, 30, 31 - breathe);
                }

                // Front paws / grooming paw / bell-pressing raised paw!
                if (state == CatState.Groom)
                {
                    float lift = (float)Math.Abs(Math.Sin(animTime * 6f)) * 11f;
                    DrawLeg(10, -22 + breathe, 10, -28 - lift, false);
                    DrawLeg(4, -14, 7, -2.5f, false);
                }
                else if (state == CatState.PressBell)
                {
                    float tap = (float)Math.Sin(animTime * 14f) * 8f;
                    DrawLeg(9, -24 + breathe, 16, -38 + tap, false);
                    DrawLeg(4, -14, 7, -2.5f, false);
                }
                else
                {
                    DrawLeg(1, -14, 4, -2.5f, false);
                    DrawLeg(8, -14, 11, -2.5f, false);
                }
            }
            else
            {
                // Tiny peeking paws on edge
                using (SolidBrush cream = new SolidBrush(cCream))
                using (Pen ol = new Pen(cOutline, 1.8f))
                {
                    g.FillEllipse(cream, 6, -24, 9, 6); g.DrawEllipse(ol, 6, -24, 9, 6);
                    g.FillEllipse(cream, 15, -24, 9, 6); g.DrawEllipse(ol, 15, -24, 9, 6);
                }
            }

            DrawCatHead(8, -39 + breathe, false, state == CatState.Peek, happyBlinkTimer > 0 || state == CatState.Groom, isBlinking, false);
        }

        private void DrawLoafCat()
        {
            float breathe = (float)Math.Sin(animTime * 2.0f) * 1.2f;
            float wag = (float)Math.Sin(animTime * 2.2f) * 7f;
            DrawTabbyTail(-16, -9, -30 + wag, -20, -26, -6, -32, -14, false);
            using (SolidBrush fur = new SolidBrush(cFur))
            using (SolidBrush cream = new SolidBrush(cCream))
            using (Pen stripe = new Pen(cStripe, 2.6f))
            using (Pen ol = new Pen(cOutline, 2.0f))
            {
                stripe.StartCap = LineCap.Round; stripe.EndCap = LineCap.Round;
                g.FillEllipse(fur, -22, -23 + breathe, 44, 23 - breathe);
                g.DrawLine(stripe, -10, -21 + breathe, -8, -12);
                g.DrawLine(stripe, -1, -22 + breathe, 1, -12);
                g.DrawLine(stripe, 8, -20 + breathe, 9, -12);
                g.DrawEllipse(ol, -22, -23 + breathe, 44, 23 - breathe);
                // Tucked paws
                g.FillEllipse(cream, 5, -6, 9, 5.5f); g.DrawEllipse(ol, 5, -6, 9, 5.5f);
                g.FillEllipse(cream, 12, -6, 9, 5.5f); g.DrawEllipse(ol, 12, -6, 9, 5.5f);
            }
            DrawCatHead(14, -23 + breathe, false, false, happyBlinkTimer > 0, isBlinking, false);
        }

        private void DrawSleepingCat()
        {
            float breathe = (float)Math.Sin(animTime * 1.7f) * 1.6f;
            using (SolidBrush fur = new SolidBrush(cFur))
            using (Pen stripe = new Pen(cStripe, 2.6f))
            using (Pen ol = new Pen(cOutline, 2.0f))
            {
                stripe.StartCap = LineCap.Round; stripe.EndCap = LineCap.Round;
                // Curled cinnamon roll body
                g.FillEllipse(fur, -22, -22 - breathe, 44, 22 + breathe);
                g.DrawLine(stripe, -12, -19 - breathe, -9, -11);
                g.DrawLine(stripe, -3, -21 - breathe, 0, -11);
                g.DrawLine(stripe, 6, -20 - breathe, 7, -12);
                g.DrawEllipse(ol, -22, -22 - breathe, 44, 22 + breathe);
            }
            // Tail curled around front
            DrawTabbyTail(-16, -7, 13, -4, -6, 3, 4, 2, false);
            DrawCatHead(11, -14 - breathe * 0.5f, true, false, false, true, false);
        }

        private void DrawScratchingCat()
        {
            float swipe1 = (float)Math.Sin(animTime * 18f) * 10f;
            float swipe2 = (float)Math.Sin(animTime * 18f + Math.PI) * 10f;
            DrawTabbyTail(-8, -10, -26, -30, -22, -8, -28, -20, false);
            using (SolidBrush fur = new SolidBrush(cFur))
            using (SolidBrush cream = new SolidBrush(cCream))
            using (Pen ol = new Pen(cOutline, 2.0f))
            {
                DrawLeg(-4, -14, -2, -2.5f, true);
                g.FillEllipse(fur, -12, -38, 26, 34);
                g.FillEllipse(cream, 2, -32, 11, 20);
                g.DrawEllipse(ol, -12, -38, 26, 34);
                DrawLeg(6, -28, 17, -42 + swipe1, false);
                DrawLeg(8, -24, 18, -32 + swipe2, false);
            }
            DrawCatHead(7, -46, false, true, false, isBlinking, true);
        }

        private void DrawStretchingCat()
        {
            float sway = (float)Math.Sin(animTime * 2f) * 3f;
            DrawTabbyTail(-18, -28, -26 + sway, -52, -28, -32, -28 + sway, -44, false);
            using (SolidBrush fur = new SolidBrush(cFur))
            using (SolidBrush cream = new SolidBrush(cCream))
            using (Pen stripe = new Pen(cStripe, 2.5f))
            using (Pen ol = new Pen(cOutline, 2.0f))
            {
                stripe.StartCap = LineCap.Round; stripe.EndCap = LineCap.Round;
                DrawLeg(-16, -24, -14, -3, true);
                g.FillEllipse(fur, -20, -32, 36, 20);
                g.DrawLine(stripe, -8, -30, -6, -21);
                g.DrawLine(stripe, 0, -29, 2, -20);
                g.DrawEllipse(ol, -20, -32, 36, 20);
                DrawLeg(10, -16, 22, -3, false);
                DrawLeg(12, -14, 19, -2.5f, false);
            }
            DrawCatHead(16, -20, false, false, true, false, false);
        }

        private void DrawDraggedCat()
        {
            float dangle = (float)Math.Sin(animTime * 11f) * 5f;
            DrawTabbyTail(-8, -14, -22 + dangle, -4, -18, -10, -24 + dangle, -6, false);
            using (SolidBrush fur = new SolidBrush(cFur))
            using (SolidBrush cream = new SolidBrush(cCream))
            using (Pen ol = new Pen(cOutline, 2.0f))
            {
                DrawLeg(-8, -12, -4 + dangle, 4, true);
                DrawLeg(4, -12, 6 + dangle, 4, true);
                g.FillEllipse(fur, -14, -36, 28, 30);
                g.FillEllipse(cream, -5, -30, 12, 20);
                g.DrawEllipse(ol, -14, -36, 28, 30);
                DrawLeg(-6, -24, -10 - dangle * 0.5f, -6, false);
                DrawLeg(6, -24, 10 - dangle * 0.5f, -6, false);
            }
            DrawCatHead(4, -44, false, true, false, false, true);
        }

        private static float Clamp(float v, float lo, float hi)
        {
            if (v < lo) return lo;
            if (v > hi) return hi;
            return v;
        }

        private static float Dist(float x1, float y1, float x2, float y2)
        {
            float dx = x2 - x1, dy = y2 - y1;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                tickTimer.Dispose();
                if (trayIcon != null) trayIcon.Dispose();
                if (trayMenu != null) trayMenu.Dispose();
                if (g != null) g.Dispose();
                if (canvas != null) canvas.Dispose();
                fx.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
