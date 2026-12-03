// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace AnyLayout;

internal sealed partial class AnyLayoutPage : ListPage
{
    public AnyLayoutPage()
    {
        Icon = IconHelpers.FromRelativePath("Assets\\icon.png");
        Title = "Use any keyboard layout for input";
        Name = "Open";
    }

    public override IListItem[] GetItems()
    {
        return [
            new ListItem(new NoOpCommand())
            {
                Title = "Type in the wrong keyboard layout",
                Subtitle = "A fallback result at the bottom of the list converts Russian letters to the English layout.",
            },
            new ListItem(new NoOpCommand())
            {
                Title = "Example: type \"рудз\", select the fallback, press Enter",
                Subtitle = "The fallback shows \"рудз → help\". Selecting it replaces the query with \"help\" and keeps the palette open.",
            },
            new ListItem(new NoOpCommand())
            {
                Title = "Hold Shift for transliteration",
                Subtitle = "\"телеграм\" becomes \"telegram\"; special symbols are not changed. The fallback preview changes while Shift is held. Normal Enter uses physical QWERTY layout.",
            },
        ];
    }
}
