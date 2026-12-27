// Copyright 2016 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net.http;

using net = net_package;
using strings = strings_package;
using utf8 = unicode.utf8_package;
using idna = go.golang.org.x.net.idna_package;
using go.golang.org.x.net;
using unicode;

partial class httpguts_package {

[GoLazy] partial class lazyᴛisTokenTable { internal static array<bool> isTokenTable = new array<bool>(256){
    ['!'] = true,
    ['#'] = true,
    ['$'] = true,
    ['%'] = true,
    ['&'] = true,
    ['\''] = true,
    ['*'] = true,
    ['+'] = true,
    ['-'] = true,
    ['.'] = true,
    ['0'] = true,
    ['1'] = true,
    ['2'] = true,
    ['3'] = true,
    ['4'] = true,
    ['5'] = true,
    ['6'] = true,
    ['7'] = true,
    ['8'] = true,
    ['9'] = true,
    ['A'] = true,
    ['B'] = true,
    ['C'] = true,
    ['D'] = true,
    ['E'] = true,
    ['F'] = true,
    ['G'] = true,
    ['H'] = true,
    ['I'] = true,
    ['J'] = true,
    ['K'] = true,
    ['L'] = true,
    ['M'] = true,
    ['N'] = true,
    ['O'] = true,
    ['P'] = true,
    ['Q'] = true,
    ['R'] = true,
    ['S'] = true,
    ['T'] = true,
    ['U'] = true,
    ['W'] = true,
    ['V'] = true,
    ['X'] = true,
    ['Y'] = true,
    ['Z'] = true,
    ['^'] = true,
    ['_'] = true,
    ['`'] = true,
    ['a'] = true,
    ['b'] = true,
    ['c'] = true,
    ['d'] = true,
    ['e'] = true,
    ['f'] = true,
    ['g'] = true,
    ['h'] = true,
    ['i'] = true,
    ['j'] = true,
    ['k'] = true,
    ['l'] = true,
    ['m'] = true,
    ['n'] = true,
    ['o'] = true,
    ['p'] = true,
    ['q'] = true,
    ['r'] = true,
    ['s'] = true,
    ['t'] = true,
    ['u'] = true,
    ['v'] = true,
    ['w'] = true,
    ['x'] = true,
    ['y'] = true,
    ['z'] = true,
    ['|'] = true,
    ['~'] = true
}; }

public static bool IsTokenRune(rune r) {
    return r < utf8.RuneSelf && isTokenTable[(byte)r];
}

public static bool HeaderValuesContainsToken(slice<@string> values, @string token) {
    foreach (var (_, v) in range(values)) {
        if (headerValueContainsToken(v, token)) {
            return true;
        }
    }
    return false;
}

internal static bool isOWS(byte b) { return b == ' ' || b == '\t'; }

internal static @string trimOWS(@string x) {
    while (len(x) > 0 && isOWS(x[0])) {
        x = x[1..];
    }
    while (len(x) > 0 && isOWS(x[len(x) - 1])) {
        x = x.slice(0, len(x) - 1);
    }
    return x;
}

internal static bool headerValueContainsToken(@string v, @string token) {
    for (nint comma = strings.IndexByte(v, (byte)','); comma != -1; comma = strings.IndexByte(v, (byte)',')) {
        if (tokenEqual(trimOWS(v.slice(0, comma)), token)) {
            return true;
        }
        v = v.slice(comma + 1);
    }
    return tokenEqual(trimOWS(v), token);
}

internal static byte lowerASCII(byte b) {
    if ('A' <= b && b <= 'Z') {
        return (byte)(b + ((rune)'a' - (rune)'A'));
    }
    return b;
}

internal static bool tokenEqual(@string t1, @string t2) {
    if (len(t1) != len(t2)) {
        return false;
    }
    foreach (var (i, b) in t1) {
        if (b >= utf8.RuneSelf) {
            return false;
        }
        if (lowerASCII((byte)b) != lowerASCII(t2[i])) {
            return false;
        }
    }
    return true;
}

internal static bool isLWS(byte b) { return b == ' ' || b == '\t'; }

internal static bool isCTL(byte b) {
    const byte del = 0x7f;
    return b < ' ' || b == del;
}

public static bool ValidHeaderFieldName(@string v) {
    if (len(v) == 0) {
        return false;
    }
    for (nint i = 0; i < len(v); i++) {
        if (!isTokenTable[v[i]]) {
            return false;
        }
    }
    return true;
}

public static bool ValidHostHeader(@string h) {
    for (nint i = 0; i < len(h); i++) {
        if (!validHostByte[h[i]]) {
            return false;
        }
    }
    return true;
}

[GoLazy] partial class lazyᴛvalidHostByte { internal static array<bool> validHostByte = new array<bool>(256){
    ['0'] = true, ['1'] = true, ['2'] = true, ['3'] = true, ['4'] = true, ['5'] = true, ['6'] = true, ['7'] = true,
    ['8'] = true, ['9'] = true,

    ['a'] = true, ['b'] = true, ['c'] = true, ['d'] = true, ['e'] = true, ['f'] = true, ['g'] = true, ['h'] = true,
    ['i'] = true, ['j'] = true, ['k'] = true, ['l'] = true, ['m'] = true, ['n'] = true, ['o'] = true, ['p'] = true,
    ['q'] = true, ['r'] = true, ['s'] = true, ['t'] = true, ['u'] = true, ['v'] = true, ['w'] = true, ['x'] = true,
    ['y'] = true, ['z'] = true,

    ['A'] = true, ['B'] = true, ['C'] = true, ['D'] = true, ['E'] = true, ['F'] = true, ['G'] = true, ['H'] = true,
    ['I'] = true, ['J'] = true, ['K'] = true, ['L'] = true, ['M'] = true, ['N'] = true, ['O'] = true, ['P'] = true,
    ['Q'] = true, ['R'] = true, ['S'] = true, ['T'] = true, ['U'] = true, ['V'] = true, ['W'] = true, ['X'] = true,
    ['Y'] = true, ['Z'] = true,

    ['!'] = true,
    ['$'] = true,
    ['%'] = true,
    ['&'] = true,
    ['('] = true,
    [')'] = true,
    ['*'] = true,
    ['+'] = true,
    [','] = true,
    ['-'] = true,
    ['.'] = true,
    [':'] = true,
    [';'] = true,
    ['='] = true,
    ['['] = true,
    ['\''] = true,
    [']'] = true,
    ['_'] = true,
    ['~'] = true
}; }

public static bool ValidHeaderFieldValue(@string v) {
    for (nint i = 0; i < len(v); i++) {
        var b = v[i];
        if (isCTL(b) && !isLWS(b)) {
            return false;
        }
    }
    return true;
}

internal static bool isASCII(@string s) {
    for (nint i = 0; i < len(s); i++) {
        if (s[i] >= utf8.RuneSelf) {
            return false;
        }
    }
    return true;
}

public static (@string, error) PunycodeHostPort(@string v) {
    if (isASCII(v)) {
        return (v, default);
    }

    var (host, port, err) = net.SplitHostPort(v);
    if (err != nil) {
        host = v;
        port = "";
    }
    (host, err) = idna.ToASCII(host);
    if (err != nil) {
        return ("", err);
    }
    if (port == ""u8) {
        return (host, default);
    }
    return (net.JoinHostPort(host, port), default);
}

} // end httpguts_package
