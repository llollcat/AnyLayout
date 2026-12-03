# AnyLayout

A PowerToys Command Palette extension that fixes queries typed in the wrong keyboard layout.

Type `рудз` while the Russian layout is active, and AnyLayout shows a fallback result:

```text
рудз → help
```

The fallback is shown at the bottom of the list. Choose it with the arrow keys or the mouse and press Enter; then the palette query is replaced with `help`, the results refresh, and the palette stays open. The extension never moves the selection for you and never executes a result on its own.

## Features

- Russian → English QWERTY mapping by physical key position.
- Punctuation is converted in normal mode: `"` → `@`, `№` → `#`, `;` → `$`, `:` → `^`, `?` → `&`, `.` → `/`, `,` → `?`, and so on.
- **Hold Shift while invoking** for Russian-to-Latin transliteration: `телеграм` → `telegram`; non-Cyrillic symbols are not changed.
- The fallback preview changes while Shift is held: `телеграм → ntktuhfv` becomes `телеграм → telegram`.
- The fallback row is shown only when the query contains Russian letters.
- Invoking the fallback only replaces the query; it does not run the top result.
- The fallback never moves the selection/focus while you type.
- The fallback stays at the bottom of the list, where the Command Palette host places third-party fallbacks.

## Requirements

- Windows 10 19041+ or Windows 11.
- PowerToys with Command Palette enabled.
- .NET 9 SDK.
- Developer Mode enabled for local MSIX registration.

## Build

```powershell
dotnet build .\AnyLayout\AnyLayout.csproj -c Debug -p:Platform=x64
```

## Install locally

```powershell
Add-AppxPackage -Register .\AnyLayout\bin\x64\Debug\net9.0-windows10.0.26100.0\win-x64\AppxManifest.xml -ForceApplicationShutdown
```

Then start or restart Command Palette.

## Usage

1. Open Command Palette.
2. Type a query in the wrong layout, for example `рудз` or `рудз"`.
3. The fallback row shows the conversion (`рудз → help`, `рудз" → help@`).
4. Select it with the arrow keys or the mouse and press Enter. The search box becomes `help` / `help@`, and the palette stays open.
5. Hold **Shift** while selecting/invoking the fallback for transliteration mode: `телеграм` → `telegram`, while `"`, `,`, `;`, `№`, etc. are left unchanged.

## How it works

- `WrongLayoutFallbackItem` implements `IFallbackCommandItem` and `IFallbackHandler`, so it receives every query from the host.
- `Transliteration` maps each Cyrillic character to the English QWERTY key at the same physical position in normal mode, including punctuation.
- With **Shift**, `ReplaceQueryCommand` checks `GetAsyncKeyState(VK_SHIFT / VK_LSHIFT / VK_RSHIFT)` and uses `Transliteration.TryTransliterateCyrillic`: Cyrillic letters are transliterated to Latin; every non-Cyrillic character is left unchanged. It uses `ShiftTargetQuery`, or recomputes from `OriginalQuery` as a fallback.
- `ReplaceQueryCommand` uses UI Automation (`ValuePattern.SetValue`) to replace the palette's search text and returns `CommandResult.KeepOpen()`.
- The fallback never selects itself or invokes anything; the user chooses it.

## Limitations

- Normal mode converts Russian → English QWERTY physical key mapping; Shift mode uses Russian-to-Latin transliteration instead. It is not a full dictionary-based Russian→English word translator.
- Shift mode still requires the Command Palette host to invoke the command while Shift is held; it does not change physical keyboard input.
- The Command Palette host appends third-party fallbacks after the regular results, so the converted row is at the bottom rather than at the top.
