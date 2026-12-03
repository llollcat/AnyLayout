// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Text;

namespace AnyLayout;

internal static class Transliteration
{
    public static bool ContainsCyrillic(string text)
    {
        foreach (var c in text)
        {
            if (c >= '\u0400' && c <= '\u04FF' && char.IsLetter(c))
            {
                return true;
            }
        }

        return false;
    }

    public static string? TryConvertToEnglishLayout(string query)
    {
        if (string.IsNullOrEmpty(query) || !ContainsCyrillic(query))
        {
            return null;
        }

        var converted = ConvertToEnglishLayout(query);
        return string.Equals(converted, query, StringComparison.Ordinal) ? null : converted;
    }

    private static string ConvertToEnglishLayout(string text)
    {
        var builder = new StringBuilder(text.Length);
        foreach (var c in text)
        {
            builder.Append(MapToEnglishLayout(c));
        }

        return builder.ToString();
    }

    private static char MapToEnglishLayout(char c) => c switch
    {
        // Lowercase Russian letters.
        'й' => 'q',
        'ц' => 'w',
        'у' => 'e',
        'к' => 'r',
        'е' => 't',
        'н' => 'y',
        'г' => 'u',
        'ш' => 'i',
        'щ' => 'o',
        'з' => 'p',
        'х' => '[',
        'ъ' => ']',
        'ф' => 'a',
        'ы' => 's',
        'в' => 'd',
        'а' => 'f',
        'п' => 'g',
        'р' => 'h',
        'о' => 'j',
        'л' => 'k',
        'д' => 'l',
        'ж' => ';',
        'э' => '\'',
        'я' => 'z',
        'ч' => 'x',
        'с' => 'c',
        'м' => 'v',
        'и' => 'b',
        'т' => 'n',
        'ь' => 'm',
        'б' => ',',
        'ю' => '.',
        'ё' => '`',

        // Uppercase Russian letters.
        'Й' => 'Q',
        'Ц' => 'W',
        'У' => 'E',
        'К' => 'R',
        'Е' => 'T',
        'Н' => 'Y',
        'Г' => 'U',
        'Ш' => 'I',
        'Щ' => 'O',
        'З' => 'P',
        'Х' => '{',
        'Ъ' => '}',
        'Ф' => 'A',
        'Ы' => 'S',
        'В' => 'D',
        'А' => 'F',
        'П' => 'G',
        'Р' => 'H',
        'О' => 'J',
        'Л' => 'K',
        'Д' => 'L',
        'Ж' => ':',
        'Э' => '"',
        'Я' => 'Z',
        'Ч' => 'X',
        'С' => 'C',
        'М' => 'V',
        'И' => 'B',
        'Т' => 'N',
        'Ь' => 'M',
        'Б' => '<',
        'Ю' => '>',
        'Ё' => '~',

        // Russian layout punctuation.
        '"' => '@',
        '№' => '#',
        ';' => '$',
        ':' => '^',
        '?' => '&',
        '.' => '/',
        ',' => '?',
        _ => c,
    };

    /// <summary>
    /// Shift mode: transliterate Russian letters to Latin while leaving every
    /// non-Cyrillic character (including punctuation) unchanged.
    /// Example: "телеграм" -> "telegram".
    /// </summary>
    public static string? TryTransliterateCyrillic(string query)
    {
        if (string.IsNullOrEmpty(query) || !ContainsCyrillic(query))
        {
            return null;
        }

        var builder = new StringBuilder(query.Length);
        foreach (var c in query)
        {
            builder.Append(IsCyrillicLetter(c) ? TransliterateCyrillicLetter(c) : c.ToString());
        }

        var converted = builder.ToString();
        return string.Equals(converted, query, StringComparison.Ordinal) ? null : converted;
    }

    private static bool IsCyrillicLetter(char c) =>
        c >= '\u0400' && c <= '\u04FF' && char.IsLetter(c);

    private static string TransliterateCyrillicLetter(char c)
    {
        var upper = char.IsUpper(c);
        var lower = char.ToLowerInvariant(c);
        var mapped = lower switch
        {
            'а' => "a",
            'б' => "b",
            'в' => "v",
            'г' => "g",
            'д' => "d",
            'е' => "e",
            'ё' => "yo",
            'ж' => "zh",
            'з' => "z",
            'и' => "i",
            'й' => "y",
            'к' => "k",
            'л' => "l",
            'м' => "m",
            'н' => "n",
            'о' => "o",
            'п' => "p",
            'р' => "r",
            'с' => "s",
            'т' => "t",
            'у' => "u",
            'ф' => "f",
            'х' => "h",
            'ц' => "ts",
            'ч' => "ch",
            'ш' => "sh",
            'щ' => "shch",
            'ъ' => "",
            'ы' => "y",
            'ь' => "",
            'э' => "e",
            'ю' => "yu",
            'я' => "ya",
            _ => lower.ToString(),
        };

        return upper ? mapped.ToUpperInvariant() : mapped;
    }
}
