// Copyright (c) All contributors. All rights reserved. Licensed under the MIT license.

using System;
using System.Runtime.InteropServices;
using Arc.Internal;
using Tinyhand;

#pragma warning disable SA1201 // Elements should appear in the correct order
#pragma warning disable SA1307 // Accessible fields should begin with upper-case letter
#pragma warning disable SA1402 // File may only contain a single type
#pragma warning disable SA1602 // Enumeration items should be documented
#pragma warning disable SA1649 // File name should match first type name
#pragma warning disable SA1600 // Elements should be documented
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Arc.WinAPI;

/// <summary>
/// Stores window placement with DPI conversion and optional physical screen positions.
/// </summary>
[TinyhandObject]
public partial class DipWindowPlacement
{ // Device Independent, 1/96 inch
    [Key(0)]
    public int Length { get; set; }

    [Key(1)]
    public int Flags { get; set; }

    [Key(2)]
    public SW ShowCommand { get; set; }

    [Key(3)]
    public DipPoint MinPosition { get; set; } = new DipPoint();

    [Key(4)]
    public DipPoint MaxPosition { get; set; } = new DipPoint();

    [Key(5)]
    public DipRect NormalPosition { get; set; } = new DipRect();

    public DipWindowPlacement()
    {
    }

    /// <summary>
    /// Converts all positions and sizes from physical pixels to DIPs.
    /// </summary>
    /// <param name="windowPlacement">The native window placement.</param>
    /// <param name="dpiX">The horizontal DPI.</param>
    /// <param name="dpiY">The vertical DPI.</param>
    public void FromWindowPlacement(WINDOWPLACEMENT windowPlacement, double dpiX, double dpiY)
    {
        this.Length = windowPlacement.length;
        this.Flags = windowPlacement.flags;
        this.ShowCommand = windowPlacement.showCmd;
        this.MinPosition.FromPoint(windowPlacement.minPosition, dpiX, dpiY);
        this.MaxPosition.FromPoint(windowPlacement.maxPosition, dpiX, dpiY);
        this.NormalPosition.FromRect(windowPlacement.normalPosition, dpiX, dpiY);
    }

    /// <summary>
    /// Converts all positions and sizes from DIPs to physical pixels.
    /// </summary>
    /// <param name="dpiX">The horizontal DPI.</param>
    /// <param name="dpiY">The vertical DPI.</param>
    /// <returns>The native window placement.</returns>
    public WINDOWPLACEMENT ToWindowPlacement(double dpiX, double dpiY)
    {
        return new WINDOWPLACEMENT
        {
            length = this.Length,
            flags = this.Flags,
            showCmd = this.ShowCommand,
            minPosition = this.MinPosition.ToPoint(dpiX, dpiY),
            maxPosition = this.MaxPosition.ToPoint(dpiX, dpiY),
            normalPosition = this.NormalPosition.ToRect(dpiX, dpiY),
        };
    }

    /// <summary>
    /// Keeps positions in physical pixels and converts only the window size from physical pixels to DIPs.
    /// </summary>
    /// <param name="windowPlacement">The native window placement.</param>
    /// <param name="dpiX">The horizontal DPI.</param>
    /// <param name="dpiY">The vertical DPI.</param>
    public void FromWindowPlacementWithPhysicalPosition(WINDOWPLACEMENT windowPlacement, double dpiX, double dpiY)
    {
        this.Length = windowPlacement.length;
        this.Flags = windowPlacement.flags;
        this.ShowCommand = windowPlacement.showCmd;
        this.MinPosition.FromPointUnscaled(windowPlacement.minPosition);
        this.MaxPosition.FromPointUnscaled(windowPlacement.maxPosition);
        this.NormalPosition.FromRectWithPhysicalPosition(windowPlacement.normalPosition, dpiX, dpiY);
    }

    /// <summary>
    /// Keeps positions in physical pixels and converts only the window size from DIPs to physical pixels.
    /// </summary>
    /// <param name="dpiX">The horizontal DPI.</param>
    /// <param name="dpiY">The vertical DPI.</param>
    /// <returns>The native window placement.</returns>
    public WINDOWPLACEMENT ToWindowPlacementWithPhysicalPosition(double dpiX, double dpiY)
    {
        return new WINDOWPLACEMENT
        {
            length = this.Length,
            flags = this.Flags,
            showCmd = this.ShowCommand,
            minPosition = this.MinPosition.ToPointUnscaled(),
            maxPosition = this.MaxPosition.ToPointUnscaled(),
            normalPosition = this.NormalPosition.ToRectWithPhysicalPosition(dpiX, dpiY),
        };
    }
}

/// <summary>
/// Stores a point with conversion between physical pixels and device-independent units.
/// </summary>
[TinyhandObject]
public partial class DipPoint
{ // Device Independent, 1/96 inch
    [Key(0)]
    public double X { get; set; }

    [Key(1)]
    public double Y { get; set; }

    public DipPoint(double x, double y)
    {
        this.X = x;
        this.Y = y;
    }

    public DipPoint(POINT point, double dpiX, double dpiY)
    {
        this.FromPoint(point, dpiX, dpiY);
    }

    public DipPoint()
    {
    }

    public void FromPoint(POINT point, double dpiX, double dpiY)
    {
        this.X = Dpi.ToDip(point.X, dpiX);
        this.Y = Dpi.ToDip(point.Y, dpiY);
    }

    public POINT ToPoint(double dpiX, double dpiY)
    {
        return new POINT(Dpi.ToPixel(this.X, dpiX), Dpi.ToPixel(this.Y, dpiY));
    }

    /// <summary>
    /// Copies the point without DPI conversion.
    /// </summary>
    /// <param name="point">The native point.</param>
    public void FromPointUnscaled(POINT point)
    {
        this.X = point.X;
        this.Y = point.Y;
    }

