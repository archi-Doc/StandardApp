// Copyright (c) All contributors. All rights reserved. Licensed under the MIT license.

using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Tinyhand;

#pragma warning disable SA1649 // File name should match first type name

namespace Arc.WPF;

/// <summary>
/// Provides the processing shared by <see cref="MessageDialog"/> and <see cref="TextInputDialog"/>.
/// </summary>
internal static class DialogHelper
{
    /// <summary>
    /// Applies the common window settings.
    /// </summary>
    /// <param name="dialog">The dialog to initialize.</param>
    /// <param name="owner">The owner window.</param>
    public static void Initialize(Window dialog, Window owner)
    {
        // settings
        dialog.FontSize = owner.FontSize;
        dialog.Owner = owner;
        dialog.WindowStartupLocation = WindowStartupLocation.CenterOwner;
        dialog.ShowInTaskbar = false;

        // visual
        dialog.Foreground = Brushes.DarkBlue;
    }

    /// <summary>
    /// Gets the message from the hash, or the alternative message if it is not found.
    /// </summary>
    /// <param name="messageHash">The message hash (0: not specified).</param>
    /// <param name="message">The alternative message.</param>
    /// <returns>The message.</returns>
    public static string GetMessage(ulong messageHash, string? message)
    {
        var text = messageHash == 0 ? string.Empty : HashedString.GetOrEmpty(messageHash);
        return text.Length > 0 ? text : message ?? string.Empty;
    }

    /// <summary>
    /// Adds the buttons to the panel and focuses the specified one. The result of each button is stored in its Tag.
    /// </summary>
    /// <param name="panel">The panel to add the buttons to.</param>
    /// <param name="buttons">The set of buttons.</param>
    /// <param name="focusedResult">The result of the button to focus (None: OK or Yes).</param>
    /// <param name="verticalMargin">The vertical margin of the buttons.</param>
    /// <param name="clickHandler">The click event handler.</param>
    public static void AddButtons(Panel panel, MessageBoxButton buttons, MessageBoxResult focusedResult, double verticalMargin, RoutedEventHandler clickHandler)
    {
        if (focusedResult == MessageBoxResult.None)
        {
            focusedResult = GetDefaultResult(buttons);
        }

        if (buttons is MessageBoxButton.OK or MessageBoxButton.OKCancel)
        {
            AddButton("btnOK", MessageBoxResult.OK, HashedString.GetOrAlternative("Dialog.Ok", "O K"));
        }

        if (buttons is MessageBoxButton.YesNo or MessageBoxButton.YesNoCancel)
        {
            AddButton("btnYes", MessageBoxResult.Yes, HashedString.GetOrAlternative("Dialog.Yes", "Yes"));
            AddButton("btnNo", MessageBoxResult.No, HashedString.GetOrAlternative("Dialog.No", "No"));
        }

        if (buttons is MessageBoxButton.OKCancel or MessageBoxButton.YesNoCancel)
        {
            AddButton("btnCancel", MessageBoxResult.Cancel, HashedString.GetOrAlternative("Dialog.Cancel", "Cancel"));
        }

        // right margin.
        panel.Children.Add(new Border { Width = 10 });

        void AddButton(string name, MessageBoxResult result, string caption)
        {
            var button = new Button
            {
                Name = name,
                Width = 80,
                Content = caption,
                Margin = new Thickness(0, verticalMargin, 6, verticalMargin),
                Tag = result,
            };

            button.Click += clickHandler;
            panel.Children.Add(button);

            if (result == focusedResult)
            {
                Keyboard.Focus(button);
            }
        }
    }

    /// <summary>
    /// Gets the result of the default button (enter key).
    /// </summary>
    /// <param name="buttons">The set of buttons.</param>
    /// <returns>OK or Yes.</returns>
    public static MessageBoxResult GetDefaultResult(MessageBoxButton buttons)
        => buttons is MessageBoxButton.YesNo or MessageBoxButton.YesNoCancel ? MessageBoxResult.Yes : MessageBoxResult.OK;

    /// <summary>
    /// Gets the result of the escape key.
    /// </summary>
    /// <param name="buttons">The set of buttons.</param>
    /// <returns>The result, or None if the dialog should not be closed.</returns>
    public static MessageBoxResult GetEscapeResult(MessageBoxButton buttons)
        => buttons switch
        {
            MessageBoxButton.OK => MessageBoxResult.OK, // ok -> ok
            MessageBoxButton.OKCancel => MessageBoxResult.Cancel, // ok cancel -> cancel
            MessageBoxButton.YesNoCancel => MessageBoxResult.Cancel, // yes no cancel -> cancel
            _ => MessageBoxResult.None, // yes no -> wait
        };
}
