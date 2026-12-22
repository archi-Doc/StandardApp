// Copyright (c) All contributors. All rights reserved. Licensed under the MIT license.

#pragma warning disable SA1202
#pragma warning disable SA1208
#pragma warning disable SA1210
#pragma warning disable SA1514

global using System;
global using Arc.Threading;
global using Arc.Unit;
global using Arc.WinUI;
global using CrystalData;
global using Microsoft.Extensions.DependencyInjection;
global using StandardWinUI;
global using Tinyhand;
using System.Globalization;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.WinUI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using StandardWinUI.PresentationState;

namespace StandardWinUI;

// TODO: Rename 'StandardWinUI' and modify the app-specific constants, icons and images.
// Dependencies and data persistence: AppUnit.
// Presentation-State model: 5.Advanced is equipped with basic functionalities, it is recommended to use this as a template.

// AppSettings manages the application's settings.
// IApp.GetService<T>() is used to retrieve a service of type T.
// IApp.TryExitAsync() attempts to exit the app, while IApp.Exit() exits the app without confirmation.
// MainWindow_Closed() is called when the main window is closed.

/// <summary>
/// Provides WinUI application services, localization, settings, and exit confirmation.
/// </summary>
public class App : AppBase
{
    public const string MutexName = "Arc.StandardWinUI"; // The name of the mutex used to prevent multiple instances of the application. Specify 'string.Empty' to allow multiple instances.
    public const string DataFolderName = "Arc\\StandardWinUI"; // The folder name for application data.
    public const string DefaultCulture = "en"; // The default culture for the application.
    public const double DefaultFontSize = 14; // The default font size for the application.

    /// <summary>
    /// Gets the settings for the application.
    /// </summary>
    public AppSettings Settings { get; private set; } = new();

    private bool isConfirmingExit; // Accessed only from the UI thread.

    private void LoadCrystalData()
    {
        var crystalControl = this.GetService<CrystalControl>();
        crystalControl.PrepareAndLoad(false).Wait();
        this.Settings = crystalControl.GetCrystal<AppSettings>().Data;
    }

    /// <summary>
    /// Loads the localized strings for the application.
    /// </summary>
    private void LoadStrings()
    {
        try
        {
            HashedString.SetDefaultCulture(DefaultCulture); // default culture
            LanguageList.Add("en", "Language.En");
            LanguageList.Add("ja", "Language.Ja");

            var asm = Assembly.GetExecutingAssembly();
            LanguageList.LoadHashedStrings(asm);
            HashedString.LoadAssembly("en", asm, "Resources.Strings.License.tinyhand"); // license
        }
        catch
        {
        }
    }

    /// <summary>
    /// Prepares the culture for the application.
    /// </summary>
    private void PrepareCulture()
    {
        if (string.IsNullOrEmpty(this.Settings.Culture))
        {
            this.Settings.Culture = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ja" ? "ja" : "en";
        }

        if (!HashedString.TrySetCurrentCulture(this.Settings.Culture))
        {// Unsupported culture
            this.Settings.Culture = DefaultCulture;
            HashedString.TrySetCurrentCulture(this.Settings.Culture);
        }
    }

    public override Application GetApplication()
        => this.GetService<StandardApp>();

    public override Window GetMainWindow()
        => this.GetService<MainWindow>();

    public override Task<bool> TryExitAsync(CancellationToken cancellationToken = default)
    {
        return this.UIDispatcherQueue.EnqueueAsync(async () =>
        {
            if (this.isConfirmingExit)
            {// The confirmation dialog is already open.
                return false;
            }

            this.isConfirmingExit = true;
            try
            {
                var result = await this.GetService<IMessageDialogService>().ShowMessageDialogAsync(0, Hashed.Dialog.Exit, Hashed.Dialog.Yes, Hashed.Dialog.No, 0, cancellationToken);
                if (result.TryGetFirst(out var r) && r == ContentDialogResult.Primary)
                {// Exit
                    this.Exit();
                    return true;
                }
                else
                {// Canceled
                    return false;
                }
            }
            finally
            {
                this.isConfirmingExit = false;
            }
        });
    }

    #region Common

    public App(IServiceProvider serviceProvider)
        : base(serviceProvider)
    {
        this.DataDirectory = EntryPoint.DataDirectory;
        this.UIDispatcherQueue = EntryPoint.UIDispatcherQueue;

        this.LoadStrings();
        this.LoadCrystalData();
        this.PrepareCulture();

        // Version
        try
        {
            var version = Windows.ApplicationModel.Package.Current.Id.Version;
            this.Version = $"{version.Major}.{version.Minor}.{version.Build}";
        }
        catch
        {
            this.Version = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? string.Empty;
        }

        // Title
        this.Title = HashedString.Get(Hashed.App.Name) + " " + this.Version;
    }

    #endregion
}
