// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.swag;

using strings = strings_package;
using unicode = unicode_package;
using utf8 = go.unicode.utf8_package;
using go.unicode;

partial class mangling_package {

internal static @string trim(@string str) { return strings.TrimSpace(str); }

internal static @string upper(@string str) {
    return strings.ToUpper(trim(str));
}

internal static @string lower(@string str) {
    return strings.ToLower(trim(str));
}

internal static bool isEqualFoldIgnoreSpace(slice<rune> @base, @string str) {
    nint i = default, baseIndex = default;
    var b = hackStringBytes(str);

    while (i < len(b)) {
        var c = b[i]; if (c < utf8.RuneSelf) {
            if (c != ' ' && c != '\t') {
                break;
            }
            i++;

            continue;
        }

        var (r, size) = utf8.DecodeRune(b.slice(i));
        if (!unicode.IsSpace(r)) {
            break;
        }
        i += size;
    }

    if (i >= len(b)) {
        return len(@base) == 0;
    }

    foreach (var (_, baseRune) in range(@base)) {
        if (i >= len(b)) {
            break;
        }

        var c = b[i]; if (c < utf8.RuneSelf) {
            if (baseRune >= utf8.RuneSelf) {
                return false;
            }

            var baseChar = (byte)baseRune;
            if (c != baseChar && ((c < 'a') || (c > 'z') || ((byte)(c - 'a' + 'A') != baseChar))) {
                return false;
            }

            baseIndex++;
            i++;

            continue;
        }

        var (r, size) = utf8.DecodeRune(b.slice(i));
        if (unicode.ToUpper(r) != baseRune) {
            return false;
        }
        baseIndex++;
        i += size;
    }

    if (baseIndex != len(@base)) {
        return false;
    }

    while (i < len(b)) {
        var c = b[i]; if (c < utf8.RuneSelf) {
            if (c != ' ' && c != '\t') {
                return false;
            }
            i++;

            continue;
        }

        var (r, size) = utf8.DecodeRune(b.slice(i));
        if (!unicode.IsSpace(r)) {
            return false;
        }

        i += size;
    }

    return true;
}

} // end mangling_package