    /// <summary>
    /// Returns the point without DPI conversion.
    /// </summary>
    /// <returns>The native point.</returns>
    public POINT ToPointUnscaled()
    {
        return new POINT((int)this.X, (int)this.Y);
    }
}

/// <summary>
/// Stores a rectangle with DPI conversion and optional physical top-left coordinates.
/// </summary>
[TinyhandObject]
public partial class DipRect
{
    [Key(0)]
    public double Left { get; set; }

    [Key(1)]
    public double Top { get; set; }

    [Key(2)]
    public double Right { get; set; }

    [Key(3)]
    public double Bottom { get; set; }

    [IgnoreMember]
    public double Width => this.Right - this.Left;

    [IgnoreMember]
    public double Height => this.Bottom - this.Top;

    public DipRect(double left, double top, double right, double bottom)
    {
        this.Left = left;
        this.Top = top;
        this.Right = right;
        this.Bottom = bottom;
    }

    public DipRect(RECT rect, double dpiX, double dpiY)
    {
        this.FromRect(rect, dpiX, dpiY);
    }

    public DipRect()
    {
    }

    public void FromRect(RECT rect, double dpiX, double dpiY)
    {
        this.Left = Dpi.ToDip(rect.Left, dpiX);
        this.Top = Dpi.ToDip(rect.Top, dpiY);
        this.Right = Dpi.ToDip(rect.Right, dpiX);
        this.Bottom = Dpi.ToDip(rect.Bottom, dpiY);
    }

    public RECT ToRect(double dpiX, double dpiY)
    {
        return new RECT(Dpi.ToPixel(this.Left, dpiX), Dpi.ToPixel(this.Top, dpiY), Dpi.ToPixel(this.Right, dpiX), Dpi.ToPixel(this.Bottom, dpiY));
    }

    /// <summary>
    /// Keeps the top-left position in physical pixels and converts only the size from physical pixels to DIPs.
    /// </summary>
    /// <param name="rect">The native rectangle.</param>
    /// <param name="dpiX">The horizontal DPI.</param>
    /// <param name="dpiY">The vertical DPI.</param>
    public void FromRectWithPhysicalPosition(RECT rect, double dpiX, double dpiY)
    {
        this.Left = rect.Left;
        this.Top = rect.Top;
        this.Right = rect.Left + Dpi.ToDip((double)rect.Right - rect.Left, dpiX);
        this.Bottom = rect.Top + Dpi.ToDip((double)rect.Bottom - rect.Top, dpiY);
    }

    /// <summary>
    /// Keeps the top-left position in physical pixels and converts only the size from DIPs to physical pixels.
    /// </summary>
    /// <param name="dpiX">The horizontal DPI.</param>
    /// <param name="dpiY">The vertical DPI.</param>
    /// <returns>The native rectangle.</returns>
    public RECT ToRectWithPhysicalPosition(double dpiX, double dpiY)
    {
        return new RECT((int)this.Left, (int)this.Top, Dpi.ToPixel(this.Width, dpiX, this.Left), Dpi.ToPixel(this.Height, dpiY, this.Top));
    }
}

/// <content>
/// Provides window placement interop.
/// </content>
public partial class NativeMethods
{
    [DllImport("user32.dll")]
    internal static extern bool SetWindowPlacement(nint hWnd, [In] ref WINDOWPLACEMENT lpwndpl);

    internal static bool GetWindowPlacement(nint hWnd, out WINDOWPLACEMENT lpwndpl)
    {
        lpwndpl = new WINDOWPLACEMENT { length = Marshal.SizeOf<WINDOWPLACEMENT>() };
        return GetWindowPlacementNative(hWnd, ref lpwndpl);
    }

    [DllImport("user32.dll", EntryPoint = "GetWindowPlacement", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetWindowPlacementNative(nint hWnd, ref WINDOWPLACEMENT lpwndpl);
}

/// <summary>
/// Represents native window placement, including its normal bounds and show state.
/// </summary>
[TinyhandObject]
[Serializable]
[StructLayout(LayoutKind.Sequential)]
public partial struct WINDOWPLACEMENT
{
    [Key(0)]
    public int length;
    [Key(1)]
    public int flags;
    [Key(2)]
    public SW showCmd;
    [Key(3)]
    public POINT minPosition;
    [Key(4)]
    public POINT maxPosition;
    [Key(5)]
    public RECT normalPosition;
}

/// <summary>
/// Represents a native point in physical pixels.
/// </summary>
[TinyhandObject]
[Serializable]
[StructLayout(LayoutKind.Sequential)]
public partial struct POINT
{
    [Key(0)]
    public int X;
    [Key(1)]
    public int Y;

    public POINT(int x, int y)
    {
        this.X = x;
        this.Y = y;
    }
}

/// <summary>
/// Represents a native rectangle in physical pixels.
/// </summary>
[TinyhandObject]
[Serializable]
[StructLayout(LayoutKind.Sequential)]
public partial struct RECT
{
    [Key(0)]
    public int Left;
    [Key(1)]
    public int Top;
    [Key(2)]
    public int Right;
    [Key(3)]
    public int Bottom;

    public RECT(int left, int top, int right, int bottom)
    {
        this.Left = left;
        this.Top = top;
        this.Right = right;
        this.Bottom = bottom;
    }
}

public enum SW
{
    HIDE = 0,
    SHOWNORMAL = 1,
    SHOWMINIMIZED = 2,
    SHOWMAXIMIZED = 3,
    SHOWNOACTIVATE = 4,
    SHOW = 5,
    MINIMIZE = 6,
    SHOWMINNOACTIVE = 7,
    SHOWNA = 8,
    RESTORE = 9,
    SHOWDEFAULT = 10,
}
