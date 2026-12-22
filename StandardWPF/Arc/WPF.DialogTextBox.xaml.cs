// Copyright (c) All contributors. All rights reserved. Licensed under the MIT license.

using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Tinyhand;

#pragma warning disable SA1201 // Elements should appear in the correct order
#pragma warning disable SA1202 // Elements should be ordered by access
#pragma warning disable SA1204 // Static elements should appear before instance elements
#pragma warning disable SA1307 // Accessible fields should begin with upper-case letter
#pragma warning disable SA1649 // File name should match first type name

namespace Arc.WPF;

public delegate bool TextValidator(ref string text); // Delegate to validate text. true:valid, false:invalid.

public delegate Task<string?> AsyncTextValidator(string text); // Asynchronous version. null:invalid non-null:valid.

/// <summary>
/// Specifies text input, validation callbacks, and dialog buttons.
/// </summary>
public struct TextInputDialogParameters
{ // parameters
    public ulong MessageHash; // 1st: Message hash
    public string Message; // 2nd: Message
    public MessageBoxButton Button;
    public MessageBoxResult Result;
    public string Text;
    public int TextMaxLength; // max length. 0=no limit
    public TextValidator? ValidateText;
    public AsyncTextValidator? ValidateTextAsync;  // public TaskCompletionSource<DialogStringResult> TCS;
}

/// <summary>
/// Contains the accepted text and the dialog result.
/// </summary>
public struct TextInputDialogResult
{ // result
    public string Text;
    public MessageBoxResult Result;

    public TextInputDialogResult(string text, MessageBoxResult result)
    {
        this.Text = text;
        this.Result = result;
    }
}

/// <summary>
/// Dialog with a text box.
/// </summary>
public partial class TextInputDialog : Window
{
    public string Message { get; set; } = string.Empty;

    public MessageBoxButton Button { get; set; } = MessageBoxButton.OK;

    public MessageBoxResult Result { get; set; } = MessageBoxResult.None; // focused button and dialog result.

    public TextBlock TextBlock
    {
        get { return this.PART_TextBlock; }
    }

    public string Text { get; private set; }

    public TextValidator? ValidateText { get; private set; }

    public AsyncTextValidator? ValidateTextAsync { get; private set; }

    private bool isProcessing; // True while the text is being validated.

    public TextInputDialog(Window owner, TextInputDialogParameters parameters)
    {
        this.InitializeComponent();

        DialogHelper.Initialize(this, owner);
        if (parameters.TextMaxLength > 0)
        {
            this.textBox.MaxLength = parameters.TextMaxLength;
        }

        // set parameters
        this.Message = DialogHelper.GetMessage(parameters.MessageHash, parameters.Message);
        this.Button = parameters.Button;
        this.Result = parameters.Result;
        this.Text = parameters.Text ?? string.Empty;
        this.ValidateText = parameters.ValidateText;
        this.ValidateTextAsync = parameters.ValidateTextAsync;

        this.textBox.Text = this.Text;
        if (this.PART_TextBlock.Inlines.Count < 1)
        {
            this.PART_TextBlock.Text = this.Message;
        }

        DialogHelper.AddButtons(this.PART_StackPanel, this.Button, this.Result, 12, this.Button_Click);
        this.Result = MessageBoxResult.None; // Closing the window without choosing a button (e.g. Alt+F4) is not a choice.

        Transformer.Instance.Register(this);
    }

    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        base.OnMouseLeftButtonDown(e);
        this.DragMove();
    }

    private async Task TryClose(MessageBoxResult result)
    {
        if (result == MessageBoxResult.OK || result == MessageBoxResult.Yes)
        { // check
            if (this.isProcessing)
            {
                return;
            }

            this.isProcessing = true;
            try
            {
                var text = this.textBox.Text;
                var valid = this.ValidateText == null || this.ValidateText(ref text);
                if (valid && this.ValidateTextAsync != null)
                {
                    this.textBox.IsReadOnly = true;
                    text = await this.ValidateTextAsync(text);
                    if (!this.IsVisible)
                    {
                        return;
                    }
                }

                if (!valid || text is null)
                {
                    if (text is not null)
                    {
                        this.textBox.Text = text;
                    }

                    this.FocusTextBox();
                    return;
                }

                this.Text = text;
            }
            finally
            {
                this.textBox.IsReadOnly = false;
                this.isProcessing = false;
            }
        }

        this.Result = result;
        this.Close();
    }

    private void FocusTextBox()
    { // focus on the text box
        Keyboard.Focus(this.textBox);
        this.textBox.SelectAll();
    }

    private async void Button_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: MessageBoxResult result })
        {
            await this.TryClose(result);
        }
    }

    private async void Window_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        { // escape key
            var result = DialogHelper.GetEscapeResult(this.Button);
            if (result != MessageBoxResult.None)
            {
                await this.TryClose(result);
            }
        }
        else if (e.Key == Key.Enter)
        {
            await this.TryClose(DialogHelper.GetDefaultResult(this.Button));
        }
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        this.FocusTextBox();
    }
}
