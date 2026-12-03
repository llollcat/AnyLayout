// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace AnyLayout;

/// <summary>
/// Converts a wrong-layout query by replacing the palette's search text.
/// The palette is intentionally kept open so the user can see the results
/// for the converted query instead of executing the first result blindly.
/// </summary>
internal sealed partial class ReplaceQueryCommand : InvokableCommand
{
    private string? _targetQuery;

    public string? TargetQuery
    {
        get => Volatile.Read(ref _targetQuery);
        set => Volatile.Write(ref _targetQuery, value);
    }

    public override ICommandResult Invoke()
    {
        var query = TargetQuery;
        if (string.IsNullOrWhiteSpace(query))
        {
            return CommandResult.KeepOpen();
        }

        // UI Automation can block, so keep it off the command handler thread.
        var thread = new Thread(() => PaletteAutomation.ReplaceQuery(query))
        {
            IsBackground = true,
            Name = "AnyLayout.ReplaceQuery",
        };
        thread.SetApartmentState(ApartmentState.MTA);
        thread.Start();

        return CommandResult.KeepOpen();
    }
}
