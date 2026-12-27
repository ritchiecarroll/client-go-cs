// Copyright 2025 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net.@internal;

using slices = slices_package;
using strconv = strconv_package;
using strings = strings_package;
using time = time_package;
using utf8 = unicode.utf8_package;
using unicode;

partial class httpsfv_package {

internal static bool isLCAlpha(byte b) {
    return (b >= 'a' && b <= 'z');
}

internal static bool isAlpha(byte b) {
    return isLCAlpha(b) || (b >= 'A' && b <= 'Z');
}

internal static bool isDigit(byte b) {
    return b >= '0' && b <= '9';
}

internal static bool isVChar(byte b) {
    return b >= 0x21 && b <= 0x7e;
}

internal static bool isSP(byte b) {
    return b == 0x20;
}

internal static bool isTChar(byte b) {
    if (isAlpha(b) || isDigit(b)) {
        return true;
    }
    return slices.Contains(slice<byte>([(byte)'!', (byte)'#', (byte)'$', (byte)'%', (byte)'&', (byte)'\'', (byte)'*', (byte)'+', (byte)'-', (byte)'.', (byte)'^', (byte)'_', (byte)'`', (byte)'|', (byte)'~']), b);
}

internal static nint countLeftWhitespace(@string s) {
    nint i = 0;
    foreach (var (_, ch) in range(slice<byte>(s))) {
        if (ch != ' ' && ch != '\t') {
            break;
        }
        i++;
    }
    return i;
}

internal static (byte ch, bool ok) decOctetHex(byte ch1, byte ch2) {
    bool ok = default;

    [GoFunc("decOctetHex.func1")] (byte @out, bool ok) decBase16(byte @in) {
        if (!isDigit(@in) && !(@in >= 'a' && @in <= 'f')) {
            return (0, false);
        }
        if (isDigit(@in)) {
            return ((byte)(@in - '0'), true);
        }
        return ((byte)(@in - 'a' + 10), true);
    }

    (ch1, ok) = decBase16(ch1); if (!ok) {
        return (0, ok);
    }
    (ch2, ok) = decBase16(ch2); if (!ok) {
        return (0, ok);
    }
    return ((byte)((byte)(ch1 << 4) | ch2), true);
}

public static bool /*ok*/ ParseList(@string s, Action<@string, @string> f) {
    bool ok = default;

    while (len(s) != 0) {
        @string member = default, param = default;
        if (len(s) != 0 && s[0] == '(') {
            (member, s, ok) = consumeBareInnerList(s, default); if (!ok) {
                return ok;
            }
        } else {
            (member, s, ok) = consumeBareItem(s); if (!ok) {
                return ok;
            }
        }
        (param, s, ok) = consumeParameter(s, default); if (!ok) {
            return ok;
        }
        if (f != nil) {
            f(member, param);
        }

        s = s.slice(countLeftWhitespace(s));
        if (len(s) == 0) {
            break;
        }
        if (s[0] != ',') {
            return false;
        }
        s = s[1..];
        s = s.slice(countLeftWhitespace(s));
        if (len(s) == 0) {
            return false;
        }
    }
    return true;
}

internal static (@string consumed, @string rest, bool ok) consumeBareInnerList(@string s, Action<@string, @string> f) {
    @string rest = default;
    bool ok = default;

    if (len(s) == 0 || s[0] != '(') {
        return ("", s, false);
    }
    rest = s[1..];
    while (len(rest) != 0) {
        @string bareItem = default, param = default;
        rest = rest.slice(countLeftWhitespace(rest));
        if (len(rest) != 0 && rest[0] == ')') {
            rest = rest[1..];
            break;
        }
        (bareItem, rest, ok) = consumeBareItem(rest); if (!ok) {
            return ("", s, ok);
        }
        (param, rest, ok) = consumeParameter(rest, default); if (!ok) {
            return ("", s, ok);
        }
        if (len(rest) == 0 || (rest[0] != ')' && !isSP(rest[0]))) {
            return ("", s, false);
        }
        if (f != nil) {
            f(bareItem, param);
        }
    }
    return (s.slice(0, len(s) - len(rest)), rest, true);
}

public static bool /*ok*/ ParseBareInnerList(@string s, Action<@string, @string> f) {
    bool ok = default;

    (_, var rest, ok) = consumeBareInnerList(s, f);
    return rest == ""u8 && ok;
}

internal static partial (@string consumed, @string rest, bool ok) consumeItem(@string s, Action<@string, @string> f) {
    @string rest = default;
    bool ok = default;

    @string bareItem = default, param = default;
    (bareItem, rest, ok) = consumeBareItem(s); if (!ok) {
        return ("", s, ok);
    }
    (param, rest, ok) = consumeParameter(rest, default); if (!ok) {
        return ("", s, ok);
    }
    if (f != nil) {
        f(bareItem, param);
    }
    return (s.slice(0, len(s) - len(rest)), rest, true);
}

public static bool /*ok*/ ParseItem(@string s, Action<@string, @string> f) {
    bool ok = default;

    (_, var rest, ok) = consumeItem(s, f);
    return rest == ""u8 && ok;
}

public static bool /*ok*/ ParseDictionary(@string s, Action<@string, @string, @string> f) {
    bool ok = default;

    while (len(s) != 0) {
        @string key = default, val = default, param = default;
        val = "?1";
        (key, s, ok) = consumeKey(s); if (!ok) {
            return ok;
        }
        if (len(s) != 0 && s[0] == '=') {
            s = s[1..];
            if (len(s) != 0 && s[0] == '(') {
                (val, s, ok) = consumeBareInnerList(s, default); if (!ok) {
                    return ok;
                }
            } else {
                (val, s, ok) = consumeBareItem(s); if (!ok) {
                    return ok;
                }
            }
        }
        (param, s, ok) = consumeParameter(s, default); if (!ok) {
            return ok;
        }
        if (f != nil) {
            f(key, val, param);
        }
        s = s.slice(countLeftWhitespace(s));
        if (len(s) == 0) {
            break;
        }
        if (s[0] == ',') {
            s = s[1..];
        }
        s = s.slice(countLeftWhitespace(s));
        if (len(s) == 0) {
            return false;
        }
    }
    return true;
}

internal static (@string consumed, @string rest, bool ok) consumeParameter(@string s, Action<@string, @string> f) {
    @string rest = default;
    bool ok = default;

    rest = s;
    while (len(rest) != 0) {
        @string key = default, val = default;
        val = "?1";
        if (rest[0] != ';') {
            break;
        }
        rest = rest[1..];
        rest = rest.slice(countLeftWhitespace(rest));
        (key, rest, ok) = consumeKey(rest);
        if (!ok) {
            return ("", s, ok);
        }
        if (len(rest) != 0 && rest[0] == '=') {
            rest = rest[1..];
            (val, rest, ok) = consumeBareItem(rest);
            if (!ok) {
                return ("", s, ok);
            }
        }
        if (f != nil) {
            f(key, val);
        }
    }
    return (s.slice(0, len(s) - len(rest)), rest, true);
}

public static bool /*ok*/ ParseParameter(@string s, Action<@string, @string> f) {
    bool ok = default;

    (_, var rest, ok) = consumeParameter(s, f);
    return rest == ""u8 && ok;
}

internal static (@string consumed, @string rest, bool ok) consumeKey(@string s) {
    if (len(s) == 0 || (!isLCAlpha(s[0]) && s[0] != '*')) {
        return ("", s, false);
    }
    nint i = 0;
    foreach (var (_, ch) in range(slice<byte>(s))) {
        if (!isLCAlpha(ch) && !isDigit(ch) && !slices.Contains(slice<byte>("_-.*"u8), ch)) {
            break;
        }
        i++;
    }
    return (s.slice(0, i), s.slice(i), true);
}

internal static (@string consumed, @string rest, bool ok) consumeIntegerOrDecimal(@string s) {
    nint i = default, signOffset = default, periodIndex = default;
    bool isDecimal = default;
    if (i < len(s) && s[i] == '-') {
        i++;
        signOffset++;
    }
    if (i >= len(s)) {
        return ("", s, false);
    }
    if (!isDigit(s[i])) {
        return ("", s, false);
    }
    while (i < len(s)) {
        var ch = s[i];
        if (isDigit(ch)) {
            i++;
            continue;
        }
        if (!isDecimal && ch == '.') {
            if (i - signOffset > 12) {
                return ("", s, false);
            }
            periodIndex = i;
            isDecimal = true;
            i++;
            continue;
        }
        break;
    }
    if (!isDecimal && i - signOffset > 15) {
        return ("", s, false);
    }
    if (isDecimal) {
        if (i - signOffset > 16) {
            return ("", s, false);
        }
        if (s[i - 1] == '.') {
            return ("", s, false);
        }
        if (i - periodIndex - 1 > 3) {
            return ("", s, false);
        }
    }
    return (s.slice(0, i), s.slice(i), true);
}

public static (int64 parsed, bool ok) ParseInteger(@string s) {
    var (_, rest, okΔ1) = consumeIntegerOrDecimal(s); if (!okΔ1 || rest != ""u8) {
        return (0, false);
    }
    var (n, err) = strconv.ParseInt(s, 10, 64); if (err == nil) {
        return (n, true);
    }
    return (0, false);
}

public static (float64 parsed, bool ok) ParseDecimal(@string s) {
    var (_, rest, okΔ1) = consumeIntegerOrDecimal(s); if (!okΔ1 || rest != ""u8) {
        return (0D, false);
    }
    if (!strings.Contains(s, ".")) {
        return (0D, false);
    }
    var (n, err) = strconv.ParseFloat(s, 64); if (err == nil) {
        return (n, true);
    }
    return (0D, false);
}

internal static (@string consumed, @string rest, bool ok) consumeString(@string s) {
    if (len(s) == 0 || s[0] != '"') {
        return ("", s, false);
    }
    for (nint i = 1; i < len(s); i++) {
        var ch = s[i];
        switch (ch) {
        case (byte)'\\': {
            if (i + 1 >= len(s)) {
                return ("", s, false);
            }
            i++;
            ch = s[i]; if (ch != '"' && ch != '\\') {
                return ("", s, false);
            }
            break;
        }
        case (byte)'"': {
            return (s.slice(0, i + 1), s.slice(i + 1), true);
        }
        default: {
            if (!isVChar(ch) && !isSP(ch)) {
                return ("", s, false);
            }
            break;
        }}

    }
    return ("", s, false);
}

public static (@string parsed, bool ok) ParseString(@string s) {
    var (_, rest, okΔ1) = consumeString(s); if (!okΔ1 || rest != ""u8) {
        return ("", false);
    }
    return (s.slice(1, len(s) - 1), true);
}

internal static (@string consumed, @string rest, bool ok) consumeToken(@string s) {
    if (len(s) == 0 || (!isAlpha(s[0]) && s[0] != '*')) {
        return ("", s, false);
    }
    nint i = 0;
    foreach (var (_, ch) in range(slice<byte>(s))) {
        if (!isTChar(ch) && !slices.Contains(slice<byte>(":/"u8), ch)) {
            break;
        }
        i++;
    }
    return (s.slice(0, i), s.slice(i), true);
}

public static (@string parsed, bool ok) ParseToken(@string s) {
    var (_, rest, okΔ1) = consumeToken(s); if (!okΔ1 || rest != ""u8) {
        return ("", false);
    }
    return (s, true);
}

internal static (@string consumed, @string rest, bool ok) consumeByteSequence(@string s) {
    if (len(s) == 0 || s[0] != ':') {
        return ("", s, false);
    }
    for (nint i = 1; i < len(s); i++) {
        {
            var ch = s[i]; if (ch == ':') {
                return (s.slice(0, i + 1), s.slice(i + 1), true);
            }
        }
        {
            var ch = s[i]; if (!isAlpha(ch) && !isDigit(ch) && !slices.Contains(slice<byte>("+/="u8), ch)) {
                return ("", s, false);
            }
        }
    }
    return ("", s, false);
}

public static (slice<byte> parsed, bool ok) ParseByteSequence(@string s) {
    var (_, rest, okΔ1) = consumeByteSequence(s); if (!okΔ1 || rest != ""u8) {
        return (default, false);
    }
    return (slice<byte>(s.slice(1, len(s) - 1)), true);
}

internal static (@string consumed, @string rest, bool ok) consumeBoolean(@string s) {
    if (len(s) >= 2 && (s[..2] == "?0" || s[..2] == "?1")) {
        return (s[..2], s[2..], true);
    }
    return ("", s, false);
}

public static (bool parsed, bool ok) ParseBoolean(@string s) {
    var (_, rest, okΔ1) = consumeBoolean(s); if (!okΔ1 || rest != ""u8) {
        return (false, false);
    }
    return (s == "?1"u8, true);
}

internal static (@string consumed, @string rest, bool ok) consumeDate(@string s) {
    @string consumed = default;
    @string rest = default;
    bool ok = default;

    if (len(s) == 0 || s[0] != '@') {
        return ("", s, false);
    }
    (_, rest, ok) = consumeIntegerOrDecimal(s[1..]); if (!ok) {
        return ("", s, ok);
    }
    consumed = s.slice(0, len(s) - len(rest));
    if (slices.Contains(slice<byte>(consumed), (byte)((rune)'.'))) {
        return ("", s, false);
    }
    return (consumed, rest, ok);
}

public static (time.Time parsed, bool ok) ParseDate(@string s) {
    var (_, rest, okΔ1) = consumeDate(s); if (!okΔ1 || rest != ""u8) {
        return (new time.Time(), false);
    }
    var (n, okΔ2) = ParseInteger(s[1..]); if (!okΔ2) {
        return (new time.Time(), false);
    } else {
        return (time.Unix(n, 0), true);
    }
}

internal static (@string consumed, @string rest, bool ok) consumeDisplayString(@string s) {
    bool ok = default;

    ref var lastRune = ref heap(new array<byte>(4), out var ᏑlastRune);
    nint runeLen = default;
    [GoFunc("consumeDisplayString.func1")] bool isPartOfValidRune(byte ch) {
        ᏑlastRune.Value[runeLen] = ch;
        runeLen++;
        if (utf8.FullRune(ᏑlastRune.Value.slice(0, runeLen))) {
            var (r, sΔ1) = utf8.DecodeRune(ᏑlastRune.Value.slice(0, runeLen));
            if (r == utf8.RuneError) {
                return false;
            }
            copy(ᏑlastRune.Value[..], ᏑlastRune.Value.slice(sΔ1, runeLen));
            runeLen -= sΔ1;
            return true;
        }
        return runeLen <= 4;
    }

    if (len(s) <= 1 || s[..2] != @"%""") {
        return ("", s, false);
    }
    nint i = 2;
    while (i < len(s)) {
        var ch = s[i];
        if (!isVChar(ch) && !isSP(ch)) {
            return ("", s, false);
        }
        switch (ch) {
        case (byte)'"': {
            if (runeLen > 0) {
                return ("", s, false);
            }
            return (s.slice(0, i + 1), s.slice(i + 1), true);
        }
        case (byte)'%': {
            if (i + 2 >= len(s)) {
                return ("", s, false);
            }
            (ch, ok) = decOctetHex(s[i + 1], s[i + 2]); if (!ok) {
                return ("", s, ok);
            }
            ok = isPartOfValidRune(ch); if (!ok) {
                return ("", s, ok);
            }
            i += 3;
            break;
        }
        default: {
            ok = isPartOfValidRune(ch); if (!ok) {
                return ("", s, ok);
            }
            i++;
            break;
        }}

    }
    return ("", s, false);
}

public static (@string parsed, bool ok) ParseDisplayString(@string s) {
    var (_, rest, okΔ1) = consumeDisplayString(s); if (!okΔ1 || rest != ""u8) {
        return ("", false);
    }
    s = s.slice(2, len(s) - 1);
    ref var b = ref heap(new strings.Builder(), out var Ꮡb);
    for (nint i = 0; i < len(s); ) {
        if (s[i] == '%') {
            var (decoded, _) = decOctetHex(s[i + 1], s[i + 2]);
            Ꮡb.WriteByte(decoded);
            i += 3;
            continue;
        }
        Ꮡb.WriteByte(s[i]);
        i++;
    }
    return (b.String(), true);
}

internal static (@string consumed, @string rest, bool ok) consumeBareItem(@string s) {
    if (len(s) == 0) {
        return ("", s, false);
    }
    var ch = s[0];
    switch (ᐧ) {
    case {} when ch == (byte)'-' || isDigit(ch): {
        return consumeIntegerOrDecimal(s);
    }
    case {} when ch is (byte)'"': {
        return consumeString(s);
    }
    case {} when ch == (byte)'*' || isAlpha(ch): {
        return consumeToken(s);
    }
    case {} when ch is (byte)':': {
        return consumeByteSequence(s);
    }
    case {} when ch is (byte)'?': {
        return consumeBoolean(s);
    }
    case {} when ch is (byte)'@': {
        return consumeDate(s);
    }
    case {} when ch is (byte)'%': {
        return consumeDisplayString(s);
    }
    default: {
        return ("", s, false);
    }}

}

} // end httpsfv_package
