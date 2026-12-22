// Copyright (c) All contributors. All rights reserved. Licensed under the MIT license.

namespace Arc.Internal;

/// <summary>
/// Converts between physical pixels and device-independent units.
/// </summary>
internal static class Dpi
{
    internal static double ToDip(double pixels, double dpi)
        => pixels * 96d / dpi;

    // Round the final coordinate to avoid losing a pixel on each save/restore cycle.
    internal static int ToPixel(double dip, double dpi, double origin = 0)
        => (int)Math.Round(origin + (dip * dpi / 96d));
}
