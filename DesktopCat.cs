using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Media;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Speech.Recognition;
using System.Speech.Synthesis;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using Microsoft.Win32;

namespace MinkyDesktopCat
{
    static class Program
    {
        private static Mutex appMutex;

        [STAThread]
        static void Main()
        {
            bool createdNew;
            appMutex = new Mutex(true, "Local\\MinkyDesktopCat_SingleInstance_v1", out createdNew);
            if (!createdNew)
            {
                MessageBox.Show(
                    "Minky is already wandering around your desktop!\nLook for the little orange cat icon in your system tray.",
                    "Minky Desktop Cat",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            try { ServicePointManager.SecurityProtocol |= (SecurityProtocolType)3072; } catch { }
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
        public const int VK_ESCAPE = 0x1B;
        public const int VK_LBUTTON = 0x01;
        public const int VK_RBUTTON = 0x02;
        public const uint MOD_ALT = 0x0001;
        public const uint MOD_CONTROL = 0x0002;
        public const uint VK_M = 0x4D;
        public const int WM_HOTKEY = 0x0312;

        public const uint GW_HWNDNEXT = 2;
        public const uint GW_HWNDPREV = 3;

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
        public static extern bool IsZoomed(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern IntPtr GetWindow(IntPtr hWnd, uint uCmd);

        [DllImport("user32.dll")]
        public static extern int GetWindowTextLength(IntPtr hWnd);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

        [DllImport("user32.dll")]
        public static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        public static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        [DllImport("user32.dll")]
        public static extern bool DestroyIcon(IntPtr hIcon);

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

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool SetCursorPos(int X, int Y);

        [DllImport("user32.dll")]
        public static extern short GetAsyncKeyState(int vKey);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        [DllImport("winmm.dll", CharSet = CharSet.Auto)]
        public static extern int mciSendString(string command, StringBuilder returnValue, int returnLength, IntPtr winHandle);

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

        [StructLayout(LayoutKind.Sequential)]
        public struct FILETIME
        {
            public uint dwLowDateTime;
            public uint dwHighDateTime;
            public ulong ToUInt64() { return ((ulong)dwHighDateTime << 32) | dwLowDateTime; }
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        public struct MEMORYSTATUSEX
        {
            public uint dwLength;
            public uint dwMemoryLoad;
            public ulong ullTotalPhys;
            public ulong ullAvailPhys;
            public ulong ullTotalPageFile;
            public ulong ullAvailPageFile;
            public ulong ullTotalVirtual;
            public ulong ullAvailVirtual;
            public ulong ullAvailExtendedVirtual;
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool GetSystemTimes(out FILETIME lpIdleTime, out FILETIME lpKernelTime, out FILETIME lpUserTime);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX lpBuffer);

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

        public static List<WindowRoom> GetRoomWindows(IntPtr ignore1, IntPtr ignore2, float scale, out List<WindowRoom> allVisibleWindows)
        {
            List<WindowRoom> all = new List<WindowRoom>();
            List<WindowRoom> rooms = new List<WindowRoom>();
            int myPid = Process.GetCurrentProcess().Id;
            int zOrder = 0;

            EnumWindows(delegate(IntPtr hWnd, IntPtr lParam)
            {
                if (hWnd == ignore1 || hWnd == ignore2) return true;
                uint pid;
                GetWindowThreadProcessId(hWnd, out pid);
                if (pid == (uint)myPid) return true;

                if (!IsWindowVisible(hWnd) || IsIconic(hWnd)) return true;

                int exStyle = GetWindowLong(hWnd, GWL_EXSTYLE);
                if ((exStyle & WS_EX_TRANSPARENT) != 0) return true;
                if ((exStyle & WS_EX_TOOLWINDOW) != 0 && (exStyle & WS_EX_APPWINDOW) == 0) return true;

                if (GetWindowTextLength(hWnd) <= 0) return true;

                string cls = GetWindowClass(hWnd);
                if (IsIgnoredShellClass(cls)) return true;

                RECT r;
                if (!GetWindowBounds(hWnd, out r)) return true;
                if (r.Width < 80 || r.Height < 60) return true;

                Rectangle rect = r.ToRectangle();
                Rectangle monWa = Screen.FromRectangle(rect).WorkingArea;
                if (!rect.IntersectsWith(monWa)) return true;

                WindowRoom wr = new WindowRoom(hWnd, rect, zOrder++, monWa);
                bool smallSize = !IsZoomed(hWnd) &&
                                 rect.Width >= 180 && rect.Width <= (int)(monWa.Width * 0.82f) &&
                                 rect.Height >= 140 && rect.Height <= (int)(monWa.Height * 0.85f);
                wr.IsSmallRoom = smallSize;
                wr.IsLargeAppWindow = !smallSize;
                wr.HasHeadroom = (rect.Top - monWa.Top) >= (int)(76f * scale);
                all.Add(wr);
                return true;
            }, IntPtr.Zero);

            for (int i = 0; i < all.Count; i++)
            {
                WindowRoom wr = all[i];
                if (wr.Rect.Width < 180 || wr.Rect.Height < 140) continue;

                wr.TopUnoccluded = ComputeEdgeVisibleFraction(all, i, 0) >= 0.60f;
                wr.BottomUnoccluded = ComputeEdgeVisibleFraction(all, i, 1) >= 0.60f;
                wr.LeftUnoccluded = ComputeEdgeVisibleFraction(all, i, 2) >= 0.60f;
                wr.RightUnoccluded = ComputeEdgeVisibleFraction(all, i, 3) >= 0.60f;
                rooms.Add(wr);
            }

            allVisibleWindows = all;
            return rooms;
        }

        private static float ComputeEdgeVisibleFraction(List<WindowRoom> all, int roomIdx, int edgeKind)
        {
            WindowRoom target = all[roomIdx];
            Rectangle r = target.Rect;
            Rectangle monWa = target.MonitorWorkArea;
            const int samples = 20;
            int visible = 0;

            for (int s = 0; s < samples; s++)
            {
                float t = (s + 0.5f) / samples;
                int px, py;
                if (edgeKind == 0) // Top
                {
                    px = r.Left + 8 + (int)((r.Width - 16) * t);
                    py = r.Top + 3;
                }
                else if (edgeKind == 1) // Bottom
                {
                    px = r.Left + 8 + (int)((r.Width - 16) * t);
                    py = r.Bottom - 3;
                }
                else if (edgeKind == 2) // Left
                {
                    px = r.Left + 3;
                    py = r.Top + 8 + (int)((r.Height - 16) * t);
                }
                else // Right
                {
                    px = r.Right - 3;
                    py = r.Top + 8 + (int)((r.Height - 16) * t);
                }

                if (!monWa.Contains(px, py)) continue;

                bool covered = false;
                for (int j = 0; j < roomIdx; j++)
                {
                    if (all[j].Rect.Contains(px, py))
                    {
                        covered = true;
                        break;
                    }
                }
                if (!covered) visible++;
            }

            return (float)visible / samples;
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
        public int ZOrder;
        public Rectangle MonitorWorkArea;
        public bool IsSmallRoom;
        public bool IsLargeAppWindow;
        public bool HasHeadroom;
        public bool TopUnoccluded;
        public bool BottomUnoccluded;
        public bool LeftUnoccluded;
        public bool RightUnoccluded;

        public WindowRoom(IntPtr hwnd, Rectangle rect, int zOrder, Rectangle monitorWorkArea)
        {
            Hwnd = hwnd;
            Rect = rect;
            ZOrder = zOrder;
            MonitorWorkArea = monitorWorkArea;
        }

        public bool IsClimbable
        {
            get { return IsSmallRoom && HasHeadroom && TopUnoccluded; }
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
        private const string RunValueName = "MinkyDesktopCat";

        public bool MischiefMode = true;
        public bool ElusiveMode = true;
        public bool SoundEnabled = true;
        public bool PauseInFullscreen = true;
        public bool GrabCursorEnabled = true;
        public bool VoiceWakeEnabled = true;
        public bool VoiceReplyEnabled = true;
        public bool AiEnabled = true;
        public bool AiVoiceQuestionEnabled = true;
        public bool AiSpeakReplies = true;
        public string GeminiApiKey = "";
        public string GeminiModel = "gemini-3.5-flash-lite";
        public string GroqApiKey = "";
        public string GroqModel = "openai/gpt-oss-20b";
        public string GroqSttModel = "whisper-large-v3-turbo";
        public string OpenRouterApiKey = "";
        public string OpenRouterModel = "openrouter/free";
        public bool StartWithWindows = true;

        public bool HasAnyAiKey()
        {
            return !string.IsNullOrEmpty(GeminiApiKey.Trim()) ||
                   !string.IsNullOrEmpty(GroqApiKey.Trim()) ||
                   !string.IsNullOrEmpty(OpenRouterApiKey.Trim());
        }
        public bool DebugInfo = false;
        public bool ShowStatsOnHover = true;
        public int MoodPreset = 0; // 0 = Natural, 1 = Sleepy, 2 = Playful
        public float Scale = 1.0f;

        private readonly string configPath;

        public CatSettings()
        {
            string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MinkyCat");
            configPath = Path.Combine(dir, "settings.ini");
        }

        public void Load()
        {
            string readPath = configPath;
            bool exists = File.Exists(configPath);
            bool migratedFromLegacy = false;
            if (!exists)
            {
                string legacyPath = Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MarmaladeCat"), "settings.ini");
                if (File.Exists(legacyPath))
                {
                    try
                    {
                        string dir = Path.GetDirectoryName(configPath);
                        if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                        File.Copy(legacyPath, configPath, false);
                        exists = true;
                    }
                    catch
                    {
                        readPath = legacyPath;
                        exists = true;
                        migratedFromLegacy = true;
                    }
                }
            }
            if (exists)
            {
                try
                {
                    string[] lines = File.ReadAllLines(readPath);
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
                        else if (key == "grabcursor") GrabCursorEnabled = ParseBool(val, GrabCursorEnabled);
                        else if (key == "voicewake") VoiceWakeEnabled = ParseBool(val, VoiceWakeEnabled);
                        else if (key == "voicereply") VoiceReplyEnabled = ParseBool(val, VoiceReplyEnabled);
                        else if (key == "aienabled") AiEnabled = ParseBool(val, AiEnabled);
                        else if (key == "aivoiceinput") AiVoiceQuestionEnabled = ParseBool(val, AiVoiceQuestionEnabled);
                        else if (key == "aivoiceoutput") AiSpeakReplies = ParseBool(val, AiSpeakReplies);
                        else if (key == "gemini_key") GeminiApiKey = val;
                        else if (key == "gemini_model" && val.Length > 0) GeminiModel = val;
                        else if (key == "groq_key") GroqApiKey = val;
                        else if (key == "groq_model" && val.Length > 0) GroqModel = val;
                        else if (key == "groq_stt_model" && val.Length > 0) GroqSttModel = val;
                        else if (key == "openrouter_key") OpenRouterApiKey = val;
                        else if (key == "openrouter_model" && val.Length > 0) OpenRouterModel = val;
                        else if (key == "startup") StartWithWindows = ParseBool(val, StartWithWindows);
                        else if (key == "debug") DebugInfo = ParseBool(val, DebugInfo);
                        else if (key == "showstats") ShowStatsOnHover = ParseBool(val, ShowStatsOnHover);
                        else if (key == "mood")
                        {
                            int m;
                            if (int.TryParse(val, out m) && m >= 0 && m <= 2) MoodPreset = m;
                        }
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
                if (migratedFromLegacy) Save();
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
                sb.AppendLine("grabcursor=" + (GrabCursorEnabled ? "1" : "0"));
                sb.AppendLine("voicewake=" + (VoiceWakeEnabled ? "1" : "0"));
                sb.AppendLine("voicereply=" + (VoiceReplyEnabled ? "1" : "0"));
                sb.AppendLine("aienabled=" + (AiEnabled ? "1" : "0"));
                sb.AppendLine("aivoiceinput=" + (AiVoiceQuestionEnabled ? "1" : "0"));
                sb.AppendLine("aivoiceoutput=" + (AiSpeakReplies ? "1" : "0"));
                sb.AppendLine("gemini_key=" + (GeminiApiKey ?? "").Trim());
                sb.AppendLine("gemini_model=" + (string.IsNullOrEmpty((GeminiModel ?? "").Trim()) ? "gemini-3.5-flash-lite" : GeminiModel.Trim()));
                sb.AppendLine("groq_key=" + (GroqApiKey ?? "").Trim());
                sb.AppendLine("groq_model=" + (string.IsNullOrEmpty((GroqModel ?? "").Trim()) ? "openai/gpt-oss-20b" : GroqModel.Trim()));
                sb.AppendLine("groq_stt_model=" + (string.IsNullOrEmpty((GroqSttModel ?? "").Trim()) ? "whisper-large-v3-turbo" : GroqSttModel.Trim()));
                sb.AppendLine("openrouter_key=" + (OpenRouterApiKey ?? "").Trim());
                sb.AppendLine("openrouter_model=" + (string.IsNullOrEmpty((OpenRouterModel ?? "").Trim()) ? "openrouter/free" : OpenRouterModel.Trim()));
                sb.AppendLine("startup=" + (StartWithWindows ? "1" : "0"));
                sb.AppendLine("debug=" + (DebugInfo ? "1" : "0"));
                sb.AppendLine("showstats=" + (ShowStatsOnHover ? "1" : "0"));
                sb.AppendLine("mood=" + MoodPreset.ToString(System.Globalization.CultureInfo.InvariantCulture));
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
                    key.DeleteValue("MarmaladeDesktopCat", false);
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

    internal enum CatVoiceKind { Meow, Trill, Purr, Sigh, Squeak }

    internal static class CatAudio
    {
        private const int SampleRate = 22050;
        private static int isPlaying = 0;
        private static readonly Random audioRng = new Random();

        private static byte[][] meowVariants;
        private static byte[][] trillVariants;
        private static byte[] purrWav;
        private static byte[] sighWav;
        private static byte[] squeakWav;

        public static void PlayMeow()
        {
            if (meowVariants == null)
            {
                meowVariants = new byte[][]
                {
                    BuildFormantMeow(0.36, 510.0, 740.0, 480.0, 111),
                    BuildFormantMeow(0.44, 560.0, 830.0, 520.0, 222),
                    BuildFormantMeow(0.50, 470.0, 690.0, 430.0, 333)
                };
            }
            int idx;
            lock (audioRng) { idx = audioRng.Next(meowVariants.Length); }
            PlayAsync(meowVariants[idx]);
        }

        public static void PlayTrill()
        {
            if (trillVariants == null)
            {
                trillVariants = new byte[][]
                {
                    BuildTrill(0.20, 540.0, 790.0, 24.0, 444),
                    BuildTrill(0.25, 490.0, 735.0, 22.0, 555)
                };
            }
            int idx;
            lock (audioRng) { idx = audioRng.Next(trillVariants.Length); }
            PlayAsync(trillVariants[idx]);
        }

        public static void PlayPurr()
        {
            if (purrWav == null) purrWav = BuildPurr();
            PlayAsync(purrWav);
        }

        public static void PlaySigh()
        {
            if (sighWav == null) sighWav = BuildSigh();
            PlayAsync(sighWav);
        }

        public static void PlaySqueak()
        {
            if (squeakWav == null) squeakWav = BuildFormantMeow(0.16, 680.0, 960.0, 640.0, 777);
            PlayAsync(squeakWav);
        }

        private static void PlayAsync(byte[] wavData)
        {
            if (wavData == null) return;
            if (Interlocked.CompareExchange(ref isPlaying, 1, 0) != 0) return;

            try
            {
                ThreadPool.QueueUserWorkItem(delegate(object s)
                {
                    try
                    {
                        using (MemoryStream ms = new MemoryStream(wavData))
                        using (SoundPlayer sp = new SoundPlayer(ms))
                        {
                            sp.PlaySync();
                        }
                    }
                    catch { }
                    finally
                    {
                        Interlocked.Exchange(ref isPlaying, 0);
                    }
                });
            }
            catch
            {
                Interlocked.Exchange(ref isPlaying, 0);
            }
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

        private static double Gaussian(double x, double center, double bw)
        {
            double d = (x - center) / bw;
            return Math.Exp(-0.5 * d * d);
        }

        private static double NextNoise(ref uint seed)
        {
            seed = seed * 1664525u + 1013904223u;
            return ((seed >> 16) & 0xFFFF) / 32768.0 - 1.0;
        }

        private static byte[] BuildFormantMeow(double durationSec, double fStart, double fPeak, double fEnd, uint seed)
        {
            int n = (int)(SampleRate * durationSec);
            short[] buf = new short[n];
            double phase = 0.0;
            double lpNoise = 0.0;
            double vibPhase = 0.0;

            for (int i = 0; i < n; i++)
            {
                double u = (double)i / n;
                double f0;
                if (u < 0.32)
                {
                    double k = Math.Sin((u / 0.32) * (Math.PI * 0.5));
                    f0 = fStart + (fPeak - fStart) * k;
                }
                else
                {
                    double k = (u - 0.32) / 0.68;
                    f0 = fPeak - (fPeak - fEnd) * (k * k);
                }
                vibPhase += 2.0 * Math.PI * 6.0 / SampleRate;
                f0 *= 1.0 + 0.012 * Math.Sin(vibPhase) * Math.Sin(Math.PI * u);

                // Moving vowel formants: nasal "m" -> open "e/a" -> rounded "o/w"
                double f1 = (u < 0.20) ? (320.0 + 580.0 * (u / 0.20)) : (900.0 - 380.0 * ((u - 0.20) / 0.80));
                double f2 = (u < 0.25) ? (1250.0 + 950.0 * (u / 0.25)) : (2200.0 - 1100.0 * ((u - 0.25) / 0.75));
                double mouthOpen = (u < 0.16) ? (0.35 + 0.65 * (u / 0.16)) : (1.0 - 0.45 * ((u - 0.16) / 0.84));

                phase += 2.0 * Math.PI * f0 / SampleRate;
                double sig = 0.0;
                double norm = 0.0;
                for (int h = 1; h <= 6; h++)
                {
                    double hf = f0 * h;
                    if (hf > SampleRate * 0.45) break;
                    double rolloff = 1.0 / Math.Pow(h, 0.85);
                    double formant = 0.28 + 0.95 * Gaussian(hf, f1, 240.0) + 0.65 * Gaussian(hf, f2, 380.0);
                    double w = rolloff * formant;
                    sig += w * Math.Sin(phase * h);
                    norm += w;
                }
                if (norm > 0.0) sig /= norm;

                double rawNoise = NextNoise(ref seed);
                lpNoise = lpNoise * 0.82 + rawNoise * 0.18;
                double breathEnv = (u < 0.22 ? (1.0 - u / 0.22) * 0.14 : 0.0) + (u > 0.65 ? ((u - 0.65) / 0.35) * 0.10 : 0.0);
                sig = sig * mouthOpen + lpNoise * breathEnv;

                double fadeIn = Math.Min(1.0, u / 0.08);
                double fadeOut = Math.Min(1.0, (1.0 - u) / 0.18);
                double env = Math.Sin(fadeIn * Math.PI * 0.5) * Math.Sin(fadeOut * Math.PI * 0.5);
                buf[i] = (short)Math.Max(-32000, Math.Min(32000, sig * env * 8200.0));
            }
            return WrapWav(buf, SampleRate);
        }

        private static byte[] BuildTrill(double durationSec, double fStart, double fEnd, double rollHz, uint seed)
        {
            int n = (int)(SampleRate * durationSec);
            short[] buf = new short[n];
            double phase = 0.0;
            double lpNoise = 0.0;

            for (int i = 0; i < n; i++)
            {
                double t = (double)i / SampleRate;
                double u = (double)i / n;
                double roll = Math.Sin(2.0 * Math.PI * rollHz * t);
                double f0 = fStart + (fEnd - fStart) * Math.Pow(u, 0.75) + 32.0 * roll;
                phase += 2.0 * Math.PI * f0 / SampleRate;

                double sig = 0.0;
                double norm = 0.0;
                double f1 = 560.0 + 360.0 * u;
                for (int h = 1; h <= 5; h++)
                {
                    double hf = f0 * h;
                    double w = (1.0 / h) * (0.35 + 0.85 * Gaussian(hf, f1, 260.0));
                    sig += w * Math.Sin(phase * h);
                    norm += w;
                }
                if (norm > 0.0) sig /= norm;

                double rawNoise = NextNoise(ref seed);
                lpNoise = lpNoise * 0.78 + rawNoise * 0.22;
                double ampMod = 0.74 + 0.26 * roll;
                double env = Math.Sin(Math.PI * u);
                env = Math.Pow(env, 0.65) * ampMod;
                buf[i] = (short)Math.Max(-32000, Math.Min(32000, (sig + lpNoise * 0.08) * env * 7600.0));
            }
            return WrapWav(buf, SampleRate);
        }

        private static byte[] BuildPurr()
        {
            double durationSec = 0.62;
            int n = (int)(SampleRate * durationSec);
            short[] buf = new short[n];
            for (int i = 0; i < n; i++)
            {
                double t = (double)i / SampleRate;
                double u = (double)i / n;
                double env = Math.Pow(Math.Sin(Math.PI * u), 0.7);
                double mod = 0.45 + 0.55 * Math.Sin(2.0 * Math.PI * 25.0 * t);
                double wave = 0.58 * Math.Sin(2.0 * Math.PI * 64.0 * t) +
                              0.28 * Math.Sin(2.0 * Math.PI * 128.0 * t) +
                              0.14 * Math.Sin(2.0 * Math.PI * 192.0 * t);
                buf[i] = (short)(wave * mod * env * 5800.0);
            }
            return WrapWav(buf, SampleRate);
        }

        private static byte[] BuildSigh()
        {
            double durationSec = 0.30;
            int n = (int)(SampleRate * durationSec);
            short[] buf = new short[n];
            double phase = 0.0;
            double lpNoise = 0.0;
            uint seed = 919u;
            for (int i = 0; i < n; i++)
            {
                double u = (double)i / n;
                double f0 = 420.0 - 140.0 * u;
                phase += 2.0 * Math.PI * f0 / SampleRate;
                double voiced = 0.72 * Math.Sin(phase) + 0.28 * Math.Sin(phase * 2.0);
                double rawNoise = NextNoise(ref seed);
                lpNoise = lpNoise * 0.85 + rawNoise * 0.15;
                double env = Math.Sin(Math.PI * u) * (1.0 - 0.35 * u);
                double sig = voiced * 0.55 + lpNoise * 0.32;
                buf[i] = (short)(sig * env * 5200.0);
            }
            return WrapWav(buf, SampleRate);
        }
    }

    internal class SystemStatsHelper
    {
        private ulong prevIdle;
        private ulong prevKernel;
        private ulong prevUser;
        private bool hasBaseline = false;
        private DateTime lastSampleUtc = DateTime.MinValue;

        public int CpuPercent { get; private set; }
        public int RamPercent { get; private set; }

        public SystemStatsHelper()
        {
            CaptureBaseline();
            SampleMemory();
        }

        private void CaptureBaseline()
        {
            NativeMethods.FILETIME id, kn, us;
            if (NativeMethods.GetSystemTimes(out id, out kn, out us))
            {
                prevIdle = id.ToUInt64();
                prevKernel = kn.ToUInt64();
                prevUser = us.ToUInt64();
                hasBaseline = true;
                lastSampleUtc = DateTime.UtcNow;
            }
        }

        private void SampleMemory()
        {
            try
            {
                NativeMethods.MEMORYSTATUSEX mem = new NativeMethods.MEMORYSTATUSEX();
                mem.dwLength = (uint)Marshal.SizeOf(typeof(NativeMethods.MEMORYSTATUSEX));
                if (NativeMethods.GlobalMemoryStatusEx(ref mem))
                {
                    RamPercent = (int)mem.dwMemoryLoad;
                }
            }
            catch { }
        }

        public void SampleIfNeeded(float minIntervalSec)
        {
            DateTime now = DateTime.UtcNow;
            if ((now - lastSampleUtc).TotalSeconds < minIntervalSec) return;
            lastSampleUtc = now;

            NativeMethods.FILETIME id, kn, us;
            if (NativeMethods.GetSystemTimes(out id, out kn, out us))
            {
                ulong curIdle = id.ToUInt64();
                ulong curKernel = kn.ToUInt64();
                ulong curUser = us.ToUInt64();

                if (hasBaseline)
                {
                    ulong idleDiff = (curIdle >= prevIdle) ? (curIdle - prevIdle) : 0;
                    ulong kernDiff = (curKernel >= prevKernel) ? (curKernel - prevKernel) : 0;
                    ulong userDiff = (curUser >= prevUser) ? (curUser - prevUser) : 0;
                    ulong total = kernDiff + userDiff; // kernelTime already includes idleTime
                    ulong busy = (total >= idleDiff) ? (total - idleDiff) : 0;
                    if (total > 0)
                    {
                        double pct = 100.0 * busy / total;
                        if (pct < 0.0) pct = 0.0;
                        if (pct > 100.0) pct = 100.0;
                        CpuPercent = (int)Math.Round(pct);
                    }
                }
                prevIdle = curIdle;
                prevKernel = curKernel;
                prevUser = curUser;
                hasBaseline = true;
            }

            SampleMemory();
        }
    }

    internal class AiSettingsForm : Form
    {
        private readonly CatSettings settings;
        private readonly CheckBox chkAiEnabled;
        private readonly CheckBox chkVoiceInput;
        private readonly CheckBox chkSpeakReplies;
        private readonly CheckBox chkShowKeys;
        private readonly TextBox txtGeminiKey;
        private readonly TextBox txtGeminiModel;
        private readonly TextBox txtGroqKey;
        private readonly TextBox txtGroqModel;
        private readonly TextBox txtGroqSttModel;
        private readonly TextBox txtOpenRouterKey;
        private readonly TextBox txtOpenRouterModel;

        public AiSettingsForm(CatSettings catSettings)
        {
            settings = catSettings;
            Text = "Minky AI Settings";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            TopMost = true;
            ClientSize = new Size(460, 448);
            Font = new Font("Segoe UI", 9f, FontStyle.Regular);
            BackColor = Color.FromArgb(255, 252, 247);

            int y = 14;
            chkAiEnabled = new CheckBox();
            chkAiEnabled.Text = "Enable Minky AI";
            chkAiEnabled.Location = new Point(18, y);
            chkAiEnabled.AutoSize = true;
            chkAiEnabled.Checked = settings.AiEnabled;
            Controls.Add(chkAiEnabled);
            y += 24;

            chkVoiceInput = new CheckBox();
            chkVoiceInput.Text = "Voice Questions after \"Hey Minky\" / Alt+M";
            chkVoiceInput.Location = new Point(18, y);
            chkVoiceInput.AutoSize = true;
            chkVoiceInput.Checked = settings.AiVoiceQuestionEnabled;
            Controls.Add(chkVoiceInput);
            y += 24;

            chkSpeakReplies = new CheckBox();
            chkSpeakReplies.Text = "Speak AI Replies";
            chkSpeakReplies.Location = new Point(18, y);
            chkSpeakReplies.AutoSize = true;
            chkSpeakReplies.Checked = settings.AiSpeakReplies;
            Controls.Add(chkSpeakReplies);

            chkShowKeys = new CheckBox();
            chkShowKeys.Text = "Show keys";
            chkShowKeys.Location = new Point(352, y);
            chkShowKeys.AutoSize = true;
            chkShowKeys.CheckedChanged += delegate
            {
                bool mask = !chkShowKeys.Checked;
                txtGeminiKey.UseSystemPasswordChar = mask;
                txtGroqKey.UseSystemPasswordChar = mask;
                txtOpenRouterKey.UseSystemPasswordChar = mask;
            };
            Controls.Add(chkShowKeys);
            y += 30;

            txtGeminiKey = AddRow("Gemini API Key:", settings.GeminiApiKey, true, ref y);
            txtGeminiModel = AddRow("Gemini Model:", settings.GeminiModel, false, ref y);
            y += 6;
            txtGroqKey = AddRow("Groq API Key:", settings.GroqApiKey, true, ref y);
            txtGroqModel = AddRow("Groq Model:", settings.GroqModel, false, ref y);
            txtGroqSttModel = AddRow("Groq STT Model:", settings.GroqSttModel, false, ref y);
            y += 6;
            txtOpenRouterKey = AddRow("OpenRouter API Key:", settings.OpenRouterApiKey, true, ref y);
            txtOpenRouterModel = AddRow("OpenRouter Model:", settings.OpenRouterModel, false, ref y);
            y += 8;

            Label note = new Label();
            note.Text = "Keys are saved locally in %APPDATA%\\MinkyCat\\settings.ini (never uploaded to GitHub). Free-tier APIs may log prompts - avoid entering passwords or private files.";
            note.Location = new Point(18, y);
            note.Size = new Size(424, 40);
            note.ForeColor = Color.FromArgb(110, 86, 68);
            note.Font = new Font("Segoe UI", 8f, FontStyle.Regular);
            Controls.Add(note);
            y += 46;

            Button btnClear = new Button();
            btnClear.Text = "Clear Keys";
            btnClear.Location = new Point(18, y);
            btnClear.Size = new Size(92, 30);
            btnClear.Click += delegate
            {
                txtGeminiKey.Text = "";
                txtGroqKey.Text = "";
                txtOpenRouterKey.Text = "";
            };
            Controls.Add(btnClear);

            Button btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(256, y);
            btnCancel.Size = new Size(88, 30);
            Controls.Add(btnCancel);

            Button btnSave = new Button();
            btnSave.Text = "Save";
            btnSave.Location = new Point(354, y);
            btnSave.Size = new Size(88, 30);
            btnSave.Click += OnSaveClick;
            Controls.Add(btnSave);

            AcceptButton = btnSave;
            CancelButton = btnCancel;
        }

        private TextBox AddRow(string labelText, string value, bool isPassword, ref int y)
        {
            Label lbl = new Label();
            lbl.Text = labelText;
            lbl.Location = new Point(18, y + 3);
            lbl.Size = new Size(128, 20);
            Controls.Add(lbl);

            TextBox tb = new TextBox();
            tb.Location = new Point(150, y);
            tb.Size = new Size(292, 24);
            tb.Text = value ?? "";
            tb.UseSystemPasswordChar = isPassword;
            Controls.Add(tb);

            y += 30;
            return tb;
        }

        private void OnSaveClick(object sender, EventArgs e)
        {
            settings.AiEnabled = chkAiEnabled.Checked;
            settings.AiVoiceQuestionEnabled = chkVoiceInput.Checked;
            settings.AiSpeakReplies = chkSpeakReplies.Checked;
            settings.GeminiApiKey = txtGeminiKey.Text.Trim();
            settings.GeminiModel = string.IsNullOrEmpty(txtGeminiModel.Text.Trim()) ? "gemini-3.5-flash-lite" : txtGeminiModel.Text.Trim();
            settings.GroqApiKey = txtGroqKey.Text.Trim();
            settings.GroqModel = string.IsNullOrEmpty(txtGroqModel.Text.Trim()) ? "openai/gpt-oss-20b" : txtGroqModel.Text.Trim();
            settings.GroqSttModel = string.IsNullOrEmpty(txtGroqSttModel.Text.Trim()) ? "whisper-large-v3-turbo" : txtGroqSttModel.Text.Trim();
            settings.OpenRouterApiKey = txtOpenRouterKey.Text.Trim();
            settings.OpenRouterModel = string.IsNullOrEmpty(txtOpenRouterModel.Text.Trim()) ? "openrouter/free" : txtOpenRouterModel.Text.Trim();
            settings.Save();
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    internal class AiResponse
    {
        public string Reply = "";
        public string Detail = "";
        public string Heard = "";
        public string Lang = "";
        public string Action = "none";
        public string Source = "";
        public bool Ok = true;
    }

    internal class AiTurn
    {
        public string Role;
        public string Text;
        public AiTurn(string role, string text)
        {
            Role = role;
            Text = text;
        }
    }

    internal static class LocalCommandMatcher
    {
        public static string Normalize(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return "";
            StringBuilder sb = new StringBuilder(raw.Length);
            bool prevSpace = true;
            for (int i = 0; i < raw.Length; i++)
            {
                char ch = char.ToLowerInvariant(raw[i]);
                if (char.IsLetterOrDigit(ch))
                {
                    sb.Append(ch);
                    prevSpace = false;
                }
                else if (char.IsWhiteSpace(ch) && !prevSpace)
                {
                    sb.Append(' ');
                    prevSpace = true;
                }
            }
            return sb.ToString().Trim();
        }

        private static bool ContainsWordOrPhrase(string norm, string phrase)
        {
            if (norm == phrase) return true;
            if (norm.StartsWith(phrase + " ")) return true;
            if (norm.EndsWith(" " + phrase)) return true;
            if (norm.IndexOf(" " + phrase + " ", StringComparison.Ordinal) >= 0) return true;
            return false;
        }

        public static bool ShouldWantLongText(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return false;
            string n = Normalize(raw);
            if (n.Length > 75) return true;
            return ContainsWordOrPhrase(n, "explain") ||
                   ContainsWordOrPhrase(n, "how does") ||
                   ContainsWordOrPhrase(n, "why does") ||
                   ContainsWordOrPhrase(n, "in detail") ||
                   ContainsWordOrPhrase(n, "step by step") ||
                   ContainsWordOrPhrase(n, "difference between");
        }

        public static AiResponse TryMatch(string rawInput, int cpuPct, int ramPct)
        {
            string n = Normalize(rawInput);
            if (n.Length == 0) return null;

            AiResponse r = new AiResponse();
            r.Source = "local";

            // Memory & voice controls
            if (ContainsWordOrPhrase(n, "clear chat") || ContainsWordOrPhrase(n, "forget chat") || ContainsWordOrPhrase(n, "reset chat"))
            {
                r.Reply = "Okay, I cleared our chat memory.";
                r.Action = "clear_chat";
                return r;
            }
            if (ContainsWordOrPhrase(n, "be quiet") || ContainsWordOrPhrase(n, "stop talking") || ContainsWordOrPhrase(n, "mute"))
            {
                r.Reply = "Okay, staying quiet now.";
                r.Action = "mute";
                return r;
            }
            if (ContainsWordOrPhrase(n, "unmute") || ContainsWordOrPhrase(n, "speak again"))
            {
                r.Reply = "Voice replies are back on!";
                r.Action = "unmute";
                return r;
            }

            // System stats
            if (ContainsWordOrPhrase(n, "cpu") || ContainsWordOrPhrase(n, "ram") ||
                ContainsWordOrPhrase(n, "memory") || ContainsWordOrPhrase(n, "pc stats") ||
                ContainsWordOrPhrase(n, "usage"))
            {
                r.Reply = string.Format("CPU is at {0} percent and RAM is {1} percent.", cpuPct, ramPct);
                r.Action = "stats";
                return r;
            }

            // Time & date
            if (ContainsWordOrPhrase(n, "what day") || ContainsWordOrPhrase(n, "date"))
            {
                r.Reply = "Today is " + DateTime.Now.ToString("dddd, MMMM d", CultureInfo.CurrentCulture) + ".";
                r.Action = "none";
                return r;
            }
            if (ContainsWordOrPhrase(n, "what time") || ContainsWordOrPhrase(n, "time") || ContainsWordOrPhrase(n, "clock"))
            {
                r.Reply = "It is " + DateTime.Now.ToString("h:mm tt", CultureInfo.CurrentCulture) + ".";
                r.Action = "none";
                return r;
            }

            // Cat actions
            if (ContainsWordOrPhrase(n, "steal cursor") || ContainsWordOrPhrase(n, "grab cursor") || ContainsWordOrPhrase(n, "take my cursor"))
            {
                r.Reply = "Catch me if you can!";
                r.Action = "steal_cursor";
                return r;
            }
            if (ContainsWordOrPhrase(n, "tidy icons") || ContainsWordOrPhrase(n, "reset icons") || ContainsWordOrPhrase(n, "clean icons"))
            {
                r.Reply = "Putting those icons back neatly.";
                r.Action = "tidy_icons";
                return r;
            }
            if (ContainsWordOrPhrase(n, "parkour"))
            {
                r.Reply = "Parkour time!";
                r.Action = "parkour";
                return r;
            }
            if (ContainsWordOrPhrase(n, "zoomies") || ContainsWordOrPhrase(n, "run fast"))
            {
                r.Reply = "Zoomies activated!";
                r.Action = "zoomies";
                return r;
            }
            if (ContainsWordOrPhrase(n, "tab edge") || ContainsWordOrPhrase(n, "hang"))
            {
                r.Reply = "Hanging onto the edge!";
                r.Action = "hang";
                return r;
            }
            if (ContainsWordOrPhrase(n, "portal"))
            {
                r.Reply = "See you on the other side!";
                r.Action = "portal";
                return r;
            }
            if (ContainsWordOrPhrase(n, "yarn"))
            {
                r.Reply = "Ooh, yarn ball!";
                r.Action = "yarn";
                return r;
            }
            if (ContainsWordOrPhrase(n, "fish") || ContainsWordOrPhrase(n, "treat"))
            {
                r.Reply = "Yum, fish treat!";
                r.Action = "fish";
                return r;
            }
            if (ContainsWordOrPhrase(n, "laser"))
            {
                r.Reply = "Red dot spotted!";
                r.Action = "laser";
                return r;
            }
            if (ContainsWordOrPhrase(n, "nap") || ContainsWordOrPhrase(n, "sleep"))
            {
                r.Reply = "Time for a cozy nap.";
                r.Action = "nap";
                return r;
            }
            if (n == "hi" || n == "hello" || n == "hey" || n == "wave" || n == "hi minky" || n == "hey minky" || n == "hello minky" || n == "minky")
            {
                r.Reply = "Hi there!";
                r.Action = "wave";
                return r;
            }

            return null;
        }
    }

    internal class AiRouter
    {
        private const int MaxTurns = 6;
        private const int HttpTimeoutMs = 12000;
        private static readonly HashSet<string> ValidActions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "none", "wave", "nap", "zoomies", "parkour", "steal_cursor",
            "hang", "portal", "tidy_icons", "stats", "yarn", "fish", "laser"
        };

        private readonly List<AiTurn> history = new List<AiTurn>();
        private readonly object histLock = new object();

        public string LastAiProvider = "none";
        public long LastAiLatencyMs = 0;

        public void ClearHistory()
        {
            lock (histLock)
            {
                history.Clear();
            }
        }

        private List<AiTurn> GetHistorySnapshot()
        {
            lock (histLock)
            {
                return new List<AiTurn>(history);
            }
        }

        private void RecordTurn(string userText, string assistantReply)
        {
            if (string.IsNullOrEmpty(userText) || string.IsNullOrEmpty(assistantReply)) return;
            lock (histLock)
            {
                history.Add(new AiTurn("user", userText));
                history.Add(new AiTurn("assistant", assistantReply));
                while (history.Count > MaxTurns * 2)
                {
                    history.RemoveAt(0);
                }
            }
        }

        private static string BuildSystemPrompt(bool wantLongText, bool isAudio)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("You are Minky, a witty orange desktop cat living on the user's Windows PC. ");
            sb.Append("Reply in ONE short, natural spoken sentence (under 20 words), plain text only, no markdown or emojis. ");
            sb.Append("IMPORTANT: If the user speaks or writes Hindi OR Hinglish (e.g. 'kaise ho', 'kya hai', 'hindi mein bolo'), always write \"reply\" strictly in Devanagari Hindi script (never Romanized Hinglish) and set \"lang\":\"hi-IN\"; otherwise reply in English and set \"lang\":\"en-IN\". ");
            if (isAudio)
            {
                sb.Append("Transcribe what the user asked into \"heard\". ");
                sb.Append("Respond as JSON: {\"heard\":\"...\",\"reply\":\"...\",\"lang\":\"en-IN\",\"action\":\"none\"} ");
            }
            else if (wantLongText)
            {
                sb.Append("Include a concise plain-text \"detail\" field (up to 4-6 short sentences, no markdown) alongside the short 1-sentence \"reply\". ");
                sb.Append("Respond as JSON: {\"reply\":\"...\",\"detail\":\"...\",\"lang\":\"en-IN\",\"action\":\"none\"} ");
            }
            else
            {
                sb.Append("Respond as JSON: {\"reply\":\"...\",\"lang\":\"en-IN\",\"action\":\"none\"} ");
            }
            sb.Append("where action may be none, wave, nap, zoomies, parkour, steal_cursor, hang, tidy_icons, stats, yarn, fish, or laser.");
            return sb.ToString();
        }

        public static string CleanPlainText(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            string t = s.Replace("*", "").Replace("`", "").Replace("#", "").Replace("\r", " ").Replace("\n", " ").Trim();
            while (t.Contains("  ")) t = t.Replace("  ", " ");
            return t;
        }

        private static string StripCodeFences(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return "";
            string t = raw.Trim();
            if (t.StartsWith("```"))
            {
                int nl = t.IndexOf('\n');
                if (nl >= 0) t = t.Substring(nl + 1);
                else t = t.Substring(3);
                int end = t.LastIndexOf("```", StringComparison.Ordinal);
                if (end >= 0) t = t.Substring(0, end);
            }
            return t.Trim();
        }

        private static AiResponse ParseModelJson(string rawText, string provider)
        {
            AiResponse res = new AiResponse();
            res.Source = provider;
            res.Ok = true;
            string cleaned = StripCodeFences(rawText);
            if (string.IsNullOrEmpty(cleaned))
            {
                res.Ok = false;
                return res;
            }

            try
            {
                JavaScriptSerializer jss = new JavaScriptSerializer();
                object obj = jss.DeserializeObject(cleaned);
                Dictionary<string, object> dict = obj as Dictionary<string, object>;
                if (dict != null)
                {
                    string reply = GetDictString(dict, "reply");
                    string detail = GetDictString(dict, "detail");
                    string heard = GetDictString(dict, "heard");
                    string lang = GetDictString(dict, "lang");
                    string act = GetDictString(dict, "action");
                    if (!string.IsNullOrEmpty(reply))
                    {
                        res.Reply = CleanPlainText(reply);
                        res.Detail = string.IsNullOrEmpty(detail) ? "" : detail.Replace("*", "").Replace("`", "").Replace("#", "").Trim();
                        res.Heard = CleanPlainText(heard);
                        res.Lang = string.IsNullOrEmpty(lang) ? "" : lang.Trim();
                        if (!string.IsNullOrEmpty(act) && ValidActions.Contains(act.Trim()))
                            res.Action = act.Trim().ToLowerInvariant();
                        else
                            res.Action = "none";
                        return res;
                    }
                }
            }
            catch { }

            // Graceful plain-text fallback if model ignored JSON format
            res.Reply = CleanPlainText(cleaned);
            if (res.Reply.Length > 180)
            {
                res.Detail = res.Reply;
                res.Reply = res.Reply.Substring(0, 177) + "...";
            }
            res.Action = "none";
            return res;
        }

        private static string GetDictString(Dictionary<string, object> dict, string key)
        {
            if (dict == null) return "";
            object v;
            if (dict.TryGetValue(key, out v) && v != null) return v.ToString();
            return "";
        }

        public void AskTextAsync(CatSettings settings, string prompt, bool wantLongText, int cpuPct, int ramPct, Action<AiResponse> callback)
        {
            string q = (prompt ?? "").Trim();
            string gKey = (settings.GeminiApiKey ?? "").Trim();
            string gModel = string.IsNullOrEmpty((settings.GeminiModel ?? "").Trim()) ? "gemini-3.5-flash-lite" : settings.GeminiModel.Trim();
            string qKey = (settings.GroqApiKey ?? "").Trim();
            string qModel = string.IsNullOrEmpty((settings.GroqModel ?? "").Trim()) ? "openai/gpt-oss-20b" : settings.GroqModel.Trim();
            string oKey = (settings.OpenRouterApiKey ?? "").Trim();
            string oModel = string.IsNullOrEmpty((settings.OpenRouterModel ?? "").Trim()) ? "openrouter/free" : settings.OpenRouterModel.Trim();

            ThreadPool.QueueUserWorkItem(delegate
            {
                AiResponse ans = AskTextBlocking(q, wantLongText, gKey, gModel, qKey, qModel, oKey, oModel);
                if (callback != null) callback(ans);
            });
        }

        public void AskAudioAsync(CatSettings settings, byte[] wavBytes, int cpuPct, int ramPct, Action<AiResponse> callback)
        {
            string gKey = (settings.GeminiApiKey ?? "").Trim();
            string gModel = string.IsNullOrEmpty((settings.GeminiModel ?? "").Trim()) ? "gemini-3.5-flash-lite" : settings.GeminiModel.Trim();
            string qKey = (settings.GroqApiKey ?? "").Trim();
            string qModel = string.IsNullOrEmpty((settings.GroqModel ?? "").Trim()) ? "openai/gpt-oss-20b" : settings.GroqModel.Trim();
            string qStt = string.IsNullOrEmpty((settings.GroqSttModel ?? "").Trim()) ? "whisper-large-v3-turbo" : settings.GroqSttModel.Trim();
            string oKey = (settings.OpenRouterApiKey ?? "").Trim();
            string oModel = string.IsNullOrEmpty((settings.OpenRouterModel ?? "").Trim()) ? "openrouter/free" : settings.OpenRouterModel.Trim();

            ThreadPool.QueueUserWorkItem(delegate
            {
                Stopwatch sw = Stopwatch.StartNew();
                bool sawRateLimit = false;
                bool anyKey = gKey.Length > 0 || qKey.Length > 0 || oKey.Length > 0;
                if (!anyKey)
                {
                    LastAiProvider = "none";
                    LastAiLatencyMs = 0;
                    if (callback != null)
                        callback(MakeError("Add a free API key in AI Settings!"));
                    return;
                }

                // Primary: direct WAV inlineData to Gemini (saves a separate STT call!)
                if (gKey.Length > 0 && wavBytes != null && wavBytes.Length > 0)
                {
                    int status;
                    AiResponse gAns = CallGeminiAudio(gKey, gModel, wavBytes, out status);
                    if (gAns != null && gAns.Ok && !string.IsNullOrEmpty(gAns.Reply))
                    {
                        sw.Stop();
                        LastAiProvider = "gemini-audio";
                        LastAiLatencyMs = sw.ElapsedMilliseconds;
                        // Check if local command matches what Gemini heard!
                        if (!string.IsNullOrEmpty(gAns.Heard))
                        {
                            AiResponse loc = LocalCommandMatcher.TryMatch(gAns.Heard, cpuPct, ramPct);
                            if (loc != null)
                            {
                                loc.Heard = gAns.Heard;
                                if (callback != null) callback(loc);
                                return;
                            }
                            RecordTurn(gAns.Heard, gAns.Reply);
                        }
                        if (callback != null) callback(gAns);
                        return;
                    }
                    if (status == 429) sawRateLimit = true;
                }

                // Fallback: Groq Whisper STT -> LocalCommandMatcher -> Groq/OpenRouter text
                if (qKey.Length > 0 && wavBytes != null && wavBytes.Length > 0)
                {
                    int sttStatus;
                    string transcript = CallGroqTranscribe(qKey, qStt, wavBytes, out sttStatus);
                    if (!string.IsNullOrEmpty(transcript))
                    {
                        AiResponse local = LocalCommandMatcher.TryMatch(transcript, cpuPct, ramPct);
                        if (local != null)
                        {
                            sw.Stop();
                            LastAiProvider = "groq-stt+local";
                            LastAiLatencyMs = sw.ElapsedMilliseconds;
                            local.Heard = transcript;
                            if (callback != null) callback(local);
                            return;
                        }
                        AiResponse txtAns = AskTextBlocking(transcript, false, "", gModel, qKey, qModel, oKey, oModel);
                        txtAns.Heard = transcript;
                        if (callback != null) callback(txtAns);
                        return;
                    }
                    if (sttStatus == 429) sawRateLimit = true;
                }

                sw.Stop();
                LastAiProvider = "error";
                LastAiLatencyMs = sw.ElapsedMilliseconds;
                if (callback != null)
                    callback(MakeError(sawRateLimit ? "Rate limited right now, try in a bit." : "Could not reach AI right now."));
            });
        }

        private AiResponse AskTextBlocking(string prompt, bool wantLongText, string gKey, string gModel, string qKey, string qModel, string oKey, string oModel)
        {
            if (gKey.Length == 0 && qKey.Length == 0 && oKey.Length == 0)
            {
                LastAiProvider = "none";
                LastAiLatencyMs = 0;
                return MakeError("Add a free API key in AI Settings!");
            }

            Stopwatch sw = Stopwatch.StartNew();
            bool sawRateLimit = false;
            List<AiTurn> snap = GetHistorySnapshot();

            // 1. Gemini
            if (gKey.Length > 0)
            {
                int status;
                AiResponse res = CallGeminiText(gKey, gModel, prompt, snap, wantLongText, out status);
                if (res != null && res.Ok && !string.IsNullOrEmpty(res.Reply))
                {
                    sw.Stop();
                    LastAiProvider = "gemini";
                    LastAiLatencyMs = sw.ElapsedMilliseconds;
                    RecordTurn(prompt, res.Reply);
                    return res;
                }
                if (status == 429) sawRateLimit = true;
            }

            // 2. Groq
            if (qKey.Length > 0)
            {
                int status;
                AiResponse res = CallOpenAiCompat(
                    "https://api.groq.com/openai/v1/chat/completions",
                    qKey, qModel, prompt, snap, wantLongText, false, "groq", out status);
                if (res != null && res.Ok && !string.IsNullOrEmpty(res.Reply))
                {
                    sw.Stop();
                    LastAiProvider = "groq";
                    LastAiLatencyMs = sw.ElapsedMilliseconds;
                    RecordTurn(prompt, res.Reply);
                    return res;
                }
                if (status == 429) sawRateLimit = true;
            }

            // 3. OpenRouter
            if (oKey.Length > 0)
            {
                int status;
                AiResponse res = CallOpenAiCompat(
                    "https://openrouter.ai/api/v1/chat/completions",
                    oKey, oModel, prompt, snap, wantLongText, true, "openrouter", out status);
                if (res != null && res.Ok && !string.IsNullOrEmpty(res.Reply))
                {
                    sw.Stop();
                    LastAiProvider = "openrouter";
                    LastAiLatencyMs = sw.ElapsedMilliseconds;
                    RecordTurn(prompt, res.Reply);
                    return res;
                }
                if (status == 429) sawRateLimit = true;
            }

            sw.Stop();
            LastAiProvider = "error";
            LastAiLatencyMs = sw.ElapsedMilliseconds;
            return MakeError(sawRateLimit ? "Rate limited right now, try in a bit." : "Could not reach AI right now.");
        }

        private static AiResponse MakeError(string msg)
        {
            AiResponse r = new AiResponse();
            r.Ok = false;
            r.Source = "error";
            r.Reply = msg;
            r.Action = "none";
            return r;
        }

        private AiResponse CallGeminiText(string apiKey, string model, string prompt, List<AiTurn> snap, bool wantLongText, out int httpStatus)
        {
            httpStatus = 0;
            string sys = BuildSystemPrompt(wantLongText, false);
            ArrayList contents = new ArrayList();
            for (int i = 0; i < snap.Count; i++)
            {
                Dictionary<string, object> p = new Dictionary<string, object>();
                p["text"] = snap[i].Text;
                Dictionary<string, object> c = new Dictionary<string, object>();
                c["role"] = (snap[i].Role == "assistant") ? "model" : "user";
                c["parts"] = new object[] { p };
                contents.Add(c);
            }
            Dictionary<string, object> uPart = new Dictionary<string, object>();
            uPart["text"] = prompt;
            Dictionary<string, object> uTurn = new Dictionary<string, object>();
            uTurn["role"] = "user";
            uTurn["parts"] = new object[] { uPart };
            contents.Add(uTurn);

            return SendGeminiRequest(apiKey, model, sys, contents, wantLongText ? 360 : 120, true, out httpStatus);
        }

        private AiResponse CallGeminiAudio(string apiKey, string model, byte[] wavBytes, out int httpStatus)
        {
            httpStatus = 0;
            string sys = BuildSystemPrompt(false, true);
            Dictionary<string, object> txtPart = new Dictionary<string, object>();
            txtPart["text"] = "Listen to the user's question in this audio and respond as Minky in JSON.";
            Dictionary<string, object> inlineData = new Dictionary<string, object>();
            inlineData["mimeType"] = "audio/wav";
            inlineData["data"] = Convert.ToBase64String(wavBytes);
            Dictionary<string, object> audPart = new Dictionary<string, object>();
            audPart["inlineData"] = inlineData;

            Dictionary<string, object> uTurn = new Dictionary<string, object>();
            uTurn["role"] = "user";
            uTurn["parts"] = new object[] { txtPart, audPart };

            ArrayList contents = new ArrayList();
            contents.Add(uTurn);
            return SendGeminiRequest(apiKey, model, sys, contents, 160, true, out httpStatus);
        }

        private AiResponse SendGeminiRequest(string apiKey, string model, string systemText, ArrayList contents, int maxTokens, bool includeThinkingConfig, out int httpStatus)
        {
            httpStatus = 0;
            string url = "https://generativelanguage.googleapis.com/v1beta/models/" + Uri.EscapeDataString(model) + ":generateContent";

            Dictionary<string, object> sysPart = new Dictionary<string, object>();
            sysPart["text"] = systemText;
            Dictionary<string, object> sysInst = new Dictionary<string, object>();
            sysInst["parts"] = new object[] { sysPart };

            Dictionary<string, object> genCfg = new Dictionary<string, object>();
            genCfg["maxOutputTokens"] = maxTokens;
            if (includeThinkingConfig)
            {
                Dictionary<string, object> tc = new Dictionary<string, object>();
                tc["thinkingLevel"] = "minimal";
                tc["includeThoughts"] = false;
                genCfg["thinkingConfig"] = tc;
            }

            Dictionary<string, object> payload = new Dictionary<string, object>();
            payload["systemInstruction"] = sysInst;
            payload["contents"] = contents;
            payload["generationConfig"] = genCfg;

            JavaScriptSerializer jss = new JavaScriptSerializer();
            jss.MaxJsonLength = 8 * 1024 * 1024;
            string bodyJson = jss.Serialize(payload);
            Dictionary<string, string> headers = new Dictionary<string, string>();
            headers["x-goog-api-key"] = apiKey;

            string respBody;
            int code = HttpPostJson(url, bodyJson, headers, out respBody);
            httpStatus = code;

            // If an older Gemini model rejects thinkingConfig/thinkingLevel with HTTP 400, retry once without it
            if (code == 400 && includeThinkingConfig && !string.IsNullOrEmpty(respBody) &&
                (respBody.IndexOf("thinkingConfig", StringComparison.OrdinalIgnoreCase) >= 0 ||
                 respBody.IndexOf("thinkingLevel", StringComparison.OrdinalIgnoreCase) >= 0))
            {
                return SendGeminiRequest(apiKey, model, systemText, contents, maxTokens, false, out httpStatus);
            }

            if (code < 200 || code >= 300 || string.IsNullOrEmpty(respBody)) return null;
            string outText = ExtractGeminiText(jss, respBody);
            if (string.IsNullOrEmpty(outText)) return null;
            return ParseModelJson(outText, "gemini");
        }

        private static string ExtractGeminiText(JavaScriptSerializer jss, string respJson)
        {
            try
            {
                Dictionary<string, object> root = jss.DeserializeObject(respJson) as Dictionary<string, object>;
                if (root == null) return "";
                object candsObj;
                if (!root.TryGetValue("candidates", out candsObj)) return "";
                object[] cands = AsObjectArray(candsObj);
                if (cands == null || cands.Length == 0) return "";
                Dictionary<string, object> c0 = cands[0] as Dictionary<string, object>;
                if (c0 == null) return "";
                object contentObj;
                if (!c0.TryGetValue("content", out contentObj)) return "";
                Dictionary<string, object> content = contentObj as Dictionary<string, object>;
                if (content == null) return "";
                object partsObj;
                if (!content.TryGetValue("parts", out partsObj)) return "";
                object[] parts = AsObjectArray(partsObj);
                if (parts == null) return "";

                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < parts.Length; i++)
                {
                    Dictionary<string, object> part = parts[i] as Dictionary<string, object>;
                    if (part == null) continue;
                    object thObj;
                    if (part.TryGetValue("thought", out thObj) && thObj is bool && (bool)thObj)
                        continue;
                    object tObj;
                    if (part.TryGetValue("text", out tObj) && tObj != null)
                        sb.Append(tObj.ToString());
                }
                return sb.ToString();
            }
            catch { return ""; }
        }

        private AiResponse CallOpenAiCompat(string url, string apiKey, string model, string prompt, List<AiTurn> snap, bool wantLongText, bool isOpenRouter, string providerName, out int httpStatus)
        {
            httpStatus = 0;
            ArrayList msgs = new ArrayList();
            Dictionary<string, object> sysMsg = new Dictionary<string, object>();
            sysMsg["role"] = "system";
            sysMsg["content"] = BuildSystemPrompt(wantLongText, false);
            msgs.Add(sysMsg);

            for (int i = 0; i < snap.Count; i++)
            {
                Dictionary<string, object> m = new Dictionary<string, object>();
                m["role"] = snap[i].Role;
                m["content"] = snap[i].Text;
                msgs.Add(m);
            }
            Dictionary<string, object> uMsg = new Dictionary<string, object>();
            uMsg["role"] = "user";
            uMsg["content"] = prompt;
            msgs.Add(uMsg);

            Dictionary<string, object> payload = new Dictionary<string, object>();
            payload["model"] = model;
            payload["messages"] = msgs;
            payload["max_tokens"] = wantLongText ? 360 : 120;

            JavaScriptSerializer jss = new JavaScriptSerializer();
            string bodyJson = jss.Serialize(payload);
            Dictionary<string, string> headers = new Dictionary<string, string>();
            headers["Authorization"] = "Bearer " + apiKey;
            if (isOpenRouter)
            {
                headers["HTTP-Referer"] = "https://github.com/ajay46639/desktop-cat";
                headers["X-Title"] = "Minky Desktop Cat";
            }

            string respBody;
            int code = HttpPostJson(url, bodyJson, headers, out respBody);
            httpStatus = code;
            if (code < 200 || code >= 300 || string.IsNullOrEmpty(respBody)) return null;

            string outText = ExtractOpenAiText(jss, respBody);
            if (string.IsNullOrEmpty(outText)) return null;
            return ParseModelJson(outText, providerName);
        }

        private static string ExtractOpenAiText(JavaScriptSerializer jss, string respJson)
        {
            try
            {
                Dictionary<string, object> root = jss.DeserializeObject(respJson) as Dictionary<string, object>;
                if (root == null) return "";
                object choicesObj;
                if (!root.TryGetValue("choices", out choicesObj)) return "";
                object[] choices = AsObjectArray(choicesObj);
                if (choices == null || choices.Length == 0) return "";
                Dictionary<string, object> ch0 = choices[0] as Dictionary<string, object>;
                if (ch0 == null) return "";
                object msgObj;
                if (!ch0.TryGetValue("message", out msgObj)) return "";
                Dictionary<string, object> msg = msgObj as Dictionary<string, object>;
                if (msg == null) return "";
                return GetDictString(msg, "content");
            }
            catch { return ""; }
        }

        private static string CallGroqTranscribe(string apiKey, string sttModel, byte[] wavBytes, out int httpStatus)
        {
            httpStatus = 0;
            try
            {
                string boundary = "----MinkyBoundary" + DateTime.UtcNow.Ticks.ToString("x", CultureInfo.InvariantCulture);
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create("https://api.groq.com/openai/v1/audio/transcriptions");
                req.Method = "POST";
                req.Timeout = HttpTimeoutMs;
                req.ReadWriteTimeout = HttpTimeoutMs;
                req.ContentType = "multipart/form-data; boundary=" + boundary;
                req.Headers["Authorization"] = "Bearer " + apiKey;

                using (MemoryStream ms = new MemoryStream())
                {
                    WriteMultipartText(ms, boundary, "model", sttModel);
                    WriteMultipartFile(ms, boundary, "file", "question.wav", "audio/wav", wavBytes);
                    byte[] trailer = Encoding.ASCII.GetBytes("--" + boundary + "--\r\n");
                    ms.Write(trailer, 0, trailer.Length);
                    byte[] body = ms.ToArray();
                    req.ContentLength = body.Length;
                    using (Stream rs = req.GetRequestStream())
                        rs.Write(body, 0, body.Length);
                }

                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                {
                    httpStatus = (int)resp.StatusCode;
                    using (StreamReader sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                    {
                        string text = sr.ReadToEnd();
                        JavaScriptSerializer jss = new JavaScriptSerializer();
                        Dictionary<string, object> root = jss.DeserializeObject(text) as Dictionary<string, object>;
                        return CleanPlainText(GetDictString(root, "text"));
                    }
                }
            }
            catch (WebException wex)
            {
                HttpWebResponse er = wex.Response as HttpWebResponse;
                if (er != null) httpStatus = (int)er.StatusCode;
                return "";
            }
            catch { return ""; }
        }

        private static void WriteMultipartText(Stream ms, string boundary, string name, string value)
        {
            string head = "--" + boundary + "\r\nContent-Disposition: form-data; name=\"" + name + "\"\r\n\r\n" + value + "\r\n";
            byte[] bytes = Encoding.UTF8.GetBytes(head);
            ms.Write(bytes, 0, bytes.Length);
        }

        private static void WriteMultipartFile(Stream ms, string boundary, string name, string filename, string contentType, byte[] data)
        {
            string head = "--" + boundary + "\r\nContent-Disposition: form-data; name=\"" + name + "\"; filename=\"" + filename + "\"\r\nContent-Type: " + contentType + "\r\n\r\n";
            byte[] hBytes = Encoding.UTF8.GetBytes(head);
            ms.Write(hBytes, 0, hBytes.Length);
            ms.Write(data, 0, data.Length);
            byte[] nl = Encoding.ASCII.GetBytes("\r\n");
            ms.Write(nl, 0, nl.Length);
        }

        private static int HttpPostJson(string url, string jsonBody, Dictionary<string, string> headers, out string responseText)
        {
            responseText = "";
            try
            {
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
                req.Method = "POST";
                req.ContentType = "application/json; charset=utf-8";
                req.Timeout = HttpTimeoutMs;
                req.ReadWriteTimeout = HttpTimeoutMs;
                if (headers != null)
                {
                    foreach (KeyValuePair<string, string> kv in headers)
                        req.Headers[kv.Key] = kv.Value;
                }
                byte[] bytes = Encoding.UTF8.GetBytes(jsonBody);
                req.ContentLength = bytes.Length;
                using (Stream rs = req.GetRequestStream())
                    rs.Write(bytes, 0, bytes.Length);

                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                {
                    using (StreamReader sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                        responseText = sr.ReadToEnd();
                    return (int)resp.StatusCode;
                }
            }
            catch (WebException wex)
            {
                HttpWebResponse er = wex.Response as HttpWebResponse;
                if (er != null)
                {
                    try
                    {
                        using (StreamReader sr = new StreamReader(er.GetResponseStream(), Encoding.UTF8))
                            responseText = sr.ReadToEnd();
                    }
                    catch { }
                    return (int)er.StatusCode;
                }
                return 0;
            }
            catch { return 0; }
        }

        private static object[] AsObjectArray(object o)
        {
            object[] arr = o as object[];
            if (arr != null) return arr;
            ArrayList list = o as ArrayList;
            if (list != null) return list.ToArray();
            return null;
        }
    }

    internal class AskMinkyForm : Form
    {
        private readonly Action<string, bool> onSubmit;
        private readonly Action onClear;
        private readonly Action onOpenSettings;
        private readonly Action onCloseCancel;
        private readonly TextBox txtInput;
        private readonly Button btnSend;
        private readonly Button btnClear;
        private readonly Button btnSettings;
        private readonly Button btnClose;
        private readonly TextBox txtDetail;
        private bool isBusy = false;

        public AskMinkyForm(Action<string, bool> submitCallback, Action clearCallback, Action settingsCallback, Action closeCancelCallback)
        {
            onSubmit = submitCallback;
            onClear = clearCallback;
            onOpenSettings = settingsCallback;
            onCloseCancel = closeCancelCallback;

            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            BackColor = Color.FromArgb(255, 250, 242);
            Font = new Font("Segoe UI", 9f, FontStyle.Regular);
            ClientSize = new Size(340, 74);
            KeyPreview = true;
            DoubleBuffered = true;

            Label lblTitle = new Label();
            lblTitle.Text = "Ask Minky\u2026";
            lblTitle.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(164, 86, 30);
            lblTitle.Location = new Point(12, 7);
            lblTitle.AutoSize = true;
            Controls.Add(lblTitle);

            btnClose = new Button();
            btnClose.Text = "\u00D7";
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.ForeColor = Color.FromArgb(128, 86, 54);
            btnClose.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btnClose.Size = new Size(22, 20);
            btnClose.Location = new Point(310, 4);
            btnClose.TabStop = false;
            btnClose.Click += delegate
            {
                if (onCloseCancel != null) onCloseCancel();
                Hide();
            };
            Controls.Add(btnClose);

            btnClear = new Button();
            btnClear.Text = "Clear";
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.FlatAppearance.BorderColor = Color.FromArgb(236, 174, 114);
            btnClear.BackColor = Color.FromArgb(255, 244, 228);
            btnClear.ForeColor = Color.FromArgb(88, 52, 28);
            btnClear.Font = new Font("Segoe UI", 7.5f, FontStyle.Regular);
            btnClear.Size = new Size(42, 20);
            btnClear.Location = new Point(214, 5);
            btnClear.TabStop = false;
            btnClear.Click += delegate
            {
                txtDetail.Visible = false;
                txtDetail.Text = "";
                ClientSize = new Size(340, 74);
                UpdateRoundedRegion();
                if (onClear != null) onClear();
            };
            Controls.Add(btnClear);

            btnSettings = new Button();
            btnSettings.Text = "Keys";
            btnSettings.FlatStyle = FlatStyle.Flat;
            btnSettings.FlatAppearance.BorderColor = Color.FromArgb(236, 174, 114);
            btnSettings.BackColor = Color.FromArgb(255, 244, 228);
            btnSettings.ForeColor = Color.FromArgb(88, 52, 28);
            btnSettings.Font = new Font("Segoe UI", 7.5f, FontStyle.Regular);
            btnSettings.Size = new Size(42, 20);
            btnSettings.Location = new Point(260, 5);
            btnSettings.TabStop = false;
            btnSettings.Click += delegate
            {
                if (onOpenSettings != null) onOpenSettings();
            };
            Controls.Add(btnSettings);

            txtInput = new TextBox();
            txtInput.Location = new Point(12, 32);
            txtInput.Size = new Size(256, 25);
            txtInput.BorderStyle = BorderStyle.FixedSingle;
            txtInput.BackColor = Color.White;
            txtInput.ForeColor = Color.FromArgb(52, 32, 18);
            txtInput.KeyDown += OnInputKeyDown;
            Controls.Add(txtInput);

            btnSend = new Button();
            btnSend.Text = "Send";
            btnSend.FlatStyle = FlatStyle.Flat;
            btnSend.FlatAppearance.BorderColor = Color.FromArgb(236, 138, 56);
            btnSend.BackColor = Color.FromArgb(245, 152, 68);
            btnSend.ForeColor = Color.White;
            btnSend.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            btnSend.Size = new Size(54, 24);
            btnSend.Location = new Point(274, 32);
            btnSend.Click += delegate { SubmitCurrent(); };
            Controls.Add(btnSend);

            txtDetail = new TextBox();
            txtDetail.Location = new Point(12, 64);
            txtDetail.Size = new Size(316, 86);
            txtDetail.Multiline = true;
            txtDetail.ReadOnly = true;
            txtDetail.ScrollBars = ScrollBars.Vertical;
            txtDetail.BorderStyle = BorderStyle.FixedSingle;
            txtDetail.BackColor = Color.FromArgb(255, 253, 248);
            txtDetail.ForeColor = Color.FromArgb(56, 32, 18);
            txtDetail.Font = new Font("Segoe UI", 8.5f, FontStyle.Regular);
            txtDetail.Visible = false;
            Controls.Add(txtDetail);

            UpdateRoundedRegion();
        }

        private void UpdateRoundedRegion()
        {
            using (GraphicsPath path = CreateRoundedPath(new Rectangle(0, 0, Width, Height), 12))
            {
                if (Region != null) Region.Dispose();
                Region = new Region(path);
            }
        }

        private static GraphicsPath CreateRoundedPath(Rectangle r, int radius)
        {
            GraphicsPath p = new GraphicsPath();
            int d = radius * 2;
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = CreateRoundedPath(new Rectangle(1, 1, Width - 3, Height - 3), 12))
            using (Pen bd = new Pen(Color.FromArgb(236, 138, 56), 1.6f))
            {
                e.Graphics.DrawPath(bd, path);
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                if (onCloseCancel != null) onCloseCancel();
                Hide();
                return;
            }
            base.OnKeyDown(e);
        }

        private void OnInputKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                SubmitCurrent();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                if (onCloseCancel != null) onCloseCancel();
                Hide();
            }
        }

        private void SubmitCurrent()
        {
            if (isBusy) return;
            string text = txtInput.Text.Trim();
            if (text.Length == 0) return;
            txtInput.Text = "";
            txtDetail.Visible = false;
            txtDetail.Text = "";
            ClientSize = new Size(340, 74);
            UpdateRoundedRegion();
            if (onSubmit != null) onSubmit(text, true);
        }

        public void SetBusy(bool busy)
        {
            isBusy = busy;
            btnSend.Enabled = !busy;
            btnSend.Text = busy ? "..." : "Send";
        }

        public void ShowDetailText(string detail)
        {
            if (string.IsNullOrEmpty(detail))
            {
                txtDetail.Visible = false;
                ClientSize = new Size(340, 74);
                UpdateRoundedRegion();
                return;
            }
            txtDetail.Text = detail;
            txtDetail.Visible = true;
            ClientSize = new Size(340, 162);
            UpdateRoundedRegion();
        }

        public void PositionNearAndFocus(float catX, float catY, float scale, Rectangle wa)
        {
            int x = (int)Math.Round(catX - Width * 0.5f);
            int y = (int)Math.Round(catY - 76f * scale - Height - 14f);
            if (y < wa.Top + 10)
                y = Math.Min(wa.Bottom - Height - 10, (int)Math.Round(catY + 12f));
            if (x < wa.Left + 10) x = wa.Left + 10;
            if (x > wa.Right - Width - 10) x = wa.Right - Width - 10;
            if (y > wa.Bottom - Height - 10) y = wa.Bottom - Height - 10;
            Location = new Point(x, y);
            Show();
            BringToFront();
            Activate();
            txtInput.Focus();
            txtInput.SelectAll();
        }
    }

    internal class VoiceRecorder : IDisposable
    {
        private const string Alias = "minkyrec";
        private bool isRecording = false;
        private readonly object syncLock = new object();

        public bool IsRecording
        {
            get { lock (syncLock) { return isRecording; } }
        }

        public int LastErrorCode = 0;

        public bool StartRecording()
        {
            lock (syncLock)
            {
                AbortInternal();
                LastErrorCode = 0;
                try
                {
                    // Attempt 1: explicit complete 16kHz 16-bit mono PCM WAVEFORMATEX
                    if (TryOpenAndRecord(true))
                        return true;

                    // Attempt 2: fall back cleanly to Windows default waveaudio format if driver rejected 16kHz PCM on record
                    AbortInternal();
                    if (TryOpenAndRecord(false))
                        return true;

                    AbortInternal();
                    return false;
                }
                catch
                {
                    AbortInternal();
                    return false;
                }
            }
        }

        private bool TryOpenAndRecord(bool explicit16kPcm)
        {
            int rc = NativeMethods.mciSendString("open new type waveaudio alias " + Alias, null, 0, IntPtr.Zero);
            if (rc != 0)
            {
                LastErrorCode = rc;
                return false;
            }
            if (explicit16kPcm)
            {
                // Note: some Windows MCI drivers return rc=282 on bytespersec after auto-computing it;
                // rely on 'record' return code below to decide whether to fall back to default waveaudio format.
                NativeMethods.mciSendString("set " + Alias + " format tag pcm", null, 0, IntPtr.Zero);
                NativeMethods.mciSendString("set " + Alias + " alignment 2", null, 0, IntPtr.Zero);
                NativeMethods.mciSendString("set " + Alias + " bitspersample 16", null, 0, IntPtr.Zero);
                NativeMethods.mciSendString("set " + Alias + " channels 1", null, 0, IntPtr.Zero);
                NativeMethods.mciSendString("set " + Alias + " samplespersec 16000", null, 0, IntPtr.Zero);
                NativeMethods.mciSendString("set " + Alias + " bytespersec 32000", null, 0, IntPtr.Zero);
            }
            NativeMethods.mciSendString("set " + Alias + " time format ms", null, 0, IntPtr.Zero);
            rc = NativeMethods.mciSendString("record " + Alias, null, 0, IntPtr.Zero);
            if (rc != 0)
            {
                LastErrorCode = rc;
                return false;
            }
            isRecording = true;
            LastErrorCode = 0;
            return true;
        }

        public bool TryGetLevel(out int level)
        {
            level = 0;
            lock (syncLock)
            {
                if (!isRecording) return false;
                try
                {
                    StringBuilder sb = new StringBuilder(64);
                    int rc = NativeMethods.mciSendString("status " + Alias + " level", sb, sb.Capacity, IntPtr.Zero);
                    if (rc != 0) return false;
                    int parsed;
                    if (int.TryParse(sb.ToString().Trim(), out parsed))
                    {
                        level = parsed;
                        return true;
                    }
                }
                catch { }
                return false;
            }
        }

        public bool StopAndSave(string outputPath)
        {
            lock (syncLock)
            {
                if (!isRecording) return false;
                isRecording = false;
                try
                {
                    NativeMethods.mciSendString("stop " + Alias, null, 0, IntPtr.Zero);
                    string saveCmd = "save " + Alias + " \"" + outputPath + "\"";
                    int rc = NativeMethods.mciSendString(saveCmd, null, 0, IntPtr.Zero);
                    NativeMethods.mciSendString("close " + Alias, null, 0, IntPtr.Zero);
                    if (rc != 0 || !File.Exists(outputPath)) return false;
                    FileInfo fi = new FileInfo(outputPath);
                    return fi.Length > 1000;
                }
                catch
                {
                    try { NativeMethods.mciSendString("close " + Alias, null, 0, IntPtr.Zero); } catch { }
                    return false;
                }
            }
        }

        public void Abort()
        {
            lock (syncLock)
            {
                AbortInternal();
            }
        }

        private void AbortInternal()
        {
            try { NativeMethods.mciSendString("stop " + Alias, null, 0, IntPtr.Zero); } catch { }
            try { NativeMethods.mciSendString("close " + Alias, null, 0, IntPtr.Zero); } catch { }
            isRecording = false;
        }

        public void Dispose()
        {
            Abort();
        }
    }

    internal class OneCoreVoiceHelper : IDisposable
    {
        private const string OneCoreVoicesKey = @"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Speech_OneCore\Voices";
        private const int SVSFlagsAsync = 1;
        private const int SVSFPurgeBeforeSpeak = 2;
        private const int SVSFIsNotXML = 16;

        private readonly object sync = new object();
        private object spVoice;
        private object enInToken;
        private object hiInToken;
        private int isSpeakingFlag = 0;
        private volatile bool cancelRequested = false;

        public string ActiveEnVoiceName { get; private set; }
        public string ActiveHiVoiceName { get; private set; }
        public string LastUsedVoiceName { get; private set; }
        public int Rate = -1;     // SAPI range: -10 (slow) to +10 (fast); -1 or 0 keeps pronunciation clear
        public int Volume = 85;   // 0 to 100

        public bool IsAvailable
        {
            get { return spVoice != null && (enInToken != null || hiInToken != null); }
        }

        public OneCoreVoiceHelper(string preferEnName, string preferHiName)
        {
            ActiveEnVoiceName = "";
            ActiveHiVoiceName = "";
            LastUsedVoiceName = "";
            Initialize(preferEnName, preferHiName);
        }

        private void Initialize(string preferEnName, string preferHiName)
        {
            object cat = null;
            object tokens = null;
            try
            {
                Type voiceType = Type.GetTypeFromProgID("SAPI.SpVoice");
                Type catType = Type.GetTypeFromProgID("SAPI.SpObjectTokenCategory");
                if (voiceType == null || catType == null) return;

                cat = Activator.CreateInstance(catType);
                catType.InvokeMember(
                    "SetId",
                    BindingFlags.InvokeMethod,
                    null,
                    cat,
                    new object[] { OneCoreVoicesKey, false });

                tokens = catType.InvokeMember(
                    "EnumerateTokens",
                    BindingFlags.InvokeMethod,
                    null,
                    cat,
                    new object[] { "", "" });

                int count = Convert.ToInt32(
                    tokens.GetType().InvokeMember("Count", BindingFlags.GetProperty, null, tokens, null));

                for (int i = 0; i < count; i++)
                {
                    object token = null;
                    bool kept = false;
                    try
                    {
                        token = tokens.GetType().InvokeMember(
                            "Item",
                            BindingFlags.InvokeMethod,
                            null,
                            tokens,
                            new object[] { i });

                        string name = GetTokenAttr(token, "Name");
                        string lang = GetTokenAttr(token, "Language");

                        bool isEnVoice =
                            (!string.IsNullOrEmpty(preferEnName) && name.IndexOf(preferEnName, StringComparison.OrdinalIgnoreCase) >= 0) ||
                            name.IndexOf("Zira", StringComparison.OrdinalIgnoreCase) >= 0 ||
                            name.IndexOf("Heera", StringComparison.OrdinalIgnoreCase) >= 0 ||
                            name.IndexOf("Ravi", StringComparison.OrdinalIgnoreCase) >= 0 ||
                            lang.IndexOf("4009", StringComparison.OrdinalIgnoreCase) >= 0 ||
                            lang.Equals("409", StringComparison.OrdinalIgnoreCase) ||
                            lang.Equals("0409", StringComparison.OrdinalIgnoreCase);

                        bool isHiIn =
                            lang.IndexOf("439", StringComparison.OrdinalIgnoreCase) >= 0 ||
                            name.IndexOf("Kalpana", StringComparison.OrdinalIgnoreCase) >= 0 ||
                            name.IndexOf("Hemant", StringComparison.OrdinalIgnoreCase) >= 0;

                        if (isEnVoice)
                        {
                            bool preferred = !string.IsNullOrEmpty(preferEnName) &&
                                             name.IndexOf(preferEnName, StringComparison.OrdinalIgnoreCase) >= 0;
                            if (enInToken == null || preferred)
                            {
                                ReleaseCom(enInToken);
                                enInToken = token;
                                ActiveEnVoiceName = name;
                                kept = true;
                            }
                        }
                        else if (isHiIn)
                        {
                            bool preferred = !string.IsNullOrEmpty(preferHiName) &&
                                             name.IndexOf(preferHiName, StringComparison.OrdinalIgnoreCase) >= 0;
                            if (hiInToken == null || preferred)
                            {
                                ReleaseCom(hiInToken);
                                hiInToken = token;
                                ActiveHiVoiceName = name;
                                kept = true;
                            }
                        }
                    }
                    catch { }
                    finally
                    {
                        if (!kept) ReleaseCom(token);
                    }
                }

                if (enInToken != null || hiInToken != null)
                {
                    spVoice = Activator.CreateInstance(voiceType);
                }
            }
            catch
            {
                Dispose();
            }
            finally
            {
                ReleaseCom(tokens);
                ReleaseCom(cat);
            }
        }

        public bool SpeakAsync(string text, string langHint, Action onFinished)
        {
            if (!IsAvailable || string.IsNullOrEmpty(text)) return false;

            bool wantHindi =
                (!string.IsNullOrEmpty(langHint) && langHint.StartsWith("hi", StringComparison.OrdinalIgnoreCase)) ||
                ContainsDevanagari(text) ||
                LooksLikeHinglish(text);

            // Use Zira/en voice for English, Kalpana/hi voice for Hindi; never mix them.
            object chosen = wantHindi ? hiInToken : enInToken;
            if (chosen == null) return false;

            if (Interlocked.CompareExchange(ref isSpeakingFlag, 1, 0) != 0)
            {
                Stop();
                Thread.Sleep(60);
            }

            cancelRequested = false;
            try
            {
                lock (sync)
                {
                    if (spVoice == null)
                    {
                        Interlocked.Exchange(ref isSpeakingFlag, 0);
                        return false;
                    }
                    Type vt = spVoice.GetType();
                    // COM SAPI.SpVoice.Voice requires PutRefDispProperty ALONE (combining with SetProperty throws ArgumentException!)
                    vt.InvokeMember("Voice", BindingFlags.PutRefDispProperty, null, spVoice, new object[] { chosen });
                    vt.InvokeMember("Rate", BindingFlags.SetProperty, null, spVoice, new object[] { Rate });
                    vt.InvokeMember("Volume", BindingFlags.SetProperty, null, spVoice, new object[] { Volume });
                    LastUsedVoiceName = wantHindi ? ActiveHiVoiceName : ActiveEnVoiceName;
                    vt.InvokeMember("Speak", BindingFlags.InvokeMethod, null, spVoice,
                        new object[] { text, SVSFlagsAsync | SVSFPurgeBeforeSpeak | SVSFIsNotXML });
                }

                ThreadPool.QueueUserWorkItem(delegate(object state)
                {
                    try
                    {
                        DateTime startUtc = DateTime.UtcNow;
                        Thread.Sleep(120);
                        while (!cancelRequested && (DateTime.UtcNow - startUtc).TotalMilliseconds < 15000)
                        {
                            int runState = 1;
                            object status = null;
                            try
                            {
                                lock (sync)
                                {
                                    if (spVoice == null) break;
                                    status = spVoice.GetType().InvokeMember(
                                        "Status", BindingFlags.GetProperty, null, spVoice, null);
                                }
                                if (status != null)
                                {
                                    runState = Convert.ToInt32(
                                        status.GetType().InvokeMember(
                                            "RunningState", BindingFlags.GetProperty, null, status, null));
                                }
                            }
                            catch
                            {
                                break;
                            }
                            finally
                            {
                                ReleaseCom(status);
                            }

                            if (runState == 1) break; // SRSEDone
                            Thread.Sleep(80);
                        }
                    }
                    finally
                    {
                        Interlocked.Exchange(ref isSpeakingFlag, 0);
                        if (onFinished != null) onFinished();
                    }
                });

                return true;
            }
            catch
            {
                Interlocked.Exchange(ref isSpeakingFlag, 0);
                return false;
            }
        }

        public void Stop()
        {
            cancelRequested = true;
            try
            {
                lock (sync)
                {
                    if (spVoice != null)
                    {
                        spVoice.GetType().InvokeMember(
                            "Speak",
                            BindingFlags.InvokeMethod,
                            null,
                            spVoice,
                            new object[] { "", SVSFlagsAsync | SVSFPurgeBeforeSpeak | SVSFIsNotXML });
                    }
                }
            }
            catch { }
        }

        public static bool LooksLikeHinglish(string s)
        {
            if (string.IsNullOrEmpty(s)) return false;
            string[] tokens = s.ToLowerInvariant().Split(new char[] { ' ', ',', '.', '!', '?', ';', ':', '"', '\'', '-', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            int hits = 0;
            for (int i = 0; i < tokens.Length; i++)
            {
                string w = tokens[i];
                if (w == "namaste" || w == "kaise" || w == "kya" || w == "hoon" || w == "hun" ||
                    w == "hai" || w == "hain" || w == "nahi" || w == "nahin" || w == "haan" ||
                    w == "main" || w == "mera" || w == "meri" || w == "aap" || w == "tum" ||
                    w == "theek" || w == "thik" || w == "accha" || w == "achha" || w == "batao" ||
                    w == "bhai" || w == "yaar" || w == "shukriya" || w == "dhanyavaad" || w == "raha" ||
                    w == "rahi" || w == "mujhe" || w == "tumhe" || w == "bahut" || w == "bilkul")
                {
                    hits++;
                    if (hits >= 2 || w == "namaste" || w == "shukriya" || w == "dhanyavaad") return true;
                }
            }
            return false;
        }

        public static bool ContainsDevanagari(string s)
        {
            if (string.IsNullOrEmpty(s)) return false;
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c >= '\u0900' && c <= '\u097F') return true;
            }
            return false;
        }

        private static string GetTokenAttr(object token, string attrName)
        {
            if (token == null) return "";
            try
            {
                object val = token.GetType().InvokeMember(
                    "GetAttribute", BindingFlags.InvokeMethod, null, token, new object[] { attrName });
                return val != null ? val.ToString() : "";
            }
            catch
            {
                return "";
            }
        }

        private static void ReleaseCom(object obj)
        {
            if (obj == null) return;
            try
            {
                if (Marshal.IsComObject(obj)) Marshal.ReleaseComObject(obj);
            }
            catch { }
        }

        public void Dispose()
        {
            Stop();
            lock (sync)
            {
                ReleaseCom(enInToken); enInToken = null;
                ReleaseCom(hiInToken); hiInToken = null;
                ReleaseCom(spVoice); spVoice = null;
            }
        }
    }

    internal class VoiceWakeHelper : IDisposable
    {
        private readonly Control marshalControl;
        private readonly Action<string, float> onWakeCallback;
        private SpeechRecognitionEngine recognizer;
        private bool isRunning = false;
        private bool isPaused = false;
        private bool wantListening = false;
        private bool engineActive = false;
        private bool disposed = false;
        private string activeCulture = "default";
        private DateTime lastTriggerUtc = DateTime.MinValue;
        private DateTime lastRestartUtc = DateTime.MinValue;
        private readonly object syncLock = new object();

        public string StatusText = "Off";
        public string LastHeardPhrase = "";
        public float LastConfidence = 0f;
        public int LiveAudioLevel = 0;

        public VoiceWakeHelper(Control owner, Action<string, float> callback)
        {
            marshalControl = owner;
            onWakeCallback = callback;
        }

        private static RecognizerInfo PickRecognizer()
        {
            System.Collections.ObjectModel.ReadOnlyCollection<RecognizerInfo> list = SpeechRecognitionEngine.InstalledRecognizers();
            if (list == null || list.Count == 0) return null;

            CultureInfo ui = CultureInfo.CurrentUICulture;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].Culture != null && list[i].Culture.Name.Equals(ui.Name, StringComparison.OrdinalIgnoreCase))
                    return list[i];
            }
            string[] preferred = new string[] { "en-US", "en-IN", "en-GB" };
            for (int p = 0; p < preferred.Length; p++)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].Culture != null && list[i].Culture.Name.Equals(preferred[p], StringComparison.OrdinalIgnoreCase))
                        return list[i];
                }
            }
            return list[0];
        }

        public void Start()
        {
            lock (syncLock)
            {
                if (disposed) return;
                wantListening = true;
                isPaused = false;
                if (isRunning && engineActive && recognizer != null)
                {
                    StatusText = "Listening (" + activeCulture + ")";
                    return;
                }
                CreateAndStartRecognizerLocked();
            }
        }

        private void CreateAndStartRecognizerLocked()
        {
            if (disposed) return;
            CleanupRecognizer();
            lastRestartUtc = DateTime.UtcNow;
            try
            {
                RecognizerInfo info = PickRecognizer();
                if (info == null)
                {
                    isRunning = false;
                    engineActive = false;
                    StatusText = "Recognizer unavailable (Alt+M only)";
                    return;
                }
                SpeechRecognitionEngine eng = new SpeechRecognitionEngine(info);
                Choices phrases = new Choices();
                phrases.Add(new string[]
                {
                    "Minky", "Minki", "Minkey",
                    "Hey Minky", "Hey Minki", "Hey Minkey",
                    "Hi Minky", "Hi Minki",
                    "Hello Minky", "Okay Minky", "Wake up Minky"
                });
                GrammarBuilder gb = new GrammarBuilder();
                gb.Culture = info.Culture;
                gb.Append(phrases);
                Grammar grammar = new Grammar(gb);
                eng.LoadGrammar(grammar);
                eng.InitialSilenceTimeout = TimeSpan.Zero;
                eng.BabbleTimeout = TimeSpan.Zero;
                eng.EndSilenceTimeout = TimeSpan.FromSeconds(0.45);
                eng.SpeechRecognized += OnSpeechRecognized;
                eng.SpeechRecognitionRejected += OnSpeechRejected;
                eng.AudioLevelUpdated += OnAudioLevelUpdated;
                eng.RecognizeCompleted += OnRecognizeCompleted;
                eng.SetInputToDefaultAudioDevice();
                eng.RecognizeAsync(RecognizeMode.Multiple);

                recognizer = eng;
                activeCulture = (info.Culture != null) ? info.Culture.Name : "default";
                isRunning = true;
                isPaused = false;
                engineActive = true;
                StatusText = "Listening (" + activeCulture + ")";
            }
            catch
            {
                CleanupRecognizer();
                isRunning = false;
                engineActive = false;
                StatusText = "No mic / retrying";
            }
        }

        public void Stop()
        {
            lock (syncLock)
            {
                wantListening = false;
                isPaused = false;
                isRunning = false;
                engineActive = false;
                CleanupRecognizer();
                StatusText = "Off";
            }
        }

        public void Pause()
        {
            lock (syncLock)
            {
                if (disposed) return;
                isPaused = true;
                if (recognizer != null && engineActive)
                {
                    try { recognizer.RecognizeAsyncCancel(); } catch { }
                }
                StatusText = "Paused";
            }
        }

        public void Resume()
        {
            lock (syncLock)
            {
                if (disposed || !wantListening) return;
                isPaused = false;
                if (recognizer != null && engineActive)
                {
                    StatusText = "Listening (" + activeCulture + ")";
                    return;
                }
                // Wait for async cancel to finish cleanly via OnRecognizeCompleted, or restart right away if stopped
                if (recognizer != null && !engineActive)
                {
                    try
                    {
                        recognizer.RecognizeAsync(RecognizeMode.Multiple);
                        engineActive = true;
                        isRunning = true;
                        StatusText = "Listening (" + activeCulture + ")";
                        return;
                    }
                    catch
                    {
                        CreateAndStartRecognizerLocked();
                        return;
                    }
                }
                CreateAndStartRecognizerLocked();
            }
        }

        public void EnsureListening()
        {
            lock (syncLock)
            {
                if (disposed || !wantListening || isPaused) return;
                if (recognizer != null && engineActive) return;
                if ((DateTime.UtcNow - lastRestartUtc).TotalSeconds < 1.5) return;
                CreateAndStartRecognizerLocked();
            }
        }

        private void OnAudioLevelUpdated(object sender, AudioLevelUpdatedEventArgs e)
        {
            if (e != null) LiveAudioLevel = e.AudioLevel;
        }

        private void OnRecognizeCompleted(object sender, RecognizeCompletedEventArgs e)
        {
            lock (syncLock)
            {
                if (!object.ReferenceEquals(sender, recognizer)) return;
                engineActive = false;
                if (disposed || !wantListening || isPaused) return;
                // Auto-restart seamlessly if recognition ever stopped unexpectedly while always-on!
                try
                {
                    recognizer.RecognizeAsync(RecognizeMode.Multiple);
                    engineActive = true;
                    isRunning = true;
                    StatusText = "Listening (" + activeCulture + ")";
                }
                catch
                {
                    if ((DateTime.UtcNow - lastRestartUtc).TotalSeconds >= 1.5)
                        CreateAndStartRecognizerLocked();
                }
            }
        }

        private void OnSpeechRejected(object sender, SpeechRecognitionRejectedEventArgs e)
        {
            if (e == null || e.Result == null) return;
            LastHeardPhrase = "(missed: " + e.Result.Text + ")";
            LastConfidence = e.Result.Confidence;
        }

        private void OnSpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {
            if (e == null || e.Result == null) return;
            string text = e.Result.Text;
            float conf = e.Result.Confidence;
            if (string.IsNullOrEmpty(text)) return;

            LastHeardPhrase = text;
            LastConfidence = conf;

            string norm = text.Trim().ToLowerInvariant();
            bool isSingleWord = (norm == "minky" || norm == "minki" || norm == "minkey");
            float threshold = isSingleWord ? 0.38f : 0.30f;
            if (conf < threshold)
            {
                LastHeardPhrase = text + " (low)";
                return;
            }

            DateTime now = DateTime.UtcNow;
            if ((now - lastTriggerUtc).TotalSeconds < 2.2) return;
            lastTriggerUtc = now;

            if (marshalControl != null && !marshalControl.IsDisposed && marshalControl.IsHandleCreated)
            {
                try
                {
                    marshalControl.BeginInvoke(new MethodInvoker(delegate
                    {
                        if (!disposed && onWakeCallback != null)
                            onWakeCallback(text, conf);
                    }));
                }
                catch { }
            }
        }

        private void CleanupRecognizer()
        {
            if (recognizer != null)
            {
                SpeechRecognitionEngine eng = recognizer;
                recognizer = null;
                engineActive = false;
                try { eng.SpeechRecognized -= OnSpeechRecognized; } catch { }
                try { eng.SpeechRecognitionRejected -= OnSpeechRejected; } catch { }
                try { eng.AudioLevelUpdated -= OnAudioLevelUpdated; } catch { }
                try { eng.RecognizeCompleted -= OnRecognizeCompleted; } catch { }
                try { eng.RecognizeAsyncCancel(); } catch { }
                try { eng.Dispose(); } catch { }
            }
        }

        public void Dispose()
        {
            lock (syncLock)
            {
                if (disposed) return;
                disposed = true;
                wantListening = false;
                isPaused = true;
                CleanupRecognizer();
                isRunning = false;
            }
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
        public IntPtr RoomHwnd;
    }

    internal class PawPrint
    {
        public float X, Y, Angle, Life, MaxLife;
        public IntPtr RoomHwnd;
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
        public IntPtr RoomHwnd;
    }

    internal static class OcclusionUtil
    {
        public static int FindWindowZOrder(List<WindowRoom> allWindows, IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero || allWindows == null) return int.MaxValue;
            for (int i = 0; i < allWindows.Count; i++)
            {
                if (allWindows[i].Hwnd == hwnd) return allWindows[i].ZOrder;
            }
            return -1;
        }

        public static bool IsPointOccluded(List<WindowRoom> allWindows, IntPtr roomHwnd, int px, int py, Rectangle primaryWa, bool allowTaskbarStrip, int taskbarStripHeight)
        {
            if (allWindows == null || allWindows.Count == 0) return false;
            int ownerZ = (roomHwnd == IntPtr.Zero) ? int.MaxValue : FindWindowZOrder(allWindows, roomHwnd);
            if (ownerZ < 0) return true; // Room not visible/minimized/closed

            for (int i = 0; i < allWindows.Count; i++)
            {
                WindowRoom w = allWindows[i];
                if (w.ZOrder >= ownerZ) break;
                if (roomHwnd == IntPtr.Zero && allowTaskbarStrip && py >= primaryWa.Bottom - taskbarStripHeight && w.Rect.Bottom <= primaryWa.Bottom + 12)
                    continue;
                if (w.Rect.Contains(px, py)) return true;
            }
            return false;
        }

        public static void ApplyOcclusionClip(Graphics g, int offsetX, int offsetY, int width, int height,
            List<WindowRoom> allWindows, IntPtr roomHwnd, Rectangle primaryWa, bool allowTaskbarStrip, int taskbarStripHeight)
        {
            g.SetClip(new Rectangle(0, 0, width, height));
            if (allWindows == null || allWindows.Count == 0) return;

            int ownerZ = (roomHwnd == IntPtr.Zero) ? int.MaxValue : FindWindowZOrder(allWindows, roomHwnd);
            if (ownerZ < 0)
            {
                g.SetClip(Rectangle.Empty);
                return;
            }

            Rectangle worldBox = new Rectangle(offsetX, offsetY, width, height);
            for (int i = 0; i < allWindows.Count; i++)
            {
                WindowRoom w = allWindows[i];
                if (w.ZOrder >= ownerZ) break;
                if (!w.Rect.IntersectsWith(worldBox)) continue;

                Rectangle r = w.Rect;
                if (roomHwnd == IntPtr.Zero && allowTaskbarStrip && r.Bottom <= primaryWa.Bottom + 12)
                {
                    // Preserve enough taskbar floor strip height for the cat's full head & ears
                    int clippedBottom = Math.Min(r.Bottom, primaryWa.Bottom - taskbarStripHeight);
                    if (clippedBottom <= r.Top) continue;
                    r = new Rectangle(r.Left, r.Top, r.Width, clippedBottom - r.Top);
                }

                Rectangle local = new Rectangle(r.Left - offsetX, r.Top - offsetY, r.Width, r.Height);
                g.ExcludeClip(local);
            }
        }
    }

    internal class FxOverlay : Form
    {
        private readonly Rectangle screenBounds;
        private readonly Random fxRng = new Random();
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
        public bool DebugVisible;
        public string DebugText = "";
        public float StatsAlpha;
        public int StatsCpuPct;
        public int StatsRamPct;
        public float StatsAnchorX;
        public float StatsAnchorY;
        public Rectangle StatsWorkArea;
        public IntPtr StatsRoomHwnd;
        public bool StatsAllowTaskbarStrip;
        public bool StatsBypassOcclusion;
        public int StatsTaskbarStripH;

        // Reusable Agent Speech Bubble (Phase 1 preview + future 1-sentence LLM replies)
        public string AgentBubbleText = "";
        public float AgentBubbleTimer;
        public float AgentBubbleMaxTime;
        public float AgentBubbleAlpha;
        public float AgentBubbleAnchorX;
        public float AgentBubbleAnchorY;
        public Rectangle AgentBubbleWorkArea;
        public bool AgentBubbleShowEmojiIcon;

        public void ShowAgentBubble(string text, float durationSec, bool drawEmojiBadge)
        {
            AgentBubbleText = text ?? "";
            AgentBubbleMaxTime = Math.Max(0.8f, durationSec);
            AgentBubbleTimer = AgentBubbleMaxTime;
            AgentBubbleAlpha = 0.05f;
            AgentBubbleShowEmojiIcon = drawEmojiBadge;
        }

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
                       Yarn.Active || Fish.Active || Mug.Active || LaserActive || DebugVisible ||
                       StatsAlpha > 0.02f || AgentBubbleTimer > 0f || AgentBubbleAlpha > 0.02f;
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

        public void AddScratch(float x, float y, bool vertical, int side, IntPtr roomHwnd)
        {
            if (Scratches.Count > 10) Scratches.RemoveAt(0);
            ScratchMark s = new ScratchMark();
            s.X = x; s.Y = y; s.Vertical = vertical; s.Side = side; s.RoomHwnd = roomHwnd;
            s.Life = 7.5f; s.MaxLife = 7.5f;
            Scratches.Add(s);
        }

        public void AddPawPrint(float x, float y, float angle, IntPtr roomHwnd)
        {
            if (PawPrints.Count > 14) PawPrints.RemoveAt(0);
            PawPrint p = new PawPrint();
            p.X = x; p.Y = y; p.Angle = angle; p.RoomHwnd = roomHwnd;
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
                    if (!rooms[i].IsClimbable) continue;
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

            if (AgentBubbleTimer > 0f)
            {
                AgentBubbleTimer -= dt;
                float elapsed = AgentBubbleMaxTime - AgentBubbleTimer;
                if (elapsed < 0.16f)
                    AgentBubbleAlpha = Math.Min(1f, elapsed / 0.16f);
                else if (AgentBubbleTimer < 0.35f)
                    AgentBubbleAlpha = Math.Max(0f, AgentBubbleTimer / 0.35f);
                else
                    AgentBubbleAlpha = 1f;
            }
            else if (AgentBubbleAlpha > 0f)
            {
                AgentBubbleAlpha = Math.Max(0f, AgentBubbleAlpha - dt * 4f);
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
                    for (int i = 0; i < 6; i++)
                    {
                        float vx = (float)(fxRng.NextDouble() * 180 - 90);
                        float vy = (float)(-fxRng.NextDouble() * 180 - 60);
                        AddParticle(ParticleKind.Shard, Mug.X, Mug.FloorY - 12f, vx, vy, 0.95f, 6f, Color.FromArgb(245, 240, 232));
                    }
                    for (int i = 0; i < 5; i++)
                    {
                        float vx = (float)(fxRng.NextDouble() * 150 - 75);
                        float vy = (float)(-fxRng.NextDouble() * 130 - 30);
                        AddParticle(ParticleKind.Splash, Mug.X, Mug.FloorY - 12f, vx, vy, 0.7f, 4.5f, Color.FromArgb(130, 82, 48));
                    }
                }
            }
        }

        public void RenderIfNeeded(List<WindowRoom> allWindows, Rectangle primaryWa)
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

            // Cap FX redraw rate lightly for low CPU (allow smooth hover tag fades)
            bool fadingTag = (StatsAlpha > 0.02f && StatsAlpha < 0.98f) || (AgentBubbleAlpha > 0.02f);
            if (!wasEmpty && (frameTick % 2 == 1) && !LaserActive && !fadingTag) return;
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

            // Paw prints (occluded per room)
            for (int i = 0; i < PawPrints.Count; i++)
            {
                PawPrint p = PawPrints[i];
                float a = Math.Max(0, Math.Min(1, p.Life / p.MaxLife));
                int alpha = (int)(a * 115);
                if (alpha <= 2) continue;
                if (OcclusionUtil.IsPointOccluded(allWindows, p.RoomHwnd, (int)p.X, (int)p.Y, primaryWa, p.Y >= primaryWa.Bottom - 20, 48))
                    continue;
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

            // Scratch marks (occluded per room)
            for (int i = 0; i < Scratches.Count; i++)
            {
                ScratchMark s = Scratches[i];
                float a = Math.Max(0, Math.Min(1, s.Life / 2.2f));
                int alpha = (int)(a * 215);
                if (alpha <= 2) continue;
                if (OcclusionUtil.IsPointOccluded(allWindows, s.RoomHwnd, (int)s.X, (int)s.Y, primaryWa, s.Y >= primaryWa.Bottom - 20, 48))
                    continue;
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

            // Coffee mug (occluded per room when resting on window)
            if (Mug.Active)
            {
                bool occluded = !Mug.Falling && OcclusionUtil.IsPointOccluded(allWindows, Mug.RoomHwnd, (int)Mug.X, (int)Mug.Y, primaryWa, false, 0);
                if (!occluded)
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

            // Suppress CPU/RAM hover pill temporarily while an agent speech bubble is active
            if (StatsAlpha > 0.02f && AgentBubbleAlpha <= 0.05f)
            {
                int a = (int)Math.Max(0, Math.Min(255, Math.Round(StatsAlpha * 255f)));
                if (a > 4 && (StatsBypassOcclusion || !OcclusionUtil.IsPointOccluded(allWindows, StatsRoomHwnd, (int)StatsAnchorX, (int)StatsAnchorY, primaryWa, StatsAllowTaskbarStrip, StatsTaskbarStripH)))
                {
                    float dpiScale = Math.Max(1.0f, Math.Min(1.5f, g.DpiY / 96f));
                    using (Font sf = new Font("Segoe UI", 8.0f * dpiScale, FontStyle.Regular))
                    {
                        string tag = string.Format("CPU {0}%  RAM {1}%", StatsCpuPct, StatsRamPct);
                        SizeF sz = g.MeasureString(tag, sf);
                        int pw = (int)Math.Ceiling(sz.Width) + 12;
                        int ph = (int)Math.Ceiling(sz.Height) + 6;
                        int px = (int)Math.Round(StatsAnchorX - pw * 0.5f) - ox;
                        int py = (int)Math.Round(StatsAnchorY - ph) - oy;

                        int minX = StatsWorkArea.Left - ox + 6;
                        int maxX = StatsWorkArea.Right - ox - pw - 6;
                        int minY = StatsWorkArea.Top - oy + 6;
                        int maxY = StatsWorkArea.Bottom - oy - ph - 6;
                        if (py < minY) py = Math.Min(maxY, (int)Math.Round(StatsAnchorY + 86f) - oy);
                        if (px < minX) px = minX;
                        if (px > maxX) px = maxX;
                        if (py > maxY) py = maxY;

                        Rectangle pillRect = new Rectangle(px, py, pw, ph);
                        dirty = Union(dirty, new Rectangle(pillRect.X - 2, pillRect.Y - 2, pillRect.Width + 4, pillRect.Height + 4));

                        bool hot = (StatsCpuPct >= 80 || StatsRamPct >= 85);
                        Color bgCol = Color.FromArgb(a * 195 / 255, 28, 28, 34);
                        Color bdCol = hot ? Color.FromArgb(a * 210 / 255, 245, 165, 66) : Color.FromArgb(a * 150 / 255, 220, 224, 232);
                        Color fgCol = hot ? Color.FromArgb(a, 255, 202, 102) : Color.FromArgb(a, 242, 244, 248);

                        using (GraphicsPath path = CreateRoundedRect(pillRect, 6))
                        using (SolidBrush bg = new SolidBrush(bgCol))
                        using (Pen bd = new Pen(bdCol, 1.0f))
                        using (SolidBrush fg = new SolidBrush(fgCol))
                        {
                            g.FillPath(bg, path);
                            g.DrawPath(bd, path);
                            g.DrawString(tag, sf, fg, pillRect.X + 6, pillRect.Y + 3);
                        }
                    }
                }
            }

            if (AgentBubbleAlpha > 0.02f)
            {
                DrawAgentSpeechBubble(ref dirty, ox, oy);
            }

            if (DebugVisible && !string.IsNullOrEmpty(DebugText))
            {
                using (Font df = new Font("Consolas", 9f, FontStyle.Regular))
                {
                    SizeF sz = g.MeasureString(DebugText, df);
                    int bw = (int)Math.Ceiling(sz.Width) + 16;
                    int bh = (int)Math.Ceiling(sz.Height) + 10;
                    Rectangle box = new Rectangle(12, 12, bw, bh);
                    dirty = Union(dirty, new Rectangle(box.X - 2, box.Y - 2, box.Width + 4, box.Height + 4));
                    using (SolidBrush bg = new SolidBrush(Color.FromArgb(185, 22, 18, 16)))
                    using (Pen bd = new Pen(Color.FromArgb(210, 245, 148, 52), 1.2f))
                    using (SolidBrush fg = new SolidBrush(Color.FromArgb(245, 255, 244, 228)))
                    {
                        g.FillRectangle(bg, box);
                        g.DrawRectangle(bd, box);
                        g.DrawString(DebugText, df, fg, box.X + 8, box.Y + 5);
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

        private void DrawAgentSpeechBubble(ref Rectangle dirty, int ox, int oy)
        {
            int a = (int)Math.Max(0, Math.Min(255, Math.Round(AgentBubbleAlpha * 255f)));
            if (a <= 4) return;

            float dpiScale = Math.Max(1.0f, Math.Min(1.5f, g.DpiY / 96f));
            bool hasText = !string.IsNullOrEmpty(AgentBubbleText);
            bool hasIcon = AgentBubbleShowEmojiIcon;
            int iconSize = hasIcon ? (int)Math.Round(18f * dpiScale) : 0;
            int padX = (int)Math.Round(12f * dpiScale);
            int padY = (int)Math.Round(7f * dpiScale);
            int gap = (hasText && hasIcon) ? (int)Math.Round(6f * dpiScale) : 0;
            int tailH = (int)Math.Round(7f * dpiScale);

            string bubbleFontName = OneCoreVoiceHelper.ContainsDevanagari(AgentBubbleText) ? "Nirmala UI" : "Segoe UI";
            using (Font bf = new Font(bubbleFontName, 9.5f * dpiScale, FontStyle.Regular))
            using (StringFormat sf = new StringFormat())
            {
                sf.Alignment = StringAlignment.Near;
                sf.LineAlignment = StringAlignment.Center;
                SizeF textSz = hasText ? g.MeasureString(AgentBubbleText, bf, (int)Math.Round(250f * dpiScale), sf) : SizeF.Empty;
                int tw = hasText ? (int)Math.Ceiling(textSz.Width) : 0;
                int th = hasText ? (int)Math.Ceiling(textSz.Height) : 0;
                int contentW = tw + gap + iconSize;
                int contentH = Math.Max(th, iconSize);
                if (contentW < (int)Math.Round(26f * dpiScale)) contentW = (int)Math.Round(26f * dpiScale);
                if (contentH < (int)Math.Round(18f * dpiScale)) contentH = (int)Math.Round(18f * dpiScale);

                int bw = contentW + padX * 2;
                int bh = contentH + padY * 2;

                int anchorX = (int)Math.Round(AgentBubbleAnchorX) - ox;
                int anchorY = (int)Math.Round(AgentBubbleAnchorY) - oy;
                int bx = anchorX - bw / 2;
                int by = anchorY - bh - tailH;
                bool flipBelow = false;

                Rectangle wa = AgentBubbleWorkArea;
                if (wa.Width <= 0) wa = Screen.PrimaryScreen.WorkingArea;
                int minX = wa.Left - ox + 8;
                int maxX = wa.Right - ox - bw - 8;
                int minY = wa.Top - oy + 8;
                int maxY = wa.Bottom - oy - bh - tailH - 8;
                if (by < minY)
                {
                    flipBelow = true;
                    by = Math.Min(maxY, anchorY + (int)Math.Round(84f * dpiScale));
                }
                if (bx < minX) bx = minX;
                if (bx > maxX) bx = maxX;
                if (by > maxY) by = maxY;

                Rectangle bubbleRect = new Rectangle(bx, by, bw, bh);
                int tailX = Math.Max(bx + 12, Math.Min(bx + bw - 12, anchorX));
                int dirtyPad = tailH + 6;
                dirty = Union(dirty, new Rectangle(bubbleRect.X - dirtyPad, bubbleRect.Y - dirtyPad, bubbleRect.Width + dirtyPad * 2, bubbleRect.Height + dirtyPad * 2));

                Color shCol = Color.FromArgb(a * 42 / 255, 42, 24, 12);
                Color bgCol = Color.FromArgb(a * 244 / 255, 255, 250, 242);
                Color bdCol = Color.FromArgb(a, 236, 138, 56);
                Color fgCol = Color.FromArgb(a, 56, 32, 18);

                Rectangle shRect = new Rectangle(bubbleRect.X + 1, bubbleRect.Y + 2, bubbleRect.Width, bubbleRect.Height);
                using (GraphicsPath shPath = CreateRoundedRect(shRect, 10))
                using (SolidBrush shBr = new SolidBrush(shCol))
                using (GraphicsPath path = CreateRoundedRect(bubbleRect, 10))
                using (SolidBrush bg = new SolidBrush(bgCol))
                using (Pen bd = new Pen(bdCol, 1.4f))
                {
                    g.FillPath(shBr, shPath);
                    g.FillPath(bg, path);

                    // Triangular pointer tail aimed at Minky's head/ears
                    Point[] tailPts;
                    if (!flipBelow)
                    {
                        tailPts = new Point[] {
                            new Point(tailX - 6, bubbleRect.Bottom - 1),
                            new Point(tailX + 6, bubbleRect.Bottom - 1),
                            new Point(tailX, bubbleRect.Bottom + tailH)
                        };
                    }
                    else
                    {
                        tailPts = new Point[] {
                            new Point(tailX - 6, bubbleRect.Top + 1),
                            new Point(tailX + 6, bubbleRect.Top + 1),
                            new Point(tailX, bubbleRect.Top - tailH)
                        };
                    }
                    g.FillPolygon(bg, tailPts);
                    g.DrawPath(bd, path);
                    g.DrawLine(bd, tailPts[0], tailPts[2]);
                    g.DrawLine(bd, tailPts[1], tailPts[2]);
                }

                float cx = bubbleRect.X + padX;
                float cy = bubbleRect.Y + padY + contentH * 0.5f;
                if (hasText)
                {
                    RectangleF textRect = new RectangleF(cx, bubbleRect.Y + padY, tw + 2, contentH);
                    using (SolidBrush fg = new SolidBrush(fgCol))
                    {
                        g.DrawString(AgentBubbleText, bf, fg, textRect, sf);
                    }
                    cx += tw + gap;
                }
                if (hasIcon)
                {
                    DrawVectorWavingPawBadge(cx + iconSize * 0.5f, cy, iconSize, a);
                }
            }
        }

        private void DrawVectorWavingPawBadge(float cx, float cy, float size, int alpha)
        {
            // Crisp custom GDI+ vector waving-paw badge (guaranteed sharp, never tofu boxes!)
            float r = size * 0.44f;
            using (SolidBrush fur = new SolidBrush(Color.FromArgb(alpha, 244, 152, 68)))
            using (SolidBrush cream = new SolidBrush(Color.FromArgb(alpha, 255, 242, 224)))
            using (SolidBrush pad = new SolidBrush(Color.FromArgb(alpha, 242, 162, 170)))
            using (Pen ol = new Pen(Color.FromArgb(alpha, 82, 48, 28), 1.25f))
            using (Pen wavePen = new Pen(Color.FromArgb(alpha, 236, 138, 56), 1.2f))
            {
                ol.StartCap = LineCap.Round; ol.EndCap = LineCap.Round;
                wavePen.StartCap = LineCap.Round; wavePen.EndCap = LineCap.Round;

                // Palm pad
                g.FillEllipse(fur, cx - r * 0.85f, cy - r * 0.45f, r * 1.7f, r * 1.45f);
                g.FillEllipse(cream, cx - r * 0.55f, cy - r * 0.1f, r * 1.1f, r * 0.9f);
                g.FillEllipse(pad, cx - r * 0.35f, cy + r * 0.1f, r * 0.7f, r * 0.48f);
                g.DrawEllipse(ol, cx - r * 0.85f, cy - r * 0.45f, r * 1.7f, r * 1.45f);

                // Three tiny toe beans across the top
                float toeR = r * 0.32f;
                float[] tx = new float[] { -r * 0.55f, 0f, r * 0.55f };
                float[] ty = new float[] { -r * 0.55f, -r * 0.78f, -r * 0.55f };
                for (int i = 0; i < 3; i++)
                {
                    g.FillEllipse(pad, cx + tx[i] - toeR, cy + ty[i] - toeR, toeR * 2f, toeR * 2f);
                    g.DrawEllipse(ol, cx + tx[i] - toeR, cy + ty[i] - toeR, toeR * 2f, toeR * 2f);
                }

                // Subtle motion arcs suggesting a friendly wave
                g.DrawArc(wavePen, cx + r * 0.75f, cy - r * 0.95f, r * 0.6f, r * 0.8f, -55, 75);
            }
        }

        private static GraphicsPath CreateRoundedRect(Rectangle r, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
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
        BellyRoll,
        Climb,
        HangEdge,
        ParkourTraverse,
        Scratch,
        Jump,
        Fall,
        Dragged,
        EnterEdge,
        Hidden,
        Peek,
        ChaseMouse,
        PounceCursor,
        GrabCursorRun,
        SwatCursor,
        BatIcon,
        PressBell,
        PushMug,
        PlayYarn,
        ChaseLaser,
        EatTreat,
        WaveHi,
        Startled
    }

    internal enum SleepPose
    {
        CinnamonRoll,
        LoafNap,
        ChinDownFlat,
        BellyStretch
    }

    internal enum CatAction
    {
        Patrol,
        Loaf,
        SitWatch,
        Sleep,
        Groom,
        Stretch,
        BellyRoll,
        CursorFollow,
        StalkPounce,
        StablePounce,
        GrabCursor,
        SwatCursor,
        HopIcons,
        BatIcon,
        Scratch,
        PressBell,
        PushMug,
        VisitWindow,
        EdgePortal,
        ClimbWindow,
        LedgeDangle,
        EdgeParkour,
        Zoomies
    }

    internal enum ApproachGoal
    {
        None,
        ClimbWindowSide,
        EnterWindowEdge,
        BatIconTarget,
        HopToTarget
    }

    internal class CatForm : Form
    {
        private const int BaseCanvas = 156;
        private int canvasSize = BaseCanvas;
        private Bitmap canvas;
        private Graphics g;

        private readonly CatSettings settings = new CatSettings();
        private readonly DesktopIconHelper iconHelper = new DesktopIconHelper();
        private readonly SystemStatsHelper statsHelper = new SystemStatsHelper();
        private VoiceWakeHelper voiceWake;
        private readonly OneCoreVoiceHelper oneCoreVoice = new OneCoreVoiceHelper("Zira", "Kalpana");
        private float voiceWatchdogTimer = 2.0f;
        private SpeechSynthesizer speechSynth;
        private bool isTtsSpeaking = false;
        private float ttsResumeDelay = 0f;
        private int wakePreviewCounter = 0;
        private readonly AiRouter aiRouter = new AiRouter();
        private readonly VoiceRecorder voiceRecorder = new VoiceRecorder();
        private AskMinkyForm askForm;
        private bool isAiTurnActive = false;
        private bool waitingForRecHandoff = false;
        private bool isRecordingVoiceQuestion = false;
        private float recHandoffTimer = 0f;
        private float recElapsed = 0f;
        private float recSilenceTimer = 0f;
        private float recPollTimer = 0f;
        private bool recSawSpeech = false;
        private bool recLevelSupported = true;
        private string recTempWavPath = "";
        private const int WakeHotKeyId = 1; // Alt+M global hotkey
        private const int ChatHotKeyId = 2; // Ctrl+Alt+M global hotkey
        private bool hotKeyRegistered = false;
        private bool chatHotKeyRegistered = false;
        private string wakeStatusNote = "";
        private readonly FxOverlay fx = new FxOverlay();
        private readonly Random rng = new Random();
        private readonly System.Windows.Forms.Timer tickTimer = new System.Windows.Forms.Timer();
        private NotifyIcon trayIcon;
        private ContextMenuStrip trayMenu;
        private ToolStripMenuItem miMischief, miElusive, miSound, miFullscreen, miGrabCursor, miVoiceWake, miVoiceReply, miStartup, miSmall, miMed, miBig, miTidy, miDebug, miShowStats;
        private ToolStripMenuItem miMoodNatural, miMoodSleepy, miMoodPlayful;

        private List<WindowRoom> rooms = new List<WindowRoom>();
        private List<WindowRoom> allVisibleWindows = new List<WindowRoom>();
        private List<DesktopIconInfo> cachedIcons = new List<DesktopIconInfo>();
        private float roomScanTimer = 0f;
        private float iconScanTimer = 0f;
        private float topmostTimer = 0f;
        private float fullscreenTimer = 0f;
        private bool isPausedFullscreen = false;
        private bool isClickThrough = false;

        // Cat physics & world
        private float catX, catY;      // bottom-center feet coordinate on screen
        private float vx, vy;
        private int facing = 1;        // +1 right, -1 left
        private float visualFacing = 1f; // Smooth eased facing (-1..+1) for natural pivot turns
        private float turnCooldown = 0f;
        private bool cursorFollowPaused = false;
        private CatState state = CatState.Walk;
        private float stateTimer = 3.0f;
        private float animTime = 0f;
        private float worldTime = 0f;
        private float walkDist = 0f;
        private float energy = 85f;
        private float mood = 80f;

        // Internal feline drives (0..100)
        private float sleepiness = 28f;
        private float curiosity = 56f;
        private float playfulness = 52f;
        private float mischiefDrive = 14f;

        // Utility AI cooldowns & history
        private readonly Dictionary<CatAction, float> actionCooldowns = new Dictionary<CatAction, float>();
        private readonly List<CatAction> recentActions = new List<CatAction>();
        private CatAction lastChosenAction = CatAction.Patrol;

        // Per-window room ownership & minimize tracking
        private IntPtr currentRoomHwnd = IntPtr.Zero; // IntPtr.Zero = Desktop Home
        private IntPtr ridingHwnd = IntPtr.Zero;
        private Rectangle ridingRect = Rectangle.Empty;
        private bool roomHidden = false;
        private float roomHiddenTimer = 0f;
        private float roomHiddenExpire = 34f;
        private float roomVisitTimer = 0f;
        private IntPtr prevForegroundHwnd = IntPtr.Zero;
        private float puffHopCooldown = 0f;
        private bool isPerchedOnIcon = false;

        // Approach / pathing state (no teleporting or levitation)
        private ApproachGoal approachGoal = ApproachGoal.None;
        private IntPtr approachHwnd = IntPtr.Zero;
        private int approachSide = -1; // -1 left, +1 right, 0 top, 2 bottom
        private float hopGoalX = 0f, hopGoalY = 0f;
        private float targetX = 0f;
        private float climbEdgeX = 0f, climbTargetY = 0f;
        private int climbSide = -1; // -1 on left side of window, +1 on right side
        private int climbSubPhase = 0; // 0: WallClimbUp, 1: MantleUp, 2: ClimbDown, 3: RunUpCrouch, 4: RunUpSprint, 5: LaunchToWall, 6: EdgeBrace
        private float climbCycle = 0f;
        private float climbMantleT = 0f;
        private float climbParticleAccum = 0f;
        private float climbRunwayX = 0f;
        private bool climbHasRunway = false;
        private float climbPhaseTimer = 0f;
        private int hangSubPhase = 0; // 0: hanging, 1: MantleUp, 2: JumpFromHang wind-up
        private float hangSubTimer = 0f;
        private float hangSwingAngle = 0f;
        private float hangSwingVel = 0f;
        private bool isTabEdgeHang = false;
        private float hangAnchorOffsetY = 0f;
        private float hangRegripTimer = 1.8f;
        private float hangRegripOffset = 0f;

        // 6-phase Edge Parkour Loop (RunUpPrep -> LongRunUp -> SideEdgeSupport -> PushToTopEdge -> HangRest -> HangShimmy -> DropToGround)
        private int parkourPhase = 0;
        private int parkourSide = -1; // -1 = left edge, +1 = right edge
        private float parkourEdgeX = 0f;
        private float parkourRunwayX = 0f;
        private float parkourBraceY = 0f;
        private float parkourHangY = 0f;
        private float parkourTimer = 0f;
        private float parkourFlightT = 0f, parkourFlightDur = 0.42f;
        private float parkourStartX = 0f, parkourStartY = 0f;
        private float parkourTargetX = 0f, parkourTargetY = 0f;
        private float parkourShimmyDir = 1f;
        private float parkourShimmyTargetX = 0f;
        private float parkourShimmySpeed = 78f;
        private float parkourShimmyCycle = 0f;
        private bool parkourInAir = false;
        private bool parkourSubClimbing = false;
        private bool parkourPausedMidShimmy = false;
        private bool parkourDidMidPause = false;
        private bool parkourDropDiagonal = false;
        private bool parkourIsSmallWindow = false;
        private IntPtr parkourWindowHwnd = IntPtr.Zero;

        // Room-edge clip illusion (entering / peeking from all 4 edges)
        private bool clipActive = false;
        private int clipSide = 0; // 1: hide X>edge, 2: hide X<edge, 3: hide Y>edge, 4: hide Y<edge
        private float clipEdge = 0f;
        private int peekPhase = 0;
        private IntPtr portalHwnd = IntPtr.Zero;
        private int portalEdgeKind = 0; // 0:Left, 1:Right, 2:Top, 3:Bottom
        private bool exitToHomePending = false;
        private bool oppositePortalPending = false;
        private int oppositePortalExitSide = 0; // 1 = emerge Right, 2 = emerge Left
        private IntPtr oppositePortalWindowHwnd = IntPtr.Zero;
        private float oppositePortalExitY = 0f;
        private bool oppositePortalWasHanging = false;
        private bool oppositePortalMidPeekHop = false;
        private bool oppositePortalQuickPeek = false;

        // 3-phase Ballistic Jump state
        private int jumpPhase = 0; // 0: crouch anticipation, 1: parabolic flight, 2: landing recovery
        private float jumpPhaseTimer = 0f;
        private float jumpStartX, jumpStartY, jumpEndX, jumpEndY, jumpT, jumpDur;
        private bool jumpToWindow = false;
        private bool jumpToClimb = false;
        private bool jumpToHang = false;
        private int jumpClimbSide = -1;
        private IntPtr jumpTargetHwnd = IntPtr.Zero;
        private IntPtr afterJumpRoomHwnd = IntPtr.Zero;
        private CatState afterJumpState = CatState.Sit;

        // Sleep, gaze, tail balance & cursor interaction
        private SleepPose sleepPose = SleepPose.CinnamonRoll;
        private float sleepPoseShiftTimer = 95f;
        private float sleepPeekTimer = 0f;
        private float gazeX = 0f, gazeY = 0f;
        private float headTrackWeight = 0f;
        private float headAngleDeg = 0f;
        private float headShiftX = 0f, headShiftY = 0f;
        private float earSwivelOffset = 0f;
        private float cursorBehindTimer = 0f;
        private Point stableAnchor = Point.Empty;
        private float stableDuration = 0f;
        private float stableThresholdSec = 2.4f;
        private int pouncePhase = 0; // 0: LockOn, 1: BackStep, 2: StalkWiggle, 3: SprintRunUp, 4: JumpFlight, 5: OutcomeCheck
        private int grabPhase = 0; // 0: StalkLock, 1: RunUp, 2: LeapToGrab, 3: CarryAndRun, 4: Release
        private float grabTimer = 0f;
        private float grabCarryRemaining = 0f;
        private float grabTargetX = 0f, grabTargetY = 0f;
        private float grabStartX = 0f, grabStartY = 0f, grabLeapT = 0f, grabLeapDur = 0.42f;
        private float grabRunSpeed = 260f;
        private int grabReversalsLeft = 1;
        private bool grabHasCarried = false;
        private Point lastSetCursorPos = Point.Empty;
        private bool hasLastSetCursorPos = false;
        private int grabCarryTicks = 0;
        private int grabSetFailCount = 0;
        private float grabStartGraceTimer = 0f;
        private bool grabButtonsWereReleased = false;
        private bool grabPrevBtnDown = false;
        private string grabStatusNote = "";
        private float pounceTimer = 0f;
        private Point pounceTargetSpot = Point.Empty;
        private float pounceBackTargetX = 0f;
        private float pounceRunStartX = 0f;
        private bool pounceAimedEmptyAir = false;
        private bool pounceCheckOutcomeOnFall = false;
        private float tailBalanceOffset = 0f;
        private float slowBlinkTimer = 0f;
        private float cursorFollowTimer = 0f;
        private bool isCursorFollowing = false;
        private float cursorNoticeCooldown = 0f;
        private float cursorStillTimer = 0f;
        private int grabAttemptCount = 0;
        private float grabAttemptResetTimer = 0f;

        // Special state memory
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
        private float bellOsCooldown = 180f;
        private float laserTimer = 0f;
        private float laserTargetX, laserTargetY;
        private bool sleepyMode = false;
        private int sleepTickSkip = 0;
        private float runAfterStartleTimer = 0f;
        private float startleFloorY = 0f;
        private float squashX = 1f, squashY = 1f;
        private float petHoverAccum = 0f;
        private float hoverStatsTime = 0f;
        private float hoverStatsLinger = 0f;
        private float hoverStatsAlpha = 0f;
        private float trayStatsTimer = 0f;

        // Infrequent natural voice cooldowns
        private float voiceGlobalCooldown = 55f;
        private float voiceTrillCooldown = 18f;
        private float voicePurrCooldown = 12f;
        private float voicePeekCooldown = 30f;
        private float voiceWakeCooldown = 60f;
        private float currentSleepDuration = 0f;

        // Mouse interaction
        private Point prevCursor;
        private bool hasPrevCursor = false;
        private bool isDragging = false;
        private bool didMoveWhileDrag = false;
        private Point dragStartCursor;
        private float dragOffX, dragOffY;
        private DateTime lastTick = DateTime.UtcNow;

        // Palette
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
            fx.DebugVisible = settings.DebugInfo;

            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;

            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            catX = wa.Left + wa.Width * 0.35f;
            catY = wa.Bottom;
            Bounds = new Rectangle((int)catX - canvasSize / 2, (int)catY - canvasSize, canvasSize, canvasSize);

            SetupTray();
            InitCooldowns();

            voiceWake = new VoiceWakeHelper(this, delegate(string phrase, float conf)
            {
                if (!isPausedFullscreen)
                    TriggerWakeGreeting("voice: \"" + phrase + "\" (" + conf.ToString("0.00", CultureInfo.InvariantCulture) + ")");
            });
            if (settings.VoiceWakeEnabled)
                voiceWake.Start();

            InitSpeechSynthesizer();

            MouseDown += OnCatMouseDown;
            MouseMove += OnCatMouseMove;
            MouseUp += OnCatMouseUp;

            rooms = NativeMethods.GetRoomWindows(Handle, fx.Handle, settings.Scale, out allVisibleWindows);
            cachedIcons = iconHelper.GetIcons();
            prevForegroundHwnd = NativeMethods.GetForegroundWindow();

            fx.Show();
            Show();

            fx.AddParticle(ParticleKind.Heart, catX + 18, catY - 58 * settings.Scale, 12, -32, 1.3f, 12, Color.FromArgb(255, 106, 134));
            SwitchState(CatState.Walk, 6.0f);
            PickWalkTargetOnCurrentSurface();

            lastTick = DateTime.UtcNow;
            tickTimer.Interval = 33;
            tickTimer.Tick += OnTick;
            tickTimer.Start();

            RenderCat();
        }

        private void InitCooldowns()
        {
            actionCooldowns[CatAction.Scratch] = (float)rng.Next(60, 140);
            actionCooldowns[CatAction.PushMug] = (float)rng.Next(140, 260);
            actionCooldowns[CatAction.PressBell] = (float)rng.Next(160, 320);
            actionCooldowns[CatAction.BatIcon] = (float)rng.Next(45, 120);
            actionCooldowns[CatAction.Zoomies] = (float)rng.Next(90, 220);
            actionCooldowns[CatAction.VisitWindow] = (float)rng.Next(40, 110);
            actionCooldowns[CatAction.ClimbWindow] = (float)rng.Next(35, 90);
            actionCooldowns[CatAction.LedgeDangle] = 45f;
            actionCooldowns[CatAction.StablePounce] = 18f;
            actionCooldowns[CatAction.Groom] = 30f;
            actionCooldowns[CatAction.Stretch] = 35f;
            actionCooldowns[CatAction.BellyRoll] = 50f;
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

        private void RequestFacing(int desiredFacing, bool immediate)
        {
            int target = (desiredFacing >= 0) ? 1 : -1;
            if (immediate)
            {
                facing = target;
                visualFacing = target;
                turnCooldown = 0f;
                return;
            }
            if (target == facing) return;
            if (turnCooldown > 0f) return;
            facing = target;
            turnCooldown = 0.35f;
        }

        private bool ShouldBypassWindowOcclusion()
        {
            if (isDragging || state == CatState.Dragged) return true;
            if (state == CatState.Jump || state == CatState.Fall || state == CatState.Startled) return true;
            if (state == CatState.PounceCursor || state == CatState.GrabCursorRun || state == CatState.ParkourTraverse || state == CatState.WaveHi) return true;
            if (isAiTurnActive || (fx != null && (fx.AgentBubbleAlpha > 0.02f || fx.AgentBubbleTimer > 0f))) return true;
            if (state == CatState.Climb && (climbSubPhase == 3 || climbSubPhase == 4 || climbSubPhase == 5 || climbSubPhase == 6)) return true;
            return false;
        }

        private void SetClickThrough(bool enable)
        {
            if (isClickThrough == enable) return;
            isClickThrough = enable;
            try
            {
                int ex = NativeMethods.GetWindowLong(Handle, NativeMethods.GWL_EXSTYLE);
                if (enable) ex |= NativeMethods.WS_EX_TRANSPARENT;
                else ex &= ~NativeMethods.WS_EX_TRANSPARENT;
                NativeMethods.SetWindowLong(Handle, NativeMethods.GWL_EXSTYLE, ex);
            }
            catch { }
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
                IntPtr hIcon = IntPtr.Zero;
                try
                {
                    hIcon = bmp.GetHicon();
                    return (Icon)Icon.FromHandle(hIcon).Clone();
                }
                finally
                {
                    if (hIcon != IntPtr.Zero) NativeMethods.DestroyIcon(hIcon);
                }
            }
        }

        private void SetupTray()
        {
            trayMenu = new ContextMenuStrip();

            trayMenu.Items.Add("Call Minky Here", null, delegate { CallCatToCursor(); });
            trayMenu.Items.Add("Ask Minky\u2026", null, delegate { OpenAskMinkyBox(); });
            trayMenu.Items.Add("Say Hi (Test Wave & Bubble)", null, delegate { TriggerWakeGreeting("tray"); });
            trayMenu.Items.Add("Hang on Active Window Edge", null, delegate { HangOnForegroundOrNearestWindow(); });
            trayMenu.Items.Add("Do Edge Parkour Loop", null, delegate { BeginEdgeParkourLoop(true); });
            trayMenu.Items.Add("Edge-to-Edge Portal", null, delegate { TriggerEdgePortalNow(); });
            trayMenu.Items.Add("Steal My Cursor!", null, delegate { StealCursorNow(); });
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

            miElusive = new ToolStripMenuItem("Elusive Mode (Dodges grabs)");
            miElusive.Checked = settings.ElusiveMode;
            miElusive.Click += delegate { settings.ElusiveMode = !settings.ElusiveMode; miElusive.Checked = settings.ElusiveMode; settings.Save(); };
            trayMenu.Items.Add(miElusive);

            miGrabCursor = new ToolStripMenuItem("Allow Cursor Grabbing");
            miGrabCursor.Checked = settings.GrabCursorEnabled;
            miGrabCursor.Click += delegate { settings.GrabCursorEnabled = !settings.GrabCursorEnabled; miGrabCursor.Checked = settings.GrabCursorEnabled; if (!settings.GrabCursorEnabled && state == CatState.GrabCursorRun) ReleaseCursorGrab(false); settings.Save(); };
            trayMenu.Items.Add(miGrabCursor);

            miSound = new ToolStripMenuItem("Meow Voice (Natural)");
            miSound.Checked = settings.SoundEnabled;
            miSound.Click += delegate { settings.SoundEnabled = !settings.SoundEnabled; miSound.Checked = settings.SoundEnabled; settings.Save(); if (settings.SoundEnabled) TrySpeak(CatVoiceKind.Meow, true); };
            trayMenu.Items.Add(miSound);

            miVoiceWake = new ToolStripMenuItem("Voice Wake (\"Hey Minky\")");
            miVoiceWake.Checked = settings.VoiceWakeEnabled;
            miVoiceWake.Click += delegate
            {
                settings.VoiceWakeEnabled = !settings.VoiceWakeEnabled;
                miVoiceWake.Checked = settings.VoiceWakeEnabled;
                if (voiceWake != null)
                {
                    if (settings.VoiceWakeEnabled && !isPausedFullscreen && !isTtsSpeaking) voiceWake.Start();
                    else voiceWake.Stop();
                }
                settings.Save();
            };
            trayMenu.Items.Add(miVoiceWake);

            miVoiceReply = new ToolStripMenuItem("Agent Voice Reply (\"Hi!\")");
            miVoiceReply.Checked = settings.VoiceReplyEnabled;
            miVoiceReply.Click += delegate
            {
                settings.VoiceReplyEnabled = !settings.VoiceReplyEnabled;
                miVoiceReply.Checked = settings.VoiceReplyEnabled;
                settings.Save();
            };
            trayMenu.Items.Add(miVoiceReply);

            trayMenu.Items.Add(new ToolStripSeparator());
            trayMenu.Items.Add("AI Settings\u2026", null, delegate { OpenAiSettingsDialog(); });
            trayMenu.Items.Add(new ToolStripSeparator());

            miFullscreen = new ToolStripMenuItem("Pause in Fullscreen Apps");
            miFullscreen.Checked = settings.PauseInFullscreen;
            miFullscreen.Click += delegate { settings.PauseInFullscreen = !settings.PauseInFullscreen; miFullscreen.Checked = settings.PauseInFullscreen; settings.Save(); };
            trayMenu.Items.Add(miFullscreen);

            miStartup = new ToolStripMenuItem("Start with Windows");
            miStartup.Checked = settings.StartWithWindows;
            miStartup.Click += delegate { settings.ApplyStartup(!settings.StartWithWindows); miStartup.Checked = settings.StartWithWindows; settings.Save(); };
            trayMenu.Items.Add(miStartup);

            ToolStripMenuItem moodRoot = new ToolStripMenuItem("Personality Mood");
            miMoodNatural = new ToolStripMenuItem("Natural Cat (Balanced)", null, delegate { SetMoodPreset(0); });
            miMoodSleepy = new ToolStripMenuItem("Sleepy Loaf (Extra Cozy)", null, delegate { SetMoodPreset(1); });
            miMoodPlayful = new ToolStripMenuItem("Playful Hunter (Extra Curious)", null, delegate { SetMoodPreset(2); });
            moodRoot.DropDownItems.Add(miMoodNatural);
            moodRoot.DropDownItems.Add(miMoodSleepy);
            moodRoot.DropDownItems.Add(miMoodPlayful);
            UpdateMoodChecks();
            trayMenu.Items.Add(moodRoot);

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
                trayIcon.ShowBalloonTip(2000, "Minky", count > 0 ? ("Put " + count + " icon(s) back neatly!") : "No icons need tidying right now.", ToolTipIcon.Info);
            });
            trayMenu.Items.Add(miTidy);

            miDebug = new ToolStripMenuItem("Debug / Behavior Info");
            miDebug.Checked = settings.DebugInfo;
            miDebug.Click += delegate
            {
                settings.DebugInfo = !settings.DebugInfo;
                miDebug.Checked = settings.DebugInfo;
                fx.DebugVisible = settings.DebugInfo;
                settings.Save();
            };
            trayMenu.Items.Add(miDebug);

            miShowStats = new ToolStripMenuItem("Show CPU/RAM Tag on Hover");
            miShowStats.Checked = settings.ShowStatsOnHover;
            miShowStats.Click += delegate
            {
                settings.ShowStatsOnHover = !settings.ShowStatsOnHover;
                miShowStats.Checked = settings.ShowStatsOnHover;
                if (!settings.ShowStatsOnHover) { hoverStatsAlpha = 0f; fx.StatsAlpha = 0f; }
                settings.Save();
            };
            trayMenu.Items.Add(miShowStats);

            trayMenu.Items.Add(new ToolStripSeparator());
            trayMenu.Items.Add("Exit Minky", null, delegate { ExitCleanly(); });

            trayIcon = new NotifyIcon();
            trayIcon.Icon = BuildTrayIcon();
            trayIcon.Text = "Minky - Desktop Cat";
            trayIcon.ContextMenuStrip = trayMenu;
            trayIcon.Visible = true;
            trayIcon.DoubleClick += delegate { CallCatToCursor(); };
        }

        private void UpdateMoodChecks()
        {
            if (miMoodNatural == null) return;
            miMoodNatural.Checked = (settings.MoodPreset == 0);
            miMoodSleepy.Checked = (settings.MoodPreset == 1);
            miMoodPlayful.Checked = (settings.MoodPreset == 2);
        }

        private void SetMoodPreset(int preset)
        {
            settings.MoodPreset = preset;
            UpdateMoodChecks();
            settings.Save();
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
            roomHidden = false;
            currentRoomHwnd = IntPtr.Zero;
            ridingHwnd = IntPtr.Zero;
            approachGoal = ApproachGoal.None;
            isPerchedOnIcon = false;
            catX = cp.X;
            catY = cp.Y - 40;
            facing = 1;
            vx = 0f; vy = 0f;
            SwitchState(CatState.Fall, 3f);
            fx.AddParticle(ParticleKind.Heart, cp.X, cp.Y - 30, 0, -35, 1.0f, 11, Color.FromArgb(255, 112, 142));
            TrySpeak(CatVoiceKind.Meow, true);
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
            clipActive = false;
            roomHidden = false;
            approachGoal = ApproachGoal.None;
            if (currentRoomHwnd != IntPtr.Zero || catY < wa.Bottom - 10)
            {
                currentRoomHwnd = IntPtr.Zero;
                ridingHwnd = IntPtr.Zero;
                isPerchedOnIcon = false;
                BeginJumpTo(Clamp(fx.Fish.X - 30f, wa.Left + 36, wa.Right - 36), wa.Bottom, false, IntPtr.Zero, CatState.EatTreat, false, 0);
            }
            else
            {
                SwitchState(CatState.EatTreat, 12f);
            }
            TrySpeak(CatVoiceKind.Trill, true);
        }

        private void TossYarnBall()
        {
            NativeMethods.POINT cp;
            NativeMethods.GetCursorPos(out cp);
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            fx.Yarn.Active = true;
            fx.Yarn.X = cp.X;
            fx.Yarn.Y = cp.Y;
            fx.Yarn.Vx = (rng.Next(2) == 0 ? 1 : -1) * rng.Next(180, 290);
            fx.Yarn.Vy = -190f;
            clipActive = false;
            roomHidden = false;
            approachGoal = ApproachGoal.None;
            if (currentRoomHwnd != IntPtr.Zero || catY < wa.Bottom - 10)
            {
                currentRoomHwnd = IntPtr.Zero;
                ridingHwnd = IntPtr.Zero;
                isPerchedOnIcon = false;
                BeginJumpTo(Clamp(catX, wa.Left + 40, wa.Right - 40), wa.Bottom, false, IntPtr.Zero, CatState.PlayYarn, false, 0);
            }
            else
            {
                SwitchState(CatState.PlayYarn, 14f);
            }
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
            roomHidden = false;
            approachGoal = ApproachGoal.None;
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            if (currentRoomHwnd != IntPtr.Zero || catY < wa.Bottom - 10)
            {
                currentRoomHwnd = IntPtr.Zero;
                ridingHwnd = IntPtr.Zero;
                isPerchedOnIcon = false;
                BeginJumpTo(Clamp(catX, wa.Left + 40, wa.Right - 40), wa.Bottom, false, IntPtr.Zero, CatState.ChaseLaser, false, 0);
            }
            else
            {
                SwitchState(CatState.ChaseLaser, 12f);
            }
            TrySpeak(CatVoiceKind.Trill, true);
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
            approachGoal = ApproachGoal.None;
            sleepPose = (SleepPose)rng.Next(4);
            sleepPoseShiftTimer = (float)rng.Next(60, 140);
            SwitchState(CatState.Sleep, 25f);
        }

        private void TriggerZoomies()
        {
            clipActive = false;
            fx.LaserActive = false;
            approachGoal = ApproachGoal.None;
            energy = Math.Min(100, energy + 25);
            playfulness = Math.Max(15, playfulness - 25);
            facing = rng.Next(2) == 0 ? 1 : -1;
            SwitchState(CatState.Run, 4.5f);
            fx.AddParticle(ParticleKind.Exclaim, catX, catY - 62 * settings.Scale, 0, -20, 0.8f, 14, Color.FromArgb(255, 200, 30));
            TrySpeak(CatVoiceKind.Trill, true);
        }

        private void ExitCleanly()
        {
            ReleaseCursorGrab(false);
            Close();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            try
            {
                hotKeyRegistered = NativeMethods.RegisterHotKey(Handle, WakeHotKeyId, NativeMethods.MOD_ALT, NativeMethods.VK_M);
            }
            catch { hotKeyRegistered = false; }
            try
            {
                chatHotKeyRegistered = NativeMethods.RegisterHotKey(Handle, ChatHotKeyId, NativeMethods.MOD_CONTROL | NativeMethods.MOD_ALT, NativeMethods.VK_M);
            }
            catch { chatHotKeyRegistered = false; }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == NativeMethods.WM_HOTKEY)
            {
                int id = m.WParam.ToInt32();
                if (id == WakeHotKeyId)
                {
                    if (!isPausedFullscreen)
                        TriggerWakeGreeting("hotkey");
                    return;
                }
                if (id == ChatHotKeyId)
                {
                    if (!isPausedFullscreen)
                        OpenAskMinkyBox();
                    return;
                }
            }
            base.WndProc(ref m);
        }

        private void OpenAskMinkyBox()
        {
            if (roomHidden || state == CatState.Hidden)
            {
                Rectangle wa = Screen.PrimaryScreen.WorkingArea;
                float s = settings.Scale;
                roomHidden = false;
                clipActive = false;
                currentRoomHwnd = IntPtr.Zero;
                ridingHwnd = IntPtr.Zero;
                catX = Clamp(catX, wa.Left + 80f * s, wa.Right - 80f * s);
                catY = wa.Bottom;
                SwitchState(CatState.Sit, 6f);
            }
            if (askForm == null || askForm.IsDisposed)
            {
                askForm = new AskMinkyForm(
                    delegate(string q, bool fromTypedBox) { SubmitAiTextQuestion(q, fromTypedBox); },
                    delegate { aiRouter.ClearHistory(); fx.ShowAgentBubble("Chat memory cleared!", 2.4f, false); },
                    delegate { OpenAiSettingsDialog(); },
                    delegate { StopOngoingTts(); });
            }
            askForm.PositionNearAndFocus(catX, catY, settings.Scale, Screen.PrimaryScreen.WorkingArea);
        }

        private void StopOngoingTts()
        {
            try { oneCoreVoice.Stop(); } catch { }
            if (speechSynth != null)
            {
                try { speechSynth.SpeakAsyncCancelAll(); } catch { }
            }
            if (isTtsSpeaking)
            {
                isTtsSpeaking = false;
                ttsResumeDelay = 0.35f;
            }
        }

        private void SubmitAiTextQuestion(string question, bool fromTypedBox)
        {
            if (string.IsNullOrEmpty(question) || isAiTurnActive) return;
            StopOngoingTts();

            // 1. Check local zero-quota commands first!
            AiResponse local = LocalCommandMatcher.TryMatch(question, statsHelper.CpuPercent, statsHelper.RamPercent);
            if (local != null)
            {
                aiRouter.LastAiProvider = "local";
                aiRouter.LastAiLatencyMs = 0;
                HandleAiResponse(local, fromTypedBox);
                return;
            }

            if (!settings.AiEnabled)
            {
                fx.ShowAgentBubble("Minky AI is turned off in AI Settings.", 3.5f, false);
                return;
            }

            // 2. Route general question to AI fallback router (Gemini -> Groq -> OpenRouter)
            isAiTurnActive = true;
            if (askForm != null && !askForm.IsDisposed) askForm.SetBusy(true);
            fx.ShowAgentBubble("Thinking\u2026", 14f, false);
            happyBlinkTimer = 1.2f;
            bool wantLong = fromTypedBox && LocalCommandMatcher.ShouldWantLongText(question);

            aiRouter.AskTextAsync(settings, question, wantLong, statsHelper.CpuPercent, statsHelper.RamPercent, delegate(AiResponse res)
            {
                if (!IsDisposed && IsHandleCreated)
                {
                    try
                    {
                        BeginInvoke(new MethodInvoker(delegate
                        {
                            isAiTurnActive = false;
                            if (askForm != null && !askForm.IsDisposed) askForm.SetBusy(false);
                            HandleAiResponse(res, fromTypedBox);
                        }));
                    }
                    catch { isAiTurnActive = false; }
                }
                else
                {
                    isAiTurnActive = false;
                }
            });
        }

        private void HandleAiResponse(AiResponse res, bool fromTypedBox)
        {
            if (res == null) return;
            string reply = AiRouter.CleanPlainText(res.Reply);
            if (string.IsNullOrEmpty(reply)) reply = "Meow? I didn't catch that.";
            float dur = Clamp(2.8f + reply.Length * 0.055f, 3.2f, 9.5f);
            fx.ShowAgentBubble(reply, dur, false);

            if (fromTypedBox && askForm != null && !askForm.IsDisposed && !string.IsNullOrEmpty(res.Detail))
            {
                askForm.ShowDetailText(res.Detail);
                askForm.PositionNearAndFocus(catX, catY, settings.Scale, Screen.PrimaryScreen.WorkingArea);
            }

            if (res.Action == "mute")
            {
                StopOngoingTts();
                settings.AiSpeakReplies = false;
                settings.Save();
                return;
            }
            if (res.Action == "unmute")
            {
                settings.AiSpeakReplies = true;
                settings.Save();
            }
            if (res.Action == "clear_chat")
            {
                aiRouter.ClearHistory();
            }

            ExecuteAiAction(res.Action);

            if (settings.AiSpeakReplies && res.Ok)
                SpeakAgentReply(reply, true, res.Lang);
            else if (res.Ok)
                TrySpeak(CatVoiceKind.Trill, true);
        }

        private void ExecuteAiAction(string action)
        {
            if (string.IsNullOrEmpty(action) || action == "none" || action == "stats" || action == "clear_chat" || action == "mute" || action == "unmute")
                return;
            if (isDragging || state == CatState.Dragged) return;

            if (action == "wave")
            {
                NativeMethods.POINT cp;
                NativeMethods.GetCursorPos(out cp);
                if (Math.Abs(cp.X - catX) > 20f * settings.Scale)
                    RequestFacing(cp.X >= catX ? 1 : -1, false);
                SwitchState(CatState.WaveHi, 2.4f);
            }
            else if (action == "nap") ForceNap();
            else if (action == "zoomies") TriggerZoomies();
            else if (action == "parkour") BeginEdgeParkourLoop(true);
            else if (action == "steal_cursor") StealCursorNow();
            else if (action == "hang") HangOnForegroundOrNearestWindow();
            else if (action == "portal") TriggerEdgePortalNow();
            else if (action == "yarn") TossYarnBall();
            else if (action == "fish") DropFishTreat();
            else if (action == "laser") StartLaserPlay();
            else if (action == "tidy_icons")
            {
                int count = iconHelper.TidyUpIcons();
                if (trayIcon != null)
                    trayIcon.ShowBalloonTip(2000, "Minky", count > 0 ? ("Put " + count + " icon(s) back neatly!") : "No icons need tidying right now.", ToolTipIcon.Info);
            }
        }

        private void OpenAiSettingsDialog()
        {
            using (AiSettingsForm dlg = new AiSettingsForm(settings))
            {
                dlg.Shown += delegate { dlg.Activate(); dlg.BringToFront(); };
                dlg.ShowDialog();
            }
        }

        private void InitSpeechSynthesizer()
        {
            try
            {
                SpeechSynthesizer s = new SpeechSynthesizer();
                s.Volume = 75;
                s.Rate = 1;
                System.Collections.ObjectModel.ReadOnlyCollection<InstalledVoice> voices = s.GetInstalledVoices();
                if (voices != null && voices.Count > 0)
                {
                    InstalledVoice chosen = null;
                    for (int i = 0; i < voices.Count; i++)
                    {
                        if (!voices[i].Enabled) continue;
                        VoiceInfo vi = voices[i].VoiceInfo;
                        if (vi.Gender == VoiceGender.Female && vi.Culture != null &&
                            (vi.Culture.Name.StartsWith("en-", StringComparison.OrdinalIgnoreCase)))
                        {
                            chosen = voices[i];
                            break;
                        }
                    }
                    if (chosen == null)
                    {
                        for (int i = 0; i < voices.Count; i++)
                        {
                            if (voices[i].Enabled && voices[i].VoiceInfo.Culture != null &&
                                voices[i].VoiceInfo.Culture.Name.StartsWith("en-", StringComparison.OrdinalIgnoreCase))
                            {
                                chosen = voices[i];
                                break;
                            }
                        }
                    }
                    if (chosen != null) s.SelectVoice(chosen.VoiceInfo.Name);
                }
                s.SetOutputToDefaultAudioDevice();
                s.SpeakCompleted += OnSpeakCompleted;
                speechSynth = s;
            }
            catch
            {
                speechSynth = null;
            }
        }

        private void OnSpeakCompleted(object sender, SpeakCompletedEventArgs e)
        {
            if (!IsDisposed && IsHandleCreated)
            {
                try
                {
                    BeginInvoke(new MethodInvoker(delegate
                    {
                        isTtsSpeaking = false;
                        ttsResumeDelay = 0.35f;
                    }));
                }
                catch { isTtsSpeaking = false; }
            }
            else
            {
                isTtsSpeaking = false;
            }
        }

        private void SpeakAgentReply(string text, bool isAiReply, string langHint)
        {
            bool allowed = isAiReply ? settings.AiSpeakReplies : settings.VoiceReplyEnabled;
            if (!allowed || string.IsNullOrEmpty(text)) return;

            if (voiceWake != null) voiceWake.Pause();
            isTtsSpeaking = true;
            ttsResumeDelay = 0f;

            // Try Windows OneCore (en-IN Heera/Ravi, hi-IN Kalpana/Hemant) first!
            bool started = oneCoreVoice.SpeakAsync(text, langHint, delegate
            {
                if (!IsDisposed && IsHandleCreated)
                {
                    try
                    {
                        BeginInvoke(new MethodInvoker(delegate
                        {
                            isTtsSpeaking = false;
                            ttsResumeDelay = 0.35f;
                        }));
                    }
                    catch { isTtsSpeaking = false; }
                }
                else
                {
                    isTtsSpeaking = false;
                }
            });
            if (started) return;

            // Fallback to legacy System.Speech.Synthesis.SpeechSynthesizer
            if (speechSynth == null)
            {
                isTtsSpeaking = false;
                ttsResumeDelay = 0.35f;
                TrySpeak(CatVoiceKind.Trill, true);
                return;
            }
            try
            {
                speechSynth.SpeakAsyncCancelAll();
                speechSynth.SpeakAsync(text);
            }
            catch
            {
                isTtsSpeaking = false;
                if (voiceWake != null && settings.VoiceWakeEnabled && !isPausedFullscreen)
                    voiceWake.Resume();
                TrySpeak(CatVoiceKind.Trill, true);
            }
        }

        private void TriggerWakeGreeting(string source)
        {
            if (isDragging || state == CatState.Dragged) return;

            // Pressing Alt+M again while recording submits the clip immediately!
            if (isRecordingVoiceQuestion && source == "hotkey")
            {
                FinishVoiceRecordingAndSubmit();
                return;
            }
            if (isAiTurnActive || waitingForRecHandoff || isRecordingVoiceQuestion) return;

            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            float s = settings.Scale;

            // Wake gently onto Desktop Home taskbar if hidden/minimized with room
            if (roomHidden || state == CatState.Hidden)
            {
                roomHidden = false;
                clipActive = false;
                currentRoomHwnd = IntPtr.Zero;
                ridingHwnd = IntPtr.Zero;
                catX = Clamp(catX, wa.Left + 80f * s, wa.Right - 80f * s);
                catY = wa.Bottom;
            }
            if (state == CatState.GrabCursorRun) ReleaseCursorGrab(false);

            NativeMethods.POINT cp;
            NativeMethods.GetCursorPos(out cp);
            if (Math.Abs(cp.X - catX) > 20f * s)
                RequestFacing(cp.X >= catX ? 1 : -1, false);

            wakeStatusNote = "Wake: " + source;
            happyBlinkTimer = 2.4f;
            isCursorFollowing = false;
            approachGoal = ApproachGoal.None;
            SwitchState(CatState.WaveHi, 2.6f);

            // Heart or Note particle beside Minky on wake
            if (rng.Next(2) == 0)
                fx.AddParticle(ParticleKind.Heart, catX + facing * 14f * s, catY - 58f * s, facing * 8f, -32f, 1.2f, 10f, Color.FromArgb(255, 104, 136));
            else
                fx.AddParticle(ParticleKind.Note, catX - facing * 12f * s, catY - 56f * s, -facing * 10f, -28f, 1.2f, 10f, Color.FromArgb(255, 158, 58));

            // If AI voice questions are enabled and at least one API key is configured, capture a short spoken question!
            if (settings.AiEnabled && settings.AiVoiceQuestionEnabled && settings.HasAnyAiKey() && source != "tray")
            {
                StopOngoingTts();
                if (voiceWake != null) voiceWake.Pause();
                TrySpeak(CatVoiceKind.Trill, true);
                fx.ShowAgentBubble("Listening\u2026", 8.0f, false);
                isAiTurnActive = true;
                waitingForRecHandoff = true;
                recHandoffTimer = 0.16f;
                return;
            }

            // Otherwise keep the exact fast v2.0.0 WaveHi + "Hi!" greeting!
            int mode = wakePreviewCounter % 3;
            wakePreviewCounter++;
            if (mode == 0)
                fx.ShowAgentBubble("Hi!", 2.5f, false);
            else if (mode == 1)
                fx.ShowAgentBubble("", 2.5f, true);
            else
                fx.ShowAgentBubble("Hi!", 2.5f, true);

            if (settings.VoiceReplyEnabled)
                SpeakAgentReply("Hi!", false, "en-IN");
            else
                TrySpeak(CatVoiceKind.Trill, true);
        }

        private void FinishVoiceRecordingAndSubmit()
        {
            if (!isRecordingVoiceQuestion) return;
            isRecordingVoiceQuestion = false;
            string wavPath = recTempWavPath;
            recTempWavPath = "";
            if (string.IsNullOrEmpty(wavPath))
                wavPath = Path.Combine(Path.GetTempPath(), "minky_q_" + Guid.NewGuid().ToString("N") + ".wav");

            byte[] wavBytes = null;
            bool ok = false;
            try
            {
                ok = voiceRecorder.StopAndSave(wavPath);
                if (ok)
                    wavBytes = File.ReadAllBytes(wavPath);
            }
            catch
            {
                ok = false;
                wavBytes = null;
            }
            finally
            {
                try { if (File.Exists(wavPath)) File.Delete(wavPath); } catch { }
            }

            if (!ok || wavBytes == null || wavBytes.Length <= 1000)
            {
                isAiTurnActive = false;
                fx.ShowAgentBubble("Didn't catch that.", 2.6f, false);
                ttsResumeDelay = 0.35f;
                return;
            }

            fx.ShowAgentBubble("Thinking\u2026", 14.0f, false);
            aiRouter.AskAudioAsync(settings, wavBytes, statsHelper.CpuPercent, statsHelper.RamPercent, delegate(AiResponse res)
            {
                if (!IsDisposed && IsHandleCreated)
                {
                    try
                    {
                        BeginInvoke(new MethodInvoker(delegate
                        {
                            isAiTurnActive = false;
                            HandleAiResponse(res, false);
                            if (!isTtsSpeaking)
                                ttsResumeDelay = 0.35f;
                        }));
                    }
                    catch
                    {
                        isAiTurnActive = false;
                        ttsResumeDelay = 0.35f;
                    }
                }
                else
                {
                    isAiTurnActive = false;
                }
            });
        }

        private void AbortVoiceRecording()
        {
            waitingForRecHandoff = false;
            isRecordingVoiceQuestion = false;
            recHandoffTimer = 0f;
            voiceRecorder.Abort();
            if (!string.IsNullOrEmpty(recTempWavPath))
            {
                try { if (File.Exists(recTempWavPath)) File.Delete(recTempWavPath); } catch { }
                recTempWavPath = "";
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            ReleaseCursorGrab(false);
            if (hotKeyRegistered)
            {
                try { NativeMethods.UnregisterHotKey(Handle, WakeHotKeyId); } catch { }
                hotKeyRegistered = false;
            }
            if (chatHotKeyRegistered)
            {
                try { NativeMethods.UnregisterHotKey(Handle, ChatHotKeyId); } catch { }
                chatHotKeyRegistered = false;
            }
            if (askForm != null && !askForm.IsDisposed)
            {
                try { askForm.Close(); askForm.Dispose(); } catch { }
                askForm = null;
            }
            try { oneCoreVoice.Dispose(); } catch { }
            if (speechSynth != null)
            {
                try { speechSynth.SpeakCompleted -= OnSpeakCompleted; } catch { }
                try { speechSynth.SpeakAsyncCancelAll(); } catch { }
                try { speechSynth.Dispose(); } catch { }
                speechSynth = null;
            }
            AbortVoiceRecording();
            if (voiceWake != null)
            {
                voiceWake.Dispose();
                voiceWake = null;
            }
            tickTimer.Stop();
            if (trayIcon != null)
            {
                trayIcon.Visible = false;
                trayIcon.Dispose();
                trayIcon = null;
            }
            if (fx != null && !fx.IsDisposed)
            {
                fx.Close();
            }
            base.OnFormClosing(e);
        }

        private void OnCatMouseDown(object sender, MouseEventArgs e)
        {
            if (roomHidden || state == CatState.Hidden) return;
            if (e.Button == MouseButtons.Right)
            {
                NativeMethods.SetForegroundWindow(Handle);
                trayMenu.Show(Cursor.Position);
                return;
            }
            if (e.Button == MouseButtons.Left)
            {
                if (state == CatState.GrabCursorRun) return;
                grabAttemptCount++;
                grabAttemptResetTimer = 4.0f;

                // Wake gently if sleeping
                if (state == CatState.Sleep)
                {
                    sleepPeekTimer = 1.5f;
                    happyBlinkTimer = 1.4f;
                }

                // In Elusive Mode, dodge repeated grab attempts or fast alert grabs!
                bool alert = (state == CatState.Walk || state == CatState.Run || state == CatState.Idle || state == CatState.ChaseMouse);
                if (settings.ElusiveMode && (grabAttemptCount >= 2 || (alert && rng.NextDouble() < 0.35)))
                {
                    grabAttemptCount = 0;
                    TriggerStartleAndFlee();
                    return;
                }

                isDragging = true;
                didMoveWhileDrag = false;
                dragStartCursor = Cursor.Position;
                dragOffX = catX - dragStartCursor.X;
                dragOffY = catY - dragStartCursor.Y;
                clipActive = false;
                oppositePortalPending = false;
                oppositePortalMidPeekHop = false;
                oppositePortalQuickPeek = false;
                approachGoal = ApproachGoal.None;
                currentRoomHwnd = IntPtr.Zero;
                ridingHwnd = IntPtr.Zero;
                isPerchedOnIcon = false;
                SwitchState(CatState.Dragged, 999f);
                TrySpeak(CatVoiceKind.Squeak, true);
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
                grabAttemptCount = 0;
                happyBlinkTimer = 1.6f;
                slowBlinkTimer = 0.8f;
                mood = Math.Min(100, mood + 10);
                fx.AddParticle(ParticleKind.Heart, catX + rng.Next(-12, 13), catY - 58 * settings.Scale, rng.Next(-14, 15), -38, 1.2f, 11, Color.FromArgb(255, 98, 132));
                TrySpeak(CatVoiceKind.Purr, true);
                if (state == CatState.Dragged)
                {
                    vx = 0f; vy = 0f;
                    SwitchState(CatState.Fall, 5f);
                }
            }
            else
            {
                // Dropped after drag - check if near a climbable small window ledge, else fall!
                WindowRoom ledge = FindWindowLedgeBelow(catX, catY - 12);
                if (ledge != null && Math.Abs(ledge.Rect.Top - catY) < 18)
                {
                    catY = ledge.Rect.Top;
                    currentRoomHwnd = ledge.Hwnd;
                    ridingHwnd = ledge.Hwnd;
                    ridingRect = ledge.Rect;
                    roomVisitTimer = (float)rng.Next(22, 46);
                    SwitchState(CatState.Sit, 4.5f);
                }
                else
                {
                    vx = 0f; vy = 0f;
                    SwitchState(CatState.Fall, 6f);
                }
            }
        }

        private bool IsWindowCloaked(IntPtr hwnd)
        {
            int cloaked = 0;
            try
            {
                if (NativeMethods.DwmGetWindowAttribute(hwnd, NativeMethods.DWMWA_CLOAKED, out cloaked, Marshal.SizeOf(typeof(int))) == 0 && cloaked != 0)
                    return true;
            }
            catch { }
            return false;
        }

        private WindowRoom FindRoomByHwnd(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero) return null;
            for (int i = 0; i < rooms.Count; i++)
            {
                if (rooms[i].Hwnd == hwnd) return rooms[i];
            }
            for (int i = 0; i < allVisibleWindows.Count; i++)
            {
                if (allVisibleWindows[i].Hwnd == hwnd) return allVisibleWindows[i];
            }
            return null;
        }

        private float GetCurrentSurfaceFloorY()
        {
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            if (currentRoomHwnd != IntPtr.Zero)
            {
                WindowRoom wr = FindRoomByHwnd(currentRoomHwnd);
                if (wr != null && wr.IsSmallRoom && Math.Abs(catY - wr.Rect.Top) <= 18f)
                    return wr.Rect.Top;
                return Math.Min(wa.Bottom, ridingRect.Bottom - 2f);
            }
            if (isPerchedOnIcon && targetIcon != null)
                return targetIcon.ScreenPos.Y + 6f;
            return wa.Bottom;
        }

        private void PushEmptyCanvas()
        {
            g.CompositingMode = CompositingMode.SourceCopy;
            g.Clear(Color.Transparent);
            g.CompositingMode = CompositingMode.SourceOver;
            g.ResetClip();
            g.ResetTransform();
            PushCanvas(Left, Top);
        }

        private void OnTick(object sender, EventArgs e)
        {
            DateTime now = DateTime.UtcNow;
            float dt = (float)(now - lastTick).TotalSeconds;
            lastTick = now;
            if (dt > 0.1f) dt = 0.033f;
            if (dt < 0.005f) dt = 0.005f;
            worldTime += dt;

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
                        if (state == CatState.GrabCursorRun) ReleaseCursorGrab(false);
                        AbortVoiceRecording();
                        isAiTurnActive = false;
                        if (voiceWake != null) voiceWake.Pause();
                        Visible = false;
                        fx.Visible = false;
                    }
                    else
                    {
                        if (voiceWake != null && settings.VoiceWakeEnabled) voiceWake.Resume();
                        fx.Visible = true;
                        Visible = true;
                        RenderCat();
                    }
                }
            }
            if (isPausedFullscreen) return;

            // Refresh open "room" windows ~4x/sec with Z-order + eligibility
            roomScanTimer -= dt;
            if (roomScanTimer <= 0f)
            {
                roomScanTimer = 0.25f;
                rooms = NativeMethods.GetRoomWindows(Handle, fx.Handle, settings.Scale, out allVisibleWindows);
            }

            // Refresh desktop icons periodically while in Desktop Home
            iconScanTimer -= dt;
            if (iconScanTimer <= 0f)
            {
                iconScanTimer = (currentRoomHwnd == IntPtr.Zero) ? 2.2f : 6.0f;
                cachedIcons = iconHelper.GetIcons();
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

            // Tick global cooldowns & timers
            animTime += dt;
            stateTimer -= dt;
            bellOsCooldown -= dt;
            pawCooldown -= dt;
            puffHopCooldown -= dt;
            cursorNoticeCooldown -= dt;
            if (voiceGlobalCooldown > 0f) voiceGlobalCooldown -= dt;
            if (voiceTrillCooldown > 0f) voiceTrillCooldown -= dt;
            if (voicePurrCooldown > 0f) voicePurrCooldown -= dt;
            if (voicePeekCooldown > 0f) voicePeekCooldown -= dt;
            if (voiceWakeCooldown > 0f) voiceWakeCooldown -= dt;
            if (!isTtsSpeaking && !isAiTurnActive && !isRecordingVoiceQuestion && !waitingForRecHandoff && ttsResumeDelay > 0f)
            {
                ttsResumeDelay -= dt;
                if (ttsResumeDelay <= 0f && voiceWake != null && settings.VoiceWakeEnabled && !isPausedFullscreen)
                    voiceWake.Resume();
            }
            voiceWatchdogTimer -= dt;
            if (voiceWatchdogTimer <= 0f)
            {
                voiceWatchdogTimer = 2.0f;
                if (voiceWake != null && settings.VoiceWakeEnabled && !isPausedFullscreen &&
                    !isTtsSpeaking && !isAiTurnActive && !isRecordingVoiceQuestion && !waitingForRecHandoff)
                {
                    voiceWake.EnsureListening();
                }
            }
            if (waitingForRecHandoff)
            {
                recHandoffTimer -= dt;
                if (recHandoffTimer <= 0f)
                {
                    waitingForRecHandoff = false;
                    recTempWavPath = Path.Combine(Path.GetTempPath(), "minky_q_" + Guid.NewGuid().ToString("N") + ".wav");
                    if (voiceRecorder.StartRecording())
                    {
                        isRecordingVoiceQuestion = true;
                        recElapsed = 0f;
                        recSilenceTimer = 0f;
                        recPollTimer = 0.12f;
                        recSawSpeech = false;
                        recLevelSupported = true;
                    }
                    else
                    {
                        isAiTurnActive = false;
                        wakeStatusNote = "Mic error rc=" + voiceRecorder.LastErrorCode;
                        fx.ShowAgentBubble("Mic unavailable.", 2.6f, false);
                        ttsResumeDelay = 0.35f;
                    }
                }
            }
            else if (isRecordingVoiceQuestion)
            {
                recElapsed += dt;
                recPollTimer -= dt;
                if (recPollTimer <= 0f)
                {
                    recPollTimer = 0.12f;
                    int lvl;
                    if (recLevelSupported && voiceRecorder.TryGetLevel(out lvl))
                    {
                        if (lvl >= 18)
                        {
                            recSawSpeech = true;
                            recSilenceTimer = 0f;
                        }
                        else if (recSawSpeech && lvl < 14)
                        {
                            recSilenceTimer += 0.12f;
                            if (recSilenceTimer >= 1.2f)
                            {
                                FinishVoiceRecordingAndSubmit();
                            }
                        }
                    }
                    else
                    {
                        recLevelSupported = false;
                    }
                }
                if (isRecordingVoiceQuestion && recElapsed >= (recLevelSupported ? 6.0f : 5.5f))
                {
                    FinishVoiceRecordingAndSubmit();
                }
            }
            if (turnCooldown > 0f) turnCooldown -= dt;
            if (happyBlinkTimer > 0f) happyBlinkTimer -= dt;
            if (slowBlinkTimer > 0f) slowBlinkTimer -= dt;
            if (sleepPeekTimer > 0f) sleepPeekTimer -= dt;
            if (grabAttemptResetTimer > 0f)
            {
                grabAttemptResetTimer -= dt;
                if (grabAttemptResetTimer <= 0f) grabAttemptCount = 0;
            }
            DecrementActionCooldowns(dt);

            // Detect foreground window switches (stay attached to currentRoomHwnd, boost curiosity!)
            IntPtr fgNow = NativeMethods.GetForegroundWindow();
            if (fgNow != prevForegroundHwnd && fgNow != Handle && fgNow != fx.Handle)
            {
                prevForegroundHwnd = fgNow;
                curiosity = Math.Min(100f, curiosity + 12f);

                // Rare startled puff-tail hop if a window suddenly pops over the cat at Desktop Home
                if (currentRoomHwnd == IntPtr.Zero && !roomHidden && state != CatState.Sleep &&
                    state != CatState.Jump && state != CatState.Fall && puffHopCooldown <= 0f)
                {
                    NativeMethods.RECT fgRect;
                    if (NativeMethods.GetWindowBounds(fgNow, out fgRect))
                    {
                        Rectangle fgr = fgRect.ToRectangle();
                        Rectangle primaryWa = Screen.PrimaryScreen.WorkingArea;
                        if (fgr.Contains((int)catX, (int)catY - 24) && catY < primaryWa.Bottom - 16 && rng.NextDouble() < 0.25)
                        {
                            puffHopCooldown = 90f;
                            fx.AddParticle(ParticleKind.Exclaim, catX, catY - 62 * settings.Scale, 0, -24, 0.8f, 14, Color.FromArgb(255, 198, 42));
                            vx = (rng.Next(2) == 0 ? -1 : 1) * 90f;
                            vy = -180f;
                            SwitchState(CatState.Fall, 4f);
                        }
                    }
                }
            }

            // Room ownership, minimize/close/restore tracking & live riding
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            if (currentRoomHwnd != IntPtr.Zero)
            {
                if (!NativeMethods.IsWindow(currentRoomHwnd))
                {
                    // Owned room window was closed completely!
                    currentRoomHwnd = IntPtr.Zero;
                    ridingHwnd = IntPtr.Zero;
                    clipActive = false;
                    oppositePortalPending = false;
                    approachGoal = ApproachGoal.None;
                    if (roomHidden)
                    {
                        roomHidden = false;
                        SwitchState(CatState.Hidden, 1.2f);
                    }
                    else if (catY < wa.Bottom - 16f)
                    {
                        TriggerStartleAndFall();
                    }
                }
                else if (!NativeMethods.IsWindowVisible(currentRoomHwnd) || NativeMethods.IsIconic(currentRoomHwnd) || IsWindowCloaked(currentRoomHwnd))
                {
                    // Owned room window was minimized/hidden! Vanish immediately WITH it!
                    if (!roomHidden)
                    {
                        roomHidden = true;
                        roomHiddenTimer = 0f;
                        roomHiddenExpire = (float)rng.Next(26, 44);
                        SetClickThrough(true);
                        PushEmptyCanvas();
                    }
                    roomHiddenTimer += dt;
                    if (roomHiddenTimer >= roomHiddenExpire)
                    {
                        // Stayed minimized too long -> slip silently back to Desktop Home
                        currentRoomHwnd = IntPtr.Zero;
                        ridingHwnd = IntPtr.Zero;
                        roomHidden = false;
                        clipActive = false;
                        oppositePortalPending = false;
                        approachGoal = ApproachGoal.None;
                        SwitchState(CatState.Hidden, 1.5f);
                    }
                }
                else
                {
                    if (roomHidden)
                    {
                        // User restored the room window within ~25-45s! Wake up right inside it!
                        roomHidden = false;
                        NativeMethods.RECT rr;
                        if (NativeMethods.GetWindowBounds(currentRoomHwnd, out rr))
                        {
                            ridingHwnd = currentRoomHwnd;
                            ridingRect = rr.ToRectangle();
                            WindowRoom wr = FindRoomByHwnd(currentRoomHwnd);
                            catX = Clamp(catX, ridingRect.Left + 24, ridingRect.Right - 24);
                            if (wr != null && wr.IsSmallRoom && catY <= ridingRect.Top + 20)
                                catY = ridingRect.Top;
                            else
                                catY = Math.Min(wa.Bottom, ridingRect.Bottom - 2f);
                            happyBlinkTimer = 1.1f;
                            fx.AddParticle(ParticleKind.Question, catX, catY - 58 * settings.Scale, 0, -26, 0.9f, 12, Color.FromArgb(255, 205, 80));
                            SwitchState(CatState.Sit, 4.0f);
                        }
                    }

                    if (!roomHidden && state != CatState.Fall && state != CatState.Jump && state != CatState.Dragged && state != CatState.Hidden &&
                        !(state == CatState.Climb && (climbSubPhase == 3 || climbSubPhase == 4 || climbSubPhase == 5)))
                    {
                        NativeMethods.RECT r;
                        if (NativeMethods.GetWindowBounds(currentRoomHwnd, out r))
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
                                climbEdgeX += dx;
                                climbTargetY += dy;
                                if (Math.Abs(dx) > 28 || Math.Abs(dy) > 28)
                                {
                                    // User shook/flung the window fast!
                                    currentRoomHwnd = IntPtr.Zero;
                                    ridingHwnd = IntPtr.Zero;
                                    clipActive = false;
                                    approachGoal = ApproachGoal.None;
                                    TriggerStartleAndFall();
                                }
                            }
                            if (dw != 0 && state != CatState.Climb && state != CatState.Scratch && state != CatState.EnterEdge && state != CatState.Peek)
                            {
                                catX = Clamp(catX, ridingRect.Left + 14, ridingRect.Right - 14);
                            }
                            if (clipActive && portalHwnd == currentRoomHwnd)
                            {
                                if (portalEdgeKind == 0) clipEdge = ridingRect.Left;
                                else if (portalEdgeKind == 1) clipEdge = ridingRect.Right;
                                else if (portalEdgeKind == 2) clipEdge = ridingRect.Top;
                                else if (portalEdgeKind == 3) clipEdge = ridingRect.Bottom;
                            }
                        }
                    }
                }
            }

            if (roomHidden)
            {
                fx.Step(dt, wa.Bottom, rooms);
                fx.RenderIfNeeded(allVisibleWindows, wa);
                return;
            }

            // Room visit duration countdown (keeps ~75-80% Desktop Home bias)
            if (currentRoomHwnd != IntPtr.Zero && state != CatState.Peek && state != CatState.EnterEdge && state != CatState.Hidden)
            {
                roomVisitTimer -= dt;
            }

            // Cursor physics & gaze tracking
            NativeMethods.POINT cp;
            NativeMethods.GetCursorPos(out cp);
            float cursorSpeed = 0f;
            float cdx = 0f, cdy = 0f;
            if (hasPrevCursor)
            {
                cdx = cp.X - prevCursor.X;
                cdy = cp.Y - prevCursor.Y;
                cursorSpeed = (float)Math.Sqrt(cdx * cdx + cdy * cdy) / dt;
            }
            if (state == CatState.GrabCursorRun)
            {
                // Ignore synthetic cursor spikes generated while Minky is chasing/carrying the cursor
                cursorSpeed = 0f;
            }
            prevCursor = new Point(cp.X, cp.Y);
            hasPrevCursor = true;

            if (cursorSpeed > 25f)
            {
                if (cursorStillTimer > 3.0f) curiosity = Math.Min(100f, curiosity + 10f);
                cursorStillTimer = 0f;
            }
            else
            {
                cursorStillTimer += dt;
            }

            // Lightweight cursor stability tracker for natural run-up pounce
            if (Math.Abs(cp.X - stableAnchor.X) <= 8 && Math.Abs(cp.Y - stableAnchor.Y) <= 8)
            {
                stableDuration += dt;
            }
            else
            {
                stableAnchor = new Point(cp.X, cp.Y);
                stableDuration = 0f;
                stableThresholdSec = 1.8f + (float)(rng.NextDouble() * 1.8);
            }

            // Determine click-through state based on Z-order occlusion at cursor!
            int taskbarStripH = (int)Math.Ceiling(86f * settings.Scale);
            bool bypassOcc = ShouldBypassWindowOcclusion();
            bool allowTaskbarStrip = (currentRoomHwnd == IntPtr.Zero && catY >= wa.Bottom - 18f && state != CatState.Fall && !(state == CatState.Jump && jumpPhase == 1)) ||
                                     (state == CatState.Climb && (climbSubPhase == 3 || climbSubPhase == 4) && catY >= wa.Bottom - 18f);
            bool cursorOccluded = (state == CatState.Hidden) ||
                                  (!bypassOcc && OcclusionUtil.IsPointOccluded(allVisibleWindows, currentRoomHwnd, cp.X, cp.Y, wa, allowTaskbarStrip, taskbarStripH));
            SetClickThrough(isDragging ? false : cursorOccluded);

            // Smooth radius-based neck-pivoted head, ear & pupil tracking (frame-rate independent)
            float sScale = settings.Scale;
            float innerDead = 16f * sScale;
            float minTrackR = 42f * sScale;
            float maxTrackR = 360f * sScale;
            float neckWorldX = catX + facing * 10f * sScale;
            float neckWorldY = catY - 30f * sScale;
            float rawDx = cp.X - neckWorldX;
            float rawDy = cp.Y - neckWorldY;
            float distNeck = (float)Math.Sqrt(rawDx * rawDx + rawDy * rawDy);
            float localDx = rawDx * facing;

            float desiredTrackW = 0f;
            if (state == CatState.Idle || state == CatState.Sit || state == CatState.Loaf ||
                state == CatState.Groom || state == CatState.Peek || state == CatState.SwatCursor ||
                state == CatState.ChaseMouse || state == CatState.PressBell || state == CatState.Walk ||
                (state == CatState.PounceCursor && pouncePhase <= 2) ||
                (state == CatState.GrabCursorRun && grabPhase <= 1) ||
                (state == CatState.ParkourTraverse && (parkourPhase == 4 || (parkourPhase == 5 && parkourPausedMidShimmy))) ||
                state == CatState.WaveHi ||
                (state == CatState.HangEdge && hangSubPhase == 0))
            {
                desiredTrackW = 1.0f;
            }
            else if (state == CatState.Sleep && sleepPeekTimer > 0f && distNeck < 150f * sScale)
            {
                desiredTrackW = 0.35f;
            }

            // Smooth visualFacing pivot easing (~0.22-0.28s) so turns never snap-mirror in 1 frame
            float kTurn = 1f - (float)Math.Exp(-10.5 * dt);
            visualFacing += (facing - visualFacing) * kTurn;
            if (Math.Abs(facing - visualFacing) < 0.01f) visualFacing = facing;

            if (!cursorOccluded && desiredTrackW > 0.6f && !isDragging && !isCursorFollowing &&
                (state == CatState.Idle || state == CatState.Sit || state == CatState.Loaf || state == CatState.SwatCursor) &&
                distNeck >= minTrackR && distNeck <= maxTrackR &&
                Math.Abs(cp.X - catX) > 28f * sScale && localDx < -28f * sScale)
            {
                cursorBehindTimer += dt;
                if (cursorBehindTimer > 0.55f)
                {
                    RequestFacing(-facing, false);
                    cursorBehindTimer = 0f;
                    localDx = -localDx;
                }
            }
            else
            {
                cursorBehindTimer = 0f;
            }

            float targetGazeX = 0f, targetGazeY = 0f;
            float targetHeadAngle = 0f, targetShiftX = 0f, targetShiftY = 0f, targetEarSwivel = 0f;
            if (!cursorOccluded && desiredTrackW > 0f && distNeck > innerDead && distNeck <= maxTrackR)
            {
                float ramp = (distNeck < minTrackR) ? Clamp((distNeck - innerDead) / Math.Max(1f, minTrackR - innerDead), 0f, 1f) : 1f;
                float activeW = desiredTrackW * ramp;
                float forwardDx = Math.Max(22f * sScale, localDx);
                float rawDeg = (float)(Math.Atan2(rawDy, forwardDx) * (180.0 / Math.PI));

                targetHeadAngle = Clamp(rawDeg * 0.65f, -26f, 22f) * activeW;
                targetShiftX = Clamp((forwardDx / Math.Max(1f, distNeck)) * 3.5f, -3.5f, 3.5f) * activeW;
                targetShiftY = Clamp((rawDy / Math.Max(1f, distNeck)) * 3.5f, -3.5f, 3.5f) * activeW;
                targetEarSwivel = (rawDy < -20f * sScale) ? (2.4f * activeW) : 0f;
                targetGazeX = Clamp(localDx / (140f * sScale), -1f, 1f) * activeW;
                targetGazeY = Clamp(rawDy / (140f * sScale), -1f, 1f) * activeW;
            }
            if (Math.Abs(visualFacing) < 0.85f)
            {
                // Head leads slightly into the new facing direction so the body follows naturally
                targetShiftX += 2.2f * (1f - Math.Abs(visualFacing));
                targetGazeX = Clamp(targetGazeX + 0.35f, -1f, 1f);
            }

            float kHead = 1f - (float)Math.Exp(-10.0 * dt);
            float kGaze = 1f - (float)Math.Exp(-14.0 * dt);
            headTrackWeight += (desiredTrackW - headTrackWeight) * kHead;
            headAngleDeg += (targetHeadAngle - headAngleDeg) * kHead;
            headShiftX += (targetShiftX - headShiftX) * kHead;
            headShiftY += (targetShiftY - headShiftY) * kHead;
            earSwivelOffset += (targetEarSwivel - earSwivelOffset) * kHead;
            gazeX += (targetGazeX - gazeX) * kGaze;
            gazeY += (targetGazeY - gazeY) * kGaze;

            // Tail balance counters horizontal motion and follows through mid-turn pivots
            float targetTailBal = Clamp(-vx * 0.04f, -12f, 12f);
            if (Math.Abs(visualFacing) < 0.55f)
                targetTailBal = (facing > 0 ? -9f : 9f);
            tailBalanceOffset += (targetTailBal - tailBalanceOffset) * Math.Min(1f, dt * 6f);

            // Squash & stretch elastic recovery
            squashX += (1f - squashX) * Math.Min(1f, dt * 12f);
            squashY += (1f - squashY) * Math.Min(1f, dt * 12f);

            // Natural blinking + slow affectionate blink when cursor rests calmly nearby
            blinkTimer -= dt;
            if (blinkTimer <= 0f)
            {
                isBlinking = !isBlinking;
                blinkTimer = isBlinking ? 0.14f : (float)(2.2 + rng.NextDouble() * 4.2);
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

            // Mouse hover interaction: separated hunting vs direct lunge fleeing!
            if (!cursorOccluded && state != CatState.Dragged && state != CatState.Hidden &&
                state != CatState.Fall && state != CatState.Jump && state != CatState.EnterEdge &&
                state != CatState.GrabCursorRun)
            {
                float bodyCx = catX;
                float bodyCy = catY - 26f * settings.Scale;
                float distToMouse = Dist(cp.X, cp.Y, bodyCx, bodyCy);

                // Moving toward the cat?
                float dotToward = (bodyCx - cp.X) * cdx + (bodyCy - cp.Y) * cdy;
                bool directLunge = settings.ElusiveMode && distToMouse < 46f && cursorSpeed > 780f && dotToward > 0f &&
                                   state != CatState.Sleep && state != CatState.Startled &&
                                   state != CatState.ChaseLaser && state != CatState.ChaseMouse && state != CatState.SwatCursor;

                if (directLunge)
                {
                    TriggerStartleAndFlee();
                }
                else if (distToMouse < 44f && cursorSpeed < 150f && state != CatState.Run && state != CatState.Scratch)
                {
                    petHoverAccum += dt;
                    if (petHoverAccum > 0.55f)
                    {
                        petHoverAccum = 0f;
                        happyBlinkTimer = 1.1f;
                        slowBlinkTimer = 0.7f;
                        mood = Math.Min(100, mood + 2);
                        fx.AddParticle(ParticleKind.Heart, catX + rng.Next(-14, 15), catY - 56 * settings.Scale, rng.Next(-10, 11), -30, 1.0f, 9f, Color.FromArgb(255, 110, 140));
                    }
                }
                else
                {
                    petHoverAccum = Math.Max(0f, petHoverAccum - dt);
                    if (distToMouse < 130f && cursorSpeed < 30f && state != CatState.Sleep && rng.NextDouble() < 0.008)
                    {
                        slowBlinkTimer = 0.65f;
                    }
                }

                // Sleeping cat subtly twitches ears / peeks eyes if cursor waves nearby
                if (state == CatState.Sleep && distToMouse < 130f && cursorSpeed > 180f)
                {
                    sleepPeekTimer = 1.3f;
                    if (distToMouse < 42f && cursorSpeed > 650f)
                    {
                        // Woken gently from nap by close wave
                        SwitchState(CatState.Stretch, 2.4f);
                    }
                }
            }

            // Stable-cursor pounce trigger when user leaves cursor still within pounce range (even over open windows)
            if (state != CatState.Hidden && !roomHidden && !isPausedFullscreen &&
                stableDuration >= stableThresholdSec && CanStartStableCursorPounce(cp, wa))
            {
                stableDuration = 0f;
                stableThresholdSec = 1.8f + (float)(rng.NextDouble() * 1.8);
                if (rng.NextDouble() < 0.72)
                {
                    BeginStableCursorPounce(cp);
                }
            }

            // Continuous cursor curiosity interruption while calmly sitting/loafing/idling (even if cursor is over an open window)
            if (state != CatState.Hidden && !roomHidden && !isPausedFullscreen && cursorNoticeCooldown <= 0f &&
                (state == CatState.Idle || state == CatState.Sit || state == CatState.Loaf) &&
                state != CatState.Sleep && sleepiness < 76f)
            {
                float dCursor = Dist(cp.X, cp.Y, catX, catY - 26f * settings.Scale);
                if (cursorSpeed > 180f && cursorSpeed < 750f && dCursor < 340f && rng.NextDouble() < 0.05)
                {
                    cursorNoticeCooldown = 8f;
                    curiosity = Math.Min(100f, curiosity + 14f);
                    if (Math.Abs(cp.X - catX) > 28f * settings.Scale)
                        RequestFacing(cp.X >= catX ? 1 : -1, false);
                    if (dCursor < 95f && cp.Y < catY - 28f * settings.Scale && cp.Y > catY - 120f * settings.Scale)
                    {
                        SwitchState(CatState.SwatCursor, 2.6f);
                    }
                    else if (TryStartVerticalCursorPursuit(cp))
                    {
                        // Started jumping/climbing toward elevated cursor!
                    }
                    else if (rng.NextDouble() < 0.55)
                    {
                        isCursorFollowing = true;
                        cursorFollowTimer = (float)(4.0 + rng.NextDouble() * 5.0);
                        SwitchState(CatState.ChaseMouse, 0.35f);
                        chaseWiggling = true;
                    }
                }
            }

            // Update internal drives smoothly
            float sleepyBias = (settings.MoodPreset == 1) ? 1.45f : ((settings.MoodPreset == 2) ? 0.65f : 1.0f);
            float playBias = (settings.MoodPreset == 2) ? 1.45f : ((settings.MoodPreset == 1) ? 0.65f : 1.0f);

            if (state == CatState.Sleep)
            {
                energy = Math.Min(100f, energy + dt * 3.8f);
                sleepiness = Math.Max(0f, sleepiness - dt * 0.55f);
                playfulness = Math.Min(100f, playfulness + dt * 0.18f * playBias);
            }
            else if (state == CatState.Loaf || state == CatState.Sit)
            {
                energy = Math.Min(100f, energy + dt * 1.4f);
                sleepiness = Clamp(sleepiness + dt * 0.12f * sleepyBias, 0f, 100f);
            }
            else if (state == CatState.Run || state == CatState.Climb || state == CatState.Jump || state == CatState.ChaseLaser)
            {
                energy = Math.Max(0f, energy - dt * 2.2f);
                sleepiness = Math.Min(100f, sleepiness + dt * 0.38f * sleepyBias);
                playfulness = Math.Max(0f, playfulness - dt * 0.35f);
            }
            else
            {
                energy = Math.Max(0f, energy - dt * 0.45f);
                sleepiness = Math.Min(100f, sleepiness + dt * 0.22f * sleepyBias);
                playfulness = Math.Min(100f, playfulness + dt * 0.12f * playBias);
            }
            curiosity = Clamp(curiosity - dt * 0.08f, 15f, 100f);
            if (settings.MischiefMode)
                mischiefDrive = Math.Min(100f, mischiefDrive + dt * 0.18f);
            else
                mischiefDrive = Math.Max(0f, mischiefDrive - dt * 0.5f);

            // Step cat AI & physics
            StepStateMachine(dt, cp);

            // Hover CPU/RAM tag & lazy tray tooltip sampling
            bool hoveringForHud = settings.ShowStatsOnHover && !cursorOccluded && !roomHidden &&
                                  state != CatState.Hidden && !isDragging &&
                                  Dist(cp.X, cp.Y, catX, catY - 26f * settings.Scale) < 46f * settings.Scale;
            if (hoveringForHud)
            {
                hoverStatsTime += dt;
                hoverStatsLinger = 0.22f;
                if (hoverStatsTime >= 0.22f)
                    hoverStatsAlpha = Math.Min(1f, hoverStatsAlpha + dt * 6f);
            }
            else
            {
                hoverStatsTime = 0f;
                if (hoverStatsLinger > 0f)
                {
                    hoverStatsLinger -= dt;
                }
                else
                {
                    hoverStatsAlpha = Math.Max(0f, hoverStatsAlpha - dt * 5f);
                }
            }

            statsHelper.SampleIfNeeded(hoverStatsAlpha > 0.01f ? 1.0f : 3.0f);
            trayStatsTimer -= dt;
            if (trayStatsTimer <= 0f && trayIcon != null)
            {
                trayStatsTimer = 3.0f;
                string tip = string.Format("Minky | CPU {0}% \u00B7 RAM {1}%", statsHelper.CpuPercent, statsHelper.RamPercent);
                if (tip.Length > 63) tip = tip.Substring(0, 63);
                trayIcon.Text = tip;
            }

            fx.StatsAlpha = hoverStatsAlpha;
            fx.StatsCpuPct = statsHelper.CpuPercent;
            fx.StatsRamPct = statsHelper.RamPercent;
            fx.StatsAnchorX = catX;
            fx.StatsAnchorY = (state == CatState.HangEdge || (state == CatState.ParkourTraverse && (parkourPhase == 4 || parkourPhase == 5)))
                ? (catY - 34f * settings.Scale) : (catY - 76f * settings.Scale);
            fx.StatsWorkArea = wa;
            fx.StatsRoomHwnd = currentRoomHwnd;
            fx.StatsAllowTaskbarStrip = allowTaskbarStrip;
            fx.StatsBypassOcclusion = bypassOcc;
            fx.StatsTaskbarStripH = taskbarStripH;

            fx.AgentBubbleAnchorX = catX;
            fx.AgentBubbleAnchorY = catY - 72f * settings.Scale;
            fx.AgentBubbleWorkArea = wa;

            // Update debug overlay text if active
            if (settings.DebugInfo)
            {
                string roomLabel = (currentRoomHwnd == IntPtr.Zero) ? "Desktop Home" : ("Room 0x" + currentRoomHwnd.ToString("X"));
                fx.DebugVisible = true;
                string voiceInfo = (voiceWake != null)
                    ? ("Voice: " + voiceWake.StatusText + " [lvl=" + voiceWake.LiveAudioLevel + "]" + (voiceWake.LastHeardPhrase.Length > 0 ? (" | Last: \"" + voiceWake.LastHeardPhrase + "\" (" + voiceWake.LastConfidence.ToString("0.00", CultureInfo.InvariantCulture) + ")") : ""))
                    : "Voice: Off";
                string aiInfo = "AI: " + aiRouter.LastAiProvider + (aiRouter.LastAiLatencyMs > 0 ? (" (" + aiRouter.LastAiLatencyMs + "ms)") : "");
                string ttsInfo = "TTS: " + (oneCoreVoice.IsAvailable
                    ? ("OneCore EN=" + (oneCoreVoice.ActiveEnVoiceName.Length > 0 ? oneCoreVoice.ActiveEnVoiceName : "none") +
                       " HI=" + (oneCoreVoice.ActiveHiVoiceName.Length > 0 ? oneCoreVoice.ActiveHiVoiceName : "none") +
                       (oneCoreVoice.LastUsedVoiceName.Length > 0 ? (" | Last=" + oneCoreVoice.LastUsedVoiceName) : ""))
                    : "Legacy SAPI fallback");
                string extraNote = (grabStatusNote.Length > 0) ? (" | " + grabStatusNote) : ((wakeStatusNote.Length > 0) ? (" | " + wakeStatusNote) : "");
                fx.DebugText = string.Format(
                    "{0} | State: {1} | Last: {2}{8}\n{9} | {10}\n{11}\nEnergy: {3:0}  Sleepy: {4:0}  Curious: {5:0}  Play: {6:0}  Mischief: {7:0}",
                    roomLabel, state, lastChosenAction, energy, sleepiness, curiosity, playfulness, mischiefDrive, extraNote, voiceInfo, aiInfo, ttsInfo);
            }
            else
            {
                fx.DebugVisible = false;
            }

            // Step FX overlay
            fx.Step(dt, wa.Bottom, rooms);
            fx.RenderIfNeeded(allVisibleWindows, wa);

            // Lower render cadence while sleeping for ultra-low CPU
            sleepyMode = (state == CatState.Sleep && sleepPeekTimer <= 0f);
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

        private void DecrementActionCooldowns(float dt)
        {
            List<CatAction> keys = new List<CatAction>(actionCooldowns.Keys);
            for (int i = 0; i < keys.Count; i++)
            {
                CatAction k = keys[i];
                if (actionCooldowns[k] > 0f)
                    actionCooldowns[k] = Math.Max(0f, actionCooldowns[k] - dt);
            }
        }

        private void StepStateMachine(float dt, NativeMethods.POINT cp)
        {
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            Rectangle vScreen = SystemInformation.VirtualScreen;
            float floorY = wa.Bottom;

            // Enforce ground invariant: grounded states at Desktop Home can never float in open air
            if (currentRoomHwnd == IntPtr.Zero && !isPerchedOnIcon && !clipActive && catY < floorY - 3f &&
                (state == CatState.Idle || state == CatState.Sit || state == CatState.Loaf ||
                 state == CatState.Groom || state == CatState.Stretch || state == CatState.BellyRoll ||
                 state == CatState.Walk || state == CatState.Run || state == CatState.SwatCursor || state == CatState.Scratch))
            {
                vx = 0f; vy = 0f;
                SwitchState(CatState.Fall, 4f);
            }

            switch (state)
            {
                case CatState.Idle:
                case CatState.Sit:
                case CatState.Loaf:
                case CatState.Groom:
                case CatState.Stretch:
                case CatState.BellyRoll:
                    if (isPerchedOnIcon && targetIcon != null && rng.NextDouble() < 0.03)
                    {
                        // Verify icon still exists in cached list
                        bool found = false;
                        for (int i = 0; i < cachedIcons.Count; i++)
                        {
                            if (cachedIcons[i].Index == targetIcon.Index) { targetIcon = cachedIcons[i]; found = true; break; }
                        }
                        if (!found) { isPerchedOnIcon = false; targetIcon = null; SwitchState(CatState.Fall, 4f); break; }
                    }
                    if (stateTimer <= 0f) ChooseNextBehavior();
                    break;

                case CatState.Sleep:
                    currentSleepDuration += dt;
                    sleepBubbleTimer -= dt;
                    if (sleepBubbleTimer <= 0f)
                    {
                        sleepBubbleTimer = (float)(7.5 + rng.NextDouble() * 4.5);
                        fx.AddParticle(ParticleKind.Zzz, catX + 16 * facing * settings.Scale, catY - 34 * settings.Scale, 8f, -15f, 2.4f, 10f, Color.FromArgb(115, 168, 235));
                    }
                    sleepPoseShiftTimer -= dt;
                    if (sleepPoseShiftTimer <= 0f)
                    {
                        sleepPoseShiftTimer = (float)rng.Next(65, 150);
                        sleepPose = (SleepPose)(((int)sleepPose + 1 + rng.Next(3)) % 4);
                    }
                    if (stateTimer <= 0f || (sleepiness <= 6f && energy >= 96f))
                    {
                        if (currentSleepDuration > 60f && rng.NextDouble() < 0.45)
                            TrySpeak(CatVoiceKind.Sigh, false);
                        currentSleepDuration = 0f;
                        SwitchState(rng.NextDouble() < 0.35 ? CatState.BellyRoll : CatState.Stretch, 2.8f);
                    }
                    break;

                case CatState.Walk:
                    {
                        float s = settings.Scale;
                        float speed = 64f * s;
                        if (isCursorFollowing)
                        {
                            cursorFollowTimer -= dt;
                            float minX = (currentRoomHwnd != IntPtr.Zero) ? ridingRect.Left + 24 : wa.Left + 24;
                            float maxX = (currentRoomHwnd != IntPtr.Zero) ? ridingRect.Right - 24 : wa.Right - 24;
                            targetX = Clamp(cp.X, minX, maxX);
                            if (cursorFollowTimer <= 0f)
                            {
                                isCursorFollowing = false;
                                cursorFollowPaused = false;
                                SwitchState(CatState.Sit, (float)rng.Next(8, 18));
                                break;
                            }

                            float cursorDx = Math.Abs(cp.X - catX);
                            if (cursorFollowPaused)
                            {
                                vx = 0f;
                                if (cp.Y < catY - 35f * s && cp.Y > catY - 125f * s && rng.NextDouble() < 0.015)
                                {
                                    isCursorFollowing = false;
                                    cursorFollowPaused = false;
                                    SwitchState(CatState.SwatCursor, 2.6f);
                                    break;
                                }
                                if (cursorDx > 40f * s)
                                {
                                    cursorFollowPaused = false;
                                    RequestFacing(cp.X >= catX ? 1 : -1, false);
                                }
                                else
                                {
                                    break;
                                }
                            }
                            else if (cursorDx <= 26f * s)
                            {
                                cursorFollowPaused = true;
                                vx = 0f;
                                if (cp.Y < catY - 35f * s && cp.Y > catY - 125f * s && rng.NextDouble() < 0.35)
                                {
                                    isCursorFollowing = false;
                                    cursorFollowPaused = false;
                                    SwitchState(CatState.SwatCursor, 2.6f);
                                }
                                break;
                            }
                        }

                        float dx = targetX - catX;
                        if (Math.Abs(dx) < 10f)
                        {
                            if (HandleApproachArrival()) break;
                            if (isCursorFollowing)
                            {
                                cursorFollowPaused = true;
                                vx = 0f;
                                if (cp.Y < catY - 35f * s && cp.Y > catY - 125f * s && rng.NextDouble() < 0.35)
                                {
                                    isCursorFollowing = false;
                                    cursorFollowPaused = false;
                                    SwitchState(CatState.SwatCursor, 2.6f);
                                    break;
                                }
                                if (cursorFollowTimer > 1f) break; // sit/stand tracking cursor
                            }

                            // Reached edge of surface: maybe climb down or enter edge
                            if (currentRoomHwnd != IntPtr.Zero && Math.Abs(catY - ridingRect.Top) < 14 &&
                                (Math.Abs(catX - ridingRect.Left) < 32 || Math.Abs(catX - ridingRect.Right) < 32) &&
                                roomVisitTimer <= 0f)
                            {
                                BeginExitRoomToHome();
                                break;
                            }
                            ChooseNextBehavior();
                            break;
                        }

                        if (!isCursorFollowing || Math.Abs(dx) > 40f * s)
                            RequestFacing(dx >= 0 ? 1 : -1, false);
                        float arriveEase = Clamp(Math.Abs(dx) / (50f * s), 0.25f, 1f);
                        float turnBrake = Math.Max(0.15f, Math.Abs(visualFacing));
                        vx = facing * speed * arriveEase * turnBrake;
                        catX += vx * dt;
                        walkDist += Math.Abs(vx) * dt;
                        pawPrintTimer -= dt;
                        if (pawPrintTimer <= 0f && rng.NextDouble() < 0.35)
                        {
                            pawPrintTimer = 0.65f;
                            fx.AddPawPrint(catX, catY - 2f, facing > 0 ? 90f : -90f, currentRoomHwnd);
                        }

                        if (currentRoomHwnd != IntPtr.Zero)
                        {
                            catX = Clamp(catX, ridingRect.Left + 14, ridingRect.Right - 14);
                        }
                        else if (!isPerchedOnIcon && approachGoal == ApproachGoal.None)
                        {
                            // Screen edge wrap (walks out one edge, peeks from the other!)
                            if (catX < wa.Left - 8)
                            {
                                BeginEnterScreenEdge(2);
                                break;
                            }
                            if (catX > wa.Right + 8)
                            {
                                BeginEnterScreenEdge(1);
                                break;
                            }
                        }

                        if (approachGoal == ApproachGoal.None && !isCursorFollowing && stateTimer <= 0f)
                            ChooseNextBehavior();
                    }
                    break;

                case CatState.Run:
                    {
                        float speed = 225f * settings.Scale;
                        float turnBrake = Math.Max(0.15f, Math.Abs(visualFacing));
                        vx = facing * speed * turnBrake;
                        catX += vx * dt;
                        walkDist += Math.Abs(vx) * dt * 1.4f;
                        pawPrintTimer -= dt;
                        if (pawPrintTimer <= 0f)
                        {
                            pawPrintTimer = 0.22f;
                            fx.AddPawPrint(catX, catY - 2f, facing > 0 ? 90f : -90f, currentRoomHwnd);
                        }

                        if (currentRoomHwnd != IntPtr.Zero)
                        {
                            if (catX < ridingRect.Left + 12 || catX > ridingRect.Right - 12)
                            {
                                if (rng.NextDouble() < 0.45)
                                {
                                    BeginEnterWindowEdge(currentRoomHwnd, ridingRect, catX < ridingRect.Left + 12 ? 1 : 2, true);
                                }
                                else
                                {
                                    currentRoomHwnd = IntPtr.Zero;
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
                            if (catX < wa.Left + 10) { BeginEnterScreenEdge(2); break; }
                            if (catX > wa.Right - 10) { BeginEnterScreenEdge(1); break; }
                        }

                        if (stateTimer <= 0f)
                        {
                            vx = 0f;
                            squashX = 1.15f; squashY = 0.88f;
                            SwitchState(CatState.Sit, (float)rng.Next(6, 15));
                        }
                    }
                    break;

                case CatState.Startled:
                    runAfterStartleTimer -= dt;
                    catY += vy * dt;
                    vy += 780f * dt;
                    if (catY >= startleFloorY)
                    {
                        catY = startleFloorY;
                        vy = 0f;
                    }
                    if (runAfterStartleTimer <= 0f && catY >= startleFloorY - 1f)
                    {
                        catY = startleFloorY;
                        vy = 0f;
                        facing = (cp.X > catX) ? -1 : 1;
                        // Flee across floor or dive into a nearby window edge!
                        WindowRoom near = FindNearestRoomForEscape();
                        if (near != null && currentRoomHwnd == IntPtr.Zero && rng.NextDouble() < 0.45 && near.IsClimbable && Math.Abs(near.Rect.Top - catY) < 230f * settings.Scale)
                        {
                            float tx = near.Rect.Left + rng.Next(40, Math.Max(45, near.Rect.Width - 40));
                            BeginJumpTo(tx, near.Rect.Top, true, near.Hwnd, CatState.Sit, false, 0);
                        }
                        else
                        {
                            SwitchState(CatState.Run, 1.7f);
                        }
                    }
                    break;

                case CatState.Jump:
                    {
                        if (jumpPhase == 0)
                        {
                            // Phase 0: Crouch anticipation
                            jumpPhaseTimer -= dt;
                            squashX = 1.20f;
                            squashY = 0.76f;
                            facing = (jumpEndX >= jumpStartX) ? 1 : -1;
                            if (jumpPhaseTimer <= 0f)
                            {
                                float G = 1280f * settings.Scale;
                                float dx = jumpEndX - jumpStartX;
                                float apexClear = Math.Max(38f * settings.Scale, Math.Abs(dx) * 0.16f);
                                float apexY = Math.Min(jumpStartY, jumpEndY) - apexClear;
                                float tUp = (float)Math.Sqrt(2.0 * Math.Max(4f, jumpStartY - apexY) / G);
                                float tDown = (float)Math.Sqrt(2.0 * Math.Max(4f, jumpEndY - apexY) / G);
                                jumpDur = Math.Max(0.24f, tUp + tDown);
                                vx = dx / jumpDur;
                                vy = -G * tUp;
                                jumpT = 0f;
                                jumpPhase = 1;
                                squashX = 0.88f;
                                squashY = 1.18f;
                            }
                        }
                        else if (jumpPhase == 1)
                        {
                            // Phase 1: True parabolic ballistic flight
                            float G = 1280f * settings.Scale;
                            catX += vx * dt;
                            catY += vy * dt;
                            vy += G * dt;
                            jumpT += dt / Math.Max(0.18f, jumpDur);
                            if (jumpT >= 1f)
                            {
                                catX = jumpEndX;
                                catY = jumpEndY;
                                vx = 0f; vy = 0f;
                                squashX = 1.26f; squashY = 0.76f;
                                tailBalanceOffset = -12f;
                                jumpPhase = 2;
                                jumpPhaseTimer = 0.14f;
                            }
                        }
                        else
                        {
                            // Phase 2: Landing recovery
                            if (afterJumpState == CatState.PounceCursor && pounceAimedEmptyAir)
                            {
                                pounceAimedEmptyAir = false;
                                pounceCheckOutcomeOnFall = true;
                                vx = facing * 45f;
                                vy = 25f;
                                SwitchState(CatState.Fall, 4f);
                                break;
                            }
                            jumpPhaseTimer -= dt;
                            if (jumpPhaseTimer <= 0f)
                            {
                                clipActive = false;
                                if (jumpToHang && jumpTargetHwnd != IntPtr.Zero)
                                {
                                    WindowRoom hwr = FindRoomByHwnd(jumpTargetHwnd);
                                    if (hwr != null)
                                    {
                                        float swingKick = Clamp(vx * 0.16f, -75f, 75f);
                                        if (Math.Abs(swingKick) < 16f) swingKick = (rng.Next(2) == 0 ? 1f : -1f) * 28f;
                                        BeginHangOnWindowTop(hwr, catX, swingKick);
                                        break;
                                    }
                                }
                                if (jumpToClimb && jumpTargetHwnd != IntPtr.Zero)
                                {
                                    NativeMethods.RECT cr;
                                    if (NativeMethods.GetWindowBounds(jumpTargetHwnd, out cr))
                                    {
                                        currentRoomHwnd = jumpTargetHwnd;
                                        ridingHwnd = jumpTargetHwnd;
                                        ridingRect = cr.ToRectangle();
                                        roomVisitTimer = (float)rng.Next(20, 44);
                                        climbSide = jumpClimbSide;
                                        climbEdgeX = climbSide < 0 ? ridingRect.Left - 8f * settings.Scale : ridingRect.Right + 8f * settings.Scale;
                                        catX = climbEdgeX;
                                        climbTargetY = ridingRect.Top;
                                        climbSubPhase = 0;
                                        climbCycle = 0f;
                                        facing = climbSide < 0 ? 1 : -1;
                                        SwitchState(CatState.Climb, 9f);
                                        break;
                                    }
                                }
                                if (jumpToWindow && jumpTargetHwnd != IntPtr.Zero)
                                {
                                    NativeMethods.RECT jr;
                                    if (NativeMethods.GetWindowBounds(jumpTargetHwnd, out jr))
                                    {
                                        currentRoomHwnd = jumpTargetHwnd;
                                        ridingHwnd = jumpTargetHwnd;
                                        ridingRect = jr.ToRectangle();
                                        roomVisitTimer = (float)rng.Next(20, 44);
                                        catY = ridingRect.Top;
                                        isPerchedOnIcon = false;
                                        if (afterJumpState == CatState.PounceCursor) pouncePhase = 5;
                                        SwitchState(afterJumpState, (afterJumpState == CatState.PounceCursor) ? 0.9f : (float)rng.Next(5, 14));
                                        break;
                                    }
                                }

                                if (afterJumpRoomHwnd != IntPtr.Zero && NativeMethods.IsWindow(afterJumpRoomHwnd))
                                {
                                    NativeMethods.RECT ar;
                                    if (NativeMethods.GetWindowBounds(afterJumpRoomHwnd, out ar))
                                    {
                                        currentRoomHwnd = afterJumpRoomHwnd;
                                        ridingHwnd = afterJumpRoomHwnd;
                                        ridingRect = ar.ToRectangle();
                                        afterJumpRoomHwnd = IntPtr.Zero;
                                        isPerchedOnIcon = false;
                                        if (afterJumpState == CatState.PounceCursor) pouncePhase = 5;
                                        SwitchState(afterJumpState, (afterJumpState == CatState.PounceCursor) ? 0.9f : (float)rng.Next(4, 12));
                                        break;
                                    }
                                }
                                afterJumpRoomHwnd = IntPtr.Zero;
                                currentRoomHwnd = IntPtr.Zero;
                                ridingHwnd = IntPtr.Zero;
                                if (approachGoal == ApproachGoal.BatIconTarget || approachGoal == ApproachGoal.HopToTarget)
                                {
                                    if (HandleApproachArrival()) break;
                                }
                                if (afterJumpState == CatState.PounceCursor) pouncePhase = 5;
                                SwitchState(afterJumpState, (afterJumpState == CatState.PounceCursor) ? 0.9f : (float)rng.Next(4, 12));
                            }
                        }
                    }
                    break;

                case CatState.Fall:
                    vy += 980f * dt;
                    catX += vx * dt;
                    catY += vy * dt;
                    vx *= 0.985f;
                    if (catX < vScreen.Left + 24) { catX = vScreen.Left + 24; vx = Math.Abs(vx) * 0.5f; }
                    if (catX > vScreen.Right - 24) { catX = vScreen.Right - 24; vx = -Math.Abs(vx) * 0.5f; }

                    if (vy > 0)
                    {
                        WindowRoom ledge = FindWindowLedgeBelow(catX, catY);
                        if (ledge != null && catY >= ledge.Rect.Top && catY - vy * dt <= ledge.Rect.Top + 18)
                        {
                            catY = ledge.Rect.Top;
                            vy = 0; vx = 0;
                            currentRoomHwnd = ledge.Hwnd;
                            ridingHwnd = ledge.Hwnd;
                            ridingRect = ledge.Rect;
                            roomVisitTimer = (float)rng.Next(18, 40);
                            isPerchedOnIcon = false;
                            squashX = 1.28f; squashY = 0.74f;
                            if (pounceCheckOutcomeOnFall)
                            {
                                pounceCheckOutcomeOnFall = false;
                                pouncePhase = 5;
                                SwitchState(CatState.PounceCursor, 0.9f);
                            }
                            else
                            {
                                SwitchState(CatState.Sit, 4.0f);
                            }
                            break;
                        }
                    }

                    if (catY >= floorY)
                    {
                        catY = floorY;
                        vy = 0; vx = 0;
                        currentRoomHwnd = IntPtr.Zero;
                        ridingHwnd = IntPtr.Zero;
                        isPerchedOnIcon = false;
                        squashX = 1.3f; squashY = 0.72f;
                        if (pounceCheckOutcomeOnFall)
                        {
                            pounceCheckOutcomeOnFall = false;
                            pouncePhase = 5;
                            SwitchState(CatState.PounceCursor, 0.9f);
                        }
                        else
                        {
                            SwitchState(CatState.Sit, 3.5f);
                        }
                    }
                    break;

                case CatState.Climb:
                    {
                        float s = settings.Scale;
                        WindowRoom wr = FindRoomByHwnd(currentRoomHwnd);
                        if (wr == null || !wr.IsClimbable)
                        {
                            currentRoomHwnd = IntPtr.Zero;
                            ridingHwnd = IntPtr.Zero;
                            vx = 0f; vy = 20f;
                            SwitchState(CatState.Fall, 4f);
                            break;
                        }

                        climbEdgeX = climbSide < 0 ? wr.Rect.Left - 8f * s : wr.Rect.Right + 8f * s;
                        climbTargetY = wr.Rect.Top;
                        float cornerHangX = climbSide < 0 ? (wr.Rect.Left + 26f * s) : (wr.Rect.Right - 26f * s);

                        if (climbSubPhase == 3)
                        {
                            // RunUpCrouch: low anticipation crouch facing window corner
                            facing = climbSide < 0 ? 1 : -1;
                            vx = 0f;
                            squashX = 1.16f; squashY = 0.82f;
                            climbPhaseTimer -= dt;
                            if (climbPhaseTimer <= 0f)
                            {
                                climbSubPhase = 4; // RunUpSprint
                                squashX = 1.0f; squashY = 1.0f;
                            }
                        }
                        else if (climbSubPhase == 4)
                        {
                            // RunUpSprint: brisk gallop toward edge launch point
                            facing = climbSide < 0 ? 1 : -1;
                            float sprintSpeed = 255f * s;
                            vx = facing * sprintSpeed;
                            catX += vx * dt;
                            walkDist += sprintSpeed * dt * 1.4f;
                            pawPrintTimer -= dt;
                            if (pawPrintTimer <= 0f)
                            {
                                pawPrintTimer = 0.18f;
                                fx.AddPawPrint(catX, catY - 2f, facing > 0 ? 90f : -90f, IntPtr.Zero);
                            }

                            float launchX = climbEdgeX - facing * (28f * s);
                            if ((facing > 0 && catX >= launchX) || (facing < 0 && catX <= launchX))
                            {
                                float contactY = Clamp(catY - 82f * s, wr.Rect.Top + 34f * s, wr.Rect.Bottom - 18f * s);
                                if (catY - contactY > 235f * s)
                                {
                                    // Too high without intermediate grip -> abort safely
                                    currentRoomHwnd = IntPtr.Zero;
                                    ridingHwnd = IntPtr.Zero;
                                    vx = 0f;
                                    SwitchState(CatState.Sit, 3f);
                                    break;
                                }
                                float G = 1280f * s;
                                float dx = climbEdgeX - catX;
                                float apexY = Math.Min(catY, contactY) - 24f * s;
                                float tUp = (float)Math.Sqrt(2.0 * Math.Max(4f, catY - apexY) / G);
                                float tDown = (float)Math.Sqrt(2.0 * Math.Max(4f, contactY - apexY) / G);
                                jumpDur = Math.Max(0.18f, tUp + tDown);
                                vx = dx / jumpDur;
                                vy = -G * tUp;
                                jumpT = 0f;
                                climbSubPhase = 5; // LaunchToWall
                            }
                        }
                        else if (climbSubPhase == 5)
                        {
                            // LaunchToWall: diagonal ballistic jump connecting against window edge
                            float G = 1280f * s;
                            catX += vx * dt;
                            catY += vy * dt;
                            vy += G * dt;
                            jumpT += dt / Math.Max(0.15f, jumpDur);
                            if (jumpT >= 1f)
                            {
                                catX = climbEdgeX;
                                catY = Clamp(catY, wr.Rect.Top + 26f * s, wr.Rect.Bottom - 16f * s);
                                vx = 0f; vy = 0f;
                                climbSubPhase = 6; // EdgeBrace
                                climbPhaseTimer = 0.16f;
                                squashX = 0.84f; squashY = 1.18f;
                                fx.AddParticle(ParticleKind.Shard, climbEdgeX, catY - 22f * s, -climbSide * 20f, 18f, 0.35f, 2.5f, Color.FromArgb(245, 225, 195));
                            }
                        }
                        else if (climbSubPhase == 6)
                        {
                            // EdgeBrace: brief squash contact braced against vertical border before pushing up
                            catX = climbEdgeX;
                            facing = climbSide < 0 ? 1 : -1;
                            climbPhaseTimer -= dt;
                            if (climbPhaseTimer <= 0f)
                            {
                                if (catY <= wr.Rect.Top + 44f * s)
                                {
                                    BeginHangOnWindowTop(wr, cornerHangX, -climbSide * 48f);
                                }
                                else
                                {
                                    climbSubPhase = 0;
                                    climbCycle = 0f;
                                }
                            }
                        }
                        else if (climbSubPhase == 0)
                        {
                            // Paw-over-paw alternating pull with tiny grip pause (~80ms)
                            climbCycle += dt * 3.1f;
                            float halfFrac = (climbCycle * 2f) % 1f;
                            catX = climbEdgeX;
                            facing = climbSide < 0 ? 1 : -1;

                            if (halfFrac < 0.68f)
                            {
                                float pullSpeed = 152f * s;
                                catY -= pullSpeed * dt;
                                climbParticleAccum += dt;
                                if (climbParticleAccum >= 0.40f)
                                {
                                    climbParticleAccum = 0f;
                                    fx.AddParticle(ParticleKind.Shard, climbEdgeX, catY - 24f * s, -climbSide * 18f, 22f, 0.35f, 2.5f, Color.FromArgb(245, 225, 195));
                                }
                            }

                            if (catY <= climbTargetY + 24f * s)
                            {
                                // Catch the roof corner lip into HangEdge!
                                BeginHangOnWindowTop(wr, cornerHangX, -climbSide * 42f);
                            }
                        }
                        else if (climbSubPhase == 1)
                        {
                            // Direct MantleUp (~0.35s)
                            climbMantleT += dt / 0.35f;
                            float endX = climbSide < 0 ? (wr.Rect.Left + 28f * s) : (wr.Rect.Right - 28f * s);
                            float t = Clamp(climbMantleT, 0f, 1f);
                            catX = climbEdgeX + (endX - climbEdgeX) * t;
                            catY = (climbTargetY + 14f * s) * (1f - t) + climbTargetY * t;
                            if (climbMantleT >= 1f)
                            {
                                catX = endX;
                                catY = climbTargetY;
                                facing = climbSide < 0 ? 1 : -1;
                                squashX = 1.16f; squashY = 0.86f;
                                SwitchState(CatState.Sit, (float)rng.Next(4, 10));
                            }
                        }
                        else
                        {
                            // Climb down the window side edge, then drop/hop gracefully onto floor
                            climbCycle += dt * 2.8f;
                            float halfFrac = (climbCycle * 2f) % 1f;
                            catX = climbEdgeX;
                            facing = climbSide < 0 ? 1 : -1;
                            if (halfFrac < 0.7f)
                            {
                                catY += 135f * s * dt;
                            }
                            if (catY >= climbTargetY)
                            {
                                catY = climbTargetY;
                                currentRoomHwnd = IntPtr.Zero;
                                ridingHwnd = IntPtr.Zero;
                                if (Math.Abs(floorY - catY) < 28f * s)
                                {
                                    catY = floorY;
                                    SwitchState(CatState.Sit, 4f);
                                }
                                else
                                {
                                    BeginJumpTo(Clamp(catX - climbSide * 24f * s, wa.Left + 36, wa.Right - 36), floorY, false, IntPtr.Zero, CatState.Sit, false, 0);
                                }
                            }
                        }
                    }
                    break;

                case CatState.HangEdge:
                    {
                        WindowRoom wr = FindRoomByHwnd(currentRoomHwnd);
                        bool tabEdgeNow;
                        float hangYNow;
                        if (wr == null || !CanHangOnWindow(wr, wa, out tabEdgeNow, out hangYNow))
                        {
                            currentRoomHwnd = IntPtr.Zero;
                            ridingHwnd = IntPtr.Zero;
                            isTabEdgeHang = false;
                            vx = 0f; vy = 20f;
                            SwitchState(CatState.Fall, 4f);
                            break;
                        }

                        isTabEdgeHang = tabEdgeNow;
                        hangAnchorOffsetY = hangYNow - wr.Rect.Top;
                        catX = Clamp(catX, wr.Rect.Left + 26f * settings.Scale, wr.Rect.Right - 26f * settings.Scale);
                        catY = hangYNow;

                        if (hangSubPhase == 0)
                        {
                            // Damped pendulum sway from momentum & paw shifts
                            hangSwingVel += (-18f * hangSwingAngle - 2.6f * hangSwingVel) * dt;
                            hangSwingAngle = Clamp(hangSwingAngle + hangSwingVel * dt, -26f, 26f);

                            // Occasional subtle re-grip / paw-slip shift (~4px dip then pull back up)
                            hangRegripTimer -= dt;
                            if (hangRegripTimer <= 0f)
                            {
                                hangRegripTimer = (float)(1.6 + rng.NextDouble() * 2.2);
                                hangRegripOffset = 4.2f;
                                hangSwingVel += (rng.Next(2) == 0 ? -1f : 1f) * 14f;
                            }
                            hangRegripOffset += (0f - hangRegripOffset) * Math.Min(1f, dt * 6.5f);

                            if (stateTimer <= 0f)
                            {
                                double exitRoll = rng.NextDouble();
                                if (!isTabEdgeHang && exitRoll < 0.42)
                                {
                                    hangSubPhase = 1; // MantleUp (small windows only)
                                    hangSubTimer = 0f;
                                }
                                else if (exitRoll < 0.78)
                                {
                                    hangSubPhase = 2; // JumpFromHang wind-up
                                    hangSubTimer = 0.20f;
                                    squashX = 1.12f; squashY = 0.88f;
                                }
                                else
                                {
                                    // Simple drop release
                                    currentRoomHwnd = IntPtr.Zero;
                                    ridingHwnd = IntPtr.Zero;
                                    isTabEdgeHang = false;
                                    vx = facing * 35f;
                                    vy = 25f;
                                    SwitchState(CatState.Fall, 4f);
                                }
                            }
                        }
                        else if (hangSubPhase == 1)
                        {
                            // MantleUp (~0.35s) onto rect.Top
                            hangSubTimer += dt / 0.35f;
                            hangSwingAngle *= Math.Max(0f, 1f - dt * 8f);
                            hangRegripOffset = 0f;
                            if (hangSubTimer >= 1f)
                            {
                                catY = wr.Rect.Top;
                                isTabEdgeHang = false;
                                squashX = 1.16f; squashY = 0.86f;
                                SwitchState(CatState.Sit, (float)rng.Next(5, 12));
                            }
                        }
                        else
                        {
                            // JumpFromHang (~0.20s push-off wind-up -> ballistic arc!)
                            hangSubTimer -= dt;
                            hangSwingAngle *= Math.Max(0f, 1f - dt * 8f);
                            if (hangSubTimer <= 0f)
                            {
                                isTabEdgeHang = false;
                                LaunchJumpFromHang(wr, wa);
                            }
                        }
                    }
                    break;

                case CatState.ParkourTraverse:
                    StepParkourTraverse(dt, wa);
                    break;

                case CatState.WaveHi:
                    vx = 0f;
                    if (stateTimer <= 0f)
                    {
                        SwitchState(CatState.Sit, (float)rng.Next(5, 11));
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
                        fx.AddScratch(sx, sy, true, side, currentRoomHwnd);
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
                        else if (clipSide == 2)
                        {
                            catX -= enterSpeed * dt;
                            if (catX < clipEdge - 48f * settings.Scale) EnterHiddenRoom();
                        }
                        else if (clipSide == 3)
                        {
                            catY += enterSpeed * dt;
                            if (catY > clipEdge + 54f * settings.Scale) EnterHiddenRoom();
                        }
                        else
                        {
                            catY -= enterSpeed * dt;
                            if (catY < clipEdge - 54f * settings.Scale) EnterHiddenRoom();
                        }
                    }
                    break;

                case CatState.Hidden:
                    if (stateTimer <= 0f)
                    {
                        if (oppositePortalPending)
                        {
                            BeginOppositeEdgeEmerge();
                        }
                        else if (exitToHomePending)
                        {
                            exitToHomePending = false;
                            BeginPeekAtHome();
                        }
                        else
                        {
                            BeginPeekFromAnotherRoom();
                        }
                    }
                    break;

                case CatState.Peek:
                    {
                        float peekDist = 4f * settings.Scale;
                        if (peekPhase == 0)
                        {
                            if (clipSide == 2) catX += (clipEdge + peekDist - catX) * Math.Min(1f, dt * 6f);
                            else if (clipSide == 1) catX += (clipEdge - peekDist - catX) * Math.Min(1f, dt * 6f);
                            else if (clipSide == 3) catY += (clipEdge + 18f * settings.Scale - catY) * Math.Min(1f, dt * 6f);
                            else if (clipSide == 4) catY += (clipEdge + 36f * settings.Scale - catY) * Math.Min(1f, dt * 6f);
                            if (stateTimer <= 0f)
                            {
                                peekPhase = 1;
                                stateTimer = oppositePortalQuickPeek ? (float)(0.35 + rng.NextDouble() * 0.30) : (float)(1.8 + rng.NextDouble() * 2.2);
                                oppositePortalQuickPeek = false;
                                if (portalHwnd != IntPtr.Zero && rng.NextDouble() < 0.32)
                                    TrySpeak(CatVoiceKind.Meow, false);
                            }
                        }
                        else
                        {
                            clipActive = false;
                            if (portalHwnd != IntPtr.Zero)
                            {
                                NativeMethods.RECT pr;
                                if (NativeMethods.GetWindowBounds(portalHwnd, out pr))
                                {
                                    currentRoomHwnd = portalHwnd;
                                    ridingHwnd = portalHwnd;
                                    ridingRect = pr.ToRectangle();
                                    WindowRoom wr = FindRoomByHwnd(portalHwnd);
                                    bool canPerchTop = (wr != null && wr.IsSmallRoom && wr.HasHeadroom);

                                    if (clipSide == 3 && portalEdgeKind == 2 && canPerchTop)
                                    {
                                        catY = pr.Top;
                                        SwitchState(CatState.Walk, 5.0f);
                                        PickWalkTargetOnCurrentSurface();
                                    }
                                    else if (clipSide == 3 && portalEdgeKind == 3)
                                    {
                                        // Pulled up over bottom edge onto bottom border inside window
                                        catY = Math.Min(wa.Bottom, pr.Bottom - 2f);
                                        squashX = 1.15f; squashY = 0.85f;
                                        SwitchState(CatState.Sit, 4.5f);
                                    }
                                    else if (clipSide == 4)
                                    {
                                        // Peeking down from top border of large window -> hop cleanly to bottom border of room
                                        float destY = Math.Min(wa.Bottom, pr.Bottom - 2f);
                                        BeginJumpTo(Clamp(catX, pr.Left + 36, pr.Right - 36), destY, false, IntPtr.Zero, CatState.Sit, false, 0);
                                        afterJumpRoomHwnd = portalHwnd;
                                        currentRoomHwnd = portalHwnd;
                                        ridingHwnd = portalHwnd;
                                        jumpToWindow = false;
                                    }
                                    else
                                    {
                                        catX = clipSide == 2 ? pr.Left + 36 : pr.Right - 36;
                                        facing = clipSide == 2 ? 1 : -1;
                                        catY = canPerchTop ? pr.Top : Math.Min(wa.Bottom, pr.Bottom - 2f);
                                        squashX = 1.15f; squashY = 0.85f;
                                        SwitchState(CatState.Sit, 4.0f);
                                    }
                                }
                                else
                                {
                                    currentRoomHwnd = IntPtr.Zero;
                                    ridingHwnd = IntPtr.Zero;
                                    SwitchState(CatState.Fall, 4f);
                                }
                            }
                            else
                            {
                                currentRoomHwnd = IntPtr.Zero;
                                ridingHwnd = IntPtr.Zero;
                                catX = clipSide == 2 ? wa.Left + 36 : wa.Right - 36;
                                RequestFacing(clipSide == 2 ? 1 : -1, true);
                                if (oppositePortalWasHanging)
                                {
                                    oppositePortalWasHanging = false;
                                    parkourPhase = 4;
                                    parkourHangY = wa.Top + 44f * settings.Scale;
                                    parkourShimmyDir = (clipSide == 2) ? 1f : -1f;
                                    parkourTimer = 1.2f;
                                    parkourInAir = false;
                                    parkourIsSmallWindow = false;
                                    isTabEdgeHang = true;
                                    hangSubPhase = 0;
                                    hangSwingVel = parkourShimmyDir * 32f;
                                    SwitchState(CatState.ParkourTraverse, 18f);
                                }
                                else if (oppositePortalMidPeekHop)
                                {
                                    oppositePortalMidPeekHop = false;
                                    float hopX = clipSide == 2 ? wa.Left + 110f * settings.Scale : wa.Right - 110f * settings.Scale;
                                    BeginJumpTo(hopX, wa.Bottom, false, IntPtr.Zero, CatState.Sit, false, 0);
                                }
                                else
                                {
                                    catY = floorY;
                                    SwitchState(CatState.Walk, 5.0f);
                                    PickWalkTargetOnCurrentSurface();
                                }
                            }
                        }
                    }
                    break;

                case CatState.PounceCursor:
                    {
                        float s = settings.Scale;
                        float surfMinX = (currentRoomHwnd != IntPtr.Zero) ? (ridingRect.Left + 24f * s) : (wa.Left + 24f * s);
                        float surfMaxX = (currentRoomHwnd != IntPtr.Zero) ? (ridingRect.Right - 24f * s) : (wa.Right - 24f * s);
                        float surfFloorY = GetCurrentSurfaceFloorY();

                        if (pouncePhase == 0)
                        {
                            // LockOn (~0.35-0.55s)
                            if (Math.Abs(pounceTargetSpot.X - catX) > 28f * s)
                                RequestFacing((pounceTargetSpot.X >= catX) ? 1 : -1, false);
                            squashX = 1.08f; squashY = 0.92f;
                            pounceTimer -= dt;
                            if (pounceTimer <= 0f)
                            {
                                float hDist = Math.Abs(pounceTargetSpot.X - catX);
                                float backX = catX - facing * (42f * s);
                                if (hDist < 135f * s && backX >= surfMinX && backX <= surfMaxX)
                                {
                                    pouncePhase = 1; // RunUpBackStep
                                    pounceBackTargetX = backX;
                                }
                                else
                                {
                                    pouncePhase = 2; // StalkWiggle
                                    pounceTimer = 0.45f + (float)(rng.NextDouble() * 0.30);
                                    TrySpeak(CatVoiceKind.Trill, false);
                                }
                            }
                        }
                        else if (pouncePhase == 1)
                        {
                            // RunUpBackStep: small step back for runway space
                            float dx = pounceBackTargetX - catX;
                            if (Math.Abs(dx) <= 6f * s)
                            {
                                vx = 0f;
                                facing = (pounceTargetSpot.X >= catX) ? 1 : -1;
                                pouncePhase = 2;
                                pounceTimer = 0.45f + (float)(rng.NextDouble() * 0.30);
                                TrySpeak(CatVoiceKind.Trill, false);
                            }
                            else
                            {
                                int moveDir = dx >= 0 ? 1 : -1;
                                facing = moveDir;
                                float spd = 82f * s;
                                vx = moveDir * spd;
                                catX = Clamp(catX + vx * dt, surfMinX, surfMaxX);
                                walkDist += spd * dt;
                            }
                        }
                        else if (pouncePhase == 2)
                        {
                            // StalkWiggle (~0.45-0.75s): low pounce crouch + butt wiggle
                            facing = (pounceTargetSpot.X >= catX) ? 1 : -1;
                            vx = 0f;
                            squashX = 1.15f; squashY = 0.80f;
                            pounceTimer -= dt;
                            if (pounceTimer <= 0f)
                            {
                                pouncePhase = 3; // SprintRunUp
                                pounceRunStartX = catX;
                                pounceTimer = 0.22f + (float)(rng.NextDouble() * 0.20);
                            }
                        }
                        else if (pouncePhase == 3)
                        {
                            // SprintRunUp: explosive 40-75px run-up toward cursor X
                            if (Math.Abs(pounceTargetSpot.X - catX) > 28f * s)
                                RequestFacing((pounceTargetSpot.X >= catX) ? 1 : -1, false);
                            float spd = 235f * s * Math.Max(0.15f, Math.Abs(visualFacing));
                            vx = facing * spd;
                            catX = Clamp(catX + vx * dt, surfMinX, surfMaxX);
                            walkDist += Math.Abs(vx) * dt * 1.4f;
                            pounceTimer -= dt;

                            float covered = Math.Abs(catX - pounceRunStartX);
                            bool hitBoundary = (catX <= surfMinX + 2f || catX >= surfMaxX - 2f);
                            if (pounceTimer <= 0f || covered >= 72f * s || hitBoundary || Math.Abs(pounceTargetSpot.X - catX) <= 52f * s)
                            {
                                LaunchStableCursorPounceJump(wa, surfFloorY);
                            }
                        }
                        else
                        {
                            // Phase 5: OutcomeCheck after landing!
                            if (stateTimer > 0.72f)
                            {
                                // Evaluate once right on landing
                                bool caught = Dist(cp.X, cp.Y, pounceTargetSpot.X, pounceTargetSpot.Y) <= 54f * s;
                                if (caught)
                                {
                                    happyBlinkTimer = 1.2f;
                                    squashX = 1.18f; squashY = 0.84f;
                                    fx.AddParticle(ParticleKind.Exclaim, cp.X, cp.Y - 14, rng.Next(-14, 15), -30, 0.6f, 11, Color.FromArgb(255, 200, 50));
                                    TrySpeak(CatVoiceKind.Trill, false);
                                    SwitchState(CatState.SwatCursor, 1.4f);
                                    break;
                                }
                                else
                                {
                                    // Mouse moved away mid-jump -> confused cat!
                                    fx.AddParticle(ParticleKind.Question, catX + facing * 8f * s, catY - 58f * s, 0, -24, 1.1f, 12, Color.FromArgb(255, 205, 80));
                                    stateTimer = 0.65f;
                                }
                            }
                            if (stateTimer <= 0f)
                            {
                                SwitchState(CatState.Sit, (float)rng.Next(4, 10));
                            }
                        }
                    }
                    break;

                case CatState.GrabCursorRun:
                    {
                        float s = settings.Scale;
                        float surfMinX = (currentRoomHwnd != IntPtr.Zero) ? (ridingRect.Left + 24f * s) : (wa.Left + 24f * s);
                        float surfMaxX = (currentRoomHwnd != IntPtr.Zero) ? (ridingRect.Right - 24f * s) : (wa.Right - 24f * s);

                        // Instant safety escapes: Escape key or fresh mouse button press (rising edge after tray-click grace)
                        bool escDown = (NativeMethods.GetAsyncKeyState(NativeMethods.VK_ESCAPE) & 0x8000) != 0;
                        bool btnDown = (NativeMethods.GetAsyncKeyState(NativeMethods.VK_LBUTTON) & 0x8000) != 0 ||
                                       (NativeMethods.GetAsyncKeyState(NativeMethods.VK_RBUTTON) & 0x8000) != 0;
                        if (grabStartGraceTimer > 0f) grabStartGraceTimer -= dt;
                        if (!btnDown) grabButtonsWereReleased = true;
                        bool freshBtnPress = btnDown && !grabPrevBtnDown && grabButtonsWereReleased && grabStartGraceTimer <= 0f;
                        grabPrevBtnDown = btnDown;

                        if (escDown)
                        {
                            fx.AddParticle(ParticleKind.Exclaim, catX, catY - 58f * s, 0, -26, 0.85f, 13, Color.FromArgb(255, 198, 42));
                            ReleaseCursorGrab(false);
                            break;
                        }
                        if (freshBtnPress && grabPhase == 3)
                        {
                            ReleaseCursorGrab(false);
                            break;
                        }

                        if (grabPhase == 0)
                        {
                            // Phase 0: StalkLock (0.35-0.50s)
                            grabTargetX = cp.X;
                            grabTargetY = cp.Y;
                            if (Math.Abs(grabTargetX - catX) > 24f * s)
                                RequestFacing(grabTargetX >= catX ? 1 : -1, false);
                            vx = 0f;
                            squashX = 1.12f; squashY = 0.84f;
                            grabTimer -= dt;
                            if (grabTimer <= 0f)
                            {
                                grabPhase = 1;
                                grabTimer = (float)(0.22 + rng.NextDouble() * 0.20);
                            }
                        }
                        else if (grabPhase == 1)
                        {
                            // Phase 1: RunUp (short back-step if very close, else quick sprint toward cursor X)
                            grabTargetX = cp.X;
                            grabTargetY = cp.Y;
                            float dx = grabTargetX - catX;
                            float spd;
                            if (Math.Abs(dx) < 120f * s)
                            {
                                int awayDir = (dx >= 0f) ? -1 : 1;
                                float nextX = catX + awayDir * 95f * s * dt;
                                if (nextX >= surfMinX && nextX <= surfMaxX)
                                {
                                    RequestFacing(awayDir, false);
                                    spd = 95f * s * Math.Max(0.15f, Math.Abs(visualFacing));
                                    vx = awayDir * spd;
                                    catX = Clamp(catX + vx * dt, surfMinX, surfMaxX);
                                    walkDist += Math.Abs(vx) * dt;
                                }
                                else
                                {
                                    vx = 0f;
                                    RequestFacing(dx >= 0f ? 1 : -1, false);
                                }
                            }
                            else
                            {
                                int towardDir = (dx >= 0f) ? 1 : -1;
                                RequestFacing(towardDir, false);
                                spd = 250f * s * Math.Max(0.15f, Math.Abs(visualFacing));
                                vx = towardDir * spd;
                                catX = Clamp(catX + vx * dt, surfMinX, surfMaxX);
                                walkDist += Math.Abs(vx) * dt * 1.4f;
                            }

                            grabTimer -= dt;
                            if (grabTimer <= 0f || (Math.Abs(grabTargetX - catX) <= 72f * s && Math.Abs(grabTargetX - catX) >= 34f * s))
                            {
                                // Launch Phase 2 parabolic leap aiming head/front paws at cursor position!
                                grabPhase = 2;
                                grabStartX = catX;
                                grabStartY = catY;
                                float aimDir = (grabTargetX >= grabStartX) ? 1f : -1f;
                                float landFootX = grabTargetX - aimDir * 14f * s;
                                float landFootY = grabTargetY + 26f * s;
                                float G = 1280f * s;
                                float jdx = landFootX - grabStartX;
                                float apexClear = Math.Max(38f * s, Math.Min(92f * s, Math.Abs(jdx) * 0.16f));
                                float apexY = Math.Min(grabStartY, landFootY) - apexClear;
                                float tUp = (float)Math.Sqrt(2.0 * Math.Max(4f, grabStartY - apexY) / G);
                                float tDown = (float)Math.Sqrt(2.0 * Math.Max(4f, landFootY - apexY) / G);
                                grabLeapDur = Math.Max(0.24f, Math.Min(0.82f, tUp + tDown));
                                vx = jdx / grabLeapDur;
                                vy = -G * tUp;
                                grabLeapT = 0f;
                                RequestFacing(aimDir >= 0f ? 1 : -1, true);
                                currentRoomHwnd = IntPtr.Zero;
                                ridingHwnd = IntPtr.Zero;
                                clipActive = false;
                                squashX = 0.88f; squashY = 1.18f;
                            }
                        }
                        else if (grabPhase == 2)
                        {
                            // Phase 2: LeapToGrab (parabolic flight over desktop or any open window)
                            float G = 1280f * s;
                            catX += vx * dt;
                            catY += vy * dt;
                            vy += G * dt;
                            grabLeapT += dt / Math.Max(0.18f, grabLeapDur);

                            // Check generous catch radius around Minky's head/front paws
                            float pawX = catX + visualFacing * 14f * s;
                            float pawY = catY - 26f * s;
                            float liveDist = Dist(cp.X, cp.Y, pawX, pawY);
                            if (grabLeapT >= 1f || (grabLeapT >= 0.65f && liveDist <= 56f * s))
                            {
                                if (grabLeapT >= 1f)
                                {
                                    catX = grabTargetX - visualFacing * 14f * s;
                                    catY = grabTargetY + 26f * s;
                                    pawX = catX + visualFacing * 14f * s;
                                    pawY = catY - 26f * s;
                                    liveDist = Dist(cp.X, cp.Y, pawX, pawY);
                                }
                                if (liveDist > 76f * s)
                                {
                                    // Cursor escaped mid-leap!
                                    fx.AddParticle(ParticleKind.Question, catX, catY - 56f * s, 0, -24, 1.0f, 12, Color.FromArgb(255, 205, 80));
                                    hasLastSetCursorPos = false;
                                    grabHasCarried = false;
                                    vx = facing * 35f;
                                    vy = 20f;
                                    SwitchState(catY < wa.Bottom - 10f ? CatState.Fall : CatState.Sit, 4f);
                                    break;
                                }

                                // Caught the cursor!
                                grabPhase = 3;
                                grabHasCarried = true;
                                grabCarryRemaining = (float)(3.0 + rng.NextDouble() * 2.0);
                                grabReversalsLeft = rng.Next(1, 3);
                                grabRunSpeed = (float)(250.0 + rng.NextDouble() * 50.0);
                                grabCarryTicks = 0;
                                grabSetFailCount = 0;
                                grabStatusNote = "";
                                vy = 0f;
                                vx = facing * grabRunSpeed * s;
                                squashX = 1.24f; squashY = 0.78f;
                                fx.AddParticle(ParticleKind.Exclaim, catX + facing * 12f * s, catY - 56f * s, rng.Next(-12, 13), -28, 0.75f, 12, Color.FromArgb(255, 200, 50));
                                TrySpeak(rng.Next(2) == 0 ? CatVoiceKind.Trill : CatVoiceKind.Squeak, true);

                                int initX = (int)Math.Round(Clamp(catX + visualFacing * 20f * s, wa.Left + 18, wa.Right - 18));
                                int initY = (int)Math.Round(Clamp(catY - 26f * s, wa.Top + 18, wa.Bottom - 18));
                                bool okInit = NativeMethods.SetCursorPos(initX, initY);
                                lastSetCursorPos = new Point(initX, initY);
                                hasLastSetCursorPos = true;
                                if (!okInit) grabSetFailCount++;
                            }
                        }
                        else if (grabPhase == 3)
                        {
                            // Pull-away safety escape (>120px away from lastSetCursorPos AFTER >= 2 carry ticks!)
                            if (hasLastSetCursorPos && grabCarryTicks >= 2)
                            {
                                float drift = Dist(cp.X, cp.Y, lastSetCursorPos.X, lastSetCursorPos.Y);
                                if (drift > 120f)
                                {
                                    // If SetCursorPos failed previously or cursor stayed stuck without moving, suspect UIPI/Admin window
                                    if (grabSetFailCount >= 2)
                                    {
                                        grabStatusNote = "Cursor grab blocked (Admin/UIPI window?)";
                                        ReleaseCursorGrab(false);
                                    }
                                    else
                                    {
                                        fx.AddParticle(ParticleKind.Question, catX, catY - 56f * s, 0, -26, 0.9f, 12, Color.FromArgb(255, 205, 80));
                                        ReleaseCursorGrab(true);
                                    }
                                    break;
                                }
                            }

                            grabCarryRemaining -= dt;
                            if (catY < wa.Bottom - 2f)
                            {
                                // Carry cursor smoothly down under gravity onto taskbar or a small window ledge
                                vy += 980f * dt;
                                float nextY = catY + vy * dt;
                                WindowRoom ledge = (vy > 0f) ? FindWindowLedgeBelow(catX, nextY) : null;
                                if (ledge != null && nextY >= ledge.Rect.Top && catY <= ledge.Rect.Top + 18f)
                                {
                                    catY = ledge.Rect.Top;
                                    vy = 0f;
                                    squashX = 1.20f; squashY = 0.82f;
                                }
                                else if (nextY >= wa.Bottom)
                                {
                                    catY = wa.Bottom;
                                    vy = 0f;
                                    squashX = 1.24f; squashY = 0.78f;
                                }
                                else
                                {
                                    catY = nextY;
                                    catX = Clamp(catX + facing * 75f * s * dt, wa.Left + 24f * s, wa.Right - 24f * s);
                                }
                            }
                            else
                            {
                                catY = wa.Bottom;
                                vy = 0f;
                                float turnBrake = Math.Max(0.15f, Math.Abs(visualFacing));
                                vx = facing * grabRunSpeed * s * turnBrake;
                                catX += vx * dt;
                                walkDist += Math.Abs(vx) * dt * 1.45f;

                                pawPrintTimer -= dt;
                                if (pawPrintTimer <= 0f)
                                {
                                    pawPrintTimer = 0.22f;
                                    fx.AddPawPrint(catX, catY - 2f, facing > 0 ? 90f : -90f, IntPtr.Zero);
                                }

                                if (catX <= wa.Left + 48f * s && facing < 0)
                                {
                                    catX = wa.Left + 48f * s;
                                    if (grabReversalsLeft > 0) { grabReversalsLeft--; RequestFacing(1, false); }
                                    else grabCarryRemaining = 0f;
                                }
                                else if (catX >= wa.Right - 48f * s && facing > 0)
                                {
                                    catX = wa.Right - 48f * s;
                                    if (grabReversalsLeft > 0) { grabReversalsLeft--; RequestFacing(-1, false); }
                                    else grabCarryRemaining = 0f;
                                }
                            }

                            // Hold cursor right at mouth/front paws (no ClipCursor) + track UIPI failures
                            int carryX = (int)Math.Round(Clamp(catX + visualFacing * 20f * s, wa.Left + 18, wa.Right - 18));
                            int carryY = (int)Math.Round(Clamp(catY - 26f * s, wa.Top + 18, wa.Bottom - 18));
                            bool setOk = NativeMethods.SetCursorPos(carryX, carryY);
                            NativeMethods.POINT verifyCp;
                            bool stuckFar = false;
                            if (NativeMethods.GetCursorPos(out verifyCp))
                            {
                                if (Dist(verifyCp.X, verifyCp.Y, carryX, carryY) > 100f)
                                    stuckFar = true;
                            }
                            if (!setOk || stuckFar)
                            {
                                grabSetFailCount++;
                                if (grabSetFailCount >= 3)
                                {
                                    grabStatusNote = "Cursor grab blocked (Admin/UIPI window?)";
                                    fx.AddParticle(ParticleKind.Question, catX, catY - 56f * s, 0, -24, 1.0f, 12, Color.FromArgb(255, 205, 80));
                                    ReleaseCursorGrab(false);
                                    break;
                                }
                            }
                            else
                            {
                                grabSetFailCount = 0;
                            }
                            lastSetCursorPos = new Point(carryX, carryY);
                            hasLastSetCursorPos = true;
                            grabCarryTicks++;

                            if (grabCarryRemaining <= 0f)
                            {
                                // Transition to Phase 4: smooth brake & release right where paws drop it
                                grabPhase = 4;
                                grabTimer = 0.60f;
                                hasLastSetCursorPos = false;
                                grabHasCarried = false;
                                grabCarryTicks = 0;
                                grabSetFailCount = 0;
                                SetCooldown(CatAction.GrabCursor, 55f, 120f);
                                fx.AddParticle(ParticleKind.Heart, catX + facing * 10f * s, catY - 56f * s, rng.Next(-10, 11), -28, 1.0f, 9f, Color.FromArgb(255, 110, 140));
                                TrySpeak(rng.Next(2) == 0 ? CatVoiceKind.Purr : CatVoiceKind.Trill, false);
                            }
                        }
                        else
                        {
                            // Phase 4: Release brake smoothly & sit watching cursor
                            vx *= Math.Max(0f, 1f - dt * 8f);
                            catX = Clamp(catX + vx * dt, wa.Left + 24f * s, wa.Right - 24f * s);
                            walkDist += Math.Abs(vx) * dt;
                            grabTimer -= dt;
                            if (grabTimer <= 0f)
                            {
                                vx = 0f;
                                if (catY < wa.Bottom - 8f)
                                {
                                    vy = 0f;
                                    SwitchState(CatState.Fall, 4f);
                                }
                                else
                                {
                                    SwitchState(CatState.Sit, (float)rng.Next(5, 12));
                                }
                            }
                        }
                    }
                    break;

                case CatState.ChaseMouse:
                    {
                        if (chaseWiggling)
                        {
                            if (Math.Abs(cp.X - catX) > 28f * settings.Scale)
                                RequestFacing(cp.X >= catX ? 1 : -1, false);
                            if (stateTimer <= 0f)
                            {
                                chaseWiggling = false;
                                if (isCursorFollowing)
                                {
                                    isCursorFollowing = false;
                                    SwitchState(CatState.Walk, cursorFollowTimer);
                                    break;
                                }
                                // Pounce toward cursor with a real ballistic jump!
                                float pounceFloor = GetCurrentSurfaceFloorY();
                                float landX = Clamp(cp.X, wa.Left + 28, wa.Right - 28);
                                float landY = pounceFloor;
                                WindowRoom winTarget = null;
                                bool toWin = false;

                                if (currentRoomHwnd != IntPtr.Zero)
                                {
                                    landX = Clamp(cp.X, ridingRect.Left + 22, ridingRect.Right - 22);
                                    winTarget = FindRoomByHwnd(currentRoomHwnd);
                                    toWin = (winTarget != null && Math.Abs(landY - winTarget.Rect.Top) < 12);
                                }
                                else
                                {
                                    // Check if cursor is over a reachable icon or small window roof!
                                    DesktopIconInfo ic = FindIconNearPoint(cp.X, cp.Y, 72f);
                                    if (ic != null && Math.Abs(ic.ScreenPos.X + 28 - catX) <= 300f * settings.Scale &&
                                        catY - (ic.ScreenPos.Y + 6) <= 240f * settings.Scale)
                                    {
                                        landX = ic.ScreenPos.X + 28f;
                                        landY = ic.ScreenPos.Y + 6f;
                                        targetIcon = ic;
                                        isPerchedOnIcon = true;
                                    }
                                    else
                                    {
                                        for (int i = 0; i < rooms.Count; i++)
                                        {
                                            WindowRoom wr = rooms[i];
                                            if (wr.IsClimbable && cp.X >= wr.Rect.Left + 16 && cp.X <= wr.Rect.Right - 16 &&
                                                Math.Abs(cp.Y - wr.Rect.Top) < 70f &&
                                                Math.Abs(cp.X - catX) <= 300f * settings.Scale &&
                                                catY - wr.Rect.Top <= 240f * settings.Scale)
                                            {
                                                landX = cp.X;
                                                landY = wr.Rect.Top;
                                                winTarget = wr;
                                                toWin = true;
                                                break;
                                            }
                                        }
                                    }
                                }

                                BeginJumpTo(landX, landY, toWin, winTarget != null ? winTarget.Hwnd : IntPtr.Zero, CatState.Sit, false, 0);
                            }
                            break;
                        }
                        if (stateTimer <= 0f) SwitchState(CatState.Sit, 3.0f);
                    }
                    break;

                case CatState.SwatCursor:
                    {
                        if (Math.Abs(cp.X - catX) > 28f * settings.Scale)
                            RequestFacing(cp.X >= catX ? 1 : -1, false);
                        if (pawCooldown <= 0f && Dist(cp.X, cp.Y, catX + facing * 14f * settings.Scale, catY - 46f * settings.Scale) < 62f * settings.Scale)
                        {
                            pawCooldown = 0.75f;
                            squashX = 1.15f; squashY = 0.86f;
                            fx.AddParticle(ParticleKind.Exclaim, cp.X, cp.Y - 12, rng.Next(-18, 19), -32, 0.55f, 10, Color.FromArgb(255, 200, 50));
                            TrySpeak(CatVoiceKind.Trill, false);
                        }
                        if (stateTimer <= 0f) SwitchState(CatState.Sit, 4.0f);
                    }
                    break;

                case CatState.BatIcon:
                    {
                        if (targetIcon == null) { ChooseNextBehavior(); break; }
                        // Swat playfully from icon perch (already landed via ballistic jump!)
                        if (Math.Abs(targetIcon.ScreenPos.X + 28 - catX) > 28f * settings.Scale)
                            RequestFacing((targetIcon.ScreenPos.X + 28 >= catX) ? 1 : -1, false);
                        if (stateTimer <= 0.55f && pawCooldown <= 0f)
                        {
                            pawCooldown = 1.5f;
                            int pushDir = rng.Next(2) == 0 ? -1 : 1;
                            if (settings.MischiefMode)
                            {
                                iconHelper.NudgeIcon(targetIcon, pushDir * rng.Next(10, 22), rng.Next(-6, 8));
                            }
                            fx.AddParticle(ParticleKind.Question, targetIcon.ScreenPos.X + 32, targetIcon.ScreenPos.Y, pushDir * 14, -30, 0.85f, 11, Color.FromArgb(255, 205, 80));
                            squashX = 1.2f; squashY = 0.82f;
                            TrySpeak(CatVoiceKind.Trill, false);
                        }
                        if (stateTimer <= 0f)
                        {
                            targetIcon = null;
                            isPerchedOnIcon = false;
                            // Jump playfully back down or sit on icon
                            if (rng.NextDouble() < 0.65)
                                BeginJumpTo(Clamp(catX + rng.Next(-90, 91), wa.Left + 36, wa.Right - 36), wa.Bottom, false, IntPtr.Zero, CatState.Sit, false, 0);
                            else
                                SwitchState(CatState.Sit, (float)rng.Next(6, 14));
                        }
                    }
                    break;

                case CatState.PressBell:
                    {
                        Rectangle bell;
                        NativeMethods.GetNotificationBellArea(out bell);
                        float goalX = bell.Left + bell.Width * 0.42f;
                        catY = floorY;
                        currentRoomHwnd = IntPtr.Zero;
                        ridingHwnd = IntPtr.Zero;
                        float dx = goalX - catX;
                        if (Math.Abs(dx) > 12f && bellActionDone == 0f)
                        {
                            facing = dx >= 0 ? 1 : -1;
                            float spd = 105f * settings.Scale;
                            vx = facing * spd;
                            catX += vx * dt;
                            walkDist += spd * dt;
                        }
                        else if (bellActionDone == 0f)
                        {
                            vx = 0f;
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
                            SwitchState(CatState.Run, 1.4f);
                        }
                    }
                    break;

                case CatState.PushMug:
                    {
                        if (!fx.Mug.Active || currentRoomHwnd == IntPtr.Zero)
                        {
                            ChooseNextBehavior();
                            break;
                        }
                        float edgeX = ridingRect.Right - 14;
                        float dx = (edgeX - 38) - catX;
                        if (mugPushProgress == 0f && Math.Abs(dx) > 10f)
                        {
                            facing = dx >= 0 ? 1 : -1;
                            vx = facing * 85f * settings.Scale;
                            catX += vx * dt;
                            walkDist += 85f * settings.Scale * dt;
                        }
                        else
                        {
                            vx = 0f;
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
                                    TrySpeak(CatVoiceKind.Purr, false);
                                }
                            }
                            if (fx.Mug.Falling || stateTimer <= 0f)
                            {
                                mugPushProgress = 0f;
                                SwitchState(CatState.Sit, 4.0f);
                            }
                        }
                    }
                    break;

                case CatState.PlayYarn:
                    {
                        if (!fx.Yarn.Active) { ChooseNextBehavior(); break; }
                        float dx = fx.Yarn.X - catX;
                        if (Math.Abs(dx) > 28f * settings.Scale)
                            RequestFacing(dx >= 0 ? 1 : -1, false);
                        if (Math.Abs(dx) > 28f)
                        {
                            float spd = 210f * settings.Scale * Math.Max(0.15f, Math.Abs(visualFacing));
                            vx = facing * spd;
                            catX += vx * dt;
                            walkDist += Math.Abs(vx) * dt * 1.3f;
                        }
                        else if (Math.Abs(fx.Yarn.Y - (catY - 12)) < 45f && pawCooldown <= 0f)
                        {
                            vx = 0f;
                            pawCooldown = 0.65f;
                            fx.Yarn.Vx = facing * rng.Next(200, 320);
                            fx.Yarn.Vy = -rng.Next(180, 260);
                            squashX = 1.2f; squashY = 0.82f;
                            TrySpeak(CatVoiceKind.Trill, true);
                        }
                        if (stateTimer <= 0f)
                        {
                            vx = 0f;
                            fx.Yarn.Active = false;
                            SwitchState(CatState.Sit, 4.0f);
                        }
                    }
                    break;

                case CatState.ChaseLaser:
                    {
                        if (!fx.LaserActive) { vx = 0f; SwitchState(CatState.Sit, 3.0f); break; }
                        float dx = fx.LaserX - catX;
                        if (Math.Abs(dx) > 28f * settings.Scale)
                            RequestFacing(dx >= 0 ? 1 : -1, false);
                        float spd = 290f * settings.Scale * Math.Max(0.15f, Math.Abs(visualFacing));
                        if (Math.Abs(dx) > 12f)
                        {
                            vx = facing * spd;
                            catX += vx * dt;
                            walkDist += Math.Abs(vx) * dt * 1.7f;
                        }
                        else vx = 0f;

                        if (fx.LaserY < catY - 70 && Math.Abs(dx) < 85 && stateTimer > 0.5f)
                        {
                            BeginJumpTo(fx.LaserX, Math.Min(floorY, fx.LaserY + 24), false, IntPtr.Zero, CatState.ChaseLaser, false, 0);
                            stateTimer = 0.4f;
                        }
                    }
                    break;

                case CatState.EatTreat:
                    {
                        if (!fx.Fish.Active) { ChooseNextBehavior(); break; }
                        float dx = fx.Fish.X - catX;
                        if (Math.Abs(dx) > 28f * settings.Scale)
                            RequestFacing(dx >= 0 ? 1 : -1, false);
                        catY = floorY;
                        if (Math.Abs(dx) > 18f)
                        {
                            float spd = 190f * settings.Scale * Math.Max(0.15f, Math.Abs(visualFacing));
                            vx = facing * spd;
                            catX += vx * dt;
                            walkDist += Math.Abs(vx) * dt * 1.3f;
                        }
                        else if (fx.Fish.Landed)
                        {
                            vx = 0f;
                            fx.Fish.Active = false;
                            mood = Math.Min(100, mood + 20);
                            energy = Math.Min(100, energy + 15);
                            happyBlinkTimer = 2.0f;
                            fx.AddParticle(ParticleKind.Heart, catX, catY - 56 * settings.Scale, 0, -34, 1.3f, 12, Color.FromArgb(255, 96, 134));
                            fx.AddParticle(ParticleKind.Heart, catX + 14, catY - 46 * settings.Scale, 14, -26, 1.1f, 9, Color.FromArgb(255, 130, 160));
                            TrySpeak(CatVoiceKind.Purr, true);
                            SwitchState(CatState.Groom, 5.2f);
                        }
                        if (stateTimer <= 0f) { vx = 0f; fx.Fish.Active = false; ChooseNextBehavior(); }
                    }
                    break;
            }
        }

        private bool HandleApproachArrival()
        {
            if (approachGoal == ApproachGoal.None) return false;
            float s = settings.Scale;
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;

            if (approachGoal == ApproachGoal.ClimbWindowSide)
            {
                WindowRoom wr = FindRoomByHwnd(approachHwnd);
                approachGoal = ApproachGoal.None;
                if (wr == null || !wr.IsClimbable) return false;
                float edgeX = approachSide < 0 ? wr.Rect.Left - 8f * s : wr.Rect.Right + 8f * s;
                float grabY = Clamp(wr.Rect.Bottom - 26f * s, wr.Rect.Top + 42f * s, wr.Rect.Bottom - 16f * s);
                currentRoomHwnd = wr.Hwnd;
                ridingHwnd = wr.Hwnd;
                ridingRect = wr.Rect;
                roomVisitTimer = (float)rng.Next(20, 44);
                climbSide = approachSide;
                climbEdgeX = edgeX;
                climbTargetY = wr.Rect.Top;

                if (climbHasRunway && Math.Abs(catX - climbRunwayX) <= 32f * s)
                {
                    climbSubPhase = 3; // RunUpCrouch -> Sprint -> LaunchToWall -> EdgeBrace -> HangEdge!
                    climbPhaseTimer = 0.24f;
                    facing = climbSide < 0 ? 1 : -1;
                    SwitchState(CatState.Climb, 10f);
                    return true;
                }
                if (Math.Abs(catY - grabY) <= 34f * s && Math.Abs(catX - edgeX) <= 30f * s)
                {
                    climbSubPhase = 0;
                    climbCycle = 0f;
                    catX = climbEdgeX;
                    catY = grabY;
                    facing = climbSide < 0 ? 1 : -1;
                    SwitchState(CatState.Climb, 9f);
                    return true;
                }
                else if (Math.Abs(catX - edgeX) <= 260f * s && catY - grabY <= 240f * s)
                {
                    BeginJumpTo(edgeX, grabY, false, wr.Hwnd, CatState.Climb, true, approachSide);
                    return true;
                }
                currentRoomHwnd = IntPtr.Zero;
                ridingHwnd = IntPtr.Zero;
                return false;
            }
            else if (approachGoal == ApproachGoal.BatIconTarget || approachGoal == ApproachGoal.HopToTarget)
            {
                float gx = hopGoalX;
                float gy = hopGoalY;
                bool isBat = (approachGoal == ApproachGoal.BatIconTarget);

                float sx, sy;
                bool finalStep;
                IntPtr stepWin;
                if (PlanJumpStepToward(gx, gy, out sx, out sy, out finalStep, out stepWin))
                {
                    if (finalStep) approachGoal = ApproachGoal.None;
                    CatState nextSt = (finalStep && isBat) ? CatState.BatIcon : CatState.Sit;
                    BeginJumpTo(sx, sy, stepWin != IntPtr.Zero, stepWin, nextSt, false, 0);
                    return true;
                }
                approachGoal = ApproachGoal.None;
                return false;
            }
            else if (approachGoal == ApproachGoal.EnterWindowEdge)
            {
                WindowRoom wr = FindRoomByHwnd(approachHwnd);
                approachGoal = ApproachGoal.None;
                if (wr == null) return false;
                BeginEnterWindowEdge(wr.Hwnd, wr.Rect, approachSide < 0 ? 1 : 2, false);
                return true;
            }
            return false;
        }

        private bool PlanJumpStepToward(float gx, float gy, out float stepX, out float stepY, out bool finalStep, out IntPtr stepWin)
        {
            float s = settings.Scale;
            float maxUp = 240f * s;
            float maxHoriz = 300f * s;
            stepWin = IntPtr.Zero;

            if (catY - gy <= maxUp && Math.Abs(gx - catX) <= maxHoriz)
            {
                stepX = gx;
                stepY = gy;
                finalStep = true;
                return true;
            }

            // Search reachable stepping-stone platforms (desktop icons & climbable windows)
            float bestScore = float.MaxValue;
            float bx = 0f, by = 0f;
            IntPtr bWin = IntPtr.Zero;
            bool found = false;

            for (int i = 0; i < cachedIcons.Count; i++)
            {
                DesktopIconInfo ic = cachedIcons[i];
                if (!IsIconVisibleOnDesktop(ic)) continue;
                float px = ic.ScreenPos.X + 28f;
                float py = ic.ScreenPos.Y + 6f;
                if (Dist(px, py, catX, catY) < 28f) continue;
                if (catY - py > maxUp || Math.Abs(px - catX) > maxHoriz) continue;
                if (gy < catY && py >= catY - 14f) continue; // must gain height when climbing up

                float remDist = Dist(px, py, gx, gy);
                if (remDist < bestScore)
                {
                    bestScore = remDist;
                    bx = px; by = py; bWin = IntPtr.Zero;
                    found = true;
                }
            }

            for (int i = 0; i < rooms.Count; i++)
            {
                WindowRoom wr = rooms[i];
                if (!wr.IsClimbable) continue;
                float px = Clamp(gx, wr.Rect.Left + 26f, wr.Rect.Right - 26f);
                float py = wr.Rect.Top;
                if (Dist(px, py, catX, catY) < 28f) continue;
                if (catY - py > maxUp || Math.Abs(px - catX) > maxHoriz) continue;
                if (gy < catY && py >= catY - 14f) continue;

                float remDist = Dist(px, py, gx, gy);
                if (remDist < bestScore)
                {
                    bestScore = remDist;
                    bx = px; by = py; bWin = wr.Hwnd;
                    found = true;
                }
            }

            stepX = bx;
            stepY = by;
            stepWin = bWin;
            finalStep = false;
            return found;
        }

        private bool IsIconVisibleOnDesktop(DesktopIconInfo ic)
        {
            if (ic == null) return false;
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            return !OcclusionUtil.IsPointOccluded(allVisibleWindows, IntPtr.Zero, ic.ScreenPos.X + 28, ic.ScreenPos.Y + 18, wa, false, 0);
        }

        private DesktopIconInfo FindIconNearPoint(float x, float y, float maxRadius)
        {
            DesktopIconInfo best = null;
            float bestD = maxRadius;
            for (int i = 0; i < cachedIcons.Count; i++)
            {
                if (!IsIconVisibleOnDesktop(cachedIcons[i])) continue;
                float d = Dist(x, y, cachedIcons[i].ScreenPos.X + 28f, cachedIcons[i].ScreenPos.Y + 24f);
                if (d < bestD)
                {
                    bestD = d;
                    best = cachedIcons[i];
                }
            }
            return best;
        }

        private WindowRoom FindNearestRoomForEscape()
        {
            WindowRoom best = null;
            float bestD = 320f * settings.Scale;
            for (int i = 0; i < rooms.Count; i++)
            {
                float cx = (rooms[i].Rect.Left + rooms[i].Rect.Right) * 0.5f;
                float d = Dist(catX, catY, cx, rooms[i].Rect.Top);
                if (d < bestD) { bestD = d; best = rooms[i]; }
            }
            return best;
        }

        private bool CanStartGrabCursor(NativeMethods.POINT cp, Rectangle wa)
        {
            if (!settings.GrabCursorEnabled || isPausedFullscreen || roomHidden || state == CatState.Hidden) return false;
            if (GetCooldown(CatAction.GrabCursor) > 0f) return false;
            if (sleepiness >= 70f || energy <= 32f) return false;
            bool btnDown = (NativeMethods.GetAsyncKeyState(NativeMethods.VK_LBUTTON) & 0x8000) != 0 ||
                           (NativeMethods.GetAsyncKeyState(NativeMethods.VK_RBUTTON) & 0x8000) != 0;
            if (btnDown) return false;
            float s = settings.Scale;
            float hDist = Math.Abs(cp.X - catX);
            float vRise = catY - cp.Y;
            if (hDist < 95f * s || hDist > 460f * s) return false;
            if (vRise > 340f * s || vRise < -60f * s) return false;
            return true;
        }

        private void BeginGrabCursorRun(NativeMethods.POINT cp, bool isManual)
        {
            if (isPausedFullscreen) return;
            bool btnDown = (NativeMethods.GetAsyncKeyState(NativeMethods.VK_LBUTTON) & 0x8000) != 0 ||
                           (NativeMethods.GetAsyncKeyState(NativeMethods.VK_RBUTTON) & 0x8000) != 0;
            if (!isManual && btnDown) return;
            if (roomHidden) roomHidden = false;
            clipActive = false;
            approachGoal = ApproachGoal.None;
            isPerchedOnIcon = false;
            grabPhase = 0;
            grabTimer = (float)(0.35 + rng.NextDouble() * 0.15);
            grabTargetX = cp.X;
            grabTargetY = cp.Y;
            grabHasCarried = false;
            hasLastSetCursorPos = false;
            grabCarryTicks = 0;
            grabSetFailCount = 0;
            grabStartGraceTimer = isManual ? 0.45f : 0.0f;
            grabButtonsWereReleased = !isManual;
            grabPrevBtnDown = (NativeMethods.GetAsyncKeyState(NativeMethods.VK_LBUTTON) & 0x8000) != 0 ||
                              (NativeMethods.GetAsyncKeyState(NativeMethods.VK_RBUTTON) & 0x8000) != 0;
            grabStatusNote = "";
            SetCooldown(CatAction.GrabCursor, 55f, 120f);
            RequestFacing(cp.X >= catX ? 1 : -1, false);
            TrySpeak(CatVoiceKind.Trill, false);
            SwitchState(CatState.GrabCursorRun, 14f);
        }

        private void StealCursorNow()
        {
            if (!settings.GrabCursorEnabled)
            {
                if (trayIcon != null)
                    trayIcon.ShowBalloonTip(2000, "Minky", "Enable \"Allow Cursor Grabbing\" first!", ToolTipIcon.Info);
                return;
            }
            if (isPausedFullscreen) return;
            rooms = NativeMethods.GetRoomWindows(Handle, fx.Handle, settings.Scale, out allVisibleWindows);
            NativeMethods.POINT cp;
            NativeMethods.GetCursorPos(out cp);
            SetCooldown(CatAction.GrabCursor, 0f, 0f);
            BeginGrabCursorRun(cp, true);
        }

        private void ReleaseCursorGrab(bool scamperOff)
        {
            bool wasHolding = (state == CatState.GrabCursorRun && grabHasCarried);
            hasLastSetCursorPos = false;
            grabHasCarried = false;
            grabCarryTicks = 0;
            grabSetFailCount = 0;
            if (state != CatState.GrabCursorRun) return;
            SetCooldown(CatAction.GrabCursor, 55f, 120f);
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            if (catY < wa.Bottom - 8f)
            {
                vx = scamperOff ? facing * 85f : 0f;
                vy = 15f;
                SwitchState(CatState.Fall, 4f);
            }
            else if (scamperOff && wasHolding)
            {
                RequestFacing(-facing, false);
                SwitchState(CatState.Run, 1.1f);
            }
            else
            {
                vx = 0f;
                SwitchState(CatState.Sit, 4.0f);
            }
        }

        private bool CanStartStableCursorPounce(NativeMethods.POINT cp, Rectangle wa)
        {
            if (isDragging || roomHidden || isPerchedOnIcon || clipActive) return false;
            if (state != CatState.Idle && state != CatState.Sit && state != CatState.Loaf && state != CatState.Walk)
                return false;
            if (sleepiness >= 76f || energy <= 28f) return false;
            if (GetCooldown(CatAction.StablePounce) > 0f) return false;

            float s = settings.Scale;
            if (currentRoomHwnd != IntPtr.Zero)
            {
                WindowRoom curWr = FindRoomByHwnd(currentRoomHwnd);
                if (curWr == null || !curWr.IsSmallRoom || Math.Abs(catY - curWr.Rect.Top) >= 14f)
                    return false;
            }

            float dx = Math.Abs(cp.X - catX);
            if (dx < 110f * s || dx > 420f * s) return false;
            if (catY - cp.Y > 250f * s) return false;
            return true;
        }

        private void BeginStableCursorPounce(NativeMethods.POINT target)
        {
            SetCooldown(CatAction.StablePounce, 35f, 85f);
            RecordAction(CatAction.StablePounce);
            pounceTargetSpot = new Point(target.X, target.Y);
            pounceAimedEmptyAir = false;
            pounceCheckOutcomeOnFall = false;
            isCursorFollowing = false;
            approachGoal = ApproachGoal.None;
            facing = (pounceTargetSpot.X >= catX) ? 1 : -1;
            pouncePhase = 0; // LockOn
            pounceTimer = 0.35f + (float)(rng.NextDouble() * 0.20);
            SwitchState(CatState.PounceCursor, 8f);
        }

        private void LaunchStableCursorPounceJump(Rectangle wa, float surfFloorY)
        {
            float s = settings.Scale;
            float landX = Clamp(pounceTargetSpot.X, wa.Left + 26f * s, wa.Right - 26f * s);
            float landY = surfFloorY;
            bool toWin = false;
            IntPtr winHwnd = IntPtr.Zero;
            pounceAimedEmptyAir = false;

            if (currentRoomHwnd != IntPtr.Zero)
            {
                landX = Clamp(pounceTargetSpot.X, ridingRect.Left + 22f * s, ridingRect.Right - 22f * s);
                winHwnd = currentRoomHwnd;
                toWin = true;
            }
            else
            {
                DesktopIconInfo ic = FindIconNearPoint(pounceTargetSpot.X, pounceTargetSpot.Y, 64f);
                if (ic != null && Math.Abs(ic.ScreenPos.X + 28f - catX) <= 320f * s && catY - (ic.ScreenPos.Y + 6f) <= 250f * s)
                {
                    landX = ic.ScreenPos.X + 28f;
                    landY = ic.ScreenPos.Y + 6f;
                    targetIcon = ic;
                    isPerchedOnIcon = true;
                }
                else
                {
                    bool foundLedge = false;
                    for (int i = 0; i < rooms.Count; i++)
                    {
                        WindowRoom wr = rooms[i];
                        if (wr.IsClimbable && pounceTargetSpot.X >= wr.Rect.Left + 16 && pounceTargetSpot.X <= wr.Rect.Right - 16 &&
                            Math.Abs(pounceTargetSpot.Y - wr.Rect.Top) < 62f &&
                            Math.Abs(pounceTargetSpot.X - catX) <= 320f * s && catY - wr.Rect.Top <= 250f * s)
                        {
                            landX = pounceTargetSpot.X;
                            landY = wr.Rect.Top;
                            winHwnd = wr.Hwnd;
                            toWin = true;
                            foundLedge = true;
                            break;
                        }
                    }
                    if (!foundLedge && pounceTargetSpot.Y < surfFloorY - 56f * s)
                    {
                        // Cursor sits high on open empty wallpaper -> aim paws through cursor spot, then fall cleanly
                        landX = pounceTargetSpot.X;
                        landY = pounceTargetSpot.Y;
                        pounceAimedEmptyAir = true;
                    }
                }
            }

            pouncePhase = 4;
            BeginJumpTo(landX, landY, toWin, winHwnd, CatState.PounceCursor, false, 0);
        }

        private bool TryStartVerticalCursorPursuit(NativeMethods.POINT cp)
        {
            float s = settings.Scale;
            // Is cursor resting above an icon?
            DesktopIconInfo ic = FindIconNearPoint(cp.X, cp.Y, 64f);
            if (ic != null && currentRoomHwnd == IntPtr.Zero && ic.ScreenPos.Y + 6f < catY - 30f * s)
            {
                float ix = ic.ScreenPos.X + 28f;
                float iy = ic.ScreenPos.Y + 6f;
                if (catY - iy <= 240f * s && Math.Abs(ix - catX) <= 300f * s)
                {
                    targetIcon = ic;
                    isPerchedOnIcon = true;
                    BeginJumpTo(ix, iy, false, IntPtr.Zero, CatState.SwatCursor, false, 0);
                    return true;
                }
                else
                {
                    float sx, sy;
                    bool finalStep;
                    IntPtr stepWin;
                    if (PlanJumpStepToward(ix, iy, out sx, out sy, out finalStep, out stepWin))
                    {
                        approachGoal = ApproachGoal.HopToTarget;
                        hopGoalX = ix; hopGoalY = iy;
                        BeginJumpTo(sx, sy, stepWin != IntPtr.Zero, stepWin, CatState.Sit, false, 0);
                        return true;
                    }
                }
            }

            // Is cursor resting near the top ledge of a climbable small window?
            for (int i = 0; i < rooms.Count; i++)
            {
                WindowRoom wr = rooms[i];
                if (!wr.IsClimbable) continue;
                if (cp.X >= wr.Rect.Left - 20 && cp.X <= wr.Rect.Right + 20 &&
                    cp.Y >= wr.Rect.Top - 55 && cp.Y <= wr.Rect.Top + 42)
                {
                    if (currentRoomHwnd == IntPtr.Zero && wr.Rect.Top < catY - 40f * s)
                    {
                        return TryStartClimbWindow(wr);
                    }
                }
            }
            return false;
        }

        private bool TryStartClimbWindow(WindowRoom wr)
        {
            if (wr == null || !wr.IsClimbable) return false;
            float s = settings.Scale;
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            float runwayDist = (85f + (float)rng.Next(55)) * s;

            int side = 0;
            bool leftSpace = wr.LeftUnoccluded && (wr.Rect.Left - wa.Left >= 55f * s);
            bool rightSpace = wr.RightUnoccluded && (wa.Right - wr.Rect.Right >= 55f * s);
            if (leftSpace && rightSpace)
                side = (Math.Abs(catX - wr.Rect.Left) <= Math.Abs(catX - wr.Rect.Right)) ? -1 : 1;
            else if (leftSpace) side = -1;
            else if (rightSpace) side = 1;
            else if (wr.LeftUnoccluded) side = -1;
            else if (wr.RightUnoccluded) side = 1;
            else return false;

            float edgeX = side < 0 ? wr.Rect.Left - 8f * s : wr.Rect.Right + 8f * s;
            float desiredRunway = (side < 0) ? (wr.Rect.Left - runwayDist) : (wr.Rect.Right + runwayDist);
            float clampedRunway = Clamp(desiredRunway, wa.Left + 26f * s, wa.Right - 26f * s);
            float availRunway = Math.Abs(clampedRunway - edgeX);

            approachGoal = ApproachGoal.ClimbWindowSide;
            approachHwnd = wr.Hwnd;
            approachSide = side;
            climbHasRunway = (availRunway >= 55f * s);
            climbRunwayX = climbHasRunway ? clampedRunway : Clamp(edgeX, wa.Left + 26f * s, wa.Right - 26f * s);

            if (Math.Abs(catX - climbRunwayX) <= 24f * s)
            {
                return HandleApproachArrival();
            }
            targetX = climbRunwayX;
            SwitchState(CatState.Walk, 7.0f);
            return true;
        }

        private bool TryStartVisitWindow(WindowRoom wr)
        {
            if (wr == null) return false;
            List<int> edges = new List<int>();
            if (wr.LeftUnoccluded) edges.Add(0);
            if (wr.RightUnoccluded) edges.Add(1);
            if (wr.TopUnoccluded) edges.Add(2);
            if (wr.BottomUnoccluded) edges.Add(3);
            if (edges.Count == 0) return false;

            int edge = edges[rng.Next(edges.Count)];
            float s = settings.Scale;
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;

            portalHwnd = wr.Hwnd;
            portalEdgeKind = edge;
            currentRoomHwnd = wr.Hwnd;
            ridingHwnd = wr.Hwnd;
            ridingRect = wr.Rect;
            roomVisitTimer = (float)rng.Next(20, 46);
            peekPhase = 0;
            clipActive = true;
            isPerchedOnIcon = false;

            if (edge == 0) // Left edge
            {
                clipSide = 2; clipEdge = wr.Rect.Left; facing = 1;
                catX = wr.Rect.Left - 24f * s;
                catY = wr.Rect.Top + rng.Next(56, Math.Max(66, wr.Rect.Height - 24));
            }
            else if (edge == 1) // Right edge
            {
                clipSide = 1; clipEdge = wr.Rect.Right; facing = -1;
                catX = wr.Rect.Right + 24f * s;
                catY = wr.Rect.Top + rng.Next(56, Math.Max(66, wr.Rect.Height - 24));
            }
            else if (edge == 2) // Top edge
            {
                if (wr.IsSmallRoom && wr.HasHeadroom)
                {
                    clipSide = 3; clipEdge = wr.Rect.Top; facing = rng.Next(2) == 0 ? 1 : -1;
                    catX = wr.Rect.Left + rng.Next(45, Math.Max(55, wr.Rect.Width - 45));
                    catY = wr.Rect.Top + 56f * s;
                }
                else
                {
                    clipSide = 4; clipEdge = wr.Rect.Top; facing = rng.Next(2) == 0 ? 1 : -1;
                    catX = wr.Rect.Left + rng.Next(55, Math.Max(65, wr.Rect.Width - 55));
                    catY = wr.Rect.Top - 4f * s;
                }
            }
            else // Bottom edge
            {
                clipSide = 3; clipEdge = Math.Min(wa.Bottom, wr.Rect.Bottom); facing = rng.Next(2) == 0 ? 1 : -1;
                catX = wr.Rect.Left + rng.Next(45, Math.Max(55, wr.Rect.Width - 45));
                catY = clipEdge + 46f * s;
            }

            SwitchState(CatState.Peek, 2.0f);
            return true;
        }

        private bool CanHangOnWindow(WindowRoom wr, Rectangle wa, out bool tabEdge, out float hangY)
        {
            tabEdge = false;
            hangY = 0f;
            if (wr == null || wr.Rect.Width < 140 || wr.Rect.Height < 110) return false;
            float s = settings.Scale;
            int minHeadroom = (int)(44f * s);
            if (wr.IsSmallRoom && (wr.Rect.Top - wa.Top) >= minHeadroom)
            {
                tabEdge = false;
                hangY = wr.Rect.Top;
                return true;
            }
            if (wr.Rect.Height >= (int)(160f * s))
            {
                tabEdge = true;
                float y = wr.Rect.Top + 42f * s;
                hangY = Clamp(y, wa.Top + 28f * s, wa.Bottom - 74f * s);
                return true;
            }
            return false;
        }

        private bool FindUnoccludedHangX(WindowRoom wr, float preferredX, float hangY, Rectangle wa, out float outX)
        {
            float s = settings.Scale;
            float minX = wr.Rect.Left + 44f * s;
            float maxX = wr.Rect.Right - 44f * s;
            if (minX > maxX)
            {
                outX = (wr.Rect.Left + wr.Rect.Right) * 0.5f;
                return false;
            }
            float clamped = Clamp(preferredX, minX, maxX);
            if (!OcclusionUtil.IsPointOccluded(allVisibleWindows, wr.Hwnd, (int)clamped, (int)(hangY + 20f * s), wa, false, 0))
            {
                outX = clamped;
                return true;
            }
            int steps = 10;
            for (int i = 0; i <= steps; i++)
            {
                float cand = minX + (maxX - minX) * (i / (float)steps);
                if (!OcclusionUtil.IsPointOccluded(allVisibleWindows, wr.Hwnd, (int)cand, (int)(hangY + 20f * s), wa, false, 0))
                {
                    outX = cand;
                    return true;
                }
            }
            outX = clamped;
            return false;
        }

        private WindowRoom FindHangableWindow(bool preferForeground, out float hangX, out float hangY, out bool tabEdge)
        {
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            hangX = catX; hangY = 0f; tabEdge = false;
            if (preferForeground)
            {
                IntPtr fg = NativeMethods.GetForegroundWindow();
                if (fg != IntPtr.Zero && fg != Handle && fg != fx.Handle)
                {
                    WindowRoom fgWr = FindRoomByHwnd(fg);
                    if (fgWr != null && CanHangOnWindow(fgWr, wa, out tabEdge, out hangY))
                    {
                        float tx;
                        if (FindUnoccludedHangX(fgWr, catX, hangY, wa, out tx))
                        {
                            hangX = tx;
                            return fgWr;
                        }
                    }
                }
            }
            for (int i = 0; i < allVisibleWindows.Count; i++)
            {
                WindowRoom w = allVisibleWindows[i];
                bool te; float hy;
                if (CanHangOnWindow(w, wa, out te, out hy))
                {
                    float tx;
                    if (FindUnoccludedHangX(w, catX, hy, wa, out tx))
                    {
                        hangX = tx;
                        hangY = hy;
                        tabEdge = te;
                        return w;
                    }
                }
            }
            return null;
        }

        private void HangOnForegroundOrNearestWindow()
        {
            rooms = NativeMethods.GetRoomWindows(Handle, fx.Handle, settings.Scale, out allVisibleWindows);
            float hx, hy; bool te;
            WindowRoom target = FindHangableWindow(true, out hx, out hy, out te);
            if (target == null)
            {
                if (trayIcon != null)
                    trayIcon.ShowBalloonTip(2000, "Minky", "No open window edge found to hang on!", ToolTipIcon.Info);
                return;
            }
            if (roomHidden) roomHidden = false;
            BeginHangOnWindowTop(target, hx, (rng.Next(2) == 0 ? 1f : -1f) * 32f);
        }

        private void BeginEdgeParkourLoop(bool isManual)
        {
            if (isPausedFullscreen) return;
            rooms = NativeMethods.GetRoomWindows(Handle, fx.Handle, settings.Scale, out allVisibleWindows);
            if (roomHidden) roomHidden = false;
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            float s = settings.Scale;

            // Choose side edge: ~65% screen left/right edge (works cleanly over side-by-side windows), ~35% outer window edge
            parkourIsSmallWindow = false;
            parkourWindowHwnd = IntPtr.Zero;
            int side = (catX <= (wa.Left + wa.Right) * 0.5f) ? -1 : 1;
            if (isManual)
                side = (catX <= (wa.Left + wa.Right) * 0.5f) ? -1 : 1;
            else if (rng.NextDouble() < 0.35)
                side = -side;

            parkourSide = side;
            parkourEdgeX = (side < 0) ? (wa.Left + 10f * s) : (wa.Right - 10f * s);
            parkourHangY = wa.Top + 44f * s;

            // Occasionally use an unobstructed small floating window side/top edge for autonomous variety
            if (!isManual && rng.NextDouble() < 0.35)
            {
                for (int i = 0; i < rooms.Count; i++)
                {
                    WindowRoom wr = rooms[i];
                    if (wr.IsSmallRoom && wr.HasHeadroom && wr.Rect.Width >= 220)
                    {
                        bool useLeft = wr.LeftUnoccluded && (wr.Rect.Left - wa.Left >= 200f * s);
                        bool useRight = wr.RightUnoccluded && (wa.Right - wr.Rect.Right >= 200f * s);
                        if (useLeft || useRight)
                        {
                            parkourSide = useLeft ? 1 : -1; // face inward toward the wall
                            parkourEdgeX = useLeft ? (wr.Rect.Left - 8f * s) : (wr.Rect.Right + 8f * s);
                            parkourHangY = wr.Rect.Top;
                            parkourIsSmallWindow = true;
                            parkourWindowHwnd = wr.Hwnd;
                            break;
                        }
                    }
                }
            }

            float runwayDist = (float)(260 + rng.Next(160)) * s;
            float awayDir = (parkourEdgeX > wa.Left + wa.Width * 0.5f) ? -1f : 1f;
            if (parkourIsSmallWindow)
                awayDir = -parkourSide;
            parkourRunwayX = Clamp(parkourEdgeX + awayDir * runwayDist, wa.Left + 36f * s, wa.Right - 36f * s);

            float minBrace = wa.Top + wa.Height * 0.35f;
            float maxBrace = wa.Top + wa.Height * 0.65f;
            parkourBraceY = minBrace + (float)rng.NextDouble() * Math.Max(20f, maxBrace - minBrace);
            if (parkourIsSmallWindow)
            {
                WindowRoom pwr = FindRoomByHwnd(parkourWindowHwnd);
                if (pwr != null)
                    parkourBraceY = Clamp(pwr.Rect.Top + pwr.Rect.Height * 0.52f, pwr.Rect.Top + 60f * s, Math.Min(wa.Bottom - 60f * s, pwr.Rect.Bottom - 18f * s));
            }

            parkourPhase = 0; // RunUpPrep
            parkourInAir = false;
            parkourSubClimbing = false;
            parkourPausedMidShimmy = false;
            parkourDidMidPause = false;
            parkourDropDiagonal = (rng.NextDouble() < 0.55);
            parkourTimer = 0f;
            parkourShimmyCycle = 0f;
            parkourShimmySpeed = (float)(68 + rng.Next(24)) * s;
            clipActive = false;
            approachGoal = ApproachGoal.None;
            isPerchedOnIcon = false;
            currentRoomHwnd = IntPtr.Zero;
            ridingHwnd = IntPtr.Zero;
            isTabEdgeHang = !parkourIsSmallWindow;
            hangSubPhase = 0;
            hangSwingAngle = 0f;
            hangSwingVel = 0f;
            hangRegripOffset = 0f;
            SetCooldown(CatAction.EdgeParkour, 85f, 190f);
            SwitchState(CatState.ParkourTraverse, 26f);
        }

        private void LaunchParkourArc(float destX, float destY, float apexExtra, float minDur, float maxDur, float s)
        {
            parkourStartX = catX;
            parkourStartY = catY;
            parkourTargetX = destX;
            parkourTargetY = destY;
            float G = 1280f * s;
            float dx = destX - parkourStartX;
            float apexClear = Math.Max(apexExtra, Math.Min(96f * s, Math.Abs(dx) * 0.14f));
            float apexY = Math.Min(parkourStartY, destY) - apexClear;
            float tUp = (float)Math.Sqrt(2.0 * Math.Max(4f, parkourStartY - apexY) / G);
            float tDown = (float)Math.Sqrt(2.0 * Math.Max(4f, destY - apexY) / G);
            parkourFlightDur = Clamp(tUp + tDown, minDur, maxDur);
            vx = dx / parkourFlightDur;
            vy = -G * tUp;
            parkourFlightT = 0f;
            parkourInAir = true;
            squashX = 0.88f; squashY = 1.18f;
        }

        private void StepParkourTraverse(float dt, Rectangle wa)
        {
            float s = settings.Scale;

            if (parkourPhase == 0)
            {
                // Phase 0: RunUpPrep - get cleanly onto ground floor and walk to runway start
                if (catY < wa.Bottom - 2f)
                {
                    vy += 980f * dt;
                    catY += vy * dt;
                    if (catY >= wa.Bottom)
                    {
                        catY = wa.Bottom;
                        vy = 0f;
                        squashX = 1.20f; squashY = 0.82f;
                    }
                    return;
                }
                catY = wa.Bottom;
                vy = 0f;
                float dx = parkourRunwayX - catX;
                if (Math.Abs(dx) <= 18f * s)
                {
                    RequestFacing(parkourEdgeX >= catX ? 1 : -1, false);
                    parkourPhase = 1; // LongRunUp
                    parkourTimer = 0f;
                }
                else
                {
                    int dir = (dx >= 0f) ? 1 : -1;
                    RequestFacing(dir, false);
                    float spd = 115f * s * Math.Max(0.15f, Math.Abs(visualFacing));
                    vx = dir * spd;
                    catX += vx * dt;
                    walkDist += Math.Abs(vx) * dt;
                }
            }
            else if (parkourPhase == 1)
            {
                // Phase 1: LongRunUp - brisk crouched gallop sprint toward side edge
                int sprintDir = (parkourEdgeX >= catX) ? 1 : -1;
                RequestFacing(sprintDir, false);
                float runSpd = (285f * s) * Math.Max(0.25f, Math.Abs(visualFacing));
                vx = sprintDir * runSpd;
                catX += vx * dt;
                walkDist += Math.Abs(vx) * dt * 1.45f;

                pawPrintTimer -= dt;
                if (pawPrintTimer <= 0f)
                {
                    pawPrintTimer = 0.18f;
                    fx.AddPawPrint(catX, catY - 2f, sprintDir > 0 ? 90f : -90f, IntPtr.Zero);
                }

                float distToEdge = Math.Abs(parkourEdgeX - catX);
                if (distToEdge <= 72f * s || parkourTimer > 2.8f)
                {
                    // True parabolic launch into SideEdgeSupport wall-kick!
                    RequestFacing(sprintDir, true);
                    parkourPhase = 2;
                    parkourTimer = 0.20f;
                    parkourSubClimbing = false;
                    LaunchParkourArc(parkourEdgeX - sprintDir * 4f * s, parkourBraceY, 36f * s, 0.28f, 0.72f, s);
                }
                parkourTimer += dt;
            }
            else if (parkourPhase == 2)
            {
                // Phase 2: SideEdgeSupport (parabolic leap to wall, then brief wall-brace squash hold!)
                if (parkourInAir)
                {
                    float G = 1280f * s;
                    catX += vx * dt;
                    catY += vy * dt;
                    vy += G * dt;
                    parkourFlightT += dt / Math.Max(0.18f, parkourFlightDur);
                    if (parkourFlightT >= 1f)
                    {
                        catX = parkourTargetX;
                        catY = parkourTargetY;
                        vx = 0f; vy = 0f;
                        parkourInAir = false;
                        squashX = 0.80f; squashY = 1.24f;
                        parkourTimer = (float)(0.16 + rng.NextDouble() * 0.08);
                        fx.AddParticle(ParticleKind.Shard, parkourEdgeX, catY - 12f * s, -parkourSide * 22f, -10f, 0.45f, 5f, Color.FromArgb(200, 192, 180));
                        TrySpeak(CatVoiceKind.Squeak, false);
                    }
                }
                else
                {
                    // Braced paws-first against vertical wall edge!
                    RequestFacing(parkourSide, true);
                    parkourTimer -= dt;
                    if (parkourTimer <= 0f)
                    {
                        if (!parkourIsSmallWindow && GetCooldown(CatAction.EdgePortal) <= 0f && rng.NextDouble() < 0.22)
                        {
                            BeginEnterScreenEdge(parkourSide > 0 ? 1 : 2);
                            return;
                        }
                        parkourPhase = 3; // PushToTopEdge
                        float vertGap = catY - parkourHangY;
                        if (vertGap > 240f * s)
                        {
                            parkourSubClimbing = true;
                            climbCycle = 0f;
                            parkourTimer = 0f;
                        }
                        else
                        {
                            parkourSubClimbing = false;
                            float inward = (parkourEdgeX < (wa.Left + wa.Right) * 0.5f) ? 1f : -1f;
                            float catchX = Clamp(parkourEdgeX + inward * 34f * s, wa.Left + 34f * s, wa.Right - 34f * s);
                            LaunchParkourArc(catchX, parkourHangY, 26f * s, 0.24f, 0.65f, s);
                        }
                    }
                }
            }
            else if (parkourPhase == 3)
            {
                // Phase 3: PushToTopEdge (1-2 quick alternating paw-over-paw pulls if tall, then diagonal kick to lip!)
                if (parkourSubClimbing)
                {
                    climbCycle += dt * 4.5f;
                    catY -= 250f * s * dt;
                    parkourTimer += dt;
                    if (catY - parkourHangY <= 190f * s || parkourTimer >= 0.72f)
                    {
                        parkourSubClimbing = false;
                        float inward = (parkourEdgeX < (wa.Left + wa.Right) * 0.5f) ? 1f : -1f;
                        float catchX = Clamp(parkourEdgeX + inward * 36f * s, wa.Left + 34f * s, wa.Right - 34f * s);
                        LaunchParkourArc(catchX, parkourHangY, 22f * s, 0.22f, 0.55f, s);
                    }
                }
                else
                {
                    float G = 1280f * s;
                    catX += vx * dt;
                    catY += vy * dt;
                    vy += G * dt;
                    parkourFlightT += dt / Math.Max(0.16f, parkourFlightDur);
                    if (parkourFlightT >= 1f)
                    {
                        catX = parkourTargetX;
                        catY = parkourTargetY;
                        vx = 0f; vy = 0f;
                        parkourInAir = false;
                        hangSubPhase = 0;
                        hangSwingAngle = 0f;
                        hangSwingVel = -parkourSide * 58f;
                        hangRegripOffset = 0f;
                        hangRegripTimer = (float)(0.8 + rng.NextDouble() * 1.1);
                        parkourPhase = 4; // HangRest
                        parkourTimer = (float)(1.0 + rng.NextDouble() * 1.4);
                    }
                }
            }
            else if (parkourPhase == 4)
            {
                // Phase 4: HangRest - damped pendulum sway + occasional re-grip dip
                catY = parkourHangY;
                hangSwingVel += (-18f * hangSwingAngle - 2.6f * hangSwingVel) * dt;
                hangSwingAngle = Clamp(hangSwingAngle + hangSwingVel * dt, -26f, 26f);
                hangRegripTimer -= dt;
                if (hangRegripTimer <= 0f)
                {
                    hangRegripTimer = (float)(1.2 + rng.NextDouble() * 1.6);
                    hangRegripOffset = 4.0f;
                    hangSwingVel += (rng.Next(2) == 0 ? -1f : 1f) * 12f;
                }
                hangRegripOffset += (0f - hangRegripOffset) * Math.Min(1f, dt * 6.5f);

                parkourTimer -= dt;
                if (parkourTimer <= 0f)
                {
                    // Choose sideways HangShimmy target (180-560px * s across top/tab edge, crossing side-by-side windows!)
                    float minX = wa.Left + 36f * s;
                    float maxX = wa.Right - 36f * s;
                    if (parkourIsSmallWindow)
                    {
                        WindowRoom pwr = FindRoomByHwnd(parkourWindowHwnd);
                        if (pwr != null) { minX = pwr.Rect.Left + 30f * s; maxX = pwr.Rect.Right - 30f * s; }
                    }
                    float dir = (catX < (minX + maxX) * 0.5f) ? 1f : -1f;
                    float dist = (float)(180 + rng.Next(380)) * s;
                    parkourShimmyDir = dir;
                    parkourShimmyTargetX = Clamp(catX + dir * dist, minX, maxX);
                    parkourShimmyCycle = 0f;
                    parkourPausedMidShimmy = false;
                    parkourDidMidPause = false;
                    parkourPhase = 5; // HangShimmy
                    RequestFacing(dir >= 0f ? 1 : -1, false);
                }
            }
            else if (parkourPhase == 5)
            {
                // Phase 5: HangShimmy - alternating hand-over-hand sideways traverse along top/tab lip!
                catY = parkourHangY;
                if (parkourPausedMidShimmy)
                {
                    hangSwingVel += (-18f * hangSwingAngle - 2.6f * hangSwingVel) * dt;
                    hangSwingAngle = Clamp(hangSwingAngle + hangSwingVel * dt, -26f, 26f);
                    parkourTimer -= dt;
                    if (parkourTimer <= 0f)
                        parkourPausedMidShimmy = false;
                }
                else
                {
                    float remaining = parkourShimmyTargetX - catX;
                    if (Math.Abs(remaining) <= 10f * s)
                    {
                        catX = parkourShimmyTargetX;
                        if (!parkourIsSmallWindow && GetCooldown(CatAction.EdgePortal) <= 0f &&
                            (catX <= wa.Left + 52f * s || catX >= wa.Right - 52f * s) && rng.NextDouble() < 0.25)
                        {
                            BeginEnterScreenEdge(catX >= wa.Right - 52f * s ? 1 : 2);
                            return;
                        }
                        hangSubPhase = 2; // brief hind-leg wind-up before drop
                        parkourPhase = 6; // DropToGround
                        parkourTimer = 0.18f;
                        parkourInAir = false;
                    }
                    else
                    {
                        float stepDir = (remaining >= 0f) ? 1f : -1f;
                        parkourShimmyDir = stepDir;
                        parkourShimmyCycle += dt * 5.2f;
                        // Subtle pull-surge rhythm matching each paw reach
                        float surge = 0.72f + 0.55f * (float)Math.Abs(Math.Sin(parkourShimmyCycle));
                        catX += stepDir * parkourShimmySpeed * surge * dt;
                        hangSwingAngle = (float)Math.Sin(parkourShimmyCycle) * 7.5f - stepDir * 4.5f;
                        hangRegripOffset = (float)Math.Abs(Math.Sin(parkourShimmyCycle)) * -3.5f;

                        // Optional single mid-traverse pause to hang & look down at cursor
                        if (!parkourDidMidPause && Math.Abs(remaining) < 200f * s && Math.Abs(remaining) > 100f * s && rng.NextDouble() < 0.015)
                        {
                            parkourDidMidPause = true;
                            parkourPausedMidShimmy = true;
                            parkourTimer = (float)(0.7 + rng.NextDouble() * 0.7);
                        }
                    }
                }
            }
            else
            {
                // Phase 6: DropToGround (straight drop or outward diagonal kick to taskbar!)
                if (!parkourInAir)
                {
                    parkourTimer -= dt;
                    hangSwingAngle *= Math.Max(0f, 1f - dt * 8f);
                    if (parkourTimer <= 0f)
                    {
                        parkourInAir = true;
                        hangSubPhase = 0;
                        hangRegripOffset = 0f;
                        isTabEdgeHang = false;
                        vx = parkourDropDiagonal ? (parkourShimmyDir * 115f * s) : 0f;
                        vy = parkourDropDiagonal ? -45f * s : 25f * s;
                    }
                }
                else
                {
                    vy += 980f * dt;
                    float nextX = Clamp(catX + vx * dt, wa.Left + 26f * s, wa.Right - 26f * s);
                    float nextY = catY + vy * dt;

                    // Check small climbable ledge beneath if dropping partway
                    WindowRoom ledge = (vy > 0f && !parkourIsSmallWindow) ? FindWindowLedgeBelow(nextX, nextY) : null;
                    if (ledge != null && nextY >= ledge.Rect.Top && catY <= ledge.Rect.Top + 18f)
                    {
                        catX = nextX;
                        catY = ledge.Rect.Top;
                        vx = 0f; vy = 0f;
                        currentRoomHwnd = ledge.Hwnd;
                        ridingHwnd = ledge.Hwnd;
                        ridingRect = ledge.Rect;
                        roomVisitTimer = (float)rng.Next(18, 36);
                        squashX = 1.26f; squashY = 0.76f;
                        tailBalanceOffset = -10f;
                        SwitchState(CatState.Sit, (float)rng.Next(4, 10));
                        return;
                    }

                    catX = nextX;
                    catY = nextY;
                    if (catY >= wa.Bottom)
                    {
                        catY = wa.Bottom;
                        vx = 0f; vy = 0f;
                        squashX = 1.28f; squashY = 0.74f;
                        tailBalanceOffset = -12f;
                        SwitchState(CatState.Sit, (float)rng.Next(4, 10));
                    }
                }
            }
        }

        private void BeginHangOnWindowTop(WindowRoom wr, float x, float initialSwingVel)
        {
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            bool tabEdge;
            float hangY;
            if (!CanHangOnWindow(wr, wa, out tabEdge, out hangY)) return;
            float s = settings.Scale;
            float tx;
            FindUnoccludedHangX(wr, x, hangY, wa, out tx);
            clipActive = false;
            approachGoal = ApproachGoal.None;
            isPerchedOnIcon = false;
            currentRoomHwnd = wr.Hwnd;
            ridingHwnd = wr.Hwnd;
            ridingRect = wr.Rect;
            roomVisitTimer = (float)rng.Next(18, 40);
            isTabEdgeHang = tabEdge;
            hangAnchorOffsetY = hangY - wr.Rect.Top;
            catX = Clamp(tx, wr.Rect.Left + 26f * s, wr.Rect.Right - 26f * s);
            catY = hangY;
            hangSubPhase = 0;
            hangSubTimer = 0f;
            hangSwingAngle = 0f;
            hangSwingVel = Clamp(initialSwingVel, -90f, 90f);
            hangRegripTimer = (float)(1.4 + rng.NextDouble() * 1.8);
            hangRegripOffset = 0f;
            SwitchState(CatState.HangEdge, (float)(2.4 + rng.NextDouble() * 3.0));
        }

        private void LaunchJumpFromHang(WindowRoom fromWr, Rectangle wa)
        {
            float s = settings.Scale;
            // Pick a landing target: nearby small window, visible icon, or taskbar outward
            WindowRoom altWin = null;
            for (int i = 0; i < rooms.Count; i++)
            {
                WindowRoom w = rooms[i];
                if (w.Hwnd != fromWr.Hwnd && w.IsClimbable &&
                    Math.Abs((w.Rect.Left + w.Rect.Right) * 0.5f - catX) <= 280f * s &&
                    catY - w.Rect.Top <= 180f * s)
                {
                    altWin = w;
                    break;
                }
            }

            if (altWin != null && rng.NextDouble() < 0.45)
            {
                float tx = Clamp(catX, altWin.Rect.Left + 28f * s, altWin.Rect.Right - 28f * s);
                BeginJumpTo(tx, altWin.Rect.Top, true, altWin.Hwnd, CatState.Sit, false, 0);
                return;
            }

            if (cachedIcons.Count > 0 && rng.NextDouble() < 0.45)
            {
                for (int i = 0; i < cachedIcons.Count; i++)
                {
                    DesktopIconInfo ic = cachedIcons[i];
                    if (!IsIconVisibleOnDesktop(ic)) continue;
                    float ix = ic.ScreenPos.X + 28f;
                    float iy = ic.ScreenPos.Y + 6f;
                    if (Math.Abs(ix - catX) <= 260f * s && catY - iy <= 150f * s)
                    {
                        targetIcon = ic;
                        isPerchedOnIcon = true;
                        currentRoomHwnd = IntPtr.Zero;
                        ridingHwnd = IntPtr.Zero;
                        BeginJumpTo(ix, iy, false, IntPtr.Zero, CatState.Sit, false, 0);
                        return;
                    }
                }
            }

            // Outward kick off window onto taskbar
            float kickDir = (Math.Abs(catX - fromWr.Rect.Left) < Math.Abs(catX - fromWr.Rect.Right)) ? -1f : 1f;
            float landX = Clamp(catX + kickDir * rng.Next(75, 165), wa.Left + 36, wa.Right - 36);
            currentRoomHwnd = IntPtr.Zero;
            ridingHwnd = IntPtr.Zero;
            BeginJumpTo(landX, wa.Bottom, false, IntPtr.Zero, CatState.Sit, false, 0);
        }

        private void BeginExitRoomToHome()
        {
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            if (currentRoomHwnd == IntPtr.Zero) return;

            WindowRoom wr = FindRoomByHwnd(currentRoomHwnd);
            // If perched on a small window roof, either climb down, jump to taskbar, or slip behind side edge
            if (wr != null && wr.IsSmallRoom && Math.Abs(catY - wr.Rect.Top) < 14f)
            {
                double r = rng.NextDouble();
                if (r < 0.35 && (wr.LeftUnoccluded || wr.RightUnoccluded))
                {
                    climbSide = wr.LeftUnoccluded ? -1 : 1;
                    climbEdgeX = climbSide < 0 ? wr.Rect.Left - 8f * settings.Scale : wr.Rect.Right + 8f * settings.Scale;
                    climbTargetY = Math.Min(wa.Bottom, wr.Rect.Bottom - 10f * settings.Scale);
                    climbSubPhase = 2;
                    climbCycle = 0f;
                    catX = climbEdgeX;
                    facing = climbSide < 0 ? 1 : -1;
                    SwitchState(CatState.Climb, 8f);
                    return;
                }
                else if (r < 0.72)
                {
                    float tx = Clamp(catX + rng.Next(-140, 141), wa.Left + 36, wa.Right - 36);
                    currentRoomHwnd = IntPtr.Zero;
                    ridingHwnd = IntPtr.Zero;
                    BeginJumpTo(tx, wa.Bottom, false, IntPtr.Zero, CatState.Sit, false, 0);
                    return;
                }
            }

            int side = (Math.Abs(catX - ridingRect.Left) < Math.Abs(catX - ridingRect.Right)) ? 1 : 2;
            BeginEnterWindowEdge(currentRoomHwnd, ridingRect, side, true);
        }

        private void TrySpeak(CatVoiceKind kind, bool userPrompted)
        {
            if (!settings.SoundEnabled || isPausedFullscreen || state == CatState.Hidden) return;
            if (!userPrompted && state == CatState.Sleep) return;
            if (!userPrompted && voiceGlobalCooldown > 0f) return;

            if (kind == CatVoiceKind.Trill)
            {
                if (!userPrompted && voiceTrillCooldown > 0f) return;
                voiceTrillCooldown = (float)rng.Next(28, 65);
                CatAudio.PlayTrill();
            }
            else if (kind == CatVoiceKind.Purr)
            {
                if (!userPrompted && voicePurrCooldown > 0f) return;
                voicePurrCooldown = (float)rng.Next(20, 48);
                CatAudio.PlayPurr();
            }
            else if (kind == CatVoiceKind.Sigh)
            {
                if (!userPrompted && voiceWakeCooldown > 0f) return;
                voiceWakeCooldown = (float)rng.Next(90, 210);
                CatAudio.PlaySigh();
            }
            else if (kind == CatVoiceKind.Squeak)
            {
                CatAudio.PlaySqueak();
            }
            else
            {
                if (!userPrompted && voicePeekCooldown > 0f) return;
                voicePeekCooldown = (float)rng.Next(60, 140);
                CatAudio.PlayMeow();
            }

            if (!userPrompted)
            {
                voiceGlobalCooldown = (float)rng.Next(120, 300);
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
            approachGoal = ApproachGoal.None;
            isPerchedOnIcon = false;
            startleFloorY = GetCurrentSurfaceFloorY();
            vy = -110f;
            runAfterStartleTimer = 0.28f;
            squashX = 0.85f; squashY = 1.24f;
            fx.AddParticle(ParticleKind.Exclaim, catX, catY - 62 * settings.Scale, 0, -25, 0.85f, 15, Color.FromArgb(255, 198, 42));
            TrySpeak(CatVoiceKind.Squeak, false);
            SwitchState(CatState.Startled, 0.4f);
        }

        private void TriggerStartleAndFall()
        {
            fx.AddParticle(ParticleKind.Exclaim, catX, catY - 60 * settings.Scale, 0, -30, 0.9f, 14, Color.FromArgb(255, 198, 42));
            vy = -150f;
            vx = rng.Next(-110, 111);
            TrySpeak(CatVoiceKind.Squeak, false);
            SwitchState(CatState.Fall, 4f);
        }

        private void BeginJumpTo(float ex, float ey, bool toWin, IntPtr targetWin, CatState afterJump, bool toClimb, int climbSideArg)
        {
            clipActive = false;
            if (!toWin && !toClimb && currentRoomHwnd != targetWin)
            {
                currentRoomHwnd = IntPtr.Zero;
                ridingHwnd = IntPtr.Zero;
            }
            jumpStartX = catX;
            jumpStartY = catY;
            jumpEndX = ex;
            jumpEndY = ey;
            jumpPhase = 0;
            jumpPhaseTimer = (afterJump == CatState.ChaseLaser || afterJump == CatState.SwatCursor) ? 0.14f : 0.26f;
            jumpT = 0f;
            jumpDur = 0.45f;
            jumpToWindow = toWin;
            jumpToClimb = toClimb;
            jumpToHang = false;
            jumpClimbSide = climbSideArg;
            jumpTargetHwnd = targetWin;
            afterJumpRoomHwnd = IntPtr.Zero;
            afterJumpState = afterJump;
            vx = 0f; vy = 0f;
            squashX = 1.18f; squashY = 0.80f;
            SwitchState(CatState.Jump, 3.0f);
        }

        private void BeginEnterWindowEdge(IntPtr hwnd, Rectangle rect, int side, bool exitHome)
        {
            portalHwnd = hwnd;
            portalEdgeKind = (side == 1) ? 0 : 1;
            currentRoomHwnd = hwnd;
            ridingHwnd = hwnd;
            ridingRect = rect;
            exitToHomePending = exitHome;
            if (!exitHome && rng.NextDouble() < 0.45)
            {
                oppositePortalPending = true;
                oppositePortalWindowHwnd = hwnd;
                oppositePortalExitSide = (side == 1) ? 2 : 1;
                oppositePortalExitY = Clamp(catY, rect.Top + 60, rect.Bottom - 8);
                oppositePortalWasHanging = false;
                oppositePortalMidPeekHop = false;
            }
            else
            {
                oppositePortalPending = false;
                oppositePortalWindowHwnd = IntPtr.Zero;
            }
            clipActive = true;
            clipSide = side; // 1: hide X > clipEdge, 2: hide X < clipEdge
            clipEdge = (side == 1) ? rect.Left : rect.Right;
            RequestFacing((side == 1) ? 1 : -1, true);
            catX = (side == 1) ? rect.Left - 38 * settings.Scale : rect.Right + 38 * settings.Scale;
            catY = Clamp(catY, rect.Top + 60, rect.Bottom - 8);
            SwitchState(CatState.EnterEdge, 2.5f);
        }

        private void BeginEnterScreenEdge(int side)
        {
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            portalHwnd = IntPtr.Zero;
            currentRoomHwnd = IntPtr.Zero;
            ridingHwnd = IntPtr.Zero;
            exitToHomePending = false;
            oppositePortalPending = true;
            oppositePortalWindowHwnd = IntPtr.Zero;
            oppositePortalExitSide = (side == 1) ? 2 : 1;
            oppositePortalExitY = catY;
            oppositePortalWasHanging = (state == CatState.ParkourTraverse && (parkourPhase == 4 || parkourPhase == 5));
            oppositePortalMidPeekHop = false;
            clipActive = true;
            clipSide = side;
            clipEdge = (side == 1) ? wa.Right : wa.Left;
            RequestFacing((side == 1) ? 1 : -1, true);
            SetCooldown(CatAction.EdgePortal, 55f, 120f);
            SwitchState(CatState.EnterEdge, 2.5f);
        }

        private void TriggerEdgePortalNow()
        {
            if (isPausedFullscreen) return;
            rooms = NativeMethods.GetRoomWindows(Handle, fx.Handle, settings.Scale, out allVisibleWindows);
            if (roomHidden) roomHidden = false;
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            float s = settings.Scale;
            int side = (catX >= (wa.Left + wa.Right) * 0.5f) ? 1 : 2; // 1 = enter Right -> emerge Left, 2 = enter Left -> emerge Right
            SetCooldown(CatAction.EdgePortal, 55f, 120f);
            catY = Clamp(catY, wa.Top + 80f * s, wa.Bottom);
            catX = (side == 1) ? (wa.Right - 14f * s) : (wa.Left + 14f * s);
            BeginEnterScreenEdge(side);
        }

        private void BeginOppositeEdgeEmerge()
        {
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            float s = settings.Scale;
            int exitSide = (oppositePortalExitSide == 1 || oppositePortalExitSide == 2) ? oppositePortalExitSide : (rng.Next(2) == 0 ? 1 : 2);
            IntPtr winHwnd = oppositePortalWindowHwnd;
            float savedY = oppositePortalExitY;
            bool wasHang = oppositePortalWasHanging;
            oppositePortalPending = false;
            oppositePortalWindowHwnd = IntPtr.Zero;
            oppositePortalQuickPeek = true;
            peekPhase = 0;

            if (winHwnd != IntPtr.Zero && NativeMethods.IsWindow(winHwnd) && NativeMethods.IsWindowVisible(winHwnd) && !NativeMethods.IsIconic(winHwnd))
            {
                NativeMethods.RECT pr;
                if (NativeMethods.GetWindowBounds(winHwnd, out pr))
                {
                    Rectangle rect = pr.ToRectangle();
                    portalHwnd = winHwnd;
                    portalEdgeKind = (exitSide == 2) ? 0 : 1;
                    currentRoomHwnd = winHwnd;
                    ridingHwnd = winHwnd;
                    ridingRect = rect;
                    clipActive = true;
                    oppositePortalWasHanging = false;
                    oppositePortalMidPeekHop = false;
                    if (exitSide == 2) // emerge from Left edge heading Right
                    {
                        clipSide = 2; clipEdge = rect.Left; RequestFacing(1, true);
                        catX = rect.Left - 24f * s;
                    }
                    else // emerge from Right edge heading Left
                    {
                        clipSide = 1; clipEdge = rect.Right; RequestFacing(-1, true);
                        catX = rect.Right + 24f * s;
                    }
                    catY = Clamp(savedY, rect.Top + 56f * s, Math.Min(wa.Bottom, rect.Bottom - 8f));
                    SwitchState(CatState.Peek, 0.9f);
                    return;
                }
            }

            // Screen-edge opposite emerge
            portalHwnd = IntPtr.Zero;
            currentRoomHwnd = IntPtr.Zero;
            ridingHwnd = IntPtr.Zero;
            clipActive = true;
            if (exitSide == 2) // emerge from Left edge heading Right
            {
                clipSide = 2; clipEdge = wa.Left; RequestFacing(1, true);
                catX = wa.Left - 24f * s;
            }
            else // emerge from Right edge heading Left
            {
                clipSide = 1; clipEdge = wa.Right; RequestFacing(-1, true);
                catX = wa.Right + 24f * s;
            }

            if (wasHang)
            {
                oppositePortalWasHanging = true;
                oppositePortalMidPeekHop = false;
                catY = wa.Top + 44f * s;
            }
            else if (rng.NextDouble() < 0.30)
            {
                oppositePortalWasHanging = false;
                oppositePortalMidPeekHop = true;
                catY = wa.Top + wa.Height * (0.38f + (float)rng.NextDouble() * 0.25f);
            }
            else
            {
                oppositePortalWasHanging = false;
                oppositePortalMidPeekHop = false;
                catY = wa.Bottom;
            }
            SwitchState(CatState.Peek, 0.9f);
        }

        private void EnterHiddenRoom()
        {
            clipActive = false;
            float wait = oppositePortalPending ? (float)(0.7 + rng.NextDouble() * 1.1) : (float)(1.4 + rng.NextDouble() * 2.2);
            SwitchState(CatState.Hidden, wait);
        }

        private void BeginPeekAtHome()
        {
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            peekPhase = 0;
            portalHwnd = IntPtr.Zero;
            currentRoomHwnd = IntPtr.Zero;
            ridingHwnd = IntPtr.Zero;
            int side = rng.Next(2) == 0 ? 1 : 2;
            clipActive = true;
            if (side == 1)
            {
                clipSide = 2; clipEdge = wa.Left; RequestFacing(1, true);
                catX = wa.Left - 24 * settings.Scale;
            }
            else
            {
                clipSide = 1; clipEdge = wa.Right; RequestFacing(-1, true);
                catX = wa.Right + 24 * settings.Scale;
            }
            catY = wa.Bottom;
            SwitchState(CatState.Peek, 2.0f);
        }

        private void BeginPeekFromAnotherRoom()
        {
            // Keep ~75-80% Desktop Home bias
            if (rooms.Count > 0 && rng.NextDouble() < 0.25)
            {
                WindowRoom target = rooms[rng.Next(rooms.Count)];
                if (TryStartVisitWindow(target)) return;
            }
            BeginPeekAtHome();
        }

        private void PickWalkTargetOnCurrentSurface()
        {
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            if (currentRoomHwnd != IntPtr.Zero)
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
                if (!rooms[i].IsClimbable) continue;
                Rectangle r = rooms[i].Rect;
                if (x >= r.Left + 10 && x <= r.Right - 10 && r.Top >= y - 24 && r.Top < bestTop)
                {
                    bestTop = r.Top;
                    best = rooms[i];
                }
            }
            return best;
        }

        private void RecordAction(CatAction act)
        {
            lastChosenAction = act;
            recentActions.Add(act);
            if (recentActions.Count > 5) recentActions.RemoveAt(0);
        }

        private void SetCooldown(CatAction act, float minS, float maxS)
        {
            actionCooldowns[act] = minS + (float)rng.NextDouble() * (maxS - minS);
        }

        private float GetCooldown(CatAction act)
        {
            float v;
            return actionCooldowns.TryGetValue(act, out v) ? v : 0f;
        }

        private float HistoryMultiplier(CatAction act)
        {
            if (recentActions.Count == 0) return 1.0f;
            if (recentActions[recentActions.Count - 1] == act) return 0f; // Never repeat back-to-back!
            for (int i = 0; i < recentActions.Count; i++)
            {
                if (recentActions[i] == act) return 0.08f;
            }
            return 1.0f;
        }

        private void ChooseNextBehavior()
        {
            clipActive = false;
            vx = 0f;
            approachGoal = ApproachGoal.None;
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            bool inWindow = (currentRoomHwnd != IntPtr.Zero);

            // If visiting an app room and visit timer expired (or getting sleepy), head back to Desktop Home!
            if (inWindow && (roomVisitTimer <= 0f || sleepiness > 76f))
            {
                BeginExitRoomToHome();
                return;
            }

            // Occasional lazy hesitation pause: blink, flick tail, watch before acting
            if (state != CatState.Idle && rng.NextDouble() < 0.16)
            {
                SwitchState(CatState.Idle, (float)(2.5 + rng.NextDouble() * 3.5));
                return;
            }

            NativeMethods.POINT cp;
            NativeMethods.GetCursorPos(out cp);
            float distCursor = Dist(cp.X, cp.Y, catX, catY - 24f * settings.Scale);

            // Build Utility AI score table
            Dictionary<CatAction, float> weights = new Dictionary<CatAction, float>();

            // Resting & Sleep (~55-65% of idle life)
            float sleepW = (sleepiness > 62f || energy < 30f) ? (3.5f + sleepiness * 0.08f) : (sleepiness * 0.03f);
            if (inWindow) sleepW *= 0.25f;
            if (settings.MoodPreset == 1) sleepW *= 1.5f;
            weights[CatAction.Sleep] = sleepW;

            float loafW = 2.4f + sleepiness * 0.03f;
            weights[CatAction.Loaf] = loafW;
            weights[CatAction.SitWatch] = 1.9f + curiosity * 0.02f;

            // Quiet patrols & self-care
            weights[CatAction.Patrol] = isPerchedOnIcon ? 0.2f : (1.5f + playfulness * 0.015f);
            if (GetCooldown(CatAction.Groom) <= 0f) weights[CatAction.Groom] = 1.2f;
            if (GetCooldown(CatAction.Stretch) <= 0f) weights[CatAction.Stretch] = 1.1f;
            if (GetCooldown(CatAction.BellyRoll) <= 0f) weights[CatAction.BellyRoll] = 0.85f + mood * 0.008f;

            // Cursor hunting & following
            if (sleepiness < 78f)
            {
                weights[CatAction.CursorFollow] = (1.1f + curiosity * 0.035f) * (distCursor < 650f ? 1.3f : 0.7f);
                weights[CatAction.StalkPounce] = (playfulness * 0.028f + curiosity * 0.022f) * (distCursor < 420f ? 1.4f : 0.5f);
                if (CanStartStableCursorPounce(cp, wa))
                    weights[CatAction.StablePounce] = 1.9f + playfulness * 0.025f + curiosity * 0.02f;
                if (CanStartGrabCursor(cp, wa))
                    weights[CatAction.GrabCursor] = 1.15f + playfulness * 0.02f + mischiefDrive * 0.012f;
                if (distCursor < 115f && cp.Y < catY - 22f * settings.Scale)
                    weights[CatAction.SwatCursor] = 2.6f + playfulness * 0.02f;
            }

            // Icon stepping-stone hopping (gentle, no nudging)
            if (!inWindow && cachedIcons.Count > 0 && sleepiness < 75f)
                weights[CatAction.HopIcons] = 1.1f + curiosity * 0.018f;

            // Climbable small window & room visits (~20-25% away from home)
            bool hasClimbable = false;
            for (int i = 0; i < rooms.Count; i++) { if (rooms[i].IsClimbable && rooms[i].Hwnd != currentRoomHwnd) { hasClimbable = true; break; } }
            if (!inWindow && hasClimbable && GetCooldown(CatAction.ClimbWindow) <= 0f && sleepiness < 70f)
                weights[CatAction.ClimbWindow] = 0.9f + curiosity * 0.016f;
            if (!inWindow && GetCooldown(CatAction.EdgeParkour) <= 0f && sleepiness < 68f && energy > 38f)
                weights[CatAction.EdgeParkour] = 0.85f + playfulness * 0.015f + curiosity * 0.01f;
            if (GetCooldown(CatAction.LedgeDangle) <= 0f && sleepiness < 72f)
            {
                if (inWindow)
                {
                    WindowRoom curWr = FindRoomByHwnd(currentRoomHwnd);
                    bool te; float hy;
                    if (curWr != null && CanHangOnWindow(curWr, wa, out te, out hy) && Math.Abs(catY - hy) < 18f)
                        weights[CatAction.LedgeDangle] = 1.05f + playfulness * 0.018f;
                }
                else
                {
                    float hx, hy; bool te;
                    WindowRoom hw = FindHangableWindow(true, out hx, out hy, out te);
                    if (hw != null && Math.Abs(hx - catX) <= 380f * settings.Scale)
                        weights[CatAction.LedgeDangle] = 0.90f + playfulness * 0.016f;
                }
            }
            if (!inWindow && rooms.Count > 0 && GetCooldown(CatAction.VisitWindow) <= 0f && sleepiness < 70f)
                weights[CatAction.VisitWindow] = 0.65f + curiosity * 0.012f;
            if (GetCooldown(CatAction.EdgePortal) <= 0f && sleepiness < 72f && energy > 25f)
                weights[CatAction.EdgePortal] = 0.72f + curiosity * 0.014f;

            // Rare Zoomies
            if (GetCooldown(CatAction.Zoomies) <= 0f && energy > 55f && sleepiness < 50f)
                weights[CatAction.Zoomies] = 0.45f + playfulness * 0.018f;

            // Rare "Once in a While" Mischief (driven by slow mischiefDrive > 65)
            if (mischiefDrive > 65f)
            {
                if (GetCooldown(CatAction.Scratch) <= 0f) weights[CatAction.Scratch] = 1.3f;
                if (!inWindow && GetCooldown(CatAction.BatIcon) <= 0f && cachedIcons.Count > 0) weights[CatAction.BatIcon] = 1.4f;
                if (!inWindow && settings.MischiefMode && GetCooldown(CatAction.PressBell) <= 0f) weights[CatAction.PressBell] = 1.1f;
                if (inWindow && ridingRect.Width > 220 && !fx.Mug.Active && GetCooldown(CatAction.PushMug) <= 0f)
                {
                    WindowRoom curWr = FindRoomByHwnd(currentRoomHwnd);
                    if (curWr != null && curWr.IsSmallRoom && Math.Abs(catY - curWr.Rect.Top) < 12)
                        weights[CatAction.PushMug] = 2.2f;
                }
            }

            // Apply history buffer penalty & pick weighted action
            float totalW = 0f;
            List<CatAction> cands = new List<CatAction>();
            List<float> candsW = new List<float>();
            foreach (KeyValuePair<CatAction, float> kv in weights)
            {
                float w = kv.Value * HistoryMultiplier(kv.Key);
                if (w > 0.01f)
                {
                    cands.Add(kv.Key);
                    candsW.Add(w);
                    totalW += w;
                }
            }

            CatAction chosen = CatAction.Loaf;
            if (totalW > 0f)
            {
                double pick = rng.NextDouble() * totalW;
                double acc = 0;
                for (int i = 0; i < cands.Count; i++)
                {
                    acc += candsW[i];
                    if (pick <= acc) { chosen = cands[i]; break; }
                }
            }

            RecordAction(chosen);
            ExecuteAction(chosen, cp, wa);
        }

        private void ExecuteAction(CatAction act, NativeMethods.POINT cp, Rectangle wa)
        {
            switch (act)
            {
                case CatAction.Sleep:
                    sleepPose = (SleepPose)rng.Next(4);
                    sleepPoseShiftTimer = (float)rng.Next(75, 160);
                    sleepBubbleTimer = (float)rng.Next(5, 10);
                    SwitchState(CatState.Sleep, (float)rng.Next(90, 420));
                    break;

                case CatAction.Loaf:
                    SwitchState(CatState.Loaf, (float)rng.Next(22, 88));
                    break;

                case CatAction.SitWatch:
                    facing = cp.X >= catX ? 1 : -1;
                    SwitchState(CatState.Sit, (float)rng.Next(18, 55));
                    break;

                case CatAction.Patrol:
                    isPerchedOnIcon = false;
                    PickWalkTargetOnCurrentSurface();
                    SwitchState(CatState.Walk, (float)rng.Next(6, 18));
                    break;

                case CatAction.Groom:
                    SetCooldown(CatAction.Groom, 90f, 210f);
                    SwitchState(CatState.Groom, (float)(4.5 + rng.NextDouble() * 4.5));
                    break;

                case CatAction.Stretch:
                    SetCooldown(CatAction.Stretch, 90f, 210f);
                    SwitchState(CatState.Stretch, (float)(2.6 + rng.NextDouble() * 1.4));
                    break;

                case CatAction.BellyRoll:
                    SetCooldown(CatAction.BellyRoll, 120f, 260f);
                    SwitchState(CatState.BellyRoll, (float)(3.5 + rng.NextDouble() * 2.5));
                    break;

                case CatAction.CursorFollow:
                    isPerchedOnIcon = false;
                    isCursorFollowing = true;
                    cursorFollowTimer = (float)rng.Next(5, 11);
                    SwitchState(CatState.Walk, cursorFollowTimer + 1f);
                    break;

                case CatAction.StalkPounce:
                    if (TryStartVerticalCursorPursuit(cp)) break;
                    chaseWiggling = true;
                    isCursorFollowing = false;
                    SwitchState(CatState.ChaseMouse, 0.55f);
                    break;

                case CatAction.StablePounce:
                    BeginStableCursorPounce(cp);
                    break;

                case CatAction.GrabCursor:
                    BeginGrabCursorRun(cp, false);
                    break;

                case CatAction.SwatCursor:
                    SwitchState(CatState.SwatCursor, 2.8f);
                    break;

                case CatAction.HopIcons:
                    if (cachedIcons.Count > 0)
                    {
                        DesktopIconInfo ic = cachedIcons[rng.Next(cachedIcons.Count)];
                        if (IsIconVisibleOnDesktop(ic))
                        {
                            float ix = ic.ScreenPos.X + 28f;
                            float iy = ic.ScreenPos.Y + 6f;
                            float sx, sy; bool finalStep; IntPtr stepWin;
                            if (PlanJumpStepToward(ix, iy, out sx, out sy, out finalStep, out stepWin))
                            {
                                targetIcon = ic;
                                isPerchedOnIcon = true;
                                approachGoal = finalStep ? ApproachGoal.None : ApproachGoal.HopToTarget;
                                hopGoalX = ix; hopGoalY = iy;
                                BeginJumpTo(sx, sy, stepWin != IntPtr.Zero, stepWin, CatState.Sit, false, 0);
                                break;
                            }
                        }
                    }
                    SwitchState(CatState.Sit, 8f);
                    break;

                case CatAction.BatIcon:
                    SetCooldown(CatAction.BatIcon, 180f, 420f);
                    mischiefDrive = 0f;
                    if (cachedIcons.Count > 0)
                    {
                        DesktopIconInfo ic = cachedIcons[rng.Next(cachedIcons.Count)];
                        if (IsIconVisibleOnDesktop(ic))
                        {
                            float ix = ic.ScreenPos.X + 28f;
                            float iy = ic.ScreenPos.Y + 6f;
                            float sx, sy; bool finalStep; IntPtr stepWin;
                            if (PlanJumpStepToward(ix, iy, out sx, out sy, out finalStep, out stepWin))
                            {
                                targetIcon = ic;
                                isPerchedOnIcon = true;
                                approachGoal = ApproachGoal.BatIconTarget;
                                hopGoalX = ix; hopGoalY = iy;
                                BeginJumpTo(sx, sy, stepWin != IntPtr.Zero, stepWin, finalStep ? CatState.BatIcon : CatState.Sit, false, 0);
                                break;
                            }
                        }
                    }
                    SwitchState(CatState.Sit, 8f);
                    break;

                case CatAction.Scratch:
                    SetCooldown(CatAction.Scratch, 180f, 420f);
                    mischiefDrive = 0f;
                    scratchFxTimer = 0.25f;
                    facing = (currentRoomHwnd != IntPtr.Zero && Math.Abs(catX - ridingRect.Left) < Math.Abs(catX - ridingRect.Right)) ? -1 : 1;
                    SwitchState(CatState.Scratch, (float)(2.4 + rng.NextDouble() * 1.8));
                    break;

                case CatAction.PressBell:
                    SetCooldown(CatAction.PressBell, 480f, 1080f);
                    mischiefDrive = 0f;
                    bellActionDone = 0f;
                    isPerchedOnIcon = false;
                    SwitchState(CatState.PressBell, 10f);
                    break;

                case CatAction.PushMug:
                    SetCooldown(CatAction.PushMug, 420f, 900f);
                    mischiefDrive = 0f;
                    fx.Mug.Active = true;
                    fx.Mug.Falling = false;
                    fx.Mug.RoomHwnd = currentRoomHwnd;
                    fx.Mug.X = ridingRect.Right - 28;
                    fx.Mug.Y = ridingRect.Top - 10;
                    fx.Mug.Angle = 0f;
                    mugPushProgress = 0f;
                    SwitchState(CatState.PushMug, 10f);
                    break;

                case CatAction.ClimbWindow:
                    SetCooldown(CatAction.ClimbWindow, 95f, 220f);
                    isPerchedOnIcon = false;
                    for (int i = 0; i < rooms.Count; i++)
                    {
                        if (rooms[i].IsClimbable && TryStartClimbWindow(rooms[i])) return;
                    }
                    SwitchState(CatState.Sit, 8f);
                    break;

                case CatAction.EdgeParkour:
                    BeginEdgeParkourLoop(false);
                    break;

                case CatAction.LedgeDangle:
                    SetCooldown(CatAction.LedgeDangle, 40f, 95f);
                    {
                        WindowRoom curWr = FindRoomByHwnd(currentRoomHwnd);
                        bool te; float hy;
                        if (curWr != null && CanHangOnWindow(curWr, wa, out te, out hy) && Math.Abs(catY - hy) < 18f)
                        {
                            BeginHangOnWindowTop(curWr, catX, (rng.Next(2) == 0 ? 1f : -1f) * 28f);
                            break;
                        }
                        // Route floor -> top-edge hangs through the natural run-up & side-edge wall-kick parkour path!
                        if (currentRoomHwnd == IntPtr.Zero && catY >= wa.Bottom - 20f * settings.Scale)
                        {
                            BeginEdgeParkourLoop(false);
                            break;
                        }
                        float hx, hTargetY; bool targetTe;
                        WindowRoom targetWr = FindHangableWindow(true, out hx, out hTargetY, out targetTe);
                        if (targetWr != null)
                        {
                            isPerchedOnIcon = false;
                            BeginJumpTo(hx, hTargetY, false, targetWr.Hwnd, CatState.HangEdge, false, 0);
                            jumpToHang = true;
                            break;
                        }
                    }
                    SwitchState(CatState.Sit, 8f);
                    break;

                case CatAction.VisitWindow:
                    SetCooldown(CatAction.VisitWindow, 120f, 300f);
                    isPerchedOnIcon = false;
                    if (rooms.Count > 0 && TryStartVisitWindow(rooms[rng.Next(rooms.Count)])) break;
                    SwitchState(CatState.Sit, 8f);
                    break;

                case CatAction.EdgePortal:
                    SetCooldown(CatAction.EdgePortal, 55f, 120f);
                    TriggerEdgePortalNow();
                    break;

                case CatAction.Zoomies:
                    SetCooldown(CatAction.Zoomies, 300f, 720f);
                    isPerchedOnIcon = false;
                    facing = rng.Next(2) == 0 ? 1 : -1;
                    SwitchState(CatState.Run, (float)(1.8 + rng.NextDouble() * 1.8));
                    break;
            }
        }

        private void RenderCat()
        {
            float s = settings.Scale;
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            bool climbGrounded = (state == CatState.Climb && (climbSubPhase == 3 || climbSubPhase == 4 || climbSubPhase == 5));
            int winLeft = (int)Math.Round(catX - canvasSize / 2f);
            int winTop = (int)Math.Round(catY - canvasSize + 18f * s);
            if (state == CatState.Climb && !climbGrounded)
            {
                winTop = (int)Math.Round(catY - canvasSize + 38f * s);
            }
            else if (state == CatState.HangEdge ||
                     (state == CatState.ParkourTraverse && (parkourPhase == 4 || parkourPhase == 5 || (parkourPhase == 6 && !parkourInAir))))
            {
                winTop = (int)Math.Round(catY - canvasSize / 2f + 16f * s);
            }
            else if (state == CatState.ParkourTraverse && ((parkourPhase == 2 && !parkourInAir) || (parkourPhase == 3 && parkourSubClimbing)))
            {
                winTop = (int)Math.Round(catY - canvasSize + 38f * s);
            }

            g.CompositingMode = CompositingMode.SourceCopy;
            g.Clear(Color.Transparent);
            g.CompositingMode = CompositingMode.SourceOver;
            g.ResetClip();
            g.ResetTransform();

            // Z-order room occlusion masking (keeps Desktop Home taskbar floor strip visible)
            int taskbarStripH = (int)Math.Ceiling(86f * s);
            if (ShouldBypassWindowOcclusion())
            {
                g.SetClip(new Rectangle(0, 0, canvasSize, canvasSize));
            }
            else
            {
                bool allowTaskbarStrip = (currentRoomHwnd == IntPtr.Zero && catY >= wa.Bottom - 18f && state != CatState.Fall && !(state == CatState.Jump && jumpPhase == 1)) ||
                                         (state == CatState.Climb && (climbSubPhase == 3 || climbSubPhase == 4) && catY >= wa.Bottom - 18f);
                IntPtr occRoom = (state == CatState.Climb && (climbSubPhase == 3 || climbSubPhase == 4 || climbSubPhase == 5)) ? IntPtr.Zero : currentRoomHwnd;
                OcclusionUtil.ApplyOcclusionClip(g, winLeft, winTop, canvasSize, canvasSize, allVisibleWindows, occRoom, wa, allowTaskbarStrip, taskbarStripH);
            }

            // Apply crisp pixel clipping against all 4 borders if stepping behind/peeking out!
            if (clipActive)
            {
                if (clipSide == 1)
                {
                    float w = clipEdge - winLeft;
                    if (w <= 0) { g.ResetClip(); PushCanvas(winLeft, winTop); return; }
                    g.IntersectClip(new RectangleF(0, 0, w, canvasSize));
                }
                else if (clipSide == 2)
                {
                    float lx = clipEdge - winLeft;
                    if (lx >= canvasSize) { g.ResetClip(); PushCanvas(winLeft, winTop); return; }
                    g.IntersectClip(new RectangleF(lx, 0, canvasSize - lx, canvasSize));
                }
                else if (clipSide == 3)
                {
                    float h = clipEdge - winTop;
                    if (h <= 0) { g.ResetClip(); PushCanvas(winLeft, winTop); return; }
                    g.IntersectClip(new RectangleF(0, 0, canvasSize, h));
                }
                else if (clipSide == 4)
                {
                    float ty = clipEdge - winTop;
                    if (ty >= canvasSize) { g.ResetClip(); PushCanvas(winLeft, winTop); return; }
                    g.IntersectClip(new RectangleF(0, ty, canvasSize, canvasSize - ty));
                }
            }

            float footX = catX - winLeft;
            float footY = catY - winTop;

            float turnWidth = Math.Max(0.32f, Math.Abs(visualFacing));
            float signedScaleX = (visualFacing >= 0f ? 1f : -1f) * turnWidth * s * squashX;
            float turnDipY = (Math.Abs(visualFacing) < 0.55f) ? ((0.55f - Math.Abs(visualFacing)) / 0.55f) * 2.2f * s : 0f;
            g.TranslateTransform(footX, footY + turnDipY);
            g.ScaleTransform(signedScaleX, s * squashY);

            if (state == CatState.Jump || (state == CatState.Climb && climbSubPhase == 5) ||
                (state == CatState.GrabCursorRun && grabPhase == 2) ||
                (state == CatState.ParkourTraverse && parkourInAir && (parkourPhase == 2 || parkourPhase == 3)))
            {
                if (jumpPhase == 1 || state == CatState.Climb || state == CatState.GrabCursorRun || state == CatState.ParkourTraverse)
                {
                    float pitchRad = (float)Math.Atan2(vy, Math.Max(40f, Math.Abs(vx)));
                    float pitchDeg = Clamp(pitchRad * 57.2958f, -36f, 38f);
                    g.TranslateTransform(0, -18f);
                    g.RotateTransform(pitchDeg);
                    g.TranslateTransform(0, 18f);
                }
            }
            else if (state == CatState.Fall || (state == CatState.ParkourTraverse && parkourPhase == 6 && parkourInAir))
            {
                float wobble = (float)Math.Sin(animTime * 16f) * 8f;
                g.TranslateTransform(0, -20f);
                g.RotateTransform(wobble);
                g.TranslateTransform(0, 20f);
            }

            // Soft ground shadow (skip while mid-air / climbing / hanging / peeking behind edge)
            if (state != CatState.Fall && state != CatState.Dragged &&
                !(state == CatState.Climb && (climbSubPhase != 3 && climbSubPhase != 4)) &&
                state != CatState.HangEdge && state != CatState.Peek && state != CatState.EnterEdge &&
                !(state == CatState.Jump && jumpPhase == 1) &&
                !(state == CatState.GrabCursorRun && grabPhase == 2) &&
                !(state == CatState.ParkourTraverse && (parkourPhase >= 2)))
            {
                using (SolidBrush sh = new SolidBrush(Color.FromArgb(62, 20, 10, 4)))
                    g.FillEllipse(sh, -25, -5, 50, 9);
            }

            if (state == CatState.Climb && !climbGrounded)
                DrawClimbingCat();
            else if (state == CatState.ParkourTraverse && parkourPhase == 2 && !parkourInAir)
                DrawWallBraceCat();
            else if (state == CatState.ParkourTraverse && parkourPhase == 3 && parkourSubClimbing)
                DrawClimbingCat();
            else if (state == CatState.HangEdge ||
                     (state == CatState.ParkourTraverse && (parkourPhase == 4 || parkourPhase == 5 || (parkourPhase == 6 && !parkourInAir))))
                DrawHangingCat();
            else if (state == CatState.Sleep)
                DrawSleepingCat();
            else if (state == CatState.Loaf)
                DrawLoafCat();
            else if (state == CatState.Sit || state == CatState.Groom || state == CatState.Peek || state == CatState.PressBell ||
                     (state == CatState.Walk && isCursorFollowing && cursorFollowPaused) ||
                     (state == CatState.PounceCursor && (pouncePhase == 0 || pouncePhase == 5)))
                DrawSittingCat();
            else if (state == CatState.SwatCursor)
                DrawSwatCat();
            else if (state == CatState.WaveHi)
                DrawWavingCat();
            else if (state == CatState.BellyRoll)
                DrawBellyRollCat();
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
            float earBack = earsPinned ? -5f : (gazeX * 1.6f + earSwivelOffset);
            float rareTwitch = ((int)(animTime * 0.7f) % 9 == 0 && (animTime * 4f) % 1f < 0.25f) ? 2.8f : 0f;
            float earTilt = gazeY * 1.5f;

            GraphicsState headState = g.Save();
            if (state != CatState.Climb && state != CatState.BellyRoll && headTrackWeight > 0.01f)
            {
                float neckX = hx - 4f;
                float neckY = hy + 9f;
                g.TranslateTransform(headShiftX, headShiftY);
                g.TranslateTransform(neckX, neckY);
                g.RotateTransform(headAngleDeg);
                g.TranslateTransform(-neckX, -neckY);
            }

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
                    new PointF(hx + 10 + earBack, hy - 25 + rareTwitch + earTilt),
                    new PointF(hx + 14, hy - 9)
                };
                g.FillPolygon(fur, backEar);
                g.DrawPolygon(ol, backEar);
                g.FillPolygon(pink, new PointF[] { new PointF(hx + 5, hy - 13), new PointF(hx + 9.5f + earBack, hy - 21 + rareTwitch + earTilt), new PointF(hx + 12, hy - 11) });

                // Front ear
                PointF[] frontEar = new PointF[]
                {
                    new PointF(hx - 14, hy - 9),
                    new PointF(hx - 12 + earBack, hy - 26 - rareTwitch + earTilt),
                    new PointF(hx - 2, hy - 12)
                };
                g.FillPolygon(fur, frontEar);
                g.DrawPolygon(ol, frontEar);
                g.FillPolygon(pink, new PointF[] { new PointF(hx - 11, hy - 11), new PointF(hx - 10 + earBack, hy - 21 - rareTwitch + earTilt), new PointF(hx - 4.5f, hy - 13) });

                // Rounded head
                g.FillEllipse(fur, hx - 16, hy - 15, 32, 26);
                g.DrawLine(stripe, hx - 2, hy - 13, hx - 1, hy - 7);
                g.DrawLine(stripe, hx + 3, hy - 12, hx + 2, hy - 6);
                g.DrawLine(stripe, hx + 7, hy - 11, hx + 5.5f, hy - 6);
                g.DrawLine(stripe, hx - 14, hy - 2, hx - 8, hy - 1);
                g.DrawLine(stripe, hx - 13, hy + 2, hx - 7, hy + 2.5f);

                // Cream muzzle
                g.FillEllipse(cream, hx - 2, hy - 1, 17, 11);
                g.DrawEllipse(ol, hx - 16, hy - 15, 32, 26);

                // Eyes with smooth cursor pupil tracking & slow affectionate blink
                float eyeY = hy - 3 + (lookingDown ? 2f : gazeY * 1.1f);
                if (closedEyes || slowBlinkTimer > 0f)
                {
                    using (Pen ep = new Pen(cOutline, 2.0f))
                    {
                        ep.StartCap = LineCap.Round; ep.EndCap = LineCap.Round;
                        g.DrawArc(ep, hx - 4, eyeY - 2, 7, 6, 190, 160);
                        g.DrawArc(ep, hx + 6, eyeY - 2, 7, 6, 190, 160);
                    }
                }
                else if (sleepyEyes && sleepPeekTimer <= 0f)
                {
                    using (Pen ep = new Pen(cOutline, 2.0f))
                    {
                        ep.StartCap = LineCap.Round; ep.EndCap = LineCap.Round;
                        g.DrawArc(ep, hx - 4, eyeY - 1, 7, 5, 10, 160);
                        g.DrawArc(ep, hx + 6, eyeY - 1, 7, 5, 10, 160);
                    }
                }
                else
                {
                    float eh = (sleepyEyes && sleepPeekTimer > 0f) ? 3.5f : (excited ? 8.4f : 7.0f);
                    float ew = excited ? 7.2f : 6.0f;
                    float pw = excited ? 4.8f : 2.6f;
                    float pOffX = Clamp(gazeX * 1.3f, -1.4f, 1.4f);
                    float pOffY = Clamp(gazeY * 1.1f, -1.2f, 1.2f);

                    g.FillEllipse(iris, hx - 3, eyeY - eh / 2, ew, eh);
                    g.DrawEllipse(ol, hx - 3, eyeY - eh / 2, ew, eh);
                    g.FillEllipse(pupil, hx - 3 + (ew - pw) / 2 + 0.4f + pOffX, eyeY - eh / 2 + 0.9f + pOffY, pw, Math.Max(2f, eh - 1.8f));
                    g.FillEllipse(white, hx - 1.6f + pOffX * 0.5f, eyeY - eh / 2 + 1.1f, 2.1f, 2.1f);

                    g.FillEllipse(iris, hx + 6.5f, eyeY - eh / 2, ew, eh);
                    g.DrawEllipse(ol, hx + 6.5f, eyeY - eh / 2, ew, eh);
                    g.FillEllipse(pupil, hx + 6.5f + (ew - pw) / 2 + 0.4f + pOffX, eyeY - eh / 2 + 0.9f + pOffY, pw, Math.Max(2f, eh - 1.8f));
                    g.FillEllipse(white, hx + 7.9f + pOffX * 0.5f, eyeY - eh / 2 + 1.1f, 2.1f, 2.1f);
                }

                // Nose + smile
                g.FillPolygon(pink, new PointF[] { new PointF(hx + 5, hy + 1.5f), new PointF(hx + 9.5f, hy + 1.5f), new PointF(hx + 7.2f, hy + 4.5f) });
                using (Pen mouth = new Pen(cOutline, 1.3f))
                {
                    mouth.StartCap = LineCap.Round; mouth.EndCap = LineCap.Round;
                    g.DrawArc(mouth, hx + 3, hy + 3, 4.5f, 3.8f, 0, 180);
                    g.DrawArc(mouth, hx + 7.2f, hy + 3, 4.5f, 3.8f, 0, 180);
                }

                // Whiskers
                using (Pen wBg = new Pen(Color.FromArgb(140, 255, 250, 240), 2.1f))
                using (Pen wFg = new Pen(Color.FromArgb(200, 74, 38, 20), 1.0f))
                {
                    g.DrawLine(wBg, hx + 11, hy + 2, hx + 21, hy);
                    g.DrawLine(wBg, hx + 11, hy + 4.5f, hx + 21, hy + 5.5f);
                    g.DrawLine(wFg, hx + 11, hy + 2, hx + 21, hy);
                    g.DrawLine(wFg, hx + 11, hy + 4.5f, hx + 21, hy + 5.5f);
                }
            }
            g.Restore(headState);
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

        private void DrawClimbingCat()
        {
            // Dedicated vertical belly-flush climbing pose (+X points INTO the window wall!)
            float phase = climbCycle * (float)(Math.PI * 2.0);
            float p1 = (float)Math.Sin(phase);
            float p2 = (float)Math.Sin(phase + Math.PI);
            float tailSway = (float)Math.Sin(animTime * 4.2f) * 6f;

            // Counterbalance tail hanging downward
            DrawTabbyTail(-5f, -4f, -14f + tailSway, 24f, -12f, 6f, -16f + tailSway * 0.6f, 16f, false);

            // Far-side paws (alternating reach/push)
            DrawLeg(4f, -38f, 6f, -50f + p2 * 7f, true);
            DrawLeg(3f, -10f, 6f, -4f - p1 * 6f, true);

            // Elongated vertical torso flush against window edge
            using (SolidBrush fur = new SolidBrush(cFur))
            using (SolidBrush cream = new SolidBrush(cCream))
            using (Pen stripe = new Pen(cStripe, 2.5f))
            using (Pen ol = new Pen(cOutline, 2.0f))
            {
                stripe.StartCap = LineCap.Round; stripe.EndCap = LineCap.Round;
                if (climbSubPhase == 1)
                {
                    // Mantle / heave over top corner!
                    float t = Clamp(climbMantleT, 0f, 1f);
                    g.FillEllipse(fur, -12f + t * 4f, -40f + t * 8f, 26f + t * 8f, 34f - t * 10f);
                    g.DrawEllipse(ol, -12f + t * 4f, -40f + t * 8f, 26f + t * 8f, 34f - t * 10f);
                }
                else
                {
                    g.FillEllipse(fur, -11f, -45f, 22f, 42f);
                    g.FillEllipse(cream, 3f, -37f, 7f, 26f);
                    g.DrawLine(stripe, -8f, -32f, 1f, -30f);
                    g.DrawLine(stripe, -9f, -23f, 1f, -21f);
                    g.DrawLine(stripe, -8f, -14f, 1f, -12f);
                    g.DrawEllipse(ol, -11f, -45f, 22f, 42f);
                }
            }

            // Near-side climbing paws gripping window edge
            DrawLeg(5f, -35f, 6f, -46f + p1 * 8f, false);
            DrawLeg(4f, -12f, 6f, -2f - p2 * 6f, false);

            // Head tilted up toward top corner (or slightly down when climbing down)
            GraphicsState st = g.Save();
            g.TranslateTransform(4f, -50f);
            g.RotateTransform(climbSubPhase == 2 ? 22f : -26f);
            DrawCatHead(0f, 0f, climbSubPhase == 2, true, false, false, false);
            g.Restore(st);
        }

        private void DrawWallBraceCat()
        {
            // Dedicated side-edge wall-kick brace pose (local +X faces INTO the vertical wall border)
            float coil = (float)Math.Sin(animTime * 12f) * 1.2f;
            DrawTabbyTail(-12f, -20f, -30f, -38f + coil, -22f, -24f, -32f, -30f, false);

            // Back legs pressed firmly against the wall lower down
            DrawLeg(-4f, -18f, 6f, -10f, true);
            DrawLeg(-6f, -14f, 5f, -4f, false);

            // Vertically angled coiled torso braced against wall
            using (SolidBrush fur = new SolidBrush(cFur))
            using (SolidBrush cream = new SolidBrush(cCream))
            using (Pen stripe = new Pen(cStripe, 2.4f))
            using (Pen ol = new Pen(cOutline, 2.0f))
            {
                stripe.StartCap = LineCap.Round; stripe.EndCap = LineCap.Round;
                g.FillEllipse(fur, -14f, -42f, 22f, 34f);
                g.FillEllipse(cream, 0f, -36f, 7f, 22f);
                g.DrawLine(stripe, -10f, -30f, -2f, -28f);
                g.DrawLine(stripe, -11f, -21f, -2f, -19f);
                g.DrawEllipse(ol, -14f, -42f, 22f, 34f);
            }

            // Front paws planted squarely onto the vertical border (+X edge)
            DrawLeg(2f, -36f, 8f, -42f, false);
            DrawLeg(2f, -28f, 8f, -32f, false);

            GraphicsState st = g.Save();
            g.TranslateTransform(2f, -46f);
            g.RotateTransform(-24f);
            DrawCatHead(0f, 0f, false, true, false, false, false);
            g.Restore(st);
        }

        private void DrawHangingCat()
        {
            // Dedicated edge hanging pose: (0,0) is right at the window top lip or browser tab-bar edge
            bool shimmyActive = (state == CatState.ParkourTraverse && parkourPhase == 5 && !parkourPausedMidShimmy);
            float chinPull = (hangSubPhase == 1) ? (hangSubTimer * 16f) : (float)Math.Max(0.0, Math.Sin(animTime * 2.1f) - 0.82) * 14f;
            float slipDip = (hangSubPhase == 0) ? hangRegripOffset : 0f;
            float bodyPull = chinPull - slipDip;
            float crouchKick = (hangSubPhase == 2) ? 9f : 0f;
            float breathe = (float)Math.Sin(animTime * 2.2f) * 0.9f;
            float tailSway = shimmyActive ? (float)Math.Sin(parkourShimmyCycle) * 10f - parkourShimmyDir * 8f : (float)Math.Sin(animTime * 2.8f) * 7f;
            float pawAdjust = (hangSubPhase == 0 && !shimmyActive && (int)(animTime * 1.4f) % 6 == 0) ? (float)Math.Sin(animTime * 10f) * 1.8f : 0f;
            float hindKick = shimmyActive ? (float)Math.Sin(parkourShimmyCycle) * 6.0f : ((hangSubPhase == 0) ? (float)Math.Sin(animTime * 4.2f) * 2.4f : 0f);
            float leftReachX = shimmyActive ? (float)Math.Sin(parkourShimmyCycle) * 7.5f : 0f;
            float rightReachX = shimmyActive ? (float)Math.Sin(parkourShimmyCycle + Math.PI) * 7.5f : 0f;
            float leftLiftY = shimmyActive ? Math.Max(0f, (float)Math.Cos(parkourShimmyCycle)) * -5.5f : pawAdjust;
            float rightLiftY = shimmyActive ? Math.Max(0f, (float)Math.Cos(parkourShimmyCycle + Math.PI)) * -5.5f : -pawAdjust * 0.5f;

            // Subtle underside grip shadow line along the edge lip so it looks latched instead of floating
            using (SolidBrush lipShadow = new SolidBrush(Color.FromArgb(isTabEdgeHang ? 92 : 68, 12, 12, 16)))
            {
                float sw = isTabEdgeHang ? 46f : 38f;
                g.FillRectangle(lipShadow, -sw * 0.5f, 0f, sw, isTabEdgeHang ? 5.5f : 4f);
            }

            // Dangling body, hind legs, and tail swing as a damped pendulum below grip
            GraphicsState swingSt = g.Save();
            g.TranslateTransform(0f, 4f - bodyPull);
            g.RotateTransform(hangSwingAngle);

            // Swaying counterbalance tail below torso
            DrawTabbyTail(-2f, 38f - crouchKick * 0.5f, -12f + tailSway, 66f - crouchKick, -8f, 48f, -14f + tailSway * 0.6f, 58f, false);

            // Dangling hind legs (bend up during JumpFromHang wind-up, subtle kick/pedal when idle)
            DrawLeg(-7f, 34f - crouchKick * 0.4f, -2f + hindKick * 0.5f, 52f - crouchKick * 1.6f - hindKick, true);
            DrawLeg(5f, 34f - crouchKick * 0.4f, 3f - hindKick * 0.5f, 53f - crouchKick * 1.6f + hindKick, false);

            // Vertical hanging torso against window face
            using (SolidBrush fur = new SolidBrush(cFur))
            using (SolidBrush cream = new SolidBrush(cCream))
            using (Pen stripe = new Pen(cStripe, 2.4f))
            using (Pen ol = new Pen(cOutline, 2.0f))
            {
                stripe.StartCap = LineCap.Round; stripe.EndCap = LineCap.Round;
                float torsoH = 38f - crouchKick * 0.6f;
                g.FillEllipse(fur, -12f, 2f, 24f + breathe * 0.6f, torsoH);
                g.FillEllipse(cream, -5f, 8f, 12f, torsoH - 12f);
                g.DrawLine(stripe, -10f, 14f, -5f, 16f);
                g.DrawLine(stripe, -10f, 23f, -5f, 24f);
                g.DrawLine(stripe, 6f, 15f, 10f, 17f);
                g.DrawEllipse(ol, -12f, 2f, 24f + breathe * 0.6f, torsoH);
            }
            g.Restore(swingSt);

            // Gripping front paws ("hands") curled over lip with soft pad highlights & dark contact shadow
            using (Pen armOl = new Pen(cOutline, 8.2f))
            using (Pen armFur = new Pen(cFur, 5.2f))
            using (SolidBrush paw = new SolidBrush(cCream))
            using (SolidBrush pad = new SolidBrush(Color.FromArgb(245, 198, 200)))
            using (SolidBrush underSh = new SolidBrush(Color.FromArgb(72, 18, 12, 10)))
            using (Pen pawOl = new Pen(cOutline, 1.7f))
            using (Pen claw = new Pen(cOutline, 1.2f))
            {
                armOl.StartCap = LineCap.Round; armOl.EndCap = LineCap.Round;
                armFur.StartCap = LineCap.Round; armFur.EndCap = LineCap.Round;

                float ly = -1f + leftLiftY + slipDip * 0.35f;
                float ry = -1f + rightLiftY + slipDip * 0.2f;
                float lx = -12f + leftReachX;
                float rx = 12f + rightReachX;
                g.DrawLine(armOl, -9f, 8f - bodyPull, lx, ly);
                g.DrawLine(armFur, -9f, 8f - bodyPull, lx, ly);
                g.DrawLine(armOl, 9f, 8f - bodyPull, rx, ry);
                g.DrawLine(armFur, 9f, 8f - bodyPull, rx, ry);

                // Contact shadows directly under both curled paws
                g.FillEllipse(underSh, lx - 4f, ly + 1.8f, 9.5f, 3.6f);
                g.FillEllipse(underSh, rx - 5f, ry + 1.8f, 9.5f, 3.6f);

                g.FillEllipse(paw, lx - 4.5f, ly - 3.5f, 9.5f, 7f);
                g.FillEllipse(pad, lx - 2.2f, ly - 1.2f, 4.8f, 2.8f);
                g.DrawEllipse(pawOl, lx - 4.5f, ly - 3.5f, 9.5f, 7f);

                g.FillEllipse(paw, rx - 5f, ry - 3.5f, 9.5f, 7f);
                g.FillEllipse(pad, rx - 2.7f, ry - 1.2f, 4.8f, 2.8f);
                g.DrawEllipse(pawOl, rx - 5f, ry - 3.5f, 9.5f, 7f);

                // Tiny gripping claw ticks on lip
                g.DrawLine(claw, lx - 2f, ly + 1.6f, lx - 2f, ly + 4.2f);
                g.DrawLine(claw, lx + 1f, ly + 1.6f, lx + 1f, ly + 4.2f);
                g.DrawLine(claw, rx - 2f, ry + 1.6f, rx - 2f, ry + 4.2f);
                g.DrawLine(claw, rx + 1f, ry + 1.6f, rx + 1f, ry + 4.2f);
            }

            // Head peeking right above the window lip (uses neck-pivoted head tracking!)
            DrawCatHead(2f, -11f - bodyPull, false, hangSubPhase != 0, happyBlinkTimer > 0, isBlinking, false);
        }

        private void DrawWalkingCat()
        {
            bool running = (state == CatState.Run || state == CatState.PlayYarn || state == CatState.ChaseLaser ||
                            (state == CatState.Climb && climbSubPhase == 4) ||
                            (state == CatState.PounceCursor && pouncePhase == 3) ||
                            (state == CatState.GrabCursorRun && (grabPhase == 1 || grabPhase == 3)) ||
                            (state == CatState.ParkourTraverse && parkourPhase == 1));
            bool jumping = (state == CatState.Jump || (state == CatState.Climb && climbSubPhase == 5) ||
                            (state == CatState.GrabCursorRun && grabPhase == 2) ||
                            (state == CatState.ParkourTraverse && parkourInAir && (parkourPhase == 2 || parkourPhase == 3)));
            bool crouch = ((state == CatState.Jump && jumpPhase == 0) ||
                           (state == CatState.Climb && climbSubPhase == 3) ||
                           (state == CatState.GrabCursorRun && grabPhase == 0));
            bool carryingCursor = (state == CatState.GrabCursorRun && grabPhase == 3);
            bool startled = (state == CatState.Startled);
            bool wiggling = ((state == CatState.ChaseMouse && chaseWiggling) ||
                             (state == CatState.PounceCursor && pouncePhase == 2));
            float phase = (state == CatState.Idle || crouch) ? 0f : walkDist * (running ? 0.2f : 0.17f);
            float bob = (state == CatState.Idle || crouch) ? (crouch ? 5f : (float)Math.Sin(animTime * 2.5f) * 1.1f)
                                                           : (float)Math.Abs(Math.Sin(phase)) * (running ? -5.0f : -2.6f);
            float wag = (float)Math.Sin(animTime * (running || wiggling ? 9f : 3.2f)) * (running ? 14f : 8f);
            float buttWiggle = wiggling ? (float)Math.Sin(animTime * 28f) * 3.5f : 0f;

            // Back legs
            float s1 = (float)Math.Sin(phase) * (running ? 10f : 6.5f);
            float s2 = (float)Math.Sin(phase + Math.PI) * (running ? 10f : 6.5f);
            if (jumping && jumpPhase == 1)
            {
                // Front paws reaching toward landing, hind legs extended
                s1 = -13f; s2 = 13f;
            }
            else if (state == CatState.Fall) { s1 = -4f; s2 = 4f; }
            DrawLeg(-14, -18 + bob, s2, -3, true);
            DrawLeg(11, -18 + bob, s1, -3, true);

            // Tail with velocity/landing counterbalance (slightly puffed when carrying cursor!)
            float arch = startled ? -18f : tailBalanceOffset;
            DrawTabbyTail(-18, -22 + bob + buttWiggle, -28 + wag, -46 + bob + arch, -34, -22 + bob, -38 + wag * 0.5f, -40 + bob + arch * 0.5f, startled || carryingCursor);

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
                g.FillEllipse(cream, -11, bodyY + bodyH - 8f + bob, 24, 7.5f);
                g.DrawLine(stripe, -10, bodyY + 2 + bob, -8, bodyY + 11 + bob);
                g.DrawLine(stripe, -2, bodyY + 1 + bob, 0, bodyY + 10 + bob);
                g.DrawLine(stripe, 6, bodyY + 2 + bob, 7, bodyY + 10 + bob);
                g.DrawEllipse(ol, -21, bodyY + bob + buttWiggle * 0.3f, 40, bodyH);
            }

            // Front legs
            DrawLeg(-12, -16 + bob, s1, -2.5f, false);
            DrawLeg(12, -16 + bob, s2, -2.5f, false);

            // Head (lean slightly forward while playfully sprinting with cursor!)
            bool excited = running || startled || jumping || state == CatState.ChaseLaser || state == CatState.ChaseMouse || state == CatState.PlayYarn;
            DrawCatHead(carryingCursor ? 20 : 17, -33 + bob + (wiggling || crouch ? 4f : (carryingCursor ? 2f : 0f)), wiggling || crouch, excited, happyBlinkTimer > 0, isBlinking, startled || running);
        }

        private void DrawWavingCat()
        {
            float breathe = (float)Math.Sin(animTime * 2.5f) * 1.0f;
            float wag = (float)Math.Sin(animTime * 5.2f) * 10f;
            float waveAngle = (float)Math.Sin(animTime * 13f) * 16f;
            float waveShiftX = (float)Math.Sin(animTime * 13f) * 5.5f;

            // Gentle cheerful tail wag
            DrawTabbyTail(-12, -11, -30 + wag * 0.6f, -36 + tailBalanceOffset, -26, -6, -32 + wag, -24, false);

            // Upright sitting body
            using (SolidBrush fur = new SolidBrush(cFur))
            using (SolidBrush cream = new SolidBrush(cCream))
            using (Pen stripe = new Pen(cStripe, 2.5f))
            using (Pen ol = new Pen(cOutline, 2.0f))
            {
                stripe.StartCap = LineCap.Round; stripe.EndCap = LineCap.Round;
                g.FillEllipse(fur, -19, -35 + breathe, 34, 34 - breathe * 0.5f);
                g.FillEllipse(cream, 0, -28 + breathe, 14, 24);
                g.DrawLine(stripe, -14, -22 + breathe, -6, -20 + breathe);
                g.DrawLine(stripe, -15, -13 + breathe, -7, -11 + breathe);
                g.DrawEllipse(ol, -19, -35 + breathe, 34, 34 - breathe * 0.5f);
            }

            // Planted paw for balance
            DrawLeg(-4, -14, -2, -2, false);

            // Raised waving paw beside head/cheek with wrist tilt & tiny pink toe-bean hint!
            using (Pen armOl = new Pen(cOutline, 8.6f))
            using (Pen armFur = new Pen(cFur, 5.6f))
            using (SolidBrush paw = new SolidBrush(cCream))
            using (SolidBrush bean = new SolidBrush(Color.FromArgb(245, 180, 186)))
            using (Pen pawOl = new Pen(cOutline, 1.6f))
            {
                armOl.StartCap = LineCap.Round; armOl.EndCap = LineCap.Round;
                armFur.StartCap = LineCap.Round; armFur.EndCap = LineCap.Round;
                float shoulderX = 11f;
                float shoulderY = -27f + breathe;
                float handX = 24f + waveShiftX;
                float handY = -50f + breathe;
                g.DrawLine(armOl, shoulderX, shoulderY, handX, handY);
                g.DrawLine(armFur, shoulderX, shoulderY, handX, handY);

                GraphicsState pw = g.Save();
                g.TranslateTransform(handX, handY);
                g.RotateTransform(waveAngle);
                g.FillEllipse(paw, -5.2f, -4.5f, 10.4f, 8.5f);
                g.FillEllipse(bean, -2.5f, -1.2f, 5.0f, 3.0f);
                g.FillEllipse(bean, -3.6f, -3.4f, 2.0f, 2.0f);
                g.FillEllipse(bean, -1.0f, -4.0f, 2.0f, 2.0f);
                g.FillEllipse(bean, 1.6f, -3.4f, 2.0f, 2.0f);
                g.DrawEllipse(pawOl, -5.2f, -4.5f, 10.4f, 8.5f);
                g.Restore(pw);
            }

            // Cheerful slightly tilted head with happy eyes & subtle neck-pivoted gaze
            GraphicsState hd = g.Save();
            g.TranslateTransform(6f, -42f + breathe);
            g.RotateTransform(-5f + (float)Math.Sin(animTime * 4.5f) * 2.5f);
            DrawCatHead(0f, 0f, false, true, true, isBlinking, false);
            g.Restore(hd);
        }

        private void DrawSittingCat()
        {
            float breathe = (float)Math.Sin(animTime * 2.5f) * 1.1f;
            float wag = (float)Math.Sin(animTime * 2.4f) * 9f;

            if (state != CatState.Peek)
            {
                DrawTabbyTail(-12, -11, -30 + wag * 0.5f, -34 + tailBalanceOffset, -26, -6, -32 + wag, -22, false);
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
                using (SolidBrush cream = new SolidBrush(cCream))
                using (Pen ol = new Pen(cOutline, 1.8f))
                {
                    g.FillEllipse(cream, 6, -24, 9, 6); g.DrawEllipse(ol, 6, -24, 9, 6);
                    g.FillEllipse(cream, 15, -24, 9, 6); g.DrawEllipse(ol, 15, -24, 9, 6);
                }
            }

            DrawCatHead(8, -39 + breathe, false, state == CatState.Peek, happyBlinkTimer > 0 || state == CatState.Groom, isBlinking, false);
        }

        private void DrawSwatCat()
        {
            float breathe = (float)Math.Sin(animTime * 3.0f) * 1.1f;
            float swat = (float)Math.Sin(animTime * 15f) * 11f;
            DrawTabbyTail(-12, -11, -28, -32, -24, -8, -30, -22, false);
            using (SolidBrush fur = new SolidBrush(cFur))
            using (SolidBrush cream = new SolidBrush(cCream))
            using (Pen ol = new Pen(cOutline, 2.0f))
            {
                g.FillEllipse(fur, -16, -32 + breathe, 30, 31 - breathe);
                g.FillEllipse(cream, -1, -26 + breathe, 13, 21);
                g.DrawEllipse(ol, -16, -32 + breathe, 30, 31 - breathe);
                DrawLeg(4, -14, 7, -2.5f, false);
                DrawLeg(10, -24, 18, -46 + swat, false);
            }
            DrawCatHead(8, -39 + breathe, false, true, false, isBlinking, false);
        }

        private void DrawBellyRollCat()
        {
            float roll = (float)Math.Sin(animTime * 3.2f) * 14f;
            float pawCurl = (float)Math.Sin(animTime * 5.0f) * 4f;
            DrawTabbyTail(-18, -8, -28, -22 + pawCurl, -24, -10, -28, -16, false);
            GraphicsState st = g.Save();
            g.TranslateTransform(0, -14);
            g.RotateTransform(roll);
            using (SolidBrush fur = new SolidBrush(cFur))
            using (SolidBrush cream = new SolidBrush(cCream))
            using (Pen stripe = new Pen(cStripe, 2.4f))
            using (Pen ol = new Pen(cOutline, 2.0f))
            {
                stripe.StartCap = LineCap.Round; stripe.EndCap = LineCap.Round;
                g.FillEllipse(fur, -22, -10, 44, 21);
                g.FillEllipse(cream, -12, -9, 26, 11);
                g.DrawLine(stripe, -8, 2, -6, 9);
                g.DrawLine(stripe, 2, 2, 4, 9);
                g.DrawEllipse(ol, -22, -10, 44, 21);
                DrawLeg(-10, -4, -12, -15 + pawCurl, false);
                DrawLeg(10, -4, 12, -15 - pawCurl, false);
            }
            DrawCatHead(15, -6, false, false, true, false, false);
            g.Restore(st);
        }

        private void DrawLoafCat()
        {
            float breathe = (float)Math.Sin(animTime * 2.0f) * 1.2f;
            float wag = (float)Math.Sin(animTime * 1.8f) * 5f;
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
                g.FillEllipse(cream, 5, -6, 9, 5.5f); g.DrawEllipse(ol, 5, -6, 9, 5.5f);
                g.FillEllipse(cream, 12, -6, 9, 5.5f); g.DrawEllipse(ol, 12, -6, 9, 5.5f);
            }
            DrawCatHead(14, -23 + breathe, false, false, happyBlinkTimer > 0, isBlinking, false);
        }

        private void DrawSleepingCat()
        {
            float breathe = (float)Math.Sin(animTime * 1.5f) * 1.5f;
            float tailTip = (float)Math.Sin(animTime * 1.2f) * 2.5f;
            float dreamFlick = ((int)(animTime * 0.45f) % 13 == 0 && (animTime * 3.5f) % 1f < 0.2f) ? -3.0f : 0f;

            using (SolidBrush fur = new SolidBrush(cFur))
            using (SolidBrush cream = new SolidBrush(cCream))
            using (Pen stripe = new Pen(cStripe, 2.6f))
            using (Pen ol = new Pen(cOutline, 2.0f))
            {
                stripe.StartCap = LineCap.Round; stripe.EndCap = LineCap.Round;

                if (sleepPose == SleepPose.CinnamonRoll)
                {
                    g.FillEllipse(fur, -22, -22 - breathe, 44, 22 + breathe);
                    g.DrawLine(stripe, -12, -19 - breathe, -9, -11);
                    g.DrawLine(stripe, -3, -21 - breathe, 0, -11);
                    g.DrawLine(stripe, 6, -20 - breathe, 7, -12);
                    g.DrawEllipse(ol, -22, -22 - breathe, 44, 22 + breathe);
                    DrawTabbyTail(-16, -7, 13, -4 + tailTip, -6, 3, 4, 2, false);
                    DrawCatHead(11, -14 - breathe * 0.5f, true, false, false, true, false);
                }
                else if (sleepPose == SleepPose.LoafNap)
                {
                    DrawTabbyTail(-16, -8, -26 + tailTip, -14, -24, -4, -28, -9, false);
                    g.FillEllipse(fur, -22, -22 - breathe, 44, 22 + breathe);
                    g.DrawLine(stripe, -10, -20 - breathe, -8, -11);
                    g.DrawLine(stripe, 0, -21 - breathe, 2, -11);
                    g.DrawEllipse(ol, -22, -22 - breathe, 44, 22 + breathe);
                    g.FillEllipse(cream, 6, -6, 9, 5); g.DrawEllipse(ol, 6, -6, 9, 5);
                    DrawCatHead(13, -16 - breathe * 0.5f, true, false, false, true, false);
                }
                else if (sleepPose == SleepPose.ChinDownFlat)
                {
                    DrawTabbyTail(-21, -8, -34 + tailTip, -5, -28, -4, -32, -6, false);
                    g.FillEllipse(fur, -23, -16 - breathe, 46, 16 + breathe);
                    g.DrawLine(stripe, -12, -15 - breathe, -10, -8);
                    g.DrawLine(stripe, -2, -15 - breathe, 0, -8);
                    g.DrawLine(stripe, 8, -14 - breathe, 9, -8);
                    g.DrawEllipse(ol, -23, -16 - breathe, 46, 16 + breathe);
                    // Front paws extended under chin (with occasional dream paw flick)
                    g.FillEllipse(cream, 13, -5.5f + dreamFlick, 10, 5); g.DrawEllipse(ol, 13, -5.5f + dreamFlick, 10, 5);
                    DrawCatHead(15, -13 - breathe * 0.4f, true, false, false, true, false);
                }
                else // BellyStretch
                {
                    DrawTabbyTail(-18, -7, -30 + tailTip, -13, -24, -4, -29, -8, false);
                    g.FillEllipse(fur, -23, -19 - breathe, 46, 19 + breathe);
                    g.FillEllipse(cream, -10, -14 - breathe * 0.5f, 24, 11);
                    g.DrawLine(stripe, -14, -17 - breathe, -12, -10);
                    g.DrawLine(stripe, 8, -17 - breathe, 9, -10);
                    g.DrawEllipse(ol, -23, -19 - breathe, 46, 19 + breathe);
                    g.FillEllipse(cream, 8, -17 + dreamFlick, 8, 5.5f); g.DrawEllipse(ol, 8, -17 + dreamFlick, 8, 5.5f);
                    DrawCatHead(13, -15 - breathe * 0.5f, true, false, false, true, false);
                }
            }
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
