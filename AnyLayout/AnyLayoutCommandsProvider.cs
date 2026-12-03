// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace AnyLayout;

public partial class AnyLayoutCommandsProvider : CommandProvider
{
    private readonly ICommandItem[] _commands;
    private readonly WrongLayoutFallbackItem _fallbackItem = new();

    public AnyLayoutCommandsProvider()
    {
        Id = "AnyLayout";
        DisplayName = "Use any keyboard layout for input";
        Icon = IconHelpers.FromRelativePath("Assets\\StoreLogo.png");
        _commands = [
            new CommandItem(new AnyLayoutPage()) { Title = DisplayName },
        ];
    }

    public override ICommandItem[] TopLevelCommands()
    {
        return _commands;
    }

    public override IFallbackCommandItem[]? FallbackCommands()
    {
        return [_fallbackItem];
    }
}
