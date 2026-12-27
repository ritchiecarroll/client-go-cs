// Copyright 2011 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.text.unicode;

using binary = encoding.binary_package;
using encoding;

partial class norm_package {

internal static UntypedInt qcInfoMask => 0x3F;
internal static UntypedInt headerLenMask => 0x1F;
internal static UntypedInt headerFlagsMask => 0xE0;

partial struct Properties {
    internal uint8 pos;
    internal uint8 size;
    internal uint8 ccc;
    internal uint8 tccc;
    internal uint8 nLead;
    internal qcInfo flags;
    internal uint16 index;
}

internal delegate Properties lookupFunc(input b, nint i);

partial struct formInfo {
    internal Form form;
    internal bool composing, compatibility;
    internal lookupFunc info;
    internal iterFunc nextMain;
}

[GoLazy] partial class lazyᴛformTable { internal static slice<ж<formInfo>> formTable = [Ꮡ(new formInfo(
    form: NFC,
    composing: true,
    compatibility: false,
    info: new lookupFunc(lookupInfoNFC),
    nextMain: new iterFunc(nextComposed))), Ꮡ(new formInfo(
    form: NFD,
    composing: false,
    compatibility: false,
    info: new lookupFunc(lookupInfoNFC),
    nextMain: new iterFunc(nextDecomposed))), Ꮡ(new formInfo(
    form: NFKC,
    composing: true,
    compatibility: true,
    info: new lookupFunc(lookupInfoNFKC),
    nextMain: new iterFunc(nextComposed))), Ꮡ(new formInfo(
    form: NFKD,
    composing: false,
    compatibility: true,
    info: new lookupFunc(lookupInfoNFKC),
    nextMain: new iterFunc(nextDecomposed)))
]; }

internal static bool BoundaryBefore⁔(/*this*/ Properties p) {
    if (p.ccc == 0 && !p.combinesBackward()) {
        return true;
    }
    return false;
}

internal static bool BoundaryAfter⁔(/*this*/ Properties p) {
    return p.isInert();
}

partial struct qcInfo /*num:uint8*/;

internal static bool isInvalid⁔(/*this*/ Properties p) { return p.flags == 0x80; }

internal static bool isYesC⁔(/*this*/ Properties p) { return (qcInfo)(p.flags & 0x10) == 0; }
internal static bool isYesD⁔(/*this*/ Properties p) { return (qcInfo)(p.flags & 0x4) == 0; }

internal static bool combinesForward⁔(/*this*/ Properties p) { return (qcInfo)(p.flags & 0x20) != 0; }
internal static bool combinesBackward⁔(/*this*/ Properties p) { return (qcInfo)(p.flags & 0x8) != 0; }
internal static bool hasDecomposition⁔(/*this*/ Properties p) { return (qcInfo)(p.flags & 0x4) != 0; }

internal static bool isInert⁔(/*this*/ Properties p) {
    return (qcInfo)(p.flags & (uint8)qcInfoMask) == 0 && p.ccc == 0;
}

internal static bool multiSegment⁔(/*this*/ Properties p) {
    return p.index >= firstMulti && p.index < endMulti;
}

internal static uint8 nLeadingNonStarters⁔(/*this*/ Properties p) {
    return p.nLead;
}

internal static uint8 nTrailingNonStarters⁔(/*this*/ Properties p) {
    return (uint8)((qcInfo)(p.flags & 0x03));
}

internal static slice<byte> Decomposition⁔(/*this*/ Properties p) {
    if (p.index == 0) {
        return default;
    }
    var i = p.index;
    var n = (byte)(decomps[i] & (byte)headerLenMask);
    if (n == 31) {
        n = 33;
    }
    i++;
    return decomps.slice(i, (uint16)(i + (uint16)n));
}

internal static nint Size⁔(/*this*/ Properties p) {
    return (nint)p.size;
}

internal static uint8 CCC⁔(/*this*/ Properties p) {
    if (p.index >= firstCCCZeroExcept) {
        return 0;
    }
    return ccc[p.ccc];
}

internal static uint8 LeadCCC⁔(/*this*/ Properties p) {
    return ccc[p.ccc];
}

internal static uint8 TrailCCC⁔(/*this*/ Properties p) {
    return ccc[p.tccc];
}

internal static void buildRecompMap() {
    recompMap = new map<uint32, rune>(len(recompMapPacked) / 8);
    array<byte> buf = new(8);
    for (nint i = 0; i < len(recompMapPacked); i += 8) {
        copy(buf[..], recompMapPacked.slice(i, i + 8));
        var key = binary.BigEndian.Uint32(buf[..4]);
        var val = binary.BigEndian.Uint32(buf[4..]);
        recompMap[key] = (rune)val;
    }
}

internal static rune combine(rune a, rune b) {
    var key = ((uint32)(uint16)a << 16) + (uint32)(uint16)b;
    if (recompMap == nil) {
        throw panic("caller error");
    }
    return recompMap[key];
}

internal static Properties lookupInfoNFC(input b, nint i) {
    var (v, sz) = b.charinfoNFC(i);
    return compInfo(v, sz);
}

internal static Properties lookupInfoNFKC(input b, nint i) {
    var (v, sz) = b.charinfoNFKC(i);
    return compInfo(v, sz);
}

internal static Properties Properties⁔(/*this*/ Form f, slice<byte> s) {
    if (f == NFC || f == NFD) {
        var (ᴛ1, ᴛ2) = nfcData.lookup(s);
        return compInfo(ᴛ1, ᴛ2);
    }
    var (ᴛ3, ᴛ4) = nfkcData.lookup(s);
    return compInfo(ᴛ3, ᴛ4);
}

internal static Properties PropertiesString⁔(/*this*/ Form f, @string s) {
    if (f == NFC || f == NFD) {
        var (ᴛ5, ᴛ6) = nfcData.lookupString(s);
        return compInfo(ᴛ5, ᴛ6);
    }
    var (ᴛ7, ᴛ8) = nfkcData.lookupString(s);
    return compInfo(ᴛ7, ᴛ8);
}

internal static Properties compInfo(uint16 v, nint sz) {
    if (sz == 0) {
        return new Properties(flags: 0x80, size: 1);
    }
    if (v == 0) {
        return new Properties(size: (uint8)sz);
    } else if (v >= 0x8000) {
        var pΔ1 = new Properties(
            size: (uint8)sz,
            ccc: (uint8)v,
            tccc: (uint8)v,
            flags: (qcInfo)(((qcInfo)(uint8)((v >> 8))) & 0x3f)
        );
        if (pΔ1.ccc > 0 || pΔ1.combinesBackward()) {
            pΔ1.nLead = (uint8)((qcInfo)(pΔ1.flags & 0x3));
        }
        return pΔ1;
    }
    var h = decomps[v];
    var f = (qcInfo)((((qcInfo)((byte)(h & (byte)headerFlagsMask))) >> 2) | 0x4);
    var p = new Properties(size: (uint8)sz, flags: f, index: v);
    if (v >= firstCCC) {
        var n = (uint16)((byte)(h & (byte)headerLenMask));
        if (n == 31) {
            n = 33;
        }
        v += (uint16)(n + 1);
        var c = decomps[v];
        p.tccc = (uint8)((c >> 2));
        p.flags |= (qcInfo)(((qcInfo)((byte)(c & 0x3))));
        if (v >= firstLeadingCCC) {
            p.nLead = (uint8)((byte)(c & 0x3));
            if (v >= firstStarterWithNLead) {
                p.flags &= (qcInfo)(0x03);
                p.index = 0;
                return p;
            }
            p.ccc = decomps[(uint16)(v + 1)];
        }
    }
    return p;
}

} // end norm_package
