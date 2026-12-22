// Copyright (c) All contributors. All rights reserved. Licensed under the MIT license.

using Microsoft.UI.Xaml.Controls;

namespace StandardWinUI.PresentationState;

/// <summary>
/// Displays the result of doubling an integer entered by the user.
/// </summary>
public sealed partial class BaibainPage : Page
{
    public BaibainPage()
    {
        this.InitializeComponent();
    }

    private void Button_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
    {
        this.textBox2.Text = int.TryParse(this.textBox1.Text, out var value) ? (value * 2L).ToString() : string.Empty;
    }
}
