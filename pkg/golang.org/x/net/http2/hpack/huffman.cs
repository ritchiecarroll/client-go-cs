// Copyright 2014 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net.http2;

using bytes = bytes_package;
using errors = errors_package;
using io = io_package;
using sync = sync_package;

partial class hpack_package {

[GoLazy] partial class lazyᴛbufPool { internal static readonly ж<sync.Pool> ᏑbufPool = new StaticBox<sync.Pool>(new sync.Pool(
    New: [GoFunc("init.func1")] () => @new<bytes.Buffer>()
)); }
internal static ref sync.Pool bufPool => ref ((StaticBox<sync.Pool>)ᏑbufPool).ValueSlot;

public static (nint, error) HuffmanDecode(io.Writer w, slice<byte> v) { GoFrame ᒐ = default; try {
    var buf = ᏑbufPool.Get()._<ж<bytes.Buffer>>();
    buf.Reset();
    defer(ᏑbufPool.Put, buf.OrTypedNil(), ref ᒐ);
    var err = huffmanDecode(buf, 0, v); if (err != nil) {
        return (0, err);
    }
    return w.Write(buf.Bytes());
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

public static (@string, error) HuffmanDecodeToString(slice<byte> v) { GoFrame ᒐ = default; try {
    var buf = ᏑbufPool.Get()._<ж<bytes.Buffer>>();
    buf.Reset();
    defer(ᏑbufPool.Put, buf.OrTypedNil(), ref ᒐ);
    var err = huffmanDecode(buf, 0, v); if (err != nil) {
        return ("", err);
    }
    return (buf.String(), default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

public static error ErrInvalidHuffman = errors.New("hpack: invalid Huffman-encoded data");

internal static error huffmanDecode(ж<bytes.Buffer> Ꮡbuf, nint maxLen, slice<byte> v) {
    ref var buf = ref Ꮡbuf.DerefOrNull();

    var rootHuffmanNode = getRootHuffmanNode();
    var n = rootHuffmanNode;
    nuint cur = (nuint)0;
    var cbits = (uint8)0;
    var sbits = (uint8)0;
    foreach (var (_, b) in range(v)) {
        cur = cur << 8 | (nuint)b;
        cbits += 8;
        sbits += 8;
        while (cbits >= 8) {
            var idx = (byte)(cur.Rsh((uint64)((uint8)(cbits - 8))));
            n = n.children.Value[idx];
            if (n == nil) {
                return ErrInvalidHuffman;
            }
            if (n.children == nil) {
                if (maxLen != 0 && buf.Len() == maxLen) {
                    return ErrStringLength;
                }
                buf.WriteByte(n.sym);
                cbits -= n.codeLen;
                n = rootHuffmanNode;
                sbits = cbits;
            } else {
                cbits -= 8;
            }
        }
    }
    while (cbits > 0) {
        n = n.children.Value[(byte)(cur.Lsh((uint64)((uint8)(8 - cbits))))];
        if (n == nil) {
            return ErrInvalidHuffman;
        }
        if (n.children != nil || n.codeLen > cbits) {
            break;
        }
        if (maxLen != 0 && buf.Len() == maxLen) {
            return ErrStringLength;
        }
        buf.WriteByte(n.sym);
        cbits -= n.codeLen;
        n = rootHuffmanNode;
        sbits = cbits;
    }
    if (sbits > 7) {
        return ErrInvalidHuffman;
    }
    nuint mask = (nuint)(((nuint)1).Lsh((uint64)(cbits)) - 1); if ((cur & mask) != mask) {
        return ErrInvalidHuffman;
    }

    return default;
}

partial struct incomparable /*[0]Action*/;

partial struct node {
    internal incomparable _;
    internal /*[256]*/ ж<array<ж<node>>> children;
    internal uint8 codeLen;
    internal byte sym;
}

internal static ж<node> newInternalNode() {
    return Ꮡ(new node(children: Ꮡ(new array<ж<node>>(256))));
}

internal static readonly ж<sync.Once> ᏑbuildRootOnce = new StaticBox<sync.Once>(default(sync.Once));
internal static ref sync.Once buildRootOnce => ref ((StaticBox<sync.Once>)ᏑbuildRootOnce).ValueSlot;
internal static ж<node> lazyRootHuffmanNode;

internal static ж<node> getRootHuffmanNode() {
    ᏑbuildRootOnce.Do(buildRootHuffmanNode);
    return lazyRootHuffmanNode;
}

internal static void buildRootHuffmanNode() {
    if (len(huffmanCodes) != 256) {
        throw panic("unexpected size");
    }
    lazyRootHuffmanNode = newInternalNode();
    var leaves = Ꮡ(new array<node>(256));

    foreach (var (sym, code) in range(huffmanCodes.ΔRangeSnapshot())) {
        var codeLen = huffmanCodeLen[sym];

        var cur = lazyRootHuffmanNode;
        while (codeLen > 8) {
            codeLen -= 8;
            var i = (uint8)(code.Rsh((uint64)(codeLen)));
            if (cur.children.Value[i] == nil) {
                var evalᴛ1 = newInternalNode();
                cur.children.Value[i] = evalᴛ1;
            }
            cur = cur.children.Value[i];
        }
        var shift = (uint8)(8 - codeLen);
        nint start = (nint)(uint8)(code.Lsh((uint64)(shift)));
        nint end = (nint)(((nint)1).Lsh((uint64)(shift)));

        leaves.Value[sym].sym = (byte)sym;
        leaves.Value[sym].codeLen = codeLen;
        for (nint i = start; i < start + end; i++) {
            cur.children.Value[i] = leaves.at<node>(sym);
        }
    }
}

public static slice<byte> AppendHuffmanString(slice<byte> dst, @string s) {
    uint64 x = default;
    nuint n = default;
    for (nint i = 0; i < len(s); i++) {
        var c = s[i];
        n += (nuint)huffmanCodeLen[c];
        x <<= (int)(huffmanCodeLen[c] % 64);
        x |= (uint64)((uint64)huffmanCodes[c]);
        if (n >= 32) {
            n %= 32;
            var yΔ1 = (uint32)(x.Rsh(n));
            dst = append(dst, (byte)(yΔ1 >> 24), (byte)(yΔ1 >> 16), (byte)(yΔ1 >> 8), (byte)yΔ1);
        }
    }
    nuint over = n % 8; if (over > 0) {
        UntypedInt eosCode = 0x3fffffff;
        UntypedInt eosNBits = 30;
        const uint64 eosPadByte = /* eosCode >> (eosNBits - 8) */ 255;
        nuint pad = 8 - over;
        x = (x.Lsh(pad)) | (eosPadByte.Rsh(over));
        n += pad;
    }
    switch (n / 8) {
    case 0: {
        return dst;
    }
    case 1: {
        return append(dst, (byte)x);
    }
    case 2: {
        var yΔ3 = (uint16)x;
        return append(dst, (byte)(yΔ3 >> 8), (byte)yΔ3);
    }
    case 3: {
        var yΔ4 = (uint16)(x >> 8);
        return append(dst, (byte)(yΔ4 >> 8), (byte)yΔ4, (byte)x);
    }}

    var y = (uint32)x;
    return append(dst, (byte)(y >> 24), (byte)(y >> 16), (byte)(y >> 8), (byte)y);
}

public static uint64 HuffmanEncodeLength(@string s) {
    var n = (uint64)0;
    for (nint i = 0; i < len(s); i++) {
        n += (uint64)huffmanCodeLen[s[i]];
    }
    return (n + 7) / 8;
}

} // end hpack_package
