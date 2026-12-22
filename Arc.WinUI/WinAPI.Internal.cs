// Copyright (c) All contributors. All rights reserved. Licensed under the MIT license.

using System.Runtime.InteropServices;
using Arc.WinUI;

#pragma warning disable SA1011 // Closing square brackets should be spaced correctly
#pragma warning disable SA1201 // Elements should appear in the correct order
#pragma warning disable SA1307 // Accessible fields should begin with upper-case letter
#pragma warning disable SA1310 // Field names should not contain underscore
#pragma warning disable SA1401 // Fields should be private
#pragma warning disable SA1601 // Partial elements should be documented
#pragma warning disable SA1602 // Enumeration items should be documented
#pragma warning disable SA1611 // Element parameters should be documented
#pragma warning disable SA1649 // File name should match first type name

namespace Arc.Internal;

internal partial class WinAPI
{
    internal const int GWL_EXSTYLE = -20;
    internal const int WS_EX_DLGMODALFRAME = 0x0001;

    internal const int SWP_NOSIZE = 0x0001;
    internal const int SWP_NOMOVE = 0x0002;
    internal const int SWP_NOZORDER = 0x0004;
    internal const int SWP_FRAMECHANGED = 0x0020;
    internal const int SWP_SHOWWINDOW = 0x0040;
    internal const int SWP_ASYNCWINDOWPOS = 0x4000;

    internal const int HWND_TOP = 0;
    internal const int HWND_BOTTOM = 1;
    internal const int HWND_TOPMOST = -1;
    internal const int HWND_NOTOPMOST = -2;

    internal const uint LR_SHARED = 0x8000;
    internal const uint WM_SETICON = 0x0080;

    internal enum ImageType
    {
        Bitmap,
        Icon,
        Cursor,
    }

    [DllImport("user32.dll")]
    public static extern bool SetWindowPlacement(nint hWnd, [In] ref NativeWindowPlacement lpwndpl);

    public static bool GetWindowPlacement(nint hWnd, out NativeWindowPlacement lpwndpl)
    {
        lpwndpl = new NativeWindowPlacement { length = Marshal.SizeOf<NativeWindowPlacement>() };
        return GetWindowPlacementNative(hWnd, ref lpwndpl);
    }

