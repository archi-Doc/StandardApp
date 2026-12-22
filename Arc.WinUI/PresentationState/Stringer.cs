// Copyright (c) All contributors. All rights reserved. Licensed under the MIT license.

using Arc.Internal;
using Microsoft.UI.Xaml.Controls;

namespace Arc.WinUI;

/// <summary>
/// Refreshes registered localized strings when the application culture changes.
/// </summary>
public static class Stringer
{
    public static void Register(object targetObject, object? targetProperty, string key)
    {
        LocalizationTargets.Register(targetObject, targetProperty, key);
    }

    /// <summary>
    /// Updates the display of Stringer.<br/>
    /// Please call from the UI thread.<br/>
    /// If not on the UI thread, consider using IApp.UIDispatcherQueue.TryEnqueue().
    /// </summary>
    public static void Refresh()
    {
        // GC.Collect();
        LocalizationTargets.Refresh(UpdateTarget);
    }

    private static void UpdateTarget(object target, object? property, string? key)
    {
        /*if (target is DependencyObject dependencyObject)
       {
           if (x.TargetProperty is DependencyProperty dependencyProperty)
           {
               dependencyObject.SetValue(dependencyProperty, HashedString.GetOrIdentifier(x.Key));
           }
           else if (x.TargetProperty is ProvideValueTargetProperty provideValueTargetProperty)
           {// .....
           }
       }*/

        if (target is StringerBindingSource stringerBindingSource)
        { // StringerBindingSource
            stringerBindingSource.NotifyLanguageChanged();
        }
        else if (key is not null)
        {
            var st = HashedString.GetOrIdentifier(key);
            if (target is TextBlock textBlock)
            {// TextBlock
                textBlock.Text = st;
            }
            else if (target is MenuFlyoutItem menuFlyoutItem)
            {
                menuFlyoutItem.Text = st;
            }
            else if (target is ContentControl contentControl and (NavigationViewItem or Button))
            {
                contentControl.Content = st;
            }
        }

        /* if (x.Value.TargetProperty != null) gl.Trace("_StringerClean: removed (target object)");
        else gl.Trace("_StringerClean: removed (StringerBindingSource)"); */
    }
}
