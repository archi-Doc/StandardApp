// Copyright (c) All contributors. All rights reserved. Licensed under the MIT license.

namespace StandardMaui;

/// <summary>
/// Displays the sample counter and announces its value for accessibility.
/// </summary>
public partial class MainPage : ContentPage
{
    private int count = 0;

    public MainPage()
    {
        this.InitializeComponent();
    }

    private void OnCounterClicked(object sender, EventArgs e)
    {
        this.count++;

        this.CounterBtn.Text = this.count == 1 ? "Clicked 1 time" : $"Clicked {this.count} times";
        SemanticScreenReader.Announce(this.CounterBtn.Text);
    }
}
