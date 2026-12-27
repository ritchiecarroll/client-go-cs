// Copyright 2014 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net.http2;

using io = io_package;

partial class hpack_package {

internal const uint32 uint32Max = /* ^uint32(0) */ 4294967295;
internal static UntypedInt initialHeaderTableSize => 4096;

partial struct Encoder {
    internal dynamicTable dynTab;
    internal uint32 minSize;
    internal uint32 maxSizeLimit;
    internal bool tableSizeUpdate;
    internal io.Writer w;
    internal slice<byte> buf;
}

public static ж<Encoder> NewEncoder(io.Writer w) {
    var e = Ꮡ(new Encoder(
        minSize: uint32Max,
        maxSizeLimit: initialHeaderTableSize,
        tableSizeUpdate: false,
        w: w
    ));
    e.ᏑdynTab.Ꮡtable.init();
    e.ᏑdynTab.setMaxSize(initialHeaderTableSize);
    return e;
}

internal static partial error WriteField⁔(/*this*/ ж<Encoder> Ꮡe, HeaderField f) {
    ref var e = ref Ꮡe.DerefOrNull();

    e.buf = e.buf[..0];

    if (e.tableSizeUpdate) {
        e.tableSizeUpdate = false;
        if (e.minSize < e.dynTab.maxSize) {
            e.buf = appendTableSize(e.buf, e.minSize);
        }
        e.minSize = uint32Max;
        e.buf = appendTableSize(e.buf, e.dynTab.maxSize);
    }

    var (idx, nameValueMatch) = Ꮡe.searchTable(f);
    if (nameValueMatch) {
        e.buf = appendIndexed(e.buf, idx);
    } else {
        var indexing = e.shouldIndex(f);
        if (indexing) {
            e.dynTab.add(f);
        }

        if (idx == 0) {
            e.buf = appendNewName(e.buf, f, indexing);
        } else {
            e.buf = appendIndexedName(e.buf, f, idx, indexing);
        }
    }
    var (n, err) = e.w.Write(e.buf);
    if (err == nil && n != len(e.buf)) {
        err = io.ErrShortWrite;
    }
    return err;
}

internal static (uint64 i, bool nameValueMatch) searchTable⁔(/*this*/ ж<Encoder> Ꮡe, HeaderField f) {
    uint64 i = default;
    bool nameValueMatch = default;

    (i, nameValueMatch) = staticTable.search(f);
    if (nameValueMatch) {
        return (i, true);
    }

    (var j, nameValueMatch) = Ꮡe.ᏑdynTab.Ꮡtable.search(f);
    if (nameValueMatch || (i == 0 && j != 0)) {
        return (j + (uint64)staticTable.len(), nameValueMatch);
    }

    return (i, false);
}

internal static void SetMaxDynamicTableSize⁔(/*this*/ ref Encoder e, uint32 v) {
    if (v > e.maxSizeLimit) {
        v = e.maxSizeLimit;
    }
    if (v < e.minSize) {
        e.minSize = v;
    }
    e.tableSizeUpdate = true;
    e.dynTab.setMaxSize(v);
}

internal static uint32 /*v*/ MaxDynamicTableSize⁔(/*this*/ ref Encoder e) {
    return e.dynTab.maxSize;
}

internal static void SetMaxDynamicTableSizeLimit⁔(/*this*/ ref Encoder e, uint32 v) {
    e.maxSizeLimit = v;
    if (e.dynTab.maxSize > v) {
        e.tableSizeUpdate = true;
        e.dynTab.setMaxSize(v);
    }
}

internal static bool shouldIndex⁔(/*this*/ ref Encoder e, HeaderField f) {
    return !f.Sensitive && f.Size() <= e.dynTab.maxSize;
}

internal static slice<byte> appendIndexed(slice<byte> dst, uint64 i) {
    nint first = len(dst);
    dst = appendVarInt(dst, 7, i);
    dst[first] |= (byte)(0x80);
    return dst;
}

internal static slice<byte> appendNewName(slice<byte> dst, HeaderField f, bool indexing) {
    dst = append(dst, encodeTypeByte(indexing, f.Sensitive));
    dst = appendHpackString(dst, f.Name);
    return appendHpackString(dst, f.Value);
}

internal static slice<byte> appendIndexedName(slice<byte> dst, HeaderField f, uint64 i, bool indexing) {
    nint first = len(dst);
    byte n = default;
    if (indexing) {
        n = 6;
    } else {
        n = 4;
    }
    dst = appendVarInt(dst, n, i);
    var evalᴛ1 = encodeTypeByte(indexing, f.Sensitive);
    dst[first] |= (byte)(evalᴛ1);
    return appendHpackString(dst, f.Value);
}

internal static slice<byte> appendTableSize(slice<byte> dst, uint32 v) {
    nint first = len(dst);
    dst = appendVarInt(dst, 5, (uint64)v);
    dst[first] |= (byte)(0x20);
    return dst;
}

internal static slice<byte> appendVarInt(slice<byte> dst, byte n, uint64 i) {
    var k = (uint64)((((uint64)1).Lsh((uint64)(n))) - 1);
    if (i < k) {
        return append(dst, (byte)i);
    }
    dst = append(dst, (byte)k);
    i -= k;
    for (; i >= 128; i >>= 7) {
        dst = append(dst, (byte)(0x80 | (i & 0x7f)));
    }
    return append(dst, (byte)i);
}

internal static slice<byte> appendHpackString(slice<byte> dst, @string s) {
    var huffmanLength = HuffmanEncodeLength(s);
    if (huffmanLength < (uint64)len(s)) {
        nint first = len(dst);
        dst = appendVarInt(dst, 7, huffmanLength);
        dst = AppendHuffmanString(dst, s);
        dst[first] |= (byte)(0x80);
    } else {
        dst = appendVarInt(dst, 7, (uint64)len(s));
        dst = append(dst, s.ꓸꓸꓸ);
    }
    return dst;
}

internal static byte encodeTypeByte(bool indexing, bool sensitive) {
    if (sensitive) {
        return 0x10;
    }
    if (indexing) {
        return 0x40;
    }
    return 0;
}

} // end hpack_package
