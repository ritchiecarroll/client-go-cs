// Copyright 2016 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.text.unicode;

using utf8 = go.unicode.utf8_package;
using go.unicode;

partial class bidi_package {

partial struct Properties {
    internal uint8 entry;
    internal uint8 last;
}

internal static ж<bidiTrie> trie = newBidiTrie(0);

internal static Class Class⁔(/*this*/ Properties p) {
    Class c = (Class)(nuint)((uint8)(p.entry & 0x0F));
    if (c == Control) {
        c = controlByteToClass[(uint8)(p.last & 0xF)];
    }
    return c;
}

internal static bool IsBracket⁔(/*this*/ Properties p) { return (uint8)(p.entry & 0xF0) != 0; }

internal static bool IsOpeningBracket⁔(/*this*/ Properties p) { return (uint8)(p.entry & (uint8)openMask) != 0; }

internal static rune reverseBracket⁔(/*this*/ Properties p, rune r) {
    return xorMasks[(p.entry >> (int)(xorMaskShift))] ^ r;
}

[GoLazy] partial class lazyᴛcontrolByteToClass { internal static array<Class> controlByteToClass = new array<Class>(16){
    [0xD] = LRO,
    [0xE] = RLO,
    [0xA] = LRE,
    [0xB] = RLE,
    [0xC] = PDF,
    [0x6] = LRI,
    [0x7] = RLI,
    [0x8] = FSI,
    [0x9] = PDI
}; }

public static (Properties p, nint size) LookupRune(rune r) {
    array<byte> buf = new(4);
    nint n = utf8.EncodeRune(buf[..], r);
    return Lookup(buf.slice(0, n));
}

public static (Properties p, nint sz) Lookup(slice<byte> s) {
    var c0 = s[0];
    switch (ᐧ) {
    case {} when c0 is < 0x80: {
        return (new Properties(entry: bidiValues[c0]), 1);
    }
    case {} when c0 is < 0xC2: {
        return (new Properties(), 1);
    }
    case {} when c0 is < 0xE0: {
        if (len(s) < 2) {
            return (new Properties(), 0);
        }
        var i = bidiIndex[c0];
        var c1 = s[1];
        if (c1 < 0x80 || 0xC0 <= c1) {
            return (new Properties(), 1);
        }
        return (new Properties(entry: trie.lookupValue((uint32)i, c1)), 2);
    }
    case {} when c0 is < 0xF0: {
        if (len(s) < 3) {
            return (new Properties(), 0);
        }
        var i = bidiIndex[c0];
        var c1 = s[1];
        if (c1 < 0x80 || 0xC0 <= c1) {
            return (new Properties(), 1);
        }
        var o = ((uint32)i << 6) + (uint32)c1;
        i = bidiIndex[o];
        var c2 = s[2];
        if (c2 < 0x80 || 0xC0 <= c2) {
            return (new Properties(), 1);
        }
        return (new Properties(entry: trie.lookupValue((uint32)i, c2), last: c2), 3);
    }
    case {} when c0 is < 0xF8: {
        if (len(s) < 4) {
            return (new Properties(), 0);
        }
        var i = bidiIndex[c0];
        var c1 = s[1];
        if (c1 < 0x80 || 0xC0 <= c1) {
            return (new Properties(), 1);
        }
        var o = ((uint32)i << 6) + (uint32)c1;
        i = bidiIndex[o];
        var c2 = s[2];
        if (c2 < 0x80 || 0xC0 <= c2) {
            return (new Properties(), 1);
        }
        o = ((uint32)i << 6) + (uint32)c2;
        i = bidiIndex[o];
        var c3 = s[3];
        if (c3 < 0x80 || 0xC0 <= c3) {
            return (new Properties(), 1);
        }
        return (new Properties(entry: trie.lookupValue((uint32)i, c3)), 4);
    }}

    return (new Properties(), 1);
}

public static (Properties p, nint sz) LookupString(@string s) {
    var c0 = s[0];
    switch (ᐧ) {
    case {} when c0 is < 0x80: {
        return (new Properties(entry: bidiValues[c0]), 1);
    }
    case {} when c0 is < 0xC2: {
        return (new Properties(), 1);
    }
    case {} when c0 is < 0xE0: {
        if (len(s) < 2) {
            return (new Properties(), 0);
        }
        var i = bidiIndex[c0];
        var c1 = s[1];
        if (c1 < 0x80 || 0xC0 <= c1) {
            return (new Properties(), 1);
        }
        return (new Properties(entry: trie.lookupValue((uint32)i, c1)), 2);
    }
    case {} when c0 is < 0xF0: {
        if (len(s) < 3) {
            return (new Properties(), 0);
        }
        var i = bidiIndex[c0];
        var c1 = s[1];
        if (c1 < 0x80 || 0xC0 <= c1) {
            return (new Properties(), 1);
        }
        var o = ((uint32)i << 6) + (uint32)c1;
        i = bidiIndex[o];
        var c2 = s[2];
        if (c2 < 0x80 || 0xC0 <= c2) {
            return (new Properties(), 1);
        }
        return (new Properties(entry: trie.lookupValue((uint32)i, c2), last: c2), 3);
    }
    case {} when c0 is < 0xF8: {
        if (len(s) < 4) {
            return (new Properties(), 0);
        }
        var i = bidiIndex[c0];
        var c1 = s[1];
        if (c1 < 0x80 || 0xC0 <= c1) {
            return (new Properties(), 1);
        }
        var o = ((uint32)i << 6) + (uint32)c1;
        i = bidiIndex[o];
        var c2 = s[2];
        if (c2 < 0x80 || 0xC0 <= c2) {
            return (new Properties(), 1);
        }
        o = ((uint32)i << 6) + (uint32)c2;
        i = bidiIndex[o];
        var c3 = s[3];
        if (c3 < 0x80 || 0xC0 <= c3) {
            return (new Properties(), 1);
        }
        return (new Properties(entry: trie.lookupValue((uint32)i, c3)), 4);
    }}

    return (new Properties(), 1);
}

} // end bidi_package
