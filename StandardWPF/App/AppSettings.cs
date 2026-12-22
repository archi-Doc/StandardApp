// Copyright (c) All contributors. All rights reserved. Licensed under the MIT license.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Arc.WinAPI;
using Arc.WPF;
using Tinyhand;

namespace StandardWPF;

/// <summary>
/// Stores persistent application preferences and window state.
/// </summary>
[TinyhandObject]
public partial class AppSettings
{// Application Settings
    [Key(0)]
    public bool HasLoadError { get; set; } // True if a load error occurred.

    [Key(1)]
    public DipWindowPlacement WindowPlacement { get; set; } = new();

    [Key(2)]
    public string Culture { get; set; } = string.Empty; // Empty: selected from the OS culture at startup.

    [Key(3)]
    public double DisplayScaling { get; set; } = 1.0d; // Display Scaling

    [Key(4)]
    public TestItem.GoshujinClass TestItems { get; set; } = new();

    [TinyhandOnDeserialized]
    public void OnDeserialized()
    {
        if (!double.IsFinite(this.DisplayScaling) || this.DisplayScaling <= 0)
        {
            this.DisplayScaling = 1;
        }

        Transformer.Instance.ScaleX = this.DisplayScaling;
        Transformer.Instance.ScaleY = this.DisplayScaling;
    }
}
