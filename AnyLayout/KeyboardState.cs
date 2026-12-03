// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Runtime.InteropServices;

namespace AnyLayout;

/// <summary>
/// Reads current keyboard modifier state without requiring a WPF/WinForms message loop.
/// </summary>
internal static class KeyboardState
{
    private const int VirtualKeyShift = 0x10;
    private const int VirtualKeyLeftShift = 0xA0;
    private const int VirtualKeyRightShift = 0xA1;

    public static bool IsShiftPressed() =>
        IsKeyDown(VirtualKeyShift)
        || IsKeyDown(VirtualKeyLeftShift)
        || IsKeyDown(VirtualKeyRightShift);

    private static bool IsKeyDown(int virtualKey) => (GetAsyncKeyState(virtualKey) & 0x8000) != 0;

    [DllImport("user32.dll", SetLastError = false)]
    private static extern short GetAsyncKeyState(int virtualKey);
}
