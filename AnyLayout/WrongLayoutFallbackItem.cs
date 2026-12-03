// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;
using Windows.System;

namespace AnyLayout;

/// <summary>
/// Fallback shown at the bottom of the list when the query contains Russian
/// letters. Normal invocation converts to the physical English QWERTY layout;
/// holding Shift uses Russian-to-Latin transliteration and leaves symbols alone.
/// It never moves the selection/focus and never invokes any result; choosing it
/// only replaces the palette's search text and keeps the palette open.
/// </summary>
internal sealed partial class WrongLayoutFallbackItem : CommandItem, IFallbackCommandItem, IFallbackHandler, IDisposable
{
    private const string FallbackSubtitle = "Convert to English; Shift: transliterate Russian, keep symbols";
    private readonly ReplaceQueryCommand _command;
    private readonly ReplaceQueryCommand _shiftCommand;
    private readonly object _previewLock = new();
    private readonly Timer _previewTimer;
    private string _title = string.Empty;
    private string? _query;
    private string? _normalTarget;
    private string? _shiftTarget;

    public WrongLayoutFallbackItem()
        : this(new ReplaceQueryCommand(), new ReplaceQueryCommand())
    {
    }

    private WrongLayoutFallbackItem(ReplaceQueryCommand command, ReplaceQueryCommand shiftCommand)
        : base(command)
    {
        _command = command;
        _shiftCommand = shiftCommand;

        _command.Id = "AnyLayout.ConvertQuery";
        _shiftCommand.Id = "AnyLayout.TransliterateRussian";

        // Keep the primary command name empty: when the fallback title is empty,
        // the host falls back to the command name, which would leave a stray row.
        _command.Name = string.Empty;
        _shiftCommand.Name = "Convert Russian transliteration";

        DisplayTitle = "English keyboard layout";
        Subtitle = FallbackSubtitle;

        var icon = IconHelpers.FromRelativePath("Assets\\icon.png");
        Icon = icon;
        _command.Icon = icon;
        _shiftCommand.Icon = icon;

        MoreCommands = [
            new CommandContextItem(_shiftCommand)
            {
                Title = "Convert Russian transliteration",
                Subtitle = "Shift+Enter; special symbols are not changed",
                RequestedShortcut = KeyChordHelpers.FromModifiers(shift: true, vkey: VirtualKey.Enter),
                Icon = icon,
            },
        ];

        _previewTimer = new Timer(OnPreviewTimer, null, Timeout.Infinite, Timeout.Infinite);
    }

    public string DisplayTitle { get; }

    public IFallbackHandler FallbackHandler => this;

    public override string Title
    {
        get
        {
            lock (_previewLock)
            {
                return _title;
            }
        }
        set => SetTitle(value ?? string.Empty);
    }

    public void UpdateQuery(string query)
    {
        var converted = Transliteration.TryConvertToEnglishLayout(query);
        if (converted is null)
        {
            lock (_previewLock)
            {
                _query = null;
                _normalTarget = null;
                _shiftTarget = null;
            }

            ClearCommand(_command);
            ClearCommand(_shiftCommand);
            _previewTimer.Change(Timeout.Infinite, Timeout.Infinite);
            SetTitle(string.Empty);
            return;
        }

        var shiftTarget = Transliteration.TryTransliterateCyrillic(query);
        lock (_previewLock)
        {
            _query = query;
            _normalTarget = converted;
            _shiftTarget = shiftTarget;
        }

        SetCommand(_command, query, converted, shiftTarget);
        SetCommand(_shiftCommand, query, converted, shiftTarget);

        UpdateTitle();

        // Track Shift changes even when the query itself hasn't changed.
        _previewTimer.Change(50, 50);
    }

    private void OnPreviewTimer(object? state) => UpdateTitle();

    private void UpdateTitle()
    {
        string? query;
        string? normalTarget;
        string? shiftTarget;
        lock (_previewLock)
        {
            query = _query;
            normalTarget = _normalTarget;
            shiftTarget = _shiftTarget;
        }

        if (query is null || normalTarget is null)
        {
            SetTitle(string.Empty);
            return;
        }

        // Show the original query next to the result it would produce.
        var target = KeyboardState.IsShiftPressed()
            ? shiftTarget ?? Transliteration.TryTransliterateCyrillic(query) ?? normalTarget
            : normalTarget;

        SetTitle($"{query} → {target}");
    }

    private void SetTitle(string title)
    {
        lock (_previewLock)
        {
            if (string.Equals(_title, title, StringComparison.Ordinal))
            {
                return;
            }

            _title = title;
        }

        OnPropertyChanged(nameof(Title));
    }

    private static void SetCommand(ReplaceQueryCommand command, string query, string converted, string? shiftTarget)
    {
        command.OriginalQuery = query;
        command.TargetQuery = converted;
        command.ShiftTargetQuery = shiftTarget;
    }

    private static void ClearCommand(ReplaceQueryCommand command)
    {
        command.OriginalQuery = null;
        command.TargetQuery = null;
        command.ShiftTargetQuery = null;
    }

    public void Dispose()
    {
        _previewTimer.Dispose();
    }
}
