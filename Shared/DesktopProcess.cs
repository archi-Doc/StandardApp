// Copyright (c) All contributors. All rights reserved. Licensed under the MIT license.

using System.Diagnostics;
using System.Threading;

namespace Arc.Internal;

/// <summary>
/// Handles browser launches and single-instance detection for desktop applications.
/// </summary>
internal static class DesktopProcess
{
    internal static void OpenBrowser(string url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new ArgumentException("An absolute HTTP or HTTPS URL is required.", nameof(url));
        }

        Process.Start(new ProcessStartInfo(uri.AbsoluteUri) { UseShellExecute = true })?.Dispose();
    }

    internal static bool TryAcquire(Mutex mutex)
    {
        try
        {
            return mutex.WaitOne(0);
        }
        catch (AbandonedMutexException)
        {
            // The previous owner exited without releasing the mutex; this thread now owns it.
            return true;
        }
    }

    internal static nint FindPreviousWindow(out int processId)
    {
        processId = 0;
        if (Environment.ProcessPath is not { } path)
        {
            return 0;
        }

        using var current = Process.GetCurrentProcess();
        var handle = nint.Zero;
        foreach (var process in Process.GetProcessesByName(current.ProcessName))
        {
            using (process)
            {
                // 自分自身のプロセスIDは無視し、プロセスのフルパス名を比較して同じアプリケーションか検証
                if (handle != 0 || process.Id == Environment.ProcessId)
                {
                    continue;
                }

                try
                {
                    if (string.Equals(process.MainModule?.FileName, path, StringComparison.OrdinalIgnoreCase))
                    {
                        handle = process.MainWindowHandle;
                        processId = process.Id;
                    }
                }
                catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception or NotSupportedException)
                {// The process has exited or access is denied (e.g. elevated).
                }
            }
        }

        return handle;
    }
}
