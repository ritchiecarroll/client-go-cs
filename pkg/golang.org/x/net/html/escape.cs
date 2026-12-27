// Copyright 2010 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

using bytes = bytes_package;
using slices = slices_package;
using strings = strings_package;
using utf8 = unicode.utf8_package;
using unicode;

partial class html_package {

[GoLazy] partial class lazyᴛreplacementTable { internal static array<rune> replacementTable = array<rune>([
    '\u20AC',
    '\u0081',
    '\u201A',
    '\u0192',
    '\u201E',
    '\u2026',
    '\u2020',
    '\u2021',
    '\u02C6',
    '\u2030',
    '\u0160',
    '\u2039',
    '\u0152',
    '\u008D',
    '\u017D',
    '\u008F',
    '\u0090',
    '\u2018',
    '\u2019',
    '\u201C',
    '\u201D',
    '\u2022',
    '\u2013',
    '\u2014',
    '\u02DC',
    '\u2122',
    '\u0161',
    '\u203A',
    '\u0153',
    '\u009D',
    '\u017E',
    '\u0178'
]); }

internal static (rune, rune, nint) unescapeEntity(slice<byte> s, bool attribute) {
    nint i = 1;

    if (len(s) <= 1) {
        return ('&', 0, 1);
    }

    if (s[i] == '#') {
        if (len(s) <= 2) {
            return ('&', 0, 1);
        }
        i++;
        var c = s[i];
        var hex = false;
        if (c == 'x' || c == 'X') {
            hex = true;
            i++;
        }

        nint i0 = i;
        var x = (rune)'\x00';
        while (i < len(s)) {
            c = s[i];
            rune d = default;
            rune mult = default;
            if (hex) {
                mult = 16;
                if ('0' <= c && c <= '9') {
                    d = (rune)c - '0';
                } else if ('a' <= c && c <= 'f') {
                    d = (rune)c - 'a' + 10;
                } else if ('A' <= c && c <= 'F') {
                    d = (rune)c - 'A' + 10;
                } else {
                    break;
                }
            } else {
                mult = 10;
                if ('0' <= c && c <= '9') {
                    d = (rune)c - '0';
                } else {
                    break;
                }
            }
            if (x <= 0x10FFFF) {
                x = mult * x + d;
            }
            i++;
        }

        if (i == i0) {
            return ('&', 0, 1);
        }

        if (i < len(s) && s[i] == ';') {
            i++;
        }

        if (0x80 <= x && x <= 0x9F) {
            x = replacementTable[x - 0x80];
        } else if (x == 0 || (0xD800 <= x && x <= 0xDFFF) || x > 0x10FFFF) {
            x = '\uFFFD';
        }

        return (x, 0, i);
    }

    while (i < len(s)) {
        var c = s[i];
        i++;
        if ('a' <= c && c <= 'z' || 'A' <= c && c <= 'Z' || '0' <= c && c <= '9') {
            continue;
        }
        if (c != ';') {
            i--;
        }
        break;
    }

    @string entityName = (@string)(s.slice(1, i));
    if (entityName == ""u8) {
    } else if (attribute && entityName[len(entityName) - 1] != ';' && len(s) > i && s[i] == '=') {
    } else if (entity[entityName] is var x && x != 0) {
        return (x, 0, i);
    } else if (entity2[entityName, () => new array<rune>(2)].Clone() is var xΔ1 && xΔ1[0] != 0) {
        return (xΔ1[0], xΔ1[1], i);
    } else if (!attribute) {
        nint maxLen = len(entityName) - 1;
        if (maxLen > longestEntityWithoutSemicolon) {
            maxLen = longestEntityWithoutSemicolon;
        }
        for (nint j = maxLen; j > 1; j--) {
            var xΔ2 = entity[entityName.slice(0, j)]; if (xΔ2 != 0) {
                return (xΔ2, 0, j + 1);
            }
        }
    }

    return ('&', 0, 1);
}

internal static slice<byte> unescape(slice<byte> b, bool attribute) {
    nint firstAmp = slices.Index(b, (byte)((rune)'&'));
    if (firstAmp == -1) {
        return b;
    }

    var @out = b.slice(0, firstAmp);
    nint src = firstAmp;
    var reusingB = true;
    while (src < len(b)) {
        if (b[src] != '&') {
            @out = append(@out, b[src]);
            src++;
            continue;
        }

        var (r1, r2, entityNameLen) = unescapeEntity(b.slice(src), attribute);
        if (entityNameLen == 1 && r1 == '&') {
            @out = append(@out, (byte)'&');
            src++;
            continue;
        }

        nint replLen = utf8.RuneLen(r1);
        if (r2 != 0) {
            replLen += utf8.RuneLen(r2);
        }

        if (replLen > entityNameLen) {
            if (reusingB) {
                @out = slices.Clone<slice<byte>, byte>(@out);
                reusingB = false;
            }
            @out = slices.Grow<slice<byte>, byte>(@out, replLen);
        }
        @out = utf8.AppendRune(@out, r1);
        if (r2 != 0) {
            @out = utf8.AppendRune(@out, r2);
        }

        src += entityNameLen;
    }

    return @out;
}

internal static slice<byte> lower(slice<byte> b) {
    foreach (var (i, c) in range(b)) {
        if ('A' <= c && c <= 'Z') {
            b[i] = (byte)(c + 'a' - 'A');
        }
    }
    return b;
}

internal static error escapeComment(writer w, @string s) {
    if (len(s) == 0) {
        return default;
    }

    nint i = 0;
    for (nint j = 0; j < len(s); j++) {
        @string escaped = "";
        switch (s[j]) {
        case (byte)'&': {
            escaped = "&amp;";
            break;
        }
        case (byte)'>': {
            if (j > 0) {
                var prev = s[j - 1]; if ((prev != '!') && (prev != '-')) {
                    continue;
                }
            }
            escaped = "&gt;";
            break;
        }
        default: {
            continue;
            break;
        }}

        if (i < j) {
            var (_, err) = w.WriteString(s.slice(i, j)); if (err != nil) {
                return err;
            }
        }
        {
            var (_, err) = w.WriteString(escaped); if (err != nil) {
                return err;
            }
        }
        i = j + 1;
    }

    if (i < len(s)) {
        var (_, err) = w.WriteString(s.slice(i)); if (err != nil) {
            return err;
        }
    }
    return default;
}

internal static @string escapeCommentString(@string s) {
    if (strings.IndexAny(s, "&>") == -1) {
        return s;
    }
    ref var buf = ref heap(new bytes.Buffer(), out var Ꮡbuf);
    escapeComment(new bytes_Bufferжwriter(Ꮡbuf), s);
    return Ꮡbuf.String();
}

internal static readonly @string escapedChars = "&'<>\"\r"u8;

internal static error escape(writer w, @string s) {
    nint i = strings.IndexAny(s, escapedChars);
    while (i != -1) {
        var (_, errΔ1) = w.WriteString(s.slice(0, i)); if (errΔ1 != nil) {
            return errΔ1;
        }
        @string esc = default;
        switch (s[i]) {
        case (byte)'&': {
            esc = "&amp;";
            break;
        }
        case (byte)'\'': {
            esc = "&#39;";
            break;
        }
        case (byte)'<': {
            esc = "&lt;";
            break;
        }
        case (byte)'>': {
            esc = "&gt;";
            break;
        }
        case (byte)'"': {
            esc = "&#34;";
            break;
        }
        case (byte)'\r': {
            esc = "&#13;";
            break;
        }
        default: {
            throw panic("html: unrecognized escape character");
            break;
        }}

        s = s.slice(i + 1);
        var (_, errΔ2) = w.WriteString(esc); if (errΔ2 != nil) {
            return errΔ2;
        }
        i = strings.IndexAny(s, escapedChars);
    }
    var (_, err) = w.WriteString(s);
    return err;
}

public static @string EscapeString(@string s) {
    if (strings.IndexAny(s, escapedChars) == -1) {
        return s;
    }
    ref var buf = ref heap(new bytes.Buffer(), out var Ꮡbuf);
    escape(new bytes_Bufferжwriter(Ꮡbuf), s);
    return Ꮡbuf.String();
}

public static @string UnescapeString(@string s) {
    foreach (var (_, c) in s) {
        if (c == '&') {
            return (@string)unescape(slice<byte>(s), false);
        }
    }
    return s;
}

} // end html_package
