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

#pragma warning disable SA1201 // Elements should appear in the correct order
#pragma warning disable SA1202 // Elements should be ordered by access
#pragma warning disable SA1204 // Static elements should appear before instance elements
#pragma warning disable SA1307 // Accessible fields should begin with upper-case letter
#pragma warning disable SA1649 // File name should match first type name

namespace Arc.WPF;

/// <summary>
/// Specifies the message, buttons, icon, and initial selection for a dialog.
/// </summary>
public struct DialogParameters
{ // Dialog Parameters
    public ulong MessageHash; // 1st: Message hash
    public string Message; // 2nd: Message
    public MessageBoxButton Button;
    public MessageBoxImage Image;
    public MessageBoxResult Result; // public TaskCompletionSource<MessageBoxResult> TCS;
}

/// <summary>
/// Displays a localized message with configurable buttons and an icon.
/// </summary>
public partial class MessageDialog : Window
{
    public string Message { get; set; } = string.Empty; // message.

    public MessageBoxButton Button { get; set; } = MessageBoxButton.OK; // button.

    public MessageBoxImage Image { get; set; } = MessageBoxImage.Information; // icon.

    public MessageBoxResult Result { get; set; } = MessageBoxResult.None; // focused button and dialog result.

    public TextBlock TextBlock
    {
        get { return this.PART_TextBlock; }
    }

    public MessageDialog(Window owner)
    {
        this.InitializeComponent();

        DialogHelper.Initialize(this, owner);
        Transformer.Instance.Register(this);
    }

    public MessageDialog(Window owner, DialogParameters parameters)
        : this(owner)
    {
        this.Message = DialogHelper.GetMessage(parameters.MessageHash, parameters.Message);
        this.Button = parameters.Button;
        this.Image = parameters.Image == MessageBoxImage.None ? MessageBoxImage.Information : parameters.Image;
        this.Result = parameters.Result;
    }

    public async Task<MessageBoxResult> ShowDialogAsync()
    {
        return await this.Dispatcher.InvokeAsync(() =>
        {
            this.ShowDialog();
            return this.Result;
        });
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        if (this.PART_TextBlock.Inlines.Count < 1)
        {
            this.PART_TextBlock.Text = this.Message;
        }

        this.SetupButtonImage();
        DialogHelper.AddButtons(this.PART_StackPanel, this.Button, this.Result, 10, this.Button_Click);
        this.Result = MessageBoxResult.None; // Closing the window without choosing a button (e.g. Alt+F4) is not a choice.

        Arc.WinAPI.NativeMethods.SendKey(Arc.WinAPI.VirtualKeyCode.DOWN); // down arrow
        Arc.WinAPI.NativeMethods.SendKey(Arc.WinAPI.VirtualKeyCode.UP); // up arrow
    }

    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        base.OnMouseLeftButtonDown(e);
        this.DragMove();
    }

    private void Button_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: MessageBoxResult result })
        {
            this.Result = result;
            this.Close();
        }
    }

    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape &&
            DialogHelper.GetEscapeResult(this.Button) is var result && result != MessageBoxResult.None)
        { // escape key
            this.Result = result;
            this.Close();
        }
    }

    private void SetupButtonImage()
    {
        StockIconId id = StockIconId.SIID_INFO;

        switch (this.Image)
        {
            case MessageBoxImage.Stop:
                // case MessageBoxImage.Hand:
                // case MessageBoxImage.Error:
                id = StockIconId.SIID_ERROR;
                break;
            case MessageBoxImage.Question:
                id = StockIconId.SIID_HELP;
                break;
            case MessageBoxImage.Exclamation:
                // case MessageBoxImage.Warning:
                id = StockIconId.SIID_WARNING;
                break;
        }

        this.PART_Image.Source = GetStockIconById(id, StockIconFlags.Large);
    }

    [DllImport("User32.dll")]
    private static extern bool DestroyIcon(nint hIcon);

    [DllImport("Shell32.dll")]
    private static extern int SHGetStockIconInfo(StockIconId siid, StockIconFlags uFlags, ref StockIconInfo psii);

    [StructLayoutAttribute(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct StockIconInfo
    {
        public uint cbSize;
        public nint hIcon;
        public int iSysImageIndex;
        public int iIcon;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
        public string szPath;
    }

    [Flags]
    private enum StockIconFlags
    {
        Large = 0x000000000,
        Small = 0x000000001,
        ShellSize = 0x000000004,
        Handle = 0x000000100,
        SystemIndex = 0x000004000,
        LinkOverlay = 0x000008000,
        Selected = 0x000010000,
    }

    private enum StockIconId
    {
        SIID_HELP = 23,
        SIID_WARNING = 78,
        SIID_INFO = 79,
        SIID_ERROR = 80,
    }

    private static BitmapSource? GetStockIconById(StockIconId id, StockIconFlags flag)
    {
        BitmapSource? bitmapSource = null;
        StockIconFlags flags = StockIconFlags.Handle | flag;

        var info = default(StockIconInfo);
        info.cbSize = (uint)Marshal.SizeOf<StockIconInfo>();

        SHGetStockIconInfo(id, flags, ref info);

        if (info.hIcon != nint.Zero)
        {
            bitmapSource = Imaging.CreateBitmapSourceFromHIcon(info.hIcon, Int32Rect.Empty, null);
            DestroyIcon(info.hIcon);
        }

        return bitmapSource;
    }
}
