// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Automation;

namespace AnyLayout;

/// <summary>
/// Replaces the Command Palette search text through UI Automation.
/// </summary>
internal static class PaletteAutomation
{
    private const string PaletteProcessName = "Microsoft.CmdPal.UI";
    private const string PaletteWindowName = "Command Palette";
    private const string SearchBoxAutomationId = "MainSearchBox";

    /// <summary>
    /// Sets the palette's search box to <paramref name="query"/>, moves focus back
    /// to it, and returns true on success. Retries briefly while the palette is
    /// still starting up or refreshing.
    /// </summary>
    public static bool ReplaceQuery(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return false;
        }

        var deadline = DateTime.UtcNow.AddSeconds(3);
        while (DateTime.UtcNow < deadline)
        {
            try
            {
                var palette = FindPaletteWindow();
                if (palette is null)
                {
                    Thread.Sleep(100);
                    continue;
                }

                var searchBox = FindSearchBox(palette);
                if (searchBox is null)
                {
                    Thread.Sleep(100);
                    continue;
                }

                if (!searchBox.TryGetCurrentPattern(ValuePattern.Pattern, out var valuePatternObject)
                    || valuePatternObject is not ValuePattern valuePattern)
                {
                    Thread.Sleep(100);
                    continue;
                }

                valuePattern.SetValue(query);
                searchBox.SetFocus();
                return true;
            }
            catch (ElementNotAvailableException)
            {
            }
            catch (InvalidOperationException)
            {
            }
            catch (COMException)
            {
            }

            Thread.Sleep(100);
        }

        return false;
    }

    private static AutomationElement? FindPaletteWindow()
    {
        foreach (var process in System.Diagnostics.Process.GetProcessesByName(PaletteProcessName))
        {
            var windows = AutomationElement.RootElement.FindAll(
                TreeScope.Children,
                new PropertyCondition(AutomationElement.ProcessIdProperty, process.Id));
            foreach (AutomationElement window in windows)
            {
                if (string.Equals(window.Current.Name, PaletteWindowName, StringComparison.Ordinal))
                {
                    return window;
                }
            }
        }

        return null;
    }

    private static AutomationElement? FindSearchBox(AutomationElement palette) =>
        palette.FindFirst(
            TreeScope.Descendants,
            new PropertyCondition(AutomationElement.AutomationIdProperty, SearchBoxAutomationId));
}
