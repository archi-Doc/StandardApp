// Copyright (c) All contributors. All rights reserved. Licensed under the MIT license.

using System.Runtime.CompilerServices;
using CommunityToolkit.WinUI;
using CommunityToolkit.WinUI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

namespace Arc.WinUI;

/// <summary>
/// Applies a shared view scale to registered WinUI controls and dialog buttons.
/// </summary>
public static class Scaler
{
    public const double DialogButtonFontSize = 14.0d;

    public static double ViewScale
    {
        get;
        set
        {
            var scale = double.IsFinite(value) && value > 0 ? value : 1.0d;
            if (field != scale)
            {
                field = scale;
                dialogButtonStyle = null;
            }
        }
    } = 1.0d;

    public static Style DialogButtonStyle
    {
        get
        {
            if (dialogButtonStyle is null)
            {
                dialogButtonStyle = new Style(typeof(Button));
                // buttonStyle.Setters.Add(new Setter(Button.BackgroundProperty, Microsoft.UI.Colors.Green));
                dialogButtonStyle.Setters.Add(new Setter(Button.CornerRadiusProperty, new CornerRadius(8)));
                dialogButtonStyle.Setters.Add(new Setter(Button.FontSizeProperty, DialogButtonFontSize * ViewScale));
            }

            return dialogButtonStyle;
        }
    }

    private static readonly ConditionalWeakTable<LayoutTransformControl, Item> Items = new();
    private static Style? dialogButtonStyle;

    private sealed class Item
    {
        private double previousScale = 1;

        public void LoadedEventHandler(object sender, RoutedEventArgs e)
            => this.Apply((LayoutTransformControl)sender);

        public void Apply(LayoutTransformControl control)
        {
            var scale = ViewScale;
            if (this.previousScale == scale)
            {
                return;
            }

            control.Transform = new ScaleTransform { ScaleX = scale, ScaleY = scale };
            this.previousScale = scale;
        }
    }

    public static string ScaleToText(double scale) => $"{scale * 100:0}%";

    public static void Register(LayoutTransformControl layoutTransformControl)
    {
        if (!Items.TryGetValue(layoutTransformControl, out var item))
        {
            item = new Item();
            Items.Add(layoutTransformControl, item);
            layoutTransformControl.Loaded += item.LoadedEventHandler;
        }

        if (layoutTransformControl.IsLoaded)
        {
            item.Apply(layoutTransformControl);
        }
    }

    public static void Refresh()
    {
        foreach (var (control, item) in Items)
        {
            item.Apply(control);
        }
    }

    /*
    /// <summary>
    /// Initializes the presentation for the specified window.
    /// </summary>
    /// <param name="window">The window to initialize the presentation for.</param>
    public static void InitializeWindow(this Window window)
    {
        // Register the viewbox
        if (window.Content is FrameworkElement element)
        {
            foreach (var x in element.FindChildren())
            {
                if (x is LayoutTransformControl layoutTransform &&
                    layoutTransform.Name == ScalerName)
                {
                    lock (syncObject)
                    {
                        var handle = WinRT.Interop.WindowNative.GetWindowHandle(window);
                        if (!scalerItems.ContainsKey(handle))
                        {
                            var item = new Item(new(layoutTransform));
                            scalerItems[handle] = item;
                            layoutTransform.Loaded += item.LoadedEventHandler;
                        }
                    }
                }
            }
        }
    }*/
}
