// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.encoding;

using io = io_package;
using math = math_package;
using bits = go.math.bits_package;
using errors = go.google.golang.org.protobuf.@internal.errors_package;
using go.google.golang.org.protobuf.@internal;
using go.math;

partial class protowire_package {

partial struct Number /*num:int32*/;

public static Number MinValidNumber => 1;
public static Number FirstReservedNumber => 19000;
public static Number LastReservedNumber => 19999;
public static Number MaxValidNumber => /* 1<<29 - 1 */ 536870911;
public static UntypedInt DefaultRecursionLimit => 10000;

internal static bool IsValid⁔(/*this*/ Number n) {
    return MinValidNumber <= n && n <= MaxValidNumber;
}

partial struct Type /*num:int8*/;

public static Type VarintType => 0;
public static Type Fixed32Type => 5;
public static Type Fixed64Type => 1;
public static Type BytesType => 2;
public static Type StartGroupType => 3;
public static Type EndGroupType => 4;

internal static UntypedInt _ᴛ1ʗ => /* -iota */ 0;
internal static UntypedInt errCodeTruncated => -1;
internal static UntypedInt errCodeFieldNumber => -2;
internal static UntypedInt errCodeOverflow => -3;
internal static UntypedInt errCodeReserved => -4;
internal static UntypedInt errCodeEndGroup => -5;
internal static UntypedInt errCodeRecursionDepth => -6;

internal static error errFieldNumber = errors.New("invalid field number");
internal static error errOverflow = errors.New("variable length integer overflow");
internal static error errReserved = errors.New("cannot parse reserved wire type");
internal static error errEndGroup = errors.New("mismatching end group marker");
internal static error errParse = errors.New("parse error");

public static error ParseError(nint n) {
    if (n >= 0) {
        return default;
    }
    switch (n) {
    case var ᴛ when ᴛ == errCodeTruncated: {
        return io.ErrUnexpectedEOF;
    }
    case var ᴛ when ᴛ == errCodeFieldNumber: {
        return errFieldNumber;
    }
    case var ᴛ when ᴛ == errCodeOverflow: {
        return errOverflow;
    }
    case var ᴛ when ᴛ == errCodeReserved: {
        return errReserved;
    }
    case var ᴛ when ᴛ == errCodeEndGroup: {
        return errEndGroup;
    }
    default: {
        return errParse;
    }}

}

public static (Number, Type, nint) ConsumeField(slice<byte> b) {
    var (num, typ, n) = ConsumeTag(b);
    if (n < 0) {
        return (0, 0, n);
    }
    nint m = ConsumeFieldValue(num, typ, b.slice(n));
    if (m < 0) {
        return (0, 0, m);
    }
    return (num, typ, n + m);
}

public static nint /*n*/ ConsumeFieldValue(Number num, Type typ, slice<byte> b) {
    return consumeFieldValueD(num, typ, b, DefaultRecursionLimit);
}

internal static nint /*n*/ consumeFieldValueD(Number num, Type typ, slice<byte> b, nint depth) {
    nint n = default;

    switch (typ) {
    case var ᴛ when ᴛ == VarintType: {
        (_, n) = ConsumeVarint(b);
        return n;
    }
    case var ᴛ when ᴛ == Fixed32Type: {
        (_, n) = ConsumeFixed32(b);
        return n;
    }
    case var ᴛ when ᴛ == Fixed64Type: {
        (_, n) = ConsumeFixed64(b);
        return n;
    }
    case var ᴛ when ᴛ == BytesType: {
        (_, n) = ConsumeBytes(b);
        return n;
    }
    case var ᴛ when ᴛ == StartGroupType: {
        if (depth < 0) {
            return errCodeRecursionDepth;
        }
        nint n0 = len(b);
        for (;;) {
            var (num2, typ2, nΔ2) = ConsumeTag(b);
            if (nΔ2 < 0) {
                return nΔ2;
            }
            b = b.slice(nΔ2);
            if (typ2 == EndGroupType) {
                if (num != num2) {
                    return errCodeEndGroup;
                }
                return n0 - len(b);
            }

            nΔ2 = consumeFieldValueD(num2, typ2, b, depth - 1);
            if (nΔ2 < 0) {
                return nΔ2;
            }
            b = b.slice(nΔ2);
        }
        break;
    }
    case var ᴛ when ᴛ == EndGroupType: {
        return errCodeEndGroup;
    }
    default: {
        return errCodeReserved;
    }}

}

public static slice<byte> AppendTag(slice<byte> b, Number num, Type typ) {
    return AppendVarint(b, EncodeTag(num, typ));
}

public static (Number, Type, nint) ConsumeTag(slice<byte> b) {
    var (v, n) = ConsumeVarint(b);
    if (n < 0) {
        return (0, 0, n);
    }
    var (num, typ) = DecodeTag(v);
    if (num < MinValidNumber) {
        return (0, 0, errCodeFieldNumber);
    }
    return (num, typ, n);
}

public static nint SizeTag(Number num) {
    return SizeVarint(EncodeTag(num, 0));
}

public static slice<byte> AppendVarint(slice<byte> b, uint64 v) {
    switch (ᐧ) {
    case {} when v < (uint64)1 << 7: {
        b = append(b, (byte)v);
        break;
    }
    case {} when v < (uint64)1 << 14: {
        b = append(b,
            (byte)((v >> 0) & 0x7f | 0x80),
            (byte)(v >> 7));
        break;
    }
    case {} when v < (uint64)1 << 21: {
        b = append(b,
            (byte)((v >> 0) & 0x7f | 0x80),
            (byte)((v >> 7) & 0x7f | 0x80),
            (byte)(v >> 14));
        break;
    }
    case {} when v < (uint64)1 << 28: {
        b = append(b,
            (byte)((v >> 0) & 0x7f | 0x80),
            (byte)((v >> 7) & 0x7f | 0x80),
            (byte)((v >> 14) & 0x7f | 0x80),
            (byte)(v >> 21));
        break;
    }
    case {} when v < (uint64)1 << 35: {
        b = append(b,
            (byte)((v >> 0) & 0x7f | 0x80),
            (byte)((v >> 7) & 0x7f | 0x80),
            (byte)((v >> 14) & 0x7f | 0x80),
            (byte)((v >> 21) & 0x7f | 0x80),
            (byte)(v >> 28));
        break;
    }
    case {} when v < (uint64)1 << 42: {
        b = append(b,
            (byte)((v >> 0) & 0x7f | 0x80),
            (byte)((v >> 7) & 0x7f | 0x80),
            (byte)((v >> 14) & 0x7f | 0x80),
            (byte)((v >> 21) & 0x7f | 0x80),
            (byte)((v >> 28) & 0x7f | 0x80),
            (byte)(v >> 35));
        break;
    }
    case {} when v < (uint64)1 << 49: {
        b = append(b,
            (byte)((v >> 0) & 0x7f | 0x80),
            (byte)((v >> 7) & 0x7f | 0x80),
            (byte)((v >> 14) & 0x7f | 0x80),
            (byte)((v >> 21) & 0x7f | 0x80),
            (byte)((v >> 28) & 0x7f | 0x80),
            (byte)((v >> 35) & 0x7f | 0x80),
            (byte)(v >> 42));
        break;
    }
    case {} when v < (uint64)1 << 56: {
        b = append(b,
            (byte)((v >> 0) & 0x7f | 0x80),
            (byte)((v >> 7) & 0x7f | 0x80),
            (byte)((v >> 14) & 0x7f | 0x80),
            (byte)((v >> 21) & 0x7f | 0x80),
            (byte)((v >> 28) & 0x7f | 0x80),
            (byte)((v >> 35) & 0x7f | 0x80),
            (byte)((v >> 42) & 0x7f | 0x80),
            (byte)(v >> 49));
        break;
    }
    case {} when v < (uint64)1 << 63: {
        b = append(b,
            (byte)((v >> 0) & 0x7f | 0x80),
            (byte)((v >> 7) & 0x7f | 0x80),
            (byte)((v >> 14) & 0x7f | 0x80),
            (byte)((v >> 21) & 0x7f | 0x80),
            (byte)((v >> 28) & 0x7f | 0x80),
            (byte)((v >> 35) & 0x7f | 0x80),
            (byte)((v >> 42) & 0x7f | 0x80),
            (byte)((v >> 49) & 0x7f | 0x80),
            (byte)(v >> 56));
        break;
    }
    default: {
        b = append(b,
            (byte)((v >> 0) & 0x7f | 0x80),
            (byte)((v >> 7) & 0x7f | 0x80),
            (byte)((v >> 14) & 0x7f | 0x80),
            (byte)((v >> 21) & 0x7f | 0x80),
            (byte)((v >> 28) & 0x7f | 0x80),
            (byte)((v >> 35) & 0x7f | 0x80),
            (byte)((v >> 42) & 0x7f | 0x80),
            (byte)((v >> 49) & 0x7f | 0x80),
            (byte)((v >> 56) & 0x7f | 0x80),
            (byte)1);
        break;
    }}

    return b;
}

public static (uint64 v, nint n) ConsumeVarint(slice<byte> b) {
    uint64 v = default;

    uint64 y = default;
    if (len(b) <= 0) {
        return (0, errCodeTruncated);
    }
    v = (uint64)b[0];
    if (v < 0x80) {
        return (v, 1);
    }
    v -= 0x80;

    if (len(b) <= 1) {
        return (0, errCodeTruncated);
    }
    y = (uint64)b[1];
    v += (y << 7);
    if (y < 0x80) {
        return (v, 2);
    }
    v -= ((uint64)0x80 << 7);

    if (len(b) <= 2) {
        return (0, errCodeTruncated);
    }
    y = (uint64)b[2];
    v += (y << 14);
    if (y < 0x80) {
        return (v, 3);
    }
    v -= ((uint64)0x80 << 14);

    if (len(b) <= 3) {
        return (0, errCodeTruncated);
    }
    y = (uint64)b[3];
    v += (y << 21);
    if (y < 0x80) {
        return (v, 4);
    }
    v -= ((uint64)0x80 << 21);

    if (len(b) <= 4) {
        return (0, errCodeTruncated);
    }
    y = (uint64)b[4];
    v += (y << 28);
    if (y < 0x80) {
        return (v, 5);
    }
    v -= ((uint64)0x80 << 28);

    if (len(b) <= 5) {
        return (0, errCodeTruncated);
    }
    y = (uint64)b[5];
    v += (y << 35);
    if (y < 0x80) {
        return (v, 6);
    }
    v -= ((uint64)0x80 << 35);

    if (len(b) <= 6) {
        return (0, errCodeTruncated);
    }
    y = (uint64)b[6];
    v += (y << 42);
    if (y < 0x80) {
        return (v, 7);
    }
    v -= ((uint64)0x80 << 42);

    if (len(b) <= 7) {
        return (0, errCodeTruncated);
    }
    y = (uint64)b[7];
    v += (y << 49);
    if (y < 0x80) {
        return (v, 8);
    }
    v -= ((uint64)0x80 << 49);

    if (len(b) <= 8) {
        return (0, errCodeTruncated);
    }
    y = (uint64)b[8];
    v += (y << 56);
    if (y < 0x80) {
        return (v, 9);
    }
    v -= ((uint64)0x80 << 56);

    if (len(b) <= 9) {
        return (0, errCodeTruncated);
    }
    y = (uint64)b[9];
    v += (y << 63);
    if (y < 2) {
        return (v, 10);
    }
    return (0, errCodeOverflow);
}

public static nint SizeVarint(uint64 v) {
    v |= (uint64)(1);

    var log2value = (uint32)bits.LeadingZeros64(v) ^ 63;
    return (nint)((log2value * 9 + (64 + 9)) / 64);
}

public static slice<byte> AppendFixed32(slice<byte> b, uint32 v) {
    return append(b,
        (byte)(v >> 0),
        (byte)(v >> 8),
        (byte)(v >> 16),
        (byte)(v >> 24));
}

public static (uint32 v, nint n) ConsumeFixed32(slice<byte> b) {
    uint32 v = default;

    if (len(b) < 4) {
        return (0, errCodeTruncated);
    }
    v = (uint32)b[0] << 0 | (uint32)b[1] << 8 | (uint32)b[2] << 16 | (uint32)b[3] << 24;
    return (v, 4);
}

public static nint SizeFixed32() {
    return 4;
}

public static slice<byte> AppendFixed64(slice<byte> b, uint64 v) {
    return append(b,
        (byte)(v >> 0),
        (byte)(v >> 8),
        (byte)(v >> 16),
        (byte)(v >> 24),
        (byte)(v >> 32),
        (byte)(v >> 40),
        (byte)(v >> 48),
        (byte)(v >> 56));
}

public static (uint64 v, nint n) ConsumeFixed64(slice<byte> b) {
    uint64 v = default;

    if (len(b) < 8) {
        return (0, errCodeTruncated);
    }
    v = (uint64)b[0] << 0 | (uint64)b[1] << 8 | (uint64)b[2] << 16 | (uint64)b[3] << 24 | (uint64)b[4] << 32 | (uint64)b[5] << 40 | (uint64)b[6] << 48 | (uint64)b[7] << 56;
    return (v, 8);
}

public static nint SizeFixed64() {
    return 8;
}

public static slice<byte> AppendBytes(slice<byte> b, slice<byte> v) {
    return appendꓸꓸꓸ(AppendVarint(b, (uint64)len(v)), v);
}

public static (slice<byte> v, nint n) ConsumeBytes(slice<byte> b) {
    nint n = default;

    (var m, n) = ConsumeVarint(b);
    if (n < 0) {
        return (default, n);
    }
    if (m > (uint64)len(b.slice(n))) {
        return (default, errCodeTruncated);
    }
    return (b.slice(n).slice(0, (nint)(m)), n + (nint)m);
}

public static nint SizeBytes(nint n) {
    return SizeVarint((uint64)n) + n;
}

public static slice<byte> AppendString(slice<byte> b, @string v) {
    return append(AppendVarint(b, (uint64)len(v)), v.ꓸꓸꓸ);
}

public static (@string v, nint n) ConsumeString(slice<byte> b) {
    nint n = default;

    (var bb, n) = ConsumeBytes(b);
    return ((@string)bb, n);
}

public static slice<byte> AppendGroup(slice<byte> b, Number num, slice<byte> v) {
    return AppendVarint(appendꓸꓸꓸ(b, v), EncodeTag(num, EndGroupType));
}

public static (slice<byte> v, nint n) ConsumeGroup(Number num, slice<byte> b) {
    nint n = default;

    n = ConsumeFieldValue(num, StartGroupType, b);
    if (n < 0) {
        return (default, n);
    }
    b = b.slice(0, n);

    while (len(b) > 0 && (byte)(b[len(b) - 1] & 0x7f) == 0) {
        b = b.slice(0, len(b) - 1);
    }
    b = b.slice(0, len(b) - SizeTag(num));
    return (b, n);
}

public static nint SizeGroup(Number num, nint n) {
    return n + SizeTag(num);
}

public static (Number, Type) DecodeTag(uint64 x) {
    if (x >> 3 > (uint64)math.MaxInt32) {
        return (-1, 0);
    }
    return ((Number)(int32)((x >> 3)), (Type)(int8)((x & 7)));
}

public static uint64 EncodeTag(Number num, Type typ) {
    return (uint64)num << 3 | (uint64)((Type)(typ & 7));
}

public static int64 DecodeZigZag(uint64 x) {
    return (int64)(x >> 1) ^ ((int64)x << 63) >> 63;
}

public static uint64 EncodeZigZag(int64 x) {
    return (uint64)(x << 1) ^ (uint64)(x >> 63);
}

public static bool DecodeBool(uint64 x) {
    return x != 0;
}

public static uint64 EncodeBool(bool x) {
    if (x) {
        return 1;
    }
    return 0;
}

} // end protowire_package