    [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
    public static extern nint LoadImage(nint hInst, string lpszName, ImageType uType, int cxDesired, int cyDesired, uint fuLoad);

    [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    public static extern nint GetModuleHandle(nint lpModuleName);

    /// <summary>
    /// Brings the window into the foreground and activates the window.
    /// </summary>
    internal static void ActivateWindow(nint hWnd)
    {
        if (hWnd == nint.Zero)
        {
            return;
        }

        ShowAndRestoreWindow(hWnd);
        SetForegroundWindow(hWnd);
    }

    internal static void ActivateWindowForce(nint hWnd)
    {
        if (hWnd == nint.Zero)
        {
            return;
        }

        ShowAndRestoreWindow(hWnd);

        // Get a window handle of the foreground window.
        nint forehWnd = GetForegroundWindow();
        if (forehWnd == hWnd)
        {
            return;
        }

        uint foreThread = GetWindowThreadProcessId(forehWnd, out var _);
        uint thisThread = GetCurrentThreadId();
        uint timeout = 200000;
        if (foreThread != thisThread)
        {
            SystemParametersInfoGet(SPI_GETFOREGROUNDLOCKTIMEOUT, 0, ref timeout, 0);
            SystemParametersInfoSet(SPI_SETFOREGROUNDLOCKTIMEOUT, 0, 0, 0);
            AttachThreadInput(thisThread, foreThread, true);
        }

        SetForegroundWindow(hWnd);
        SetWindowPos(hWnd, (nint)HWND_TOP, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_SHOWWINDOW | SWP_ASYNCWINDOWPOS);
        BringWindowToTop(hWnd);
        ShowWindowAsync(hWnd, (int)ShowCommand.SHOW);
        SetFocus(hWnd);

        if (foreThread != thisThread)
        {
            SystemParametersInfoSet(SPI_SETFOREGROUNDLOCKTIMEOUT, 0, timeout, 0);
            AttachThreadInput(thisThread, foreThread, false);
        }
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    internal static extern nint MonitorFromWindow(nint hwnd, MonitorDefaultTo dwFlags);

    [DllImport("SHCore.dll", CharSet = CharSet.Unicode, PreserveSig = false)]
    internal static extern void GetDpiForMonitor(nint hmonitor, MonitorDpiType dpiType, ref uint dpiX, ref uint dpiY);

    /// <summary>
    /// Get the dots per inch (dpi) of a display.
    /// </summary>
    /// <returns>True if the correct dpi value is obtained.</returns>
    internal static bool GetMonitorDpi(nint hwnd, out double dpiX, out double dpiY)
    {
        try
        {
            uint x = 96;
            uint y = 96;

            var hmonitor = Arc.Internal.WinAPI.MonitorFromWindow(hwnd, MonitorDefaultTo.MONITOR_DEFAULTTONEAREST);
            Arc.Internal.WinAPI.GetDpiForMonitor(hmonitor, MonitorDpiType.Default, ref x, ref y);
            dpiX = x;
            dpiY = y;
            return true;
        }
        catch
        {
            dpiX = 96;
            dpiY = 96;
            return false;
        }
    }

    [DllImport("user32.dll")]
    internal static extern bool SetForegroundWindow(nint hWnd);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool BringWindowToTop(nint hWnd);

    [DllImport("user32.dll")]
    internal static extern nint SetFocus(nint hWnd);

    [DllImport("user32.dll")]
    internal static extern nint GetForegroundWindow();

    [DllImport("user32.dll")]
    internal static extern bool ShowWindowAsync(nint hWnd, int nCmdShow);

    [DllImport("user32.dll")]
    internal static extern bool IsIconic(nint hWnd);

    [DllImport("user32.dll")]
    internal static extern bool IsWindowVisible(nint hWnd);

    [DllImport("user32.dll")]
    internal static extern uint GetWindowThreadProcessId(nint hWnd, out int lpdwProcessId);

    [DllImport("kernel32.dll")]
    internal static extern uint GetCurrentThreadId();

    [DllImport("user32.dll")]
    internal static extern int GetWindowLong(nint hwnd, int index);

    [DllImport("user32.dll")]
    internal static extern int SetWindowLong(nint hwnd, int index, int newStyle);

    [DllImport("user32.dll")]
    internal static extern bool SetWindowPos(nint hwnd, nint hwndInsertAfter, int x, int y, int width, int height, uint flags);

    [DllImport("user32.dll")]
    internal static extern nint SendMessage(nint hwnd, uint msg, nint wParam, nint lParam);

    private static void ShowAndRestoreWindow(nint hWnd)
    {
        if (!IsWindowVisible(hWnd))
        {
            SendMessage(hWnd, 0x0018 /*WM_SHOWWINDOW*/, nint.Zero, (nint)3 /*SW_PARENTOPENING*/);
            ShowWindowAsync(hWnd, (int)ShowCommand.SHOW);
        }

        if (IsIconic(hWnd))
        { // Restore the window if iconic.
            ShowWindowAsync(hWnd, (int)ShowCommand.RESTORE);
        }
    }

    [DllImport("user32.dll", EntryPoint = "SystemParametersInfo", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SystemParametersInfoGet(uint action, uint param, ref uint vparam, uint init);

    [DllImport("user32.dll", EntryPoint = "SystemParametersInfo", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SystemParametersInfoSet(uint action, uint param, uint vparam, uint init);

    private const uint SPI_GETFOREGROUNDLOCKTIMEOUT = 0x2000;
    private const uint SPI_SETFOREGROUNDLOCKTIMEOUT = 0x2001;

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool AttachThreadInput(uint idAttach, uint idAttachTo, bool fAttach);

    [DllImport("user32.dll", EntryPoint = "GetWindowPlacement", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetWindowPlacementNative(nint hWnd, ref NativeWindowPlacement lpwndpl);
}

internal enum MonitorDefaultTo
{
    MONITOR_DEFAULTTONULL = 0,
    MONITOR_DEFAULTTOPRIMARY = 1,
    MONITOR_DEFAULTTONEAREST = 2,
}

internal enum MonitorDpiType
{
    EffectiveDpi = 0,
    AngularDpi = 1,
    RawDpi = 2,
    Default = EffectiveDpi,
}
