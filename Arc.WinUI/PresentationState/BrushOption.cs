// Copyright (c) All contributors. All rights reserved. Licensed under the MIT license.

using System.Runtime.CompilerServices;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.UI;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace Arc.WinUI;

/// <summary>
/// Stores a default or customized brush color for serialization and data binding.
/// </summary>
[TinyhandObject]
public partial class BrushOption : ObservableObject
{ // Constructor -> (OnDeserialized()) -> Prepare() -> ... -> OnSerializing()
    public BrushOption()
        : this(Colors.Black)
    {
    }

    public BrushOption(Color color)
    {
        this.initialColorArgb = ColorToArgb(color);
        this.ColorArgb = this.initialColorArgb;
    }

    private readonly int initialColorArgb;
    private SolidColorBrush? brush; // [ObservableProperty]

    [IgnoreMember]
    public SolidColorBrush Brush
    {
        get
        {
            return this.brush ??= new(ArgbToColor(this.IsColorChanged ? this.ColorArgb : this.initialColorArgb));
        }

        set
        {
            this.ColorArgb = ColorToArgb(value.Color);
            this.IsColorChanged = true;
            this.SetProperty(ref this.brush, value);
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether the color has been changed from the initial color.
    /// </summary>
    [Key(0)]
    public bool IsColorChanged { get; set; } // true:changed, false:default

    /// <summary>
    /// Gets or sets the color as a 32-bit ARGB value.
    /// </summary>
    [Key(1)]
    public int ColorArgb { get; set; }

    public void SetColor(Color color)
    {
        this.IsColorChanged = true;
        this.ColorArgb = ColorToArgb(color);
        if (this.brush?.Color != color)
        {
            this.SetProperty(ref this.brush, new SolidColorBrush(color), nameof(this.Brush));
        }
    }

    public void Reset()
    {
        if (this.IsColorChanged)
        {
            this.IsColorChanged = false;
            this.ColorArgb = this.initialColorArgb;
            if (this.brush is not null)
            {
                this.SetProperty(ref this.brush, null, nameof(this.Brush));
            }
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int ColorToArgb(Color color)
        => ((int)color.A << 24) | ((int)color.R << 16) | ((int)color.G << 8) | (int)color.B;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Color ArgbToColor(int argb)
        => Color.FromArgb((byte)(argb >> 24), (byte)(argb >> 16), (byte)(argb >> 8), (byte)argb);
}
