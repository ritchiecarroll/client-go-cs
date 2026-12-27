// Copyright 2016 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.text.secure;

using errors = errors_package;
using utf8 = go.unicode.utf8_package;
using transform = go.golang.org.x.text.transform_package;
using bidi = go.golang.org.x.text.unicode.bidi_package;
using go.golang.org.x.text;
using go.golang.org.x.text.unicode;
using go.unicode;

partial class bidirule_package {

public static error ErrInvalid = errors.New("bidirule: failed Bidi Rule");

partial struct ruleState /*num:uint8*/;

internal static ruleState ruleInitial => /* iota */ 0;
internal static ruleState ruleLTR => 1;
internal static ruleState ruleLTRFinal => 2;
internal static ruleState ruleRTL => 3;
internal static ruleState ruleRTLFinal => 4;
internal static ruleState ruleInvalid => 5;

partial struct ruleTransition {
    internal ruleState next;
    internal uint16 mask;
}

[GoLazy] partial class lazyᴛtransitions { internal static array<array<ruleTransition>> transitions = new golib.SparseArray<array<ruleTransition>>{
    [ruleInitial] = array<ruleTransition>([
        new(ruleLTRFinal, (uint16)(1 << (int)(bidi.L))),
        new(ruleRTLFinal, (uint16)(1 << (int)(bidi.R) | 1 << (int)(bidi.AL)))]),
    [ruleRTL] = array<ruleTransition>([
        new(ruleRTLFinal, (uint16)((UntypedInt)((UntypedInt)(1 << (int)(bidi.R) | 1 << (int)(bidi.AL)) | 1 << (int)(bidi.EN)) | 1 << (int)(bidi.AN))),

        new(ruleRTL, (uint16)((UntypedInt)((UntypedInt)((UntypedInt)((UntypedInt)(1 << (int)(bidi.ES) | 1 << (int)(bidi.CS)) | 1 << (int)(bidi.ET)) | 1 << (int)(bidi.ON)) | 1 << (int)(bidi.BN)) | 1 << (int)(bidi.NSM)))]),
    [ruleRTLFinal] = array<ruleTransition>([
        new(ruleRTLFinal, (uint16)((UntypedInt)((UntypedInt)((UntypedInt)(1 << (int)(bidi.R) | 1 << (int)(bidi.AL)) | 1 << (int)(bidi.EN)) | 1 << (int)(bidi.AN)) | 1 << (int)(bidi.NSM))),

        new(ruleRTL, (uint16)((UntypedInt)((UntypedInt)((UntypedInt)(1 << (int)(bidi.ES) | 1 << (int)(bidi.CS)) | 1 << (int)(bidi.ET)) | 1 << (int)(bidi.ON)) | 1 << (int)(bidi.BN)))]),
    [ruleLTR] = array<ruleTransition>([
        new(ruleLTRFinal, (uint16)(1 << (int)(bidi.L) | 1 << (int)(bidi.EN))),

        new(ruleLTR, (uint16)((UntypedInt)((UntypedInt)((UntypedInt)((UntypedInt)(1 << (int)(bidi.ES) | 1 << (int)(bidi.CS)) | 1 << (int)(bidi.ET)) | 1 << (int)(bidi.ON)) | 1 << (int)(bidi.BN)) | 1 << (int)(bidi.NSM)))]),
    [ruleLTRFinal] = array<ruleTransition>([
        new(ruleLTRFinal, (uint16)((UntypedInt)(1 << (int)(bidi.L) | 1 << (int)(bidi.EN)) | 1 << (int)(bidi.NSM))),

        new(ruleLTR, (uint16)((UntypedInt)((UntypedInt)((UntypedInt)(1 << (int)(bidi.ES) | 1 << (int)(bidi.CS)) | 1 << (int)(bidi.ET)) | 1 << (int)(bidi.ON)) | 1 << (int)(bidi.BN)))]),
    [ruleInvalid] = array<ruleTransition>([
        new(ruleInvalid, 0),
        new(ruleInvalid, 0)])
}.array(); }

internal const uint16 exclusiveRTL = /* uint16(1<<bidi.EN | 1<<bidi.AN) */ 36;

public static bidi.Direction Direction(slice<byte> b) {
    for (nint i = 0; i < len(b); ) {
        var (e, sz) = bidi.Lookup(b.slice(i));
        if (sz == 0) {
            i++;
        }
        bidi.Class c = e.Class();
        if (c == bidi.R || c == bidi.AL || c == bidi.AN) {
            return bidi.RightToLeft;
        }
        i += sz;
    }
    return bidi.LeftToRight;
}

public static bidi.Direction DirectionString(@string s) {
    for (nint i = 0; i < len(s); ) {
        var (e, sz) = bidi.LookupString(s.slice(i));
        if (sz == 0) {
            i++;
            continue;
        }
        bidi.Class c = e.Class();
        if (c == bidi.R || c == bidi.AL || c == bidi.AN) {
            return bidi.RightToLeft;
        }
        i += sz;
    }
    return bidi.LeftToRight;
}

public static bool Valid(slice<byte> b) {
    Transformer t = default;
    var (n, ok) = t.advance(b); if (!ok || n < len(b)) {
        return false;
    }
    return t.isFinal();
}

public static bool ValidString(@string s) {
    Transformer t = default;
    var (n, ok) = t.advanceString(s); if (!ok || n < len(s)) {
        return false;
    }
    return t.isFinal();
}

public static ж<Transformer> New() {
    return Ꮡ(new Transformer());
}

partial struct Transformer {
    internal ruleState state;
    internal bool hasRTL;
    internal uint16 seen;
}

internal static bool isRTL⁔(/*this*/ ref Transformer t) {
    const uint16 isRTL = /* 1<<bidi.R | 1<<bidi.AL | 1<<bidi.AN */ 8226;
    return (uint16)(t.seen & isRTL) != 0;
}

internal static void Reset⁔(/*this*/ ref Transformer t) { t = new Transformer(); }

internal static (nint nDst, nint nSrc, error err) Transform⁔(/*this*/ ref Transformer t, slice<byte> dst, slice<byte> src, bool atEOF) {
    error err = default;

    if (len(dst) < len(src)) {
        src = src.slice(0, len(dst));
        atEOF = false;
        err = transform.ErrShortDst;
    }
    var (n, err1) = t.Span(src, atEOF);
    copy(dst, src.slice(0, n));
    if (err == nil || err1 != nil && !AreEqual(err1, transform.ErrShortSrc)) {
        err = err1;
    }
    return (n, n, err);
}

internal static (nint n, error err) Span⁔(/*this*/ ref Transformer t, slice<byte> src, bool atEOF) {
    nint n = default;
    error err = default;

    if (t.state == ruleInvalid && t.isRTL()) {
        return (0, ErrInvalid);
    }
    (n, var ok) = t.advance(src);
    switch (ᐧ) {
    case {} when !ok: {
        err = ErrInvalid;
        break;
    }
    case {} when n < len(src): {
        if (!atEOF) {
            err = transform.ErrShortSrc;
            break;
        }
        err = ErrInvalid;
        break;
    }
    case {} when !t.isFinal(): {
        err = ErrInvalid;
        break;
    }}

    return (n, err);
}

internal static array<bidi.Properties> asciiTable = new(128);

internal static void init() {
    foreach (var i in range(len(asciiTable))) {
        var (p, _) = bidi.LookupRune((rune)i);
        asciiTable[i] = p;
    }
}

internal static (nint n, bool ok) advance⁔(/*this*/ ref Transformer t, slice<byte> s) {
    nint n = default;

    bidi.Properties e = default;
    nint sz = default;
    while (n < len(s)) {
        if (s[n] < utf8.RuneSelf) {
            (e, sz) = (asciiTable[s[n]], 1);
        } else {
            (e, sz) = bidi.Lookup(s.slice(n));
            if (sz <= 1) {
                if (sz == 1) {
                    return (n, false);
                }
                return (n, true);
            }
        }
        var c = (uint16)(((uint16)1).Lsh(e.Class()));
        t.seen |= (uint16)(c);
        if ((uint16)(t.seen & exclusiveRTL) == exclusiveRTL) {
            t.state = ruleInvalid;
            return (n, false);
        }
        var tr = transitions[t.state].Clone();
        switch (ᐧ) {
        case {} when (uint16)(tr[0].mask & c) != 0: {
            t.state = tr[0].next;
            break;
        }
        case {} when (uint16)(tr[1].mask & c) != 0: {
            t.state = tr[1].next;
            break;
        }
        default: {
            t.state = ruleInvalid;
            if (t.isRTL()) {
                return (n, false);
            }
            break;
        }}

        n += sz;
    }
    return (n, true);
}

internal static (nint n, bool ok) advanceString⁔(/*this*/ ref Transformer t, @string s) {
    nint n = default;

    bidi.Properties e = default;
    nint sz = default;
    while (n < len(s)) {
        if (s[n] < utf8.RuneSelf) {
            (e, sz) = (asciiTable[s[n]], 1);
        } else {
            (e, sz) = bidi.LookupString(s.slice(n));
            if (sz <= 1) {
                if (sz == 1) {
                    return (n, false);
                }
                return (n, true);
            }
        }
        var c = (uint16)(((uint16)1).Lsh(e.Class()));
        t.seen |= (uint16)(c);
        if ((uint16)(t.seen & exclusiveRTL) == exclusiveRTL) {
            t.state = ruleInvalid;
            return (n, false);
        }
        var tr = transitions[t.state].Clone();
        switch (ᐧ) {
        case {} when (uint16)(tr[0].mask & c) != 0: {
            t.state = tr[0].next;
            break;
        }
        case {} when (uint16)(tr[1].mask & c) != 0: {
            t.state = tr[1].next;
            break;
        }
        default: {
            t.state = ruleInvalid;
            if (t.isRTL()) {
                return (n, false);
            }
            break;
        }}

        n += sz;
    }
    return (n, true);
}

internal static bool isFinal⁔(/*this*/ ref Transformer t) {
    return t.state == ruleLTRFinal || t.state == ruleRTLFinal || t.state == ruleInitial;
}

} // end bidirule_package
