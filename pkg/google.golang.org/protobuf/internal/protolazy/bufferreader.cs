// Copyright 2024 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using errors = go.errors_package;
using fmt = fmt_package;
using io = io_package;
using protowire = go.google.golang.org.protobuf.encoding.protowire_package;
using go;
using go.google.golang.org.protobuf.encoding;

partial class protolazy_package {

partial struct BufferReader {
    public slice<byte> Buf;
    public nint Pos;
}

public static BufferReader NewBufferReader(slice<byte> buf) {
    return new BufferReader(Buf: buf, Pos: 0);
}

internal static error errOutOfBounds = errors.New("protobuf decoding: out of bounds");
internal static error errOverflow = errors.New("proto: integer overflow");

internal static (uint64 x, error err) DecodeVarintSlow⁔(/*this*/ ref BufferReader b) {
    uint64 x = default;
    error err = default;

    nint i = b.Pos;
    nint l = len(b.Buf);

    for (nuint shift = (nuint)0; shift < 64; shift += 7) {
        if (i >= l) {
            err = io.ErrUnexpectedEOF;
            return (x, err);
        }
        var v = b.Buf[i];
        i++;
        x |= (uint64)(((uint64)v & 0x7F).Lsh(shift));
        if (v < 0x80) {
            b.Pos = i;
            return (x, err);
        }
    }

    err = errOverflow;
    return (x, err);
}

internal static (uint64 x, error err) DecodeVarint⁔(/*this*/ ref BufferReader b) {
    uint64 x = default;
    error err = default;

    nint i = b.Pos;
    var buf = b.Buf;

    if (i >= len(buf)) {
        return (0, io.ErrUnexpectedEOF);
    } else if (buf[i] < 0x80) {
        b.Pos++;
        return ((uint64)buf[i], default);
    } else if (len(buf) - i < 10) {
        return b.DecodeVarintSlow();
    }

    uint64 v = default;
    x = (uint64)buf[i] & 127;
    i++;

    v = (uint64)buf[i];
    i++;
    x |= (uint64)(((v & 127) << 7));
    if (v < 128) {
        goto done;
    }

    v = (uint64)buf[i];
    i++;
    x |= (uint64)(((v & 127) << 14));
    if (v < 128) {
        goto done;
    }

    v = (uint64)buf[i];
    i++;
    x |= (uint64)(((v & 127) << 21));
    if (v < 128) {
        goto done;
    }

    v = (uint64)buf[i];
    i++;
    x |= (uint64)(((v & 127) << 28));
    if (v < 128) {
        goto done;
    }

    v = (uint64)buf[i];
    i++;
    x |= (uint64)(((v & 127) << 35));
    if (v < 128) {
        goto done;
    }

    v = (uint64)buf[i];
    i++;
    x |= (uint64)(((v & 127) << 42));
    if (v < 128) {
        goto done;
    }

    v = (uint64)buf[i];
    i++;
    x |= (uint64)(((v & 127) << 49));
    if (v < 128) {
        goto done;
    }

    v = (uint64)buf[i];
    i++;
    x |= (uint64)(((v & 127) << 56));
    if (v < 128) {
        goto done;
    }

    v = (uint64)buf[i];
    i++;
    x |= (uint64)(((v & 127) << 63));
    if (v < 128) {
        goto done;
    }

    return (0, errOverflow);

done:
    b.Pos = i;
    return (x, err);
}

internal static (uint32 x, error err) DecodeVarint32⁔(/*this*/ ref BufferReader b) {
    uint32 x = default;
    error err = default;

    nint i = b.Pos;
    var buf = b.Buf;

    if (i >= len(buf)) {
        return (0, io.ErrUnexpectedEOF);
    } else if (buf[i] < 0x80) {
        b.Pos++;
        return ((uint32)buf[i], default);
    } else if (len(buf) - i < 5) {
        var (vΔ1, errΔ1) = b.DecodeVarintSlow();
        return ((uint32)vΔ1, errΔ1);
    }

    uint32 v = default;
    x = (uint32)buf[i] & 127;
    i++;

    v = (uint32)buf[i];
    i++;
    x |= (uint32)(((v & 127) << 7));
    if (v < 128) {
        goto done;
    }

    v = (uint32)buf[i];
    i++;
    x |= (uint32)(((v & 127) << 14));
    if (v < 128) {
        goto done;
    }

    v = (uint32)buf[i];
    i++;
    x |= (uint32)(((v & 127) << 21));
    if (v < 128) {
        goto done;
    }

    v = (uint32)buf[i];
    i++;
    x |= (uint32)(((v & 127) << 28));
    if (v < 128) {
        goto done;
    }

    return (0, errOverflow);

done:
    b.Pos = i;
    return (x, err);
}

internal static error /*err*/ SkipValue⁔(/*this*/ ref BufferReader b, uint32 tag) {
    error err = default;

    var wireType = tag & 0x7;
    switch (((protowire.Type)(int8)wireType)) {
    case var ᴛ when ᴛ == protowire.VarintType: {
        err = b.SkipVarint();
        break;
    }
    case var ᴛ when ᴛ == protowire.Fixed64Type: {
        err = b.SkipFixed64();
        break;
    }
    case var ᴛ when ᴛ == protowire.BytesType: {
        uint32 n = default;
        (n, err) = b.DecodeVarint32();
        if (err == nil) {
            err = b.Skip((nint)n);
        }
        break;
    }
    case var ᴛ when ᴛ == protowire.StartGroupType: {
        err = b.SkipGroup(tag);
        break;
    }
    case var ᴛ when ᴛ == protowire.Fixed32Type: {
        err = b.SkipFixed32();
        break;
    }
    default: {
        err = fmt.Errorf("Unexpected wire type (%d)"u8, wireType);
        break;
    }}

    return err;
}

internal static error /*err*/ SkipGroup⁔(/*this*/ ref BufferReader b, uint32 tag) {
    error err = default;

    var tagStack = new slice<uint32>(0, 16);
    tagStack = append(tagStack, tag);
    uint32 n = default;
    while (len(tagStack) > 0) {
        (tag, err) = b.DecodeVarint32();
        if (err != nil) {
            return err;
        }
        switch (((protowire.Type)(int8)((tag & 0x7)))) {
        case var ᴛ when ᴛ == protowire.VarintType: {
            err = b.SkipVarint();
            break;
        }
        case var ᴛ when ᴛ == protowire.Fixed64Type: {
            err = b.Skip(8);
            break;
        }
        case var ᴛ when ᴛ == protowire.BytesType: {
            (n, err) = b.DecodeVarint32();
            if (err == nil) {
                err = b.Skip((nint)n);
            }
            break;
        }
        case var ᴛ when ᴛ == protowire.StartGroupType: {
            tagStack = append(tagStack, tag);
            break;
        }
        case var ᴛ when ᴛ == protowire.Fixed32Type: {
            err = b.SkipFixed32();
            break;
        }
        case var ᴛ when ᴛ == protowire.EndGroupType: {
            if (protoFieldNumber(tagStack[len(tagStack) - 1]) == protoFieldNumber(tag)) {
                tagStack = tagStack.slice(0, len(tagStack) - 1);
            } else {
                err = fmt.Errorf("end group tag %d does not match begin group tag %d at pos %d"u8,
                    protoFieldNumber(tag), protoFieldNumber(tagStack[len(tagStack) - 1]), b.Pos);
            }
            break;
        }}

        if (err != nil) {
            return err;
        }
    }
    return default;
}

internal static error /*err*/ SkipVarint⁔(/*this*/ ref BufferReader b) {
    nint i = b.Pos;

    if (len(b.Buf) - i < 10) {
        var (_, errΔ1) = b.DecodeVarintSlow(); if (errΔ1 != nil) {
            return errΔ1;
        }
        return default;
    }

    if (b.Buf[i] < 0x80) {
        goto @out;
    }
    i++;

    if (b.Buf[i] < 0x80) {
        goto @out;
    }
    i++;

    if (b.Buf[i] < 0x80) {
        goto @out;
    }
    i++;

    if (b.Buf[i] < 0x80) {
        goto @out;
    }
    i++;

    if (b.Buf[i] < 0x80) {
        goto @out;
    }
    i++;

    if (b.Buf[i] < 0x80) {
        goto @out;
    }
    i++;

    if (b.Buf[i] < 0x80) {
        goto @out;
    }
    i++;

    if (b.Buf[i] < 0x80) {
        goto @out;
    }
    i++;

    if (b.Buf[i] < 0x80) {
        goto @out;
    }
    i++;

    if (b.Buf[i] < 0x80) {
        goto @out;
    }
    return errOverflow;

@out:
    b.Pos = i + 1;
    return default;
}

internal static error /*err*/ Skip⁔(/*this*/ ref BufferReader b, nint n) {
    error err = default;

    if (len(b.Buf) < b.Pos + n) {
        return io.ErrUnexpectedEOF;
    }
    b.Pos += n;
    return err;
}

internal static error /*err*/ SkipFixed64⁔(/*this*/ ref BufferReader b) {
    return b.Skip(8);
}

internal static error /*err*/ SkipFixed32⁔(/*this*/ ref BufferReader b) {
    return b.Skip(4);
}

internal static error /*err*/ SkipBytes⁔(/*this*/ ref BufferReader b) {
    error err = default;

    (var n, err) = b.DecodeVarint32();
    if (err != nil) {
        return err;
    }
    return b.Skip((nint)n);
}

internal static bool Done⁔(/*this*/ ref BufferReader b) {
    return b.Pos == len(b.Buf);
}

internal static nint Remaining⁔(/*this*/ ref BufferReader b) {
    return len(b.Buf) - b.Pos;
}

} // end protolazy_package
