// Copyright 2011 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.text.unicode;

using utf8 = go.unicode.utf8_package;
using go.unicode;

partial class norm_package {

internal static UntypedInt maxNonStarters => 30;
internal static UntypedInt maxBufferSize => /* maxNonStarters + 2 */ 32;
internal static UntypedInt maxNFCExpansion => 3;
internal static UntypedInt maxNFKCExpansion => 18;
internal static UntypedInt maxByteBufferSize => /* utf8.UTFMax * maxBufferSize */ 128;

partial struct ssState /*num:nint*/;

internal static ssState ssSuccess => /* iota */ 0;
internal static ssState ssStarter => 1;
internal static ssState ssOverflow => 2;

partial struct streamSafe /*num:uint8*/;

internal static void first⁔(/*this*/ ref streamSafe ss, Properties p) {
    ss = (streamSafe)p.nTrailingNonStarters();
}

internal static ssState next⁔(/*this*/ ref streamSafe ss, Properties p) {
    if (ss > maxNonStarters) {
        throw panic("streamSafe was not reset");
    }
    var n = p.nLeadingNonStarters();
    ss += ((streamSafe)n); if (ss > maxNonStarters) {
        ss = 0;
        return ssOverflow;
    }
    if (n == 0) {
        ss = (streamSafe)p.nTrailingNonStarters();
        return ssStarter;
    }
    return ssSuccess;
}

internal static ssState backwards⁔(/*this*/ ref streamSafe ss, Properties p) {
    if (ss > maxNonStarters) {
        throw panic("streamSafe was not reset");
    }
    var evalᴛ1 = p.nTrailingNonStarters();
    var c = (streamSafe)(ss + ((streamSafe)evalᴛ1));
    if (c > maxNonStarters) {
        return ssOverflow;
    }
    ss = c;
    if (p.nLeadingNonStarters() == 0) {
        return ssStarter;
    }
    return ssSuccess;
}

internal static bool isMax⁔(/*this*/ streamSafe ss) {
    return ss == maxNonStarters;
}

public static readonly @string GraphemeJoiner = "\u034F"u8;

partial struct reorderBuffer {
    internal array<Properties> rune = new(maxBufferSize);
    internal array<byte> @byte = new(maxByteBufferSize);
    internal uint8 nbyte;
    internal streamSafe ss;
    internal nint nrune;
    internal formInfo f;
    internal input src;
    internal nint nsrc;
    internal input tmpBytes;
    internal slice<byte> @out;
    internal Func<ж<reorderBuffer>, bool> flushF;
}

internal static void init⁔(/*this*/ ref reorderBuffer rb, Form f, slice<byte> src) {
    rb.f = formTable[f].Value;
    rb.src.setBytes(src);
    rb.nsrc = len(src);
    rb.ss = 0;
}

internal static void initString⁔(/*this*/ ref reorderBuffer rb, Form f, @string src) {
    rb.f = formTable[f].Value;
    rb.src.setString(src);
    rb.nsrc = len(src);
    rb.ss = 0;
}

internal static void setFlusher⁔(/*this*/ ref reorderBuffer rb, slice<byte> @out, Func<ж<reorderBuffer>, bool> f) {
    rb.@out = @out;
    rb.flushF = f;
}

internal static void reset⁔(/*this*/ ref reorderBuffer rb) {
    rb.nrune = 0;
    rb.nbyte = 0;
}

internal static partial bool doFlush⁔(/*this*/ ж<reorderBuffer> Ꮡrb) {
    ref var rb = ref Ꮡrb.DerefOrNull();

    if (rb.f.composing) {
        rb.compose();
    }
    var res = rb.flushF(Ꮡrb);
    rb.reset();
    return res;
}

internal static bool appendFlush(ж<reorderBuffer> Ꮡrb) {
    ref var rb = ref Ꮡrb.DerefOrNull();

    for (nint i = 0; i < rb.nrune; i++) {
        var start = rb.rune[i].pos;
        var end = (uint8)(start + rb.rune[i].size);
        rb.@out = appendꓸꓸꓸ(rb.@out, rb.@byte.slice(start, end));
    }
    return true;
}

internal static slice<byte> flush⁔(/*this*/ ref reorderBuffer rb, slice<byte> @out) {
    for (nint i = 0; i < rb.nrune; i++) {
        var start = rb.rune[i].pos;
        var end = (uint8)(start + rb.rune[i].size);
        @out = appendꓸꓸꓸ(@out, rb.@byte.slice(start, end));
    }
    rb.reset();
    return @out;
}

internal static nint flushCopy⁔(/*this*/ ref reorderBuffer rb, slice<byte> buf) {
    nint p = 0;
    for (nint i = 0; i < rb.nrune; i++) {
        var runep = rb.rune[i];
        p += copy(buf.slice(p), rb.@byte.slice(runep.pos, (uint8)(runep.pos + runep.size)));
    }
    rb.reset();
    return p;
}

internal static void insertOrdered⁔(/*this*/ ref reorderBuffer rb, Properties info) {
    nint n = rb.nrune;
    var b = rb.rune[..];
    var cc = info.ccc;
    if (cc > 0) {
        for (; n > 0; n--) {
            if (b[n - 1].ccc <= cc) {
                break;
            }
            b[n] = b[n - 1];
        }
    }
    rb.nrune += 1;
    var pos = (uint8)rb.nbyte;
    rb.nbyte += utf8.UTFMax;
    info.pos = pos;
    b[n] = info;
}

partial struct insertErr /*num:nint*/;

internal static insertErr iSuccess => /* -iota */ 0;
internal static insertErr iShortDst => -1;
internal static insertErr iShortSrc => -2;

internal static insertErr insertFlush⁔(/*this*/ ж<reorderBuffer> Ꮡrb, input src, nint i, Properties info) {
    ref var rb = ref Ꮡrb.DerefOrNull();

    var rune = src.hangul(i); if (rune != 0) {
        rb.decomposeHangul(rune);
        return iSuccess;
    }
    if (info.hasDecomposition()) {
        return Ꮡrb.insertDecomposed(info.Decomposition());
    }
    rb.insertSingle(src, i, info);
    return iSuccess;
}

internal static void insertUnsafe⁔(/*this*/ ж<reorderBuffer> Ꮡrb, input src, nint i, Properties info) {
    ref var rb = ref Ꮡrb.DerefOrNull();

    var rune = src.hangul(i); if (rune != 0) {
        rb.decomposeHangul(rune);
    }
    if (info.hasDecomposition()) {
        Ꮡrb.insertDecomposed(info.Decomposition());
    } else {
        rb.insertSingle(src, i, info);
    }
}

internal static insertErr insertDecomposed⁔(/*this*/ ж<reorderBuffer> Ꮡrb, slice<byte> dcomp) {
    ref var rb = ref Ꮡrb.DerefOrNull();

    rb.tmpBytes.setBytes(dcomp);
    for (nint i = 0; i < len(dcomp); ) {
        var info = rb.f.info(rb.tmpBytes, i);
        if (info.BoundaryBefore() && rb.nrune > 0 && !Ꮡrb.doFlush()) {
            return iShortDst;
        }
        i += copy(rb.@byte.slice(rb.nbyte), dcomp.slice(i, i + (nint)info.size));
        rb.insertOrdered(info);
    }
    return iSuccess;
}

internal static void insertSingle⁔(/*this*/ ref reorderBuffer rb, input src, nint i, Properties info) {
    src.copySlice(rb.@byte.slice(rb.nbyte), i, i + (nint)info.size);
    rb.insertOrdered(info);
}

internal static void insertCGJ⁔(/*this*/ ref reorderBuffer rb) {
    rb.insertSingle(new input(str: GraphemeJoiner), 0, new Properties(size: (uint8)len(GraphemeJoiner)));
}

internal static void appendRune⁔(/*this*/ ref reorderBuffer rb, rune r) {
    var bn = rb.nbyte;
    nint sz = utf8.EncodeRune(rb.@byte.slice(bn), (rune)r);
    rb.nbyte += utf8.UTFMax;
    rb.rune[rb.nrune] = new Properties(pos: bn, size: (uint8)sz);
    rb.nrune++;
}

internal static void assignRune⁔(/*this*/ ref reorderBuffer rb, nint pos, rune r) {
    var bn = rb.rune[pos].pos;
    nint sz = utf8.EncodeRune(rb.@byte.slice(bn), (rune)r);
    rb.rune[pos] = new Properties(pos: bn, size: (uint8)sz);
}

internal static rune runeAt⁔(/*this*/ ref reorderBuffer rb, nint n) {
    var inf = rb.rune[n];
    var (r, _) = utf8.DecodeRune(rb.@byte.slice(inf.pos, (uint8)(inf.pos + inf.size)));
    return r;
}

internal static slice<byte> bytesAt⁔(/*this*/ ref reorderBuffer rb, nint n) {
    var inf = rb.rune[n];
    return rb.@byte.slice(inf.pos, (nint)inf.pos + (nint)inf.size);
}

internal static UntypedInt hangulBase => 0xAC00;
internal static UntypedInt hangulBase0 => 0xEA;
internal static UntypedInt hangulBase1 => 0xB0;
internal static UntypedInt hangulBase2 => 0x80;
internal static UntypedInt hangulEnd => /* hangulBase + jamoLVTCount */ 55204;
internal static UntypedInt hangulEnd0 => 0xED;
internal static UntypedInt hangulEnd1 => 0x9E;
internal static UntypedInt hangulEnd2 => 0xA4;
internal static UntypedInt jamoLBase => 0x1100;
internal static UntypedInt jamoLBase0 => 0xE1;
internal static UntypedInt jamoLBase1 => 0x84;
internal static UntypedInt jamoLEnd => 0x1113;
internal static UntypedInt jamoVBase => 0x1161;
internal static UntypedInt jamoVEnd => 0x1176;
internal static UntypedInt jamoTBase => 0x11A7;
internal static UntypedInt jamoTEnd => 0x11C3;
internal static UntypedInt jamoTCount => 28;
internal static UntypedInt jamoVCount => 21;
internal static UntypedInt jamoVTCount => /* 21 * 28 */ 588;
internal static UntypedInt jamoLVTCount => /* 19 * 21 * 28 */ 11172;

internal static UntypedInt hangulUTF8Size => 3;

internal static bool isHangul(slice<byte> b) {
    if (len(b) < hangulUTF8Size) {
        return false;
    }
    var b0 = b[0];
    if (b0 < hangulBase0) {
        return false;
    }
    var b1 = b[1];
    switch (ᐧ) {
    case {} when b0 == hangulBase0: {
        return b1 >= hangulBase1;
    }
    case {} when b0 < hangulEnd0: {
        return true;
    }
    case {} when b0 > hangulEnd0: {
        return false;
    }
    case {} when b1 < hangulEnd1: {
        return true;
    }}

    return b1 == hangulEnd1 && b[2] < hangulEnd2;
}

internal static bool isHangulString(@string b) {
    if (len(b) < hangulUTF8Size) {
        return false;
    }
    var b0 = b[0];
    if (b0 < hangulBase0) {
        return false;
    }
    var b1 = b[1];
    switch (ᐧ) {
    case {} when b0 == hangulBase0: {
        return b1 >= hangulBase1;
    }
    case {} when b0 < hangulEnd0: {
        return true;
    }
    case {} when b0 > hangulEnd0: {
        return false;
    }
    case {} when b1 < hangulEnd1: {
        return true;
    }}

    return b1 == hangulEnd1 && b[2] < hangulEnd2;
}

internal static bool isJamoVT(slice<byte> b) {
    return b[0] == jamoLBase0 && ((byte)(b[1] & 0xFC)) == jamoLBase1;
}

internal static bool isHangulWithoutJamoT(slice<byte> b) {
    var (c, _) = utf8.DecodeRune(b);
    c -= hangulBase;
    return c < jamoLVTCount && c % (rune)jamoTCount == 0;
}

internal static nint decomposeHangul(slice<byte> buf, rune r) {
    UntypedInt JamoUTF8Len = 3;
    r -= hangulBase;
    var x = r % (rune)jamoTCount;
    r /= jamoTCount;
    utf8.EncodeRune(buf, (rune)jamoLBase + r / (rune)jamoVCount);
    utf8.EncodeRune(buf[(int)(JamoUTF8Len)..], (rune)jamoVBase + r % (rune)jamoVCount);
    if (x != 0) {
        utf8.EncodeRune(buf[(int)(2 * JamoUTF8Len)..], (rune)jamoTBase + x);
        return 3 * JamoUTF8Len;
    }
    return 2 * JamoUTF8Len;
}

internal static void decomposeHangul⁔(/*this*/ ref reorderBuffer rb, rune r) {
    r -= hangulBase;
    var x = r % (rune)jamoTCount;
    r /= jamoTCount;
    rb.appendRune((rune)jamoLBase + r / (rune)jamoVCount);
    rb.appendRune((rune)jamoVBase + r % (rune)jamoVCount);
    if (x != 0) {
        rb.appendRune((rune)jamoTBase + x);
    }
}

internal static void combineHangul⁔(/*this*/ ref reorderBuffer rb, nint s, nint i, nint k) {
    var b = rb.rune[..];
    nint bn = rb.nrune;
    for (; i < bn; i++) {
        var cccB = b[k - 1].ccc;
        var cccC = b[i].ccc;
        if (cccB == 0) {
            s = k - 1;
        }
        if (s != k - 1 && cccB >= cccC) {
            b[k] = b[i];
            k++;
        } else {
            var l = rb.runeAt(s);
            var v = rb.runeAt(i);
            switch (ᐧ) {
            case {} when jamoLBase <= l && l < jamoLEnd && jamoVBase <= v && v < jamoVEnd: {
                rb.assignRune(s, (rune)hangulBase + (l - (rune)jamoLBase) * (rune)jamoVTCount + (v - (rune)jamoVBase) * (rune)jamoTCount);
                break;
            }
            case {} when hangulBase <= l && l < hangulEnd && jamoTBase < v && v < jamoTEnd && ((l - (rune)hangulBase) % (rune)jamoTCount) == 0: {
                rb.assignRune(s, l + v - (rune)jamoTBase);
                break;
            }
            default: {
                b[k] = b[i];
                k++;
                break;
            }}

        }
    }
    rb.nrune = k;
}

internal static void compose⁔(/*this*/ ref reorderBuffer rb) {
    ᏑrecompMapOnce.Do(buildRecompMap);

    nint bn = rb.nrune;
    if (bn == 0) {
        return;
    }
    nint k = 1;
    var b = rb.rune[..];
    for ((nint s, nint i) = (0, 1); i < bn; i++) {
        if (isJamoVT(rb.bytesAt(i))) {
            rb.combineHangul(s, i, k);
            return;
        }
        var ii = b[i];
        if (ii.combinesBackward()) {
            var cccB = b[k - 1].ccc;
            var cccC = ii.ccc;
            var blocked = false;
            if (cccB == 0) {
                s = k - 1;
            } else {
                blocked = s != k - 1 && cccB >= cccC;
            }
            if (!blocked) {
                var combined = combine(rb.runeAt(s), rb.runeAt(i));
                if (combined != 0) {
                    rb.assignRune(s, combined);
                    continue;
                }
            }
        }
        b[k] = b[i];
        k++;
    }
    rb.nrune = k;
}

} // end norm_package
