// Copyright 2012 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net.html;

partial class atom_package {

partial struct Atom /*num:uint32*/;

internal static @string String⁔(/*this*/ Atom a) {
    var start = (uint32)(a >> 8);
    var n = (uint32)((Atom)(a & 0xff));
    if (start + n > (uint32)len(atomText)) {
        return "";
    }
    return atomText.slice((nint)(start), (nint)(start + n));
}

internal static @string string⁔(/*this*/ Atom a) {
    return atomText.slice((nint)(a >> 8), (nint)((a >> 8) + (Atom)(a & 0xff)));
}

internal static uint32 fnv(uint32 h, slice<byte> s) {
    foreach (var i in range(len(s))) {
        h ^= (uint32)((uint32)s[i]);
        h *= 16777619;
    }
    return h;
}

internal static bool match(@string s, slice<byte> t) {
    foreach (var (i, c) in range(t)) {
        if (s[i] != c) {
            return false;
        }
    }
    return true;
}

public static Atom Lookup(slice<byte> s) {
    if (len(s) == 0 || len(s) > maxAtomLen) {
        return 0;
    }
    var h = fnv(hash0, s);
    {
        var a = table[(h & (uint32)(len(table) - 1))]; if ((nint)((Atom)(a & 0xff)) == len(s) && match(a.@string(), s)) {
            return a;
        }
    }
    {
        var a = table[((h >> 16) & (uint32)(len(table) - 1))]; if ((nint)((Atom)(a & 0xff)) == len(s) && match(a.@string(), s)) {
            return a;
        }
    }
    return 0;
}

public static @string String(slice<byte> s) {
    var a = Lookup(s); if (a != 0) {
        return a.String();
    }
    return (@string)s;
}

} // end atom_package
