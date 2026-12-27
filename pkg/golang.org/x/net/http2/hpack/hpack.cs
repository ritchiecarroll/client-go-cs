// Copyright 2014 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net.http2;

using bytes = bytes_package;
using errors = errors_package;
using fmt = fmt_package;

partial class hpack_package {

partial struct DecodingError {
    public error Err;
}

internal static @string Error⁔(/*this*/ DecodingError de) {
    return fmt.Sprintf("decoding error: %v"u8, de.Err);
}

partial struct InvalidIndexError /*num:nint*/;

internal static @string Error⁔(/*this*/ InvalidIndexError e) {
    return fmt.Sprintf("invalid indexed representation index %d"u8, (nint)e);
}

partial struct HeaderField {
    public @string Name, Value;
    public bool Sensitive;
}

internal static bool IsPseudo⁔(/*this*/ HeaderField hf) {
    return len(hf.Name) != 0 && hf.Name[0] == ':';
}

internal static @string String⁔(/*this*/ HeaderField hf) {
    @string suffix = default;
    if (hf.Sensitive) {
        suffix = " (sensitive)";
    }
    return fmt.Sprintf("header field %q = %q%s"u8, hf.Name, hf.Value, suffix);
}

internal static uint32 Size⁔(/*this*/ HeaderField hf) {
    return (uint32)(len(hf.Name) + len(hf.Value) + 32);
}

partial struct Decoder {
    internal dynamicTable dynTab;
    internal Action<HeaderField> emit;
    internal bool emitEnabled;
    internal nint maxStrLen;
    internal slice<byte> buf;
    internal bytes.Buffer saveBuf;
    internal bool firstField;
}

public static ж<Decoder> NewDecoder(uint32 maxDynamicTableSize, Action<HeaderField> emitFunc) {
    var d = Ꮡ(new Decoder(
        emit: emitFunc,
        emitEnabled: true,
        firstField: true
    ));
    d.ᏑdynTab.Ꮡtable.init();
    d.dynTab.allowedMaxSize = maxDynamicTableSize;
    d.ᏑdynTab.setMaxSize(maxDynamicTableSize);
    return d;
}

public static error ErrStringLength = errors.New("hpack: string too long");

internal static void SetMaxStringLength⁔(/*this*/ ref Decoder d, nint n) {
    d.maxStrLen = n;
}

internal static void SetEmitFunc⁔(/*this*/ ref Decoder d, Action<HeaderField> emitFunc) {
    d.emit = emitFunc;
}

internal static void SetEmitEnabled⁔(/*this*/ ref Decoder d, bool v) { d.emitEnabled = v; }

internal static bool EmitEnabled⁔(/*this*/ ref Decoder d) { return d.emitEnabled; }

internal static void SetMaxDynamicTableSize⁔(/*this*/ ref Decoder d, uint32 v) {
    d.dynTab.setMaxSize(v);
}

internal static void SetAllowedMaxDynamicTableSize⁔(/*this*/ ref Decoder d, uint32 v) {
    d.dynTab.allowedMaxSize = v;
}

partial struct dynamicTable {
    internal headerFieldTable table;
    internal uint32 size;
    internal uint32 maxSize;
    internal uint32 allowedMaxSize;
}

internal static void setMaxSize⁔(/*this*/ ref dynamicTable dt, uint32 v) {
    dt.maxSize = v;
    dt.evict();
}

internal static void add⁔(/*this*/ ref dynamicTable dt, HeaderField f) {
    dt.table.addEntry(f);
    var evalᴛ1 = f.Size();
    dt.size += evalᴛ1;
    dt.evict();
}

internal static void evict⁔(/*this*/ ref dynamicTable dt) {
    nint n = default;
    while (dt.size > dt.maxSize && n < dt.table.len()) {
        var evalᴛ1 = dt.table.ents[n].Size();
        dt.size -= evalᴛ1;
        n++;
    }
    dt.table.evictOldest(n);
}

internal static nint maxTableIndex⁔(/*this*/ ref Decoder d) {
    return d.dynTab.table.len() + staticTable.len();
}

internal static (HeaderField hf, bool ok) at⁔(/*this*/ ref Decoder d, uint64 i) {
    HeaderField hf = default;
    bool ok = default;

    if (i == 0) {
        return (hf, ok);
    }
    if (i <= (uint64)staticTable.len()) {
        return (staticTable.ents[i - 1], true);
    }
    if (i > (uint64)d.maxTableIndex()) {
        return (hf, ok);
    }
    var dt = d.dynTab.table;
    var evalᴛ1 = dt.len();
    var evalᴛ2 = staticTable.len();
    return (dt.ents[evalᴛ1 - ((nint)i - evalᴛ2)], true);
}

internal static (slice<HeaderField>, error) DecodeFull⁔(/*this*/ ж<Decoder> Ꮡd, slice<byte> p) { GoFrame ᒐ = default; try {
    ref var d = ref Ꮡd.DerefOrNull();

    ref var hf = ref heap<slice<HeaderField>>(out var Ꮡhf);
    var saveFunc = d.emit;
    var saveFuncʗ1 = saveFunc;
    defer([GoFunc("(*Decoder).DecodeFull.func1")] () => {
        Ꮡd.Value.emit = saveFuncʗ1;
    }, ref ᒐ);
    d.emit = [GoFunc("(*Decoder).DecodeFull.func2")] (HeaderField f) => {
        Ꮡhf.ValueSlot = append(Ꮡhf.ValueSlot, f);
    };
    {
        var (_, err) = d.Write(p); if (err != nil) {
            return (default, err);
        }
    }
    {
        var err = d.Close(); if (err != nil) {
            return (default, err);
        }
    }
    return (hf, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static error Close⁔(/*this*/ ref Decoder d) {
    if (d.saveBuf.Len() > 0) {
        d.saveBuf.Reset();
        return new DecodingError(errors.New("truncated headers"));
    }
    d.firstField = true;
    return default;
}

internal static (nint n, error err) Write⁔(/*this*/ ref Decoder d, slice<byte> p) {
    nint n = default;
    error err = default;

    if (len(p) == 0) {
        return (n, err);
    }
    if (d.saveBuf.Len() == 0) {
        d.buf = p;
    } else {
        d.saveBuf.Write(p);
        d.buf = d.saveBuf.Bytes();
        d.saveBuf.Reset();
    }

    while (len(d.buf) > 0) {
        err = d.parseHeaderFieldRepr();
        if (AreEqual(err, errNeedMore)) {
            const int64 varIntOverhead = 8;
            if (d.maxStrLen != 0 && (int64)len(d.buf) > 2 * ((int64)d.maxStrLen + varIntOverhead)) {
                return (0, ErrStringLength);
            }
            d.saveBuf.Write(d.buf);
            return (len(p), default);
        }
        d.firstField = false;
        if (err != nil) {
            break;
        }
    }
    return (len(p), err);
}

internal static error errNeedMore = errors.New("need more data");

partial struct indexType /*num:nint*/;

internal static indexType indexedTrue => /* iota */ 0;
internal static indexType indexedFalse => 1;
internal static indexType indexedNever => 2;

internal static bool indexed⁔(/*this*/ indexType v) { return v == indexedTrue; }
internal static bool sensitive⁔(/*this*/ indexType v) { return v == indexedNever; }

internal static error parseHeaderFieldRepr⁔(/*this*/ ref Decoder d) {
    var b = d.buf[0];
    switch (ᐧ) {
    case {} when (byte)(b & 128) != 0: {
        return d.parseFieldIndexed();
    }
    case {} when (byte)(b & 192) == 64: {
        return d.parseFieldLiteral(6, indexedTrue);
    }
    case {} when (byte)(b & 240) == 0: {
        return d.parseFieldLiteral(4, indexedFalse);
    }
    case {} when (byte)(b & 240) == 16: {
        return d.parseFieldLiteral(4, indexedNever);
    }
    case {} when (byte)(b & 224) == 32: {
        return d.parseDynamicTableSizeUpdate();
    }}

    return new DecodingError(errors.New("invalid encoding"));
}

internal static error parseFieldIndexed⁔(/*this*/ ref Decoder d) {
    var buf = d.buf;
    (var idx, buf, var err) = readVarInt(7, buf);
    if (err != nil) {
        return err;
    }
    var (hf, ok) = d.at(idx);
    if (!ok) {
        return new DecodingError((InvalidIndexError)(nint)idx);
    }
    d.buf = buf;
    return d.callEmit(new HeaderField(Name: hf.Name, Value: hf.Value));
}

internal static error parseFieldLiteral⁔(/*this*/ ref Decoder d, uint8 n, indexType it) {
    var buf = d.buf;
    (var nameIdx, buf, var err) = readVarInt(n, buf);
    if (err != nil) {
        return err;
    }

    HeaderField hf = default;
    var wantStr = d.emitEnabled || it.indexed();
    undecodedString undecodedName = default;
    if (nameIdx > 0) {
        var (ihf, ok) = d.at(nameIdx);
        if (!ok) {
            return new DecodingError((InvalidIndexError)(nint)nameIdx);
        }
        hf.Name = ihf.Name;
    } else {
        (undecodedName, buf, err) = d.readString(buf);
        if (err != nil) {
            return err;
        }
    }
    (var undecodedValue, buf, err) = d.readString(buf);
    if (err != nil) {
        return err;
    }
    if (wantStr) {
        if (nameIdx <= 0) {
            (hf.Name, err) = d.decodeString(undecodedName);
            if (err != nil) {
                return err;
            }
        }
        (hf.Value, err) = d.decodeString(undecodedValue);
        if (err != nil) {
            return err;
        }
    }
    d.buf = buf;
    if (it.indexed()) {
        d.dynTab.add(hf);
    }
    hf.Sensitive = it.sensitive();
    return d.callEmit(hf);
}

internal static partial error callEmit⁔(/*this*/ ref Decoder d, HeaderField hf) {
    if (d.maxStrLen != 0) {
        if (len(hf.Name) > d.maxStrLen || len(hf.Value) > d.maxStrLen) {
            return ErrStringLength;
        }
    }
    if (d.emitEnabled) {
        d.emit(hf);
    }
    return default;
}

internal static error parseDynamicTableSizeUpdate⁔(/*this*/ ref Decoder d) {
    if (!d.firstField && d.dynTab.size > 0) {
        return new DecodingError(errors.New("dynamic table size update MUST occur at the beginning of a header block"));
    }

    var buf = d.buf;
    (var size, buf, var err) = readVarInt(5, buf);
    if (err != nil) {
        return err;
    }
    if (size > (uint64)d.dynTab.allowedMaxSize) {
        return new DecodingError(errors.New("dynamic table size update too large"));
    }
    d.dynTab.setMaxSize((uint32)size);
    d.buf = buf;
    return default;
}

internal static DecodingError errVarintOverflow = new DecodingError(errors.New("varint integer overflow"));

internal static (uint64 i, slice<byte> remain, error err) readVarInt(byte n, slice<byte> p) {
    uint64 i = default;

    if (n < 1 || n > 8) {
        throw panic("bad n");
    }
    if (len(p) == 0) {
        return (0, p, errNeedMore);
    }
    i = (uint64)p[0];
    if (n < 8) {
        i &= (uint64)((((uint64)1).Lsh((uint64)n)) - 1);
    }
    if (i < (((uint64)1).Lsh((uint64)n)) - 1) {
        return (i, p[1..], default);
    }

    var origP = p;
    p = p[1..];
    uint64 m = default;
    while (len(p) > 0) {
        var b = p[0];
        p = p[1..];
        i += ((uint64)((byte)(b & 127))).Lsh(m);
        if ((byte)(b & 128) == 0) {
            return (i, p, default);
        }
        m += 7;
        if (m >= 63) {
            return (0, origP, errVarintOverflow);
        }
    }
    return (0, origP, errNeedMore);
}

internal static (undecodedString u, slice<byte> remain, error err) readString⁔(/*this*/ ref Decoder d, slice<byte> p) {
    undecodedString u = default;
    error err = default;

    if (len(p) == 0) {
        return (u, p, errNeedMore);
    }
    var isHuff = (byte)(p[0] & 128) != 0;
    (var strLen, p, err) = readVarInt(7, p);
    if (err != nil) {
        return (u, p, err);
    }
    if (d.maxStrLen != 0 && strLen > (uint64)d.maxStrLen) {
        return (u, default, ErrStringLength);
    }
    if ((uint64)len(p) < strLen) {
        return (u, p, errNeedMore);
    }
    u.isHuff = isHuff;
    u.b = p.slice(0, (nint)(strLen));
    return (u, p.slice((nint)(strLen)), default);
}

partial struct undecodedString {
    internal bool isHuff;
    internal slice<byte> b;
}

internal static (@string, error) decodeString⁔(/*this*/ ref Decoder d, undecodedString u) {
    if (!u.isHuff) {
        return ((@string)u.b, default);
    }
    var buf = ᏑbufPool.Get()._<ж<bytes.Buffer>>();
    buf.Reset();
    @string s = default;
    var err = huffmanDecode(buf, d.maxStrLen, u.b);
    if (err == nil) {
        s = buf.String();
    }
    buf.Reset();
    ᏑbufPool.Put(buf.OrTypedNil());
    return (s, err);
}

} // end hpack_package
