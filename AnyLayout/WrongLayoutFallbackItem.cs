// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace AnyLayout;

/// <summary>
/// Fallback shown at the bottom of the list when the query contains Russian
/// letters. It converts the query to the physical English QWERTY layout.
/// It never moves the selection/focus and never invokes any result; choosing it
/// only replaces the palette's search text and keeps the palette open.
/// </summary>
internal sealed partial class WrongLayoutFallbackItem : CommandItem, IFallbackCommandItem, IFallbackHandler
{
    private const string FallbackSubtitle = "Convert the query to English";
    private readonly ReplaceQueryCommand _command;
    private string _title = string.Empty;

    public WrongLayoutFallbackItem()
        : this(new ReplaceQueryCommand())
    {
    }

    private WrongLayoutFallbackItem(ReplaceQueryCommand command)
        : base(command)
    {
        _command = command;
        _command.Id = "AnyLayout.ConvertQuery";

        // Keep the command name empty: when the fallback title is empty, the host
        // falls back to the command name, which would leave a stray row in the list.
        _command.Name = string.Empty;
        DisplayTitle = "English keyboard layout";
        Subtitle = FallbackSubtitle;
        Icon = IconHelpers.FromRelativePath("Assets\\StoreLogo.png");
    }

    public string DisplayTitle { get; }

    public IFallbackHandler FallbackHandler => this;

    public override string Title
    {
        get => _title;
        set
        {
            if (!string.Equals(_title, value, StringComparison.Ordinal))
            {
                _title = value;
                OnPropertyChanged(nameof(Title));
            }
        }
    }

    public void UpdateQuery(string query)
    {
        var converted = Transliteration.TryConvertToEnglishLayout(query);
        if (converted is null)
        {
            _command.TargetQuery = null;
            Title = string.Empty;
            return;
        }

        _command.TargetQuery = converted;

        // Show the original query next to the converted text so the row explains itself.
        Title = $"{query} → {converted}";
    }
}
