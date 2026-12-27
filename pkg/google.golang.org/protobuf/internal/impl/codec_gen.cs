// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using math = math_package;
using utf8 = unicode.utf8_package;
using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using global::go.google.golang.org.protobuf.encoding;
using global::go.google.golang.org.protobuf.reflect;
using unicode;

partial class impl_package {

internal static nint /*size*/ sizeBool(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Bool().Value;
    var evalᴛ1 = protowire.EncodeBool(v);
    var evalᴛ2 = protowire.SizeVarint(evalᴛ1);
    return f.tagsize + evalᴛ2;
}

internal static (slice<byte>, error) appendBool(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Bool().Value;
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendVarint(b, protowire.EncodeBool(v));
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeBool(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.VarintType) {
        return (@out, errUnknown);
    }
    uint64 v = default;
    nint n = default;
    if (len(b) >= 1 && b[0] < 0x80) {
        v = (uint64)b[0];
        n = 1;
    } else if (len(b) >= 2 && b[1] < 128) {
        v = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
        n = 2;
    } else {
        (v, n) = protowire.ConsumeVarint(b);
    }
    if (n < 0) {
        return (@out, errDecode);
    }
    p.Bool().Value = protowire.DecodeBool(v);
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderBool;
internal static void initᴛcoderBool() { coderBool = new pointerCoderFuncs(
    size: sizeBool,
    marshal: appendBool,
    unmarshal: consumeBool,
    merge: mergeBool
); }

internal static nint /*size*/ sizeBoolNoZero(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Bool().Value;
    if (v == false) {
        return 0;
    }
    var evalᴛ1 = protowire.EncodeBool(v);
    var evalᴛ2 = protowire.SizeVarint(evalᴛ1);
    return f.tagsize + evalᴛ2;
}

internal static (slice<byte>, error) appendBoolNoZero(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Bool().Value;
    if (v == false) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendVarint(b, protowire.EncodeBool(v));
    return (b, default);
}

internal static pointerCoderFuncs coderBoolNoZero;
internal static void initᴛcoderBoolNoZero() { coderBoolNoZero = new pointerCoderFuncs(
    size: sizeBoolNoZero,
    marshal: appendBoolNoZero,
    unmarshal: consumeBool,
    merge: mergeBoolNoZero
); }

internal static nint /*size*/ sizeBoolPtr(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = (p.BoolPtr().ValueSlot).Value;
    var evalᴛ1 = protowire.EncodeBool(v);
    var evalᴛ2 = protowire.SizeVarint(evalᴛ1);
    return f.tagsize + evalᴛ2;
}

internal static (slice<byte>, error) appendBoolPtr(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = (p.BoolPtr().ValueSlot).Value;
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendVarint(b, protowire.EncodeBool(v));
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeBoolPtr(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.VarintType) {
        return (@out, errUnknown);
    }
    uint64 v = default;
    nint n = default;
    if (len(b) >= 1 && b[0] < 0x80) {
        v = (uint64)b[0];
        n = 1;
    } else if (len(b) >= 2 && b[1] < 128) {
        v = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
        n = 2;
    } else {
        (v, n) = protowire.ConsumeVarint(b);
    }
    if (n < 0) {
        return (@out, errDecode);
    }
    var vp = p.BoolPtr();
    if (vp.ValueSlot == nil) {
        global::go.golib.HeaderStore.StoreSlot(vp, @new<bool>());
    }
    var evalᴛ1 = protowire.DecodeBool(v);
    (vp.ValueSlot).Value = evalᴛ1;
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderBoolPtr;
internal static void initᴛcoderBoolPtr() { coderBoolPtr = new pointerCoderFuncs(
    size: sizeBoolPtr,
    marshal: appendBoolPtr,
    unmarshal: consumeBoolPtr,
    merge: mergeBoolPtr
); }

internal static nint /*size*/ sizeBoolSlice(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    nint size = default;
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.BoolSlice().ValueSlot;
    foreach (var (_, v) in range(s)) {
        var evalᴛ1 = protowire.EncodeBool(v);
        var evalᴛ2 = protowire.SizeVarint(evalᴛ1);
        size += f.tagsize + evalᴛ2;
    }
    return size;
}

internal static (slice<byte>, error) appendBoolSlice(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.BoolSlice().ValueSlot;
    foreach (var (_, v) in range(s)) {
        b = protowire.AppendVarint(b, f.wiretag);
        b = protowire.AppendVarint(b, protowire.EncodeBool(v));
    }
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeBoolSlice(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    var sp = p.BoolSlice();
    if (wtyp == protowire.BytesType) {
        var (bΔ1, nΔ1) = protowire.ConsumeBytes(b);
        if (nΔ1 < 0) {
            return (@out, errDecode);
        }
        nint count = 0;
        foreach (var (_, vΔ1) in range(bΔ1)) {
            if (vΔ1 < 0x80) {
                count++;
            }
        }
        if (count > 0) {
            p.growBoolSlice(count);
        }
        var s = sp.ValueSlot;
        while (len(bΔ1) > 0) {
            uint64 vΔ2 = default;
            nint nΔ2 = default;
            if (len(bΔ1) >= 1 && bΔ1[0] < 0x80) {
                vΔ2 = (uint64)bΔ1[0];
                nΔ2 = 1;
            } else if (len(bΔ1) >= 2 && bΔ1[1] < 128) {
                vΔ2 = (uint64)((byte)(bΔ1[0] & 0x7f)) + ((uint64)bΔ1[1] << 7);
                nΔ2 = 2;
            } else {
                (vΔ2, nΔ2) = protowire.ConsumeVarint(bΔ1);
            }
            if (nΔ2 < 0) {
                return (@out, errDecode);
            }
            s = append(s, protowire.DecodeBool(vΔ2));
            bΔ1 = bΔ1.slice(nΔ2);
        }
        sp.ValueSlot = s;
        @out.n = nΔ1;
        return (@out, default);
    }
    if (wtyp != protowire.VarintType) {
        return (@out, errUnknown);
    }
    uint64 v = default;
    nint n = default;
    if (len(b) >= 1 && b[0] < 0x80) {
        v = (uint64)b[0];
        n = 1;
    } else if (len(b) >= 2 && b[1] < 128) {
        v = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
        n = 2;
    } else {
        (v, n) = protowire.ConsumeVarint(b);
    }
    if (n < 0) {
        return (@out, errDecode);
    }
    var evalᴛ1 = protowire.DecodeBool(v);
    sp.ValueSlot = append(sp.ValueSlot, evalᴛ1);
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderBoolSlice;
internal static void initᴛcoderBoolSlice() { coderBoolSlice = new pointerCoderFuncs(
    size: sizeBoolSlice,
    marshal: appendBoolSlice,
    unmarshal: consumeBoolSlice,
    merge: mergeBoolSlice
); }

internal static nint /*size*/ sizeBoolPackedSlice(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.BoolSlice().ValueSlot;
    if (len(s) == 0) {
        return 0;
    }
    nint n = 0;
    foreach (var (_, v) in range(s)) {
        n += protowire.SizeVarint(protowire.EncodeBool(v));
    }
    var evalᴛ1 = protowire.SizeBytes(n);
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendBoolPackedSlice(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.BoolSlice().ValueSlot;
    if (len(s) == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, f.wiretag);
    nint n = 0;
    foreach (var (_, v) in range(s)) {
        n += protowire.SizeVarint(protowire.EncodeBool(v));
    }
    b = protowire.AppendVarint(b, (uint64)n);
    foreach (var (_, v) in range(s)) {
        b = protowire.AppendVarint(b, protowire.EncodeBool(v));
    }
    return (b, default);
}

internal static pointerCoderFuncs coderBoolPackedSlice;
internal static void initᴛcoderBoolPackedSlice() { coderBoolPackedSlice = new pointerCoderFuncs(
    size: sizeBoolPackedSlice,
    marshal: appendBoolPackedSlice,
    unmarshal: consumeBoolSlice,
    merge: mergeBoolSlice
); }

internal static nint sizeBoolValue(protoreflect.Value v, nint tagsize, marshalOptions opts) {
    return tagsize + protowire.SizeVarint(protowire.EncodeBool(v.Bool()));
}

internal static (slice<byte>, error) appendBoolValue(slice<byte> b, protoreflect.Value v, uint64 wiretag, marshalOptions opts) {
    b = protowire.AppendVarint(b, wiretag);
    b = protowire.AppendVarint(b, protowire.EncodeBool(v.Bool()));
    return (b, default);
}

internal static (protoreflect.Value, unmarshalOutput @out, error err) consumeBoolValue(slice<byte> b, protoreflect.Value _Δp1, protowire.Number _Δp2, protowire.Type wtyp, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.VarintType) {
        return (new protoreflect.Value(), @out, errUnknown);
    }
    uint64 v = default;
    nint n = default;
    if (len(b) >= 1 && b[0] < 0x80) {
        v = (uint64)b[0];
        n = 1;
    } else if (len(b) >= 2 && b[1] < 128) {
        v = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
        n = 2;
    } else {
        (v, n) = protowire.ConsumeVarint(b);
    }
    if (n < 0) {
        return (new protoreflect.Value(), @out, errDecode);
    }
    @out.n = n;
    return (protoreflect.ValueOfBool(protowire.DecodeBool(v)), @out, default);
}

internal static valueCoderFuncs coderBoolValue;
internal static void initᴛcoderBoolValue() { coderBoolValue = new valueCoderFuncs(
    size: sizeBoolValue,
    marshal: appendBoolValue,
    unmarshal: consumeBoolValue,
    merge: mergeScalarValue
); }

internal static nint /*size*/ sizeBoolSliceValue(protoreflect.Value listv, nint tagsize, marshalOptions opts) {
    nint size = default;

    var list = listv.List();
    for ((nint i, nint llen) = (0, list.Len()); i < llen; i++) {
        var v = list.Get(i);
        size += tagsize + protowire.SizeVarint(protowire.EncodeBool(v.Bool()));
    }
    return size;
}

internal static (slice<byte>, error) appendBoolSliceValue(slice<byte> b, protoreflect.Value listv, uint64 wiretag, marshalOptions opts) {
    var list = listv.List();
    for ((nint i, nint llen) = (0, list.Len()); i < llen; i++) {
        var v = list.Get(i);
        b = protowire.AppendVarint(b, wiretag);
        b = protowire.AppendVarint(b, protowire.EncodeBool(v.Bool()));
    }
    return (b, default);
}

internal static (protoreflect.Value, unmarshalOutput @out, error err) consumeBoolSliceValue(slice<byte> b, protoreflect.Value listv, protowire.Number _, protowire.Type wtyp, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    var list = listv.List();
    if (wtyp == protowire.BytesType) {
        var (bΔ1, nΔ1) = protowire.ConsumeBytes(b);
        if (nΔ1 < 0) {
            return (new protoreflect.Value(), @out, errDecode);
        }
        while (len(bΔ1) > 0) {
            uint64 vΔ1 = default;
            nint nΔ2 = default;
            if (len(bΔ1) >= 1 && bΔ1[0] < 0x80) {
                vΔ1 = (uint64)bΔ1[0];
                nΔ2 = 1;
            } else if (len(bΔ1) >= 2 && bΔ1[1] < 128) {
                vΔ1 = (uint64)((byte)(bΔ1[0] & 0x7f)) + ((uint64)bΔ1[1] << 7);
                nΔ2 = 2;
            } else {
                (vΔ1, nΔ2) = protowire.ConsumeVarint(bΔ1);
            }
            if (nΔ2 < 0) {
                return (new protoreflect.Value(), @out, errDecode);
            }
            list.Append(protoreflect.ValueOfBool(protowire.DecodeBool(vΔ1)));
            bΔ1 = bΔ1.slice(nΔ2);
        }
        @out.n = nΔ1;
        return (listv, @out, default);
    }
    if (wtyp != protowire.VarintType) {
        return (new protoreflect.Value(), @out, errUnknown);
    }
    uint64 v = default;
    nint n = default;
    if (len(b) >= 1 && b[0] < 0x80) {
        v = (uint64)b[0];
        n = 1;
    } else if (len(b) >= 2 && b[1] < 128) {
        v = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
        n = 2;
    } else {
        (v, n) = protowire.ConsumeVarint(b);
    }
    if (n < 0) {
        return (new protoreflect.Value(), @out, errDecode);
    }
    list.Append(protoreflect.ValueOfBool(protowire.DecodeBool(v)));
    @out.n = n;
    return (listv, @out, default);
}

internal static valueCoderFuncs coderBoolSliceValue;
internal static void initᴛcoderBoolSliceValue() { coderBoolSliceValue = new valueCoderFuncs(
    size: sizeBoolSliceValue,
    marshal: appendBoolSliceValue,
    unmarshal: consumeBoolSliceValue,
    merge: mergeListValue
); }

internal static nint /*size*/ sizeBoolPackedSliceValue(protoreflect.Value listv, nint tagsize, marshalOptions opts) {
    var list = listv.List();
    nint llen = list.Len();
    if (llen == 0) {
        return 0;
    }
    nint n = 0;
    for ((nint i, nint llenΔ1) = (0, llen); i < llenΔ1; i++) {
        var v = list.Get(i);
        n += protowire.SizeVarint(protowire.EncodeBool(v.Bool()));
    }
    return tagsize + protowire.SizeBytes(n);
}

internal static (slice<byte>, error) appendBoolPackedSliceValue(slice<byte> b, protoreflect.Value listv, uint64 wiretag, marshalOptions opts) {
    var list = listv.List();
    nint llen = list.Len();
    if (llen == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, wiretag);
    nint n = 0;
    for (nint i = 0; i < llen; i++) {
        var v = list.Get(i);
        n += protowire.SizeVarint(protowire.EncodeBool(v.Bool()));
    }
    b = protowire.AppendVarint(b, (uint64)n);
    for (nint i = 0; i < llen; i++) {
        var v = list.Get(i);
        b = protowire.AppendVarint(b, protowire.EncodeBool(v.Bool()));
    }
    return (b, default);
}

internal static valueCoderFuncs coderBoolPackedSliceValue;
internal static void initᴛcoderBoolPackedSliceValue() { coderBoolPackedSliceValue = new valueCoderFuncs(
    size: sizeBoolPackedSliceValue,
    marshal: appendBoolPackedSliceValue,
    unmarshal: consumeBoolSliceValue,
    merge: mergeListValue
); }

internal static nint sizeEnumValue(protoreflect.Value v, nint tagsize, marshalOptions opts) {
    return tagsize + protowire.SizeVarint((uint64)v.Enum());
}

internal static (slice<byte>, error) appendEnumValue(slice<byte> b, protoreflect.Value v, uint64 wiretag, marshalOptions opts) {
    b = protowire.AppendVarint(b, wiretag);
    b = protowire.AppendVarint(b, (uint64)v.Enum());
    return (b, default);
}

internal static (protoreflect.Value, unmarshalOutput @out, error err) consumeEnumValue(slice<byte> b, protoreflect.Value _Δp1, protowire.Number _Δp2, protowire.Type wtyp, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.VarintType) {
        return (new protoreflect.Value(), @out, errUnknown);
    }
    uint64 v = default;
    nint n = default;
    if (len(b) >= 1 && b[0] < 0x80) {
        v = (uint64)b[0];
        n = 1;
    } else if (len(b) >= 2 && b[1] < 128) {
        v = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
        n = 2;
    } else {
        (v, n) = protowire.ConsumeVarint(b);
    }
    if (n < 0) {
        return (new protoreflect.Value(), @out, errDecode);
    }
    @out.n = n;
    return (protoreflect.ValueOfEnum((protoreflect.EnumNumber)(int32)v), @out, default);
}

internal static valueCoderFuncs coderEnumValue;
internal static void initᴛcoderEnumValue() { coderEnumValue = new valueCoderFuncs(
    size: sizeEnumValue,
    marshal: appendEnumValue,
    unmarshal: consumeEnumValue,
    merge: mergeScalarValue
); }

internal static nint /*size*/ sizeEnumSliceValue(protoreflect.Value listv, nint tagsize, marshalOptions opts) {
    nint size = default;

    var list = listv.List();
    for ((nint i, nint llen) = (0, list.Len()); i < llen; i++) {
        var v = list.Get(i);
        size += tagsize + protowire.SizeVarint((uint64)v.Enum());
    }
    return size;
}

internal static (slice<byte>, error) appendEnumSliceValue(slice<byte> b, protoreflect.Value listv, uint64 wiretag, marshalOptions opts) {
    var list = listv.List();
    for ((nint i, nint llen) = (0, list.Len()); i < llen; i++) {
        var v = list.Get(i);
        b = protowire.AppendVarint(b, wiretag);
        b = protowire.AppendVarint(b, (uint64)v.Enum());
    }
    return (b, default);
}

internal static (protoreflect.Value, unmarshalOutput @out, error err) consumeEnumSliceValue(slice<byte> b, protoreflect.Value listv, protowire.Number _, protowire.Type wtyp, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    var list = listv.List();
    if (wtyp == protowire.BytesType) {
        var (bΔ1, nΔ1) = protowire.ConsumeBytes(b);
        if (nΔ1 < 0) {
            return (new protoreflect.Value(), @out, errDecode);
        }
        while (len(bΔ1) > 0) {
            uint64 vΔ1 = default;
            nint nΔ2 = default;
            if (len(bΔ1) >= 1 && bΔ1[0] < 0x80) {
                vΔ1 = (uint64)bΔ1[0];
                nΔ2 = 1;
            } else if (len(bΔ1) >= 2 && bΔ1[1] < 128) {
                vΔ1 = (uint64)((byte)(bΔ1[0] & 0x7f)) + ((uint64)bΔ1[1] << 7);
                nΔ2 = 2;
            } else {
                (vΔ1, nΔ2) = protowire.ConsumeVarint(bΔ1);
            }
            if (nΔ2 < 0) {
                return (new protoreflect.Value(), @out, errDecode);
            }
            list.Append(protoreflect.ValueOfEnum((protoreflect.EnumNumber)(int32)vΔ1));
            bΔ1 = bΔ1.slice(nΔ2);
        }
        @out.n = nΔ1;
        return (listv, @out, default);
    }
    if (wtyp != protowire.VarintType) {
        return (new protoreflect.Value(), @out, errUnknown);
    }
    uint64 v = default;
    nint n = default;
    if (len(b) >= 1 && b[0] < 0x80) {
        v = (uint64)b[0];
        n = 1;
    } else if (len(b) >= 2 && b[1] < 128) {
        v = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
        n = 2;
    } else {
        (v, n) = protowire.ConsumeVarint(b);
    }
    if (n < 0) {
        return (new protoreflect.Value(), @out, errDecode);
    }
    list.Append(protoreflect.ValueOfEnum((protoreflect.EnumNumber)(int32)v));
    @out.n = n;
    return (listv, @out, default);
}

internal static valueCoderFuncs coderEnumSliceValue;
internal static void initᴛcoderEnumSliceValue() { coderEnumSliceValue = new valueCoderFuncs(
    size: sizeEnumSliceValue,
    marshal: appendEnumSliceValue,
    unmarshal: consumeEnumSliceValue,
    merge: mergeListValue
); }

internal static nint /*size*/ sizeEnumPackedSliceValue(protoreflect.Value listv, nint tagsize, marshalOptions opts) {
    var list = listv.List();
    nint llen = list.Len();
    if (llen == 0) {
        return 0;
    }
    nint n = 0;
    for ((nint i, nint llenΔ1) = (0, llen); i < llenΔ1; i++) {
        var v = list.Get(i);
        n += protowire.SizeVarint((uint64)v.Enum());
    }
    return tagsize + protowire.SizeBytes(n);
}

internal static (slice<byte>, error) appendEnumPackedSliceValue(slice<byte> b, protoreflect.Value listv, uint64 wiretag, marshalOptions opts) {
    var list = listv.List();
    nint llen = list.Len();
    if (llen == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, wiretag);
    nint n = 0;
    for (nint i = 0; i < llen; i++) {
        var v = list.Get(i);
        n += protowire.SizeVarint((uint64)v.Enum());
    }
    b = protowire.AppendVarint(b, (uint64)n);
    for (nint i = 0; i < llen; i++) {
        var v = list.Get(i);
        b = protowire.AppendVarint(b, (uint64)v.Enum());
    }
    return (b, default);
}

internal static valueCoderFuncs coderEnumPackedSliceValue;
internal static void initᴛcoderEnumPackedSliceValue() { coderEnumPackedSliceValue = new valueCoderFuncs(
    size: sizeEnumPackedSliceValue,
    marshal: appendEnumPackedSliceValue,
    unmarshal: consumeEnumSliceValue,
    merge: mergeListValue
); }

internal static nint /*size*/ sizeInt32(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Int32().Value;
    var evalᴛ1 = protowire.SizeVarint((uint64)v);
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendInt32(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Int32().Value;
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendVarint(b, (uint64)v);
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeInt32(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.VarintType) {
        return (@out, errUnknown);
    }
    uint64 v = default;
    nint n = default;
    if (len(b) >= 1 && b[0] < 0x80) {
        v = (uint64)b[0];
        n = 1;
    } else if (len(b) >= 2 && b[1] < 128) {
        v = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
        n = 2;
    } else {
        (v, n) = protowire.ConsumeVarint(b);
    }
    if (n < 0) {
        return (@out, errDecode);
    }
    p.Int32().Value = (int32)v;
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderInt32;
internal static void initᴛcoderInt32() { coderInt32 = new pointerCoderFuncs(
    size: sizeInt32,
    marshal: appendInt32,
    unmarshal: consumeInt32,
    merge: mergeInt32
); }

internal static nint /*size*/ sizeInt32NoZero(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Int32().Value;
    if (v == 0) {
        return 0;
    }
    var evalᴛ1 = protowire.SizeVarint((uint64)v);
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendInt32NoZero(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Int32().Value;
    if (v == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendVarint(b, (uint64)v);
    return (b, default);
}

internal static pointerCoderFuncs coderInt32NoZero;
internal static void initᴛcoderInt32NoZero() { coderInt32NoZero = new pointerCoderFuncs(
    size: sizeInt32NoZero,
    marshal: appendInt32NoZero,
    unmarshal: consumeInt32,
    merge: mergeInt32NoZero
); }

internal static nint /*size*/ sizeInt32Ptr(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = (p.Int32Ptr().ValueSlot).Value;
    var evalᴛ1 = protowire.SizeVarint((uint64)v);
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendInt32Ptr(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = (p.Int32Ptr().ValueSlot).Value;
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendVarint(b, (uint64)v);
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeInt32Ptr(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.VarintType) {
        return (@out, errUnknown);
    }
    uint64 v = default;
    nint n = default;
    if (len(b) >= 1 && b[0] < 0x80) {
        v = (uint64)b[0];
        n = 1;
    } else if (len(b) >= 2 && b[1] < 128) {
        v = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
        n = 2;
    } else {
        (v, n) = protowire.ConsumeVarint(b);
    }
    if (n < 0) {
        return (@out, errDecode);
    }
    var vp = p.Int32Ptr();
    if (vp.ValueSlot == nil) {
        global::go.golib.HeaderStore.StoreSlot(vp, @new<int32>());
    }
    (vp.ValueSlot).Value = (int32)v;
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderInt32Ptr;
internal static void initᴛcoderInt32Ptr() { coderInt32Ptr = new pointerCoderFuncs(
    size: sizeInt32Ptr,
    marshal: appendInt32Ptr,
    unmarshal: consumeInt32Ptr,
    merge: mergeInt32Ptr
); }

internal static nint /*size*/ sizeInt32Slice(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    nint size = default;
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Int32Slice().ValueSlot;
    foreach (var (_, v) in range(s)) {
        var evalᴛ1 = protowire.SizeVarint((uint64)v);
        size += f.tagsize + evalᴛ1;
    }
    return size;
}

internal static (slice<byte>, error) appendInt32Slice(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Int32Slice().ValueSlot;
    foreach (var (_, v) in range(s)) {
        b = protowire.AppendVarint(b, f.wiretag);
        b = protowire.AppendVarint(b, (uint64)v);
    }
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeInt32Slice(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    var sp = p.Int32Slice();
    if (wtyp == protowire.BytesType) {
        var (bΔ1, nΔ1) = protowire.ConsumeBytes(b);
        if (nΔ1 < 0) {
            return (@out, errDecode);
        }
        nint count = 0;
        foreach (var (_, vΔ1) in range(bΔ1)) {
            if (vΔ1 < 0x80) {
                count++;
            }
        }
        if (count > 0) {
            p.growInt32Slice(count);
        }
        var s = sp.ValueSlot;
        while (len(bΔ1) > 0) {
            uint64 vΔ2 = default;
            nint nΔ2 = default;
            if (len(bΔ1) >= 1 && bΔ1[0] < 0x80) {
                vΔ2 = (uint64)bΔ1[0];
                nΔ2 = 1;
            } else if (len(bΔ1) >= 2 && bΔ1[1] < 128) {
                vΔ2 = (uint64)((byte)(bΔ1[0] & 0x7f)) + ((uint64)bΔ1[1] << 7);
                nΔ2 = 2;
            } else {
                (vΔ2, nΔ2) = protowire.ConsumeVarint(bΔ1);
            }
            if (nΔ2 < 0) {
                return (@out, errDecode);
            }
            s = append(s, (int32)vΔ2);
            bΔ1 = bΔ1.slice(nΔ2);
        }
        sp.ValueSlot = s;
        @out.n = nΔ1;
        return (@out, default);
    }
    if (wtyp != protowire.VarintType) {
        return (@out, errUnknown);
    }
    uint64 v = default;
    nint n = default;
    if (len(b) >= 1 && b[0] < 0x80) {
        v = (uint64)b[0];
        n = 1;
    } else if (len(b) >= 2 && b[1] < 128) {
        v = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
        n = 2;
    } else {
        (v, n) = protowire.ConsumeVarint(b);
    }
    if (n < 0) {
        return (@out, errDecode);
    }
    sp.ValueSlot = append(sp.ValueSlot, (int32)v);
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderInt32Slice;
internal static void initᴛcoderInt32Slice() { coderInt32Slice = new pointerCoderFuncs(
    size: sizeInt32Slice,
    marshal: appendInt32Slice,
    unmarshal: consumeInt32Slice,
    merge: mergeInt32Slice
); }

internal static nint /*size*/ sizeInt32PackedSlice(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Int32Slice().ValueSlot;
    if (len(s) == 0) {
        return 0;
    }
    nint n = 0;
    foreach (var (_, v) in range(s)) {
        n += protowire.SizeVarint((uint64)v);
    }
    var evalᴛ1 = protowire.SizeBytes(n);
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendInt32PackedSlice(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Int32Slice().ValueSlot;
    if (len(s) == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, f.wiretag);
    nint n = 0;
    foreach (var (_, v) in range(s)) {
        n += protowire.SizeVarint((uint64)v);
    }
    b = protowire.AppendVarint(b, (uint64)n);
    foreach (var (_, v) in range(s)) {
        b = protowire.AppendVarint(b, (uint64)v);
    }
    return (b, default);
}

internal static pointerCoderFuncs coderInt32PackedSlice;
internal static void initᴛcoderInt32PackedSlice() { coderInt32PackedSlice = new pointerCoderFuncs(
    size: sizeInt32PackedSlice,
    marshal: appendInt32PackedSlice,
    unmarshal: consumeInt32Slice,
    merge: mergeInt32Slice
); }

internal static nint sizeInt32Value(protoreflect.Value v, nint tagsize, marshalOptions opts) {
    return tagsize + protowire.SizeVarint((uint64)(int32)v.Int());
}

internal static (slice<byte>, error) appendInt32Value(slice<byte> b, protoreflect.Value v, uint64 wiretag, marshalOptions opts) {
    b = protowire.AppendVarint(b, wiretag);
    b = protowire.AppendVarint(b, (uint64)(int32)v.Int());
    return (b, default);
}

internal static (protoreflect.Value, unmarshalOutput @out, error err) consumeInt32Value(slice<byte> b, protoreflect.Value _Δp1, protowire.Number _Δp2, protowire.Type wtyp, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.VarintType) {
        return (new protoreflect.Value(), @out, errUnknown);
    }
    uint64 v = default;
    nint n = default;
    if (len(b) >= 1 && b[0] < 0x80) {
        v = (uint64)b[0];
        n = 1;
    } else if (len(b) >= 2 && b[1] < 128) {
        v = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
        n = 2;
    } else {
        (v, n) = protowire.ConsumeVarint(b);
    }
    if (n < 0) {
        return (new protoreflect.Value(), @out, errDecode);
    }
    @out.n = n;
    return (protoreflect.ValueOfInt32((int32)v), @out, default);
}

internal static valueCoderFuncs coderInt32Value;
internal static void initᴛcoderInt32Value() { coderInt32Value = new valueCoderFuncs(
    size: sizeInt32Value,
    marshal: appendInt32Value,
    unmarshal: consumeInt32Value,
    merge: mergeScalarValue
); }

internal static nint /*size*/ sizeInt32SliceValue(protoreflect.Value listv, nint tagsize, marshalOptions opts) {
    nint size = default;

    var list = listv.List();
    for ((nint i, nint llen) = (0, list.Len()); i < llen; i++) {
        var v = list.Get(i);
        size += tagsize + protowire.SizeVarint((uint64)(int32)v.Int());
    }
    return size;
}

internal static (slice<byte>, error) appendInt32SliceValue(slice<byte> b, protoreflect.Value listv, uint64 wiretag, marshalOptions opts) {
    var list = listv.List();
    for ((nint i, nint llen) = (0, list.Len()); i < llen; i++) {
        var v = list.Get(i);
        b = protowire.AppendVarint(b, wiretag);
        b = protowire.AppendVarint(b, (uint64)(int32)v.Int());
    }
    return (b, default);
}

internal static (protoreflect.Value, unmarshalOutput @out, error err) consumeInt32SliceValue(slice<byte> b, protoreflect.Value listv, protowire.Number _, protowire.Type wtyp, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    var list = listv.List();
    if (wtyp == protowire.BytesType) {
        var (bΔ1, nΔ1) = protowire.ConsumeBytes(b);
        if (nΔ1 < 0) {
            return (new protoreflect.Value(), @out, errDecode);
        }
        while (len(bΔ1) > 0) {
            uint64 vΔ1 = default;
            nint nΔ2 = default;
            if (len(bΔ1) >= 1 && bΔ1[0] < 0x80) {
                vΔ1 = (uint64)bΔ1[0];
                nΔ2 = 1;
            } else if (len(bΔ1) >= 2 && bΔ1[1] < 128) {
                vΔ1 = (uint64)((byte)(bΔ1[0] & 0x7f)) + ((uint64)bΔ1[1] << 7);
                nΔ2 = 2;
            } else {
                (vΔ1, nΔ2) = protowire.ConsumeVarint(bΔ1);
            }
            if (nΔ2 < 0) {
                return (new protoreflect.Value(), @out, errDecode);
            }
            list.Append(protoreflect.ValueOfInt32((int32)vΔ1));
            bΔ1 = bΔ1.slice(nΔ2);
        }
        @out.n = nΔ1;
        return (listv, @out, default);
    }
    if (wtyp != protowire.VarintType) {
        return (new protoreflect.Value(), @out, errUnknown);
    }
    uint64 v = default;
    nint n = default;
    if (len(b) >= 1 && b[0] < 0x80) {
        v = (uint64)b[0];
        n = 1;
    } else if (len(b) >= 2 && b[1] < 128) {
        v = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
        n = 2;
    } else {
        (v, n) = protowire.ConsumeVarint(b);
    }
    if (n < 0) {
        return (new protoreflect.Value(), @out, errDecode);
    }
    list.Append(protoreflect.ValueOfInt32((int32)v));
    @out.n = n;
    return (listv, @out, default);
}

internal static valueCoderFuncs coderInt32SliceValue;
internal static void initᴛcoderInt32SliceValue() { coderInt32SliceValue = new valueCoderFuncs(
    size: sizeInt32SliceValue,
    marshal: appendInt32SliceValue,
    unmarshal: consumeInt32SliceValue,
    merge: mergeListValue
); }

internal static nint /*size*/ sizeInt32PackedSliceValue(protoreflect.Value listv, nint tagsize, marshalOptions opts) {
    var list = listv.List();
    nint llen = list.Len();
    if (llen == 0) {
        return 0;
    }
    nint n = 0;
    for ((nint i, nint llenΔ1) = (0, llen); i < llenΔ1; i++) {
        var v = list.Get(i);
        n += protowire.SizeVarint((uint64)(int32)v.Int());
    }
    return tagsize + protowire.SizeBytes(n);
}

internal static (slice<byte>, error) appendInt32PackedSliceValue(slice<byte> b, protoreflect.Value listv, uint64 wiretag, marshalOptions opts) {
    var list = listv.List();
    nint llen = list.Len();
    if (llen == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, wiretag);
    nint n = 0;
    for (nint i = 0; i < llen; i++) {
        var v = list.Get(i);
        n += protowire.SizeVarint((uint64)(int32)v.Int());
    }
    b = protowire.AppendVarint(b, (uint64)n);
    for (nint i = 0; i < llen; i++) {
        var v = list.Get(i);
        b = protowire.AppendVarint(b, (uint64)(int32)v.Int());
    }
    return (b, default);
}

internal static valueCoderFuncs coderInt32PackedSliceValue;
internal static void initᴛcoderInt32PackedSliceValue() { coderInt32PackedSliceValue = new valueCoderFuncs(
    size: sizeInt32PackedSliceValue,
    marshal: appendInt32PackedSliceValue,
    unmarshal: consumeInt32SliceValue,
    merge: mergeListValue
); }

internal static nint /*size*/ sizeSint32(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Int32().Value;
    var evalᴛ1 = protowire.EncodeZigZag((int64)v);
    var evalᴛ2 = protowire.SizeVarint(evalᴛ1);
    return f.tagsize + evalᴛ2;
}

internal static (slice<byte>, error) appendSint32(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Int32().Value;
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendVarint(b, protowire.EncodeZigZag((int64)v));
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeSint32(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.VarintType) {
        return (@out, errUnknown);
    }
    uint64 v = default;
    nint n = default;
    if (len(b) >= 1 && b[0] < 0x80) {
        v = (uint64)b[0];
        n = 1;
    } else if (len(b) >= 2 && b[1] < 128) {
        v = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
        n = 2;
    } else {
        (v, n) = protowire.ConsumeVarint(b);
    }
    if (n < 0) {
        return (@out, errDecode);
    }
    p.Int32().Value = (int32)protowire.DecodeZigZag(v & (uint64)math.MaxUint32);
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderSint32;
internal static void initᴛcoderSint32() { coderSint32 = new pointerCoderFuncs(
    size: sizeSint32,
    marshal: appendSint32,
    unmarshal: consumeSint32,
    merge: mergeInt32
); }

internal static nint /*size*/ sizeSint32NoZero(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Int32().Value;
    if (v == 0) {
        return 0;
    }
    var evalᴛ1 = protowire.EncodeZigZag((int64)v);
    var evalᴛ2 = protowire.SizeVarint(evalᴛ1);
    return f.tagsize + evalᴛ2;
}

internal static (slice<byte>, error) appendSint32NoZero(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Int32().Value;
    if (v == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendVarint(b, protowire.EncodeZigZag((int64)v));
    return (b, default);
}

internal static pointerCoderFuncs coderSint32NoZero;
internal static void initᴛcoderSint32NoZero() { coderSint32NoZero = new pointerCoderFuncs(
    size: sizeSint32NoZero,
    marshal: appendSint32NoZero,
    unmarshal: consumeSint32,
    merge: mergeInt32NoZero
); }

internal static nint /*size*/ sizeSint32Ptr(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = (p.Int32Ptr().ValueSlot).Value;
    var evalᴛ1 = protowire.EncodeZigZag((int64)v);
    var evalᴛ2 = protowire.SizeVarint(evalᴛ1);
    return f.tagsize + evalᴛ2;
}

internal static (slice<byte>, error) appendSint32Ptr(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = (p.Int32Ptr().ValueSlot).Value;
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendVarint(b, protowire.EncodeZigZag((int64)v));
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeSint32Ptr(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.VarintType) {
        return (@out, errUnknown);
    }
    uint64 v = default;
    nint n = default;
    if (len(b) >= 1 && b[0] < 0x80) {
        v = (uint64)b[0];
        n = 1;
    } else if (len(b) >= 2 && b[1] < 128) {
        v = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
        n = 2;
    } else {
        (v, n) = protowire.ConsumeVarint(b);
    }
    if (n < 0) {
        return (@out, errDecode);
    }
    var vp = p.Int32Ptr();
    if (vp.ValueSlot == nil) {
        global::go.golib.HeaderStore.StoreSlot(vp, @new<int32>());
    }
    var evalᴛ1 = protowire.DecodeZigZag(v & (uint64)math.MaxUint32);
    (vp.ValueSlot).Value = (int32)evalᴛ1;
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderSint32Ptr;
internal static void initᴛcoderSint32Ptr() { coderSint32Ptr = new pointerCoderFuncs(
    size: sizeSint32Ptr,
    marshal: appendSint32Ptr,
    unmarshal: consumeSint32Ptr,
    merge: mergeInt32Ptr
); }

internal static nint /*size*/ sizeSint32Slice(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    nint size = default;
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Int32Slice().ValueSlot;
    foreach (var (_, v) in range(s)) {
        var evalᴛ1 = protowire.EncodeZigZag((int64)v);
        var evalᴛ2 = protowire.SizeVarint(evalᴛ1);
        size += f.tagsize + evalᴛ2;
    }
    return size;
}

internal static (slice<byte>, error) appendSint32Slice(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Int32Slice().ValueSlot;
    foreach (var (_, v) in range(s)) {
        b = protowire.AppendVarint(b, f.wiretag);
        b = protowire.AppendVarint(b, protowire.EncodeZigZag((int64)v));
    }
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeSint32Slice(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    var sp = p.Int32Slice();
    if (wtyp == protowire.BytesType) {
        var (bΔ1, nΔ1) = protowire.ConsumeBytes(b);
        if (nΔ1 < 0) {
            return (@out, errDecode);
        }
        nint count = 0;
        foreach (var (_, vΔ1) in range(bΔ1)) {
            if (vΔ1 < 0x80) {
                count++;
            }
        }
        if (count > 0) {
            p.growInt32Slice(count);
        }
        var s = sp.ValueSlot;
        while (len(bΔ1) > 0) {
            uint64 vΔ2 = default;
            nint nΔ2 = default;
            if (len(bΔ1) >= 1 && bΔ1[0] < 0x80) {
                vΔ2 = (uint64)bΔ1[0];
                nΔ2 = 1;
            } else if (len(bΔ1) >= 2 && bΔ1[1] < 128) {
                vΔ2 = (uint64)((byte)(bΔ1[0] & 0x7f)) + ((uint64)bΔ1[1] << 7);
                nΔ2 = 2;
            } else {
                (vΔ2, nΔ2) = protowire.ConsumeVarint(bΔ1);
            }
            if (nΔ2 < 0) {
                return (@out, errDecode);
            }
            s = append(s, (int32)protowire.DecodeZigZag(vΔ2 & (uint64)math.MaxUint32));
            bΔ1 = bΔ1.slice(nΔ2);
        }
        sp.ValueSlot = s;
        @out.n = nΔ1;
        return (@out, default);
    }
    if (wtyp != protowire.VarintType) {
        return (@out, errUnknown);
    }
    uint64 v = default;
    nint n = default;
    if (len(b) >= 1 && b[0] < 0x80) {
        v = (uint64)b[0];
        n = 1;
    } else if (len(b) >= 2 && b[1] < 128) {
        v = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
        n = 2;
    } else {
        (v, n) = protowire.ConsumeVarint(b);
    }
    if (n < 0) {
        return (@out, errDecode);
    }
    var evalᴛ1 = protowire.DecodeZigZag(v & (uint64)math.MaxUint32);
    sp.ValueSlot = append(sp.ValueSlot, (int32)evalᴛ1);
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderSint32Slice;
internal static void initᴛcoderSint32Slice() { coderSint32Slice = new pointerCoderFuncs(
    size: sizeSint32Slice,
    marshal: appendSint32Slice,
    unmarshal: consumeSint32Slice,
    merge: mergeInt32Slice
); }

internal static nint /*size*/ sizeSint32PackedSlice(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Int32Slice().ValueSlot;
    if (len(s) == 0) {
        return 0;
    }
    nint n = 0;
    foreach (var (_, v) in range(s)) {
        n += protowire.SizeVarint(protowire.EncodeZigZag((int64)v));
    }
    var evalᴛ1 = protowire.SizeBytes(n);
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendSint32PackedSlice(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Int32Slice().ValueSlot;
    if (len(s) == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, f.wiretag);
    nint n = 0;
    foreach (var (_, v) in range(s)) {
        n += protowire.SizeVarint(protowire.EncodeZigZag((int64)v));
    }
    b = protowire.AppendVarint(b, (uint64)n);
    foreach (var (_, v) in range(s)) {
        b = protowire.AppendVarint(b, protowire.EncodeZigZag((int64)v));
    }
    return (b, default);
}

internal static pointerCoderFuncs coderSint32PackedSlice;
internal static void initᴛcoderSint32PackedSlice() { coderSint32PackedSlice = new pointerCoderFuncs(
    size: sizeSint32PackedSlice,
    marshal: appendSint32PackedSlice,
    unmarshal: consumeSint32Slice,
    merge: mergeInt32Slice
); }

internal static nint sizeSint32Value(protoreflect.Value v, nint tagsize, marshalOptions opts) {
    return tagsize + protowire.SizeVarint(protowire.EncodeZigZag((int64)(int32)v.Int()));
}

internal static (slice<byte>, error) appendSint32Value(slice<byte> b, protoreflect.Value v, uint64 wiretag, marshalOptions opts) {
    b = protowire.AppendVarint(b, wiretag);
    b = protowire.AppendVarint(b, protowire.EncodeZigZag((int64)(int32)v.Int()));
    return (b, default);
}

internal static (protoreflect.Value, unmarshalOutput @out, error err) consumeSint32Value(slice<byte> b, protoreflect.Value _Δp1, protowire.Number _Δp2, protowire.Type wtyp, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.VarintType) {
        return (new protoreflect.Value(), @out, errUnknown);
    }
    uint64 v = default;
    nint n = default;
    if (len(b) >= 1 && b[0] < 0x80) {
        v = (uint64)b[0];
        n = 1;
    } else if (len(b) >= 2 && b[1] < 128) {
        v = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
        n = 2;
    } else {
        (v, n) = protowire.ConsumeVarint(b);
    }
    if (n < 0) {
        return (new protoreflect.Value(), @out, errDecode);
    }
    @out.n = n;
    return (protoreflect.ValueOfInt32((int32)protowire.DecodeZigZag(v & (uint64)math.MaxUint32)), @out, default);
}

internal static valueCoderFuncs coderSint32Value;
internal static void initᴛcoderSint32Value() { coderSint32Value = new valueCoderFuncs(
    size: sizeSint32Value,
    marshal: appendSint32Value,
    unmarshal: consumeSint32Value,
    merge: mergeScalarValue
); }

internal static nint /*size*/ sizeSint32SliceValue(protoreflect.Value listv, nint tagsize, marshalOptions opts) {
    nint size = default;

    var list = listv.List();
    for ((nint i, nint llen) = (0, list.Len()); i < llen; i++) {
        var v = list.Get(i);
        size += tagsize + protowire.SizeVarint(protowire.EncodeZigZag((int64)(int32)v.Int()));
    }
    return size;
}

internal static (slice<byte>, error) appendSint32SliceValue(slice<byte> b, protoreflect.Value listv, uint64 wiretag, marshalOptions opts) {
    var list = listv.List();
    for ((nint i, nint llen) = (0, list.Len()); i < llen; i++) {
        var v = list.Get(i);
        b = protowire.AppendVarint(b, wiretag);
        b = protowire.AppendVarint(b, protowire.EncodeZigZag((int64)(int32)v.Int()));
    }
    return (b, default);
}

internal static (protoreflect.Value, unmarshalOutput @out, error err) consumeSint32SliceValue(slice<byte> b, protoreflect.Value listv, protowire.Number _, protowire.Type wtyp, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    var list = listv.List();
    if (wtyp == protowire.BytesType) {
        var (bΔ1, nΔ1) = protowire.ConsumeBytes(b);
        if (nΔ1 < 0) {
            return (new protoreflect.Value(), @out, errDecode);
        }
        while (len(bΔ1) > 0) {
            uint64 vΔ1 = default;
            nint nΔ2 = default;
            if (len(bΔ1) >= 1 && bΔ1[0] < 0x80) {
                vΔ1 = (uint64)bΔ1[0];
                nΔ2 = 1;
            } else if (len(bΔ1) >= 2 && bΔ1[1] < 128) {
                vΔ1 = (uint64)((byte)(bΔ1[0] & 0x7f)) + ((uint64)bΔ1[1] << 7);
                nΔ2 = 2;
            } else {
                (vΔ1, nΔ2) = protowire.ConsumeVarint(bΔ1);
            }
            if (nΔ2 < 0) {
                return (new protoreflect.Value(), @out, errDecode);
            }
            list.Append(protoreflect.ValueOfInt32((int32)protowire.DecodeZigZag(vΔ1 & (uint64)math.MaxUint32)));
            bΔ1 = bΔ1.slice(nΔ2);
        }
        @out.n = nΔ1;
        return (listv, @out, default);
    }
    if (wtyp != protowire.VarintType) {
        return (new protoreflect.Value(), @out, errUnknown);
    }
    uint64 v = default;
    nint n = default;
    if (len(b) >= 1 && b[0] < 0x80) {
        v = (uint64)b[0];
        n = 1;
    } else if (len(b) >= 2 && b[1] < 128) {
        v = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
        n = 2;
    } else {
        (v, n) = protowire.ConsumeVarint(b);
    }
    if (n < 0) {
        return (new protoreflect.Value(), @out, errDecode);
    }
    list.Append(protoreflect.ValueOfInt32((int32)protowire.DecodeZigZag(v & (uint64)math.MaxUint32)));
    @out.n = n;
    return (listv, @out, default);
}

internal static valueCoderFuncs coderSint32SliceValue;
internal static void initᴛcoderSint32SliceValue() { coderSint32SliceValue = new valueCoderFuncs(
    size: sizeSint32SliceValue,
    marshal: appendSint32SliceValue,
    unmarshal: consumeSint32SliceValue,
    merge: mergeListValue
); }

internal static nint /*size*/ sizeSint32PackedSliceValue(protoreflect.Value listv, nint tagsize, marshalOptions opts) {
    var list = listv.List();
    nint llen = list.Len();
    if (llen == 0) {
        return 0;
    }
    nint n = 0;
    for ((nint i, nint llenΔ1) = (0, llen); i < llenΔ1; i++) {
        var v = list.Get(i);
        n += protowire.SizeVarint(protowire.EncodeZigZag((int64)(int32)v.Int()));
    }
    return tagsize + protowire.SizeBytes(n);
}

internal static (slice<byte>, error) appendSint32PackedSliceValue(slice<byte> b, protoreflect.Value listv, uint64 wiretag, marshalOptions opts) {
    var list = listv.List();
    nint llen = list.Len();
    if (llen == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, wiretag);
    nint n = 0;
    for (nint i = 0; i < llen; i++) {
        var v = list.Get(i);
        n += protowire.SizeVarint(protowire.EncodeZigZag((int64)(int32)v.Int()));
    }
    b = protowire.AppendVarint(b, (uint64)n);
    for (nint i = 0; i < llen; i++) {
        var v = list.Get(i);
        b = protowire.AppendVarint(b, protowire.EncodeZigZag((int64)(int32)v.Int()));
    }
    return (b, default);
}

internal static valueCoderFuncs coderSint32PackedSliceValue;
internal static void initᴛcoderSint32PackedSliceValue() { coderSint32PackedSliceValue = new valueCoderFuncs(
    size: sizeSint32PackedSliceValue,
    marshal: appendSint32PackedSliceValue,
    unmarshal: consumeSint32SliceValue,
    merge: mergeListValue
); }

internal static nint /*size*/ sizeUint32(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Uint32().Value;
    var evalᴛ1 = protowire.SizeVarint((uint64)v);
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendUint32(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Uint32().Value;
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendVarint(b, (uint64)v);
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeUint32(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.VarintType) {
        return (@out, errUnknown);
    }
    uint64 v = default;
    nint n = default;
    if (len(b) >= 1 && b[0] < 0x80) {
        v = (uint64)b[0];
        n = 1;
    } else if (len(b) >= 2 && b[1] < 128) {
        v = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
        n = 2;
    } else {
        (v, n) = protowire.ConsumeVarint(b);
    }
    if (n < 0) {
        return (@out, errDecode);
    }
    p.Uint32().Value = (uint32)v;
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderUint32;
internal static void initᴛcoderUint32() { coderUint32 = new pointerCoderFuncs(
    size: sizeUint32,
    marshal: appendUint32,
    unmarshal: consumeUint32,
    merge: mergeUint32
); }

internal static nint /*size*/ sizeUint32NoZero(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Uint32().Value;
    if (v == 0) {
        return 0;
    }
    var evalᴛ1 = protowire.SizeVarint((uint64)v);
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendUint32NoZero(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Uint32().Value;
    if (v == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendVarint(b, (uint64)v);
    return (b, default);
}

internal static pointerCoderFuncs coderUint32NoZero;
internal static void initᴛcoderUint32NoZero() { coderUint32NoZero = new pointerCoderFuncs(
    size: sizeUint32NoZero,
    marshal: appendUint32NoZero,
    unmarshal: consumeUint32,
    merge: mergeUint32NoZero
); }

internal static nint /*size*/ sizeUint32Ptr(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = (p.Uint32Ptr().ValueSlot).Value;
    var evalᴛ1 = protowire.SizeVarint((uint64)v);
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendUint32Ptr(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = (p.Uint32Ptr().ValueSlot).Value;
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendVarint(b, (uint64)v);
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeUint32Ptr(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.VarintType) {
        return (@out, errUnknown);
    }
    uint64 v = default;
    nint n = default;
    if (len(b) >= 1 && b[0] < 0x80) {
        v = (uint64)b[0];
        n = 1;
    } else if (len(b) >= 2 && b[1] < 128) {
        v = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
        n = 2;
    } else {
        (v, n) = protowire.ConsumeVarint(b);
    }
    if (n < 0) {
        return (@out, errDecode);
    }
    var vp = p.Uint32Ptr();
    if (vp.ValueSlot == nil) {
        global::go.golib.HeaderStore.StoreSlot(vp, @new<uint32>());
    }
    (vp.ValueSlot).Value = (uint32)v;
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderUint32Ptr;
internal static void initᴛcoderUint32Ptr() { coderUint32Ptr = new pointerCoderFuncs(
    size: sizeUint32Ptr,
    marshal: appendUint32Ptr,
    unmarshal: consumeUint32Ptr,
    merge: mergeUint32Ptr
); }

internal static nint /*size*/ sizeUint32Slice(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    nint size = default;
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Uint32Slice().ValueSlot;
    foreach (var (_, v) in range(s)) {
        var evalᴛ1 = protowire.SizeVarint((uint64)v);
        size += f.tagsize + evalᴛ1;
    }
    return size;
}

internal static (slice<byte>, error) appendUint32Slice(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Uint32Slice().ValueSlot;
    foreach (var (_, v) in range(s)) {
        b = protowire.AppendVarint(b, f.wiretag);
        b = protowire.AppendVarint(b, (uint64)v);
    }
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeUint32Slice(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    var sp = p.Uint32Slice();
    if (wtyp == protowire.BytesType) {
        var (bΔ1, nΔ1) = protowire.ConsumeBytes(b);
        if (nΔ1 < 0) {
            return (@out, errDecode);
        }
        nint count = 0;
        foreach (var (_, vΔ1) in range(bΔ1)) {
            if (vΔ1 < 0x80) {
                count++;
            }
        }
        if (count > 0) {
            p.growUint32Slice(count);
        }
        var s = sp.ValueSlot;
        while (len(bΔ1) > 0) {
            uint64 vΔ2 = default;
            nint nΔ2 = default;
            if (len(bΔ1) >= 1 && bΔ1[0] < 0x80) {
                vΔ2 = (uint64)bΔ1[0];
                nΔ2 = 1;
            } else if (len(bΔ1) >= 2 && bΔ1[1] < 128) {
                vΔ2 = (uint64)((byte)(bΔ1[0] & 0x7f)) + ((uint64)bΔ1[1] << 7);
                nΔ2 = 2;
            } else {
                (vΔ2, nΔ2) = protowire.ConsumeVarint(bΔ1);
            }
            if (nΔ2 < 0) {
                return (@out, errDecode);
            }
            s = append(s, (uint32)vΔ2);
            bΔ1 = bΔ1.slice(nΔ2);
        }
        sp.ValueSlot = s;
        @out.n = nΔ1;
        return (@out, default);
    }
    if (wtyp != protowire.VarintType) {
        return (@out, errUnknown);
    }
    uint64 v = default;
    nint n = default;
    if (len(b) >= 1 && b[0] < 0x80) {
        v = (uint64)b[0];
        n = 1;
    } else if (len(b) >= 2 && b[1] < 128) {
        v = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
        n = 2;
    } else {
        (v, n) = protowire.ConsumeVarint(b);
    }
    if (n < 0) {
        return (@out, errDecode);
    }
    sp.ValueSlot = append(sp.ValueSlot, (uint32)v);
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderUint32Slice;
internal static void initᴛcoderUint32Slice() { coderUint32Slice = new pointerCoderFuncs(
    size: sizeUint32Slice,
    marshal: appendUint32Slice,
    unmarshal: consumeUint32Slice,
    merge: mergeUint32Slice
); }

internal static nint /*size*/ sizeUint32PackedSlice(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Uint32Slice().ValueSlot;
    if (len(s) == 0) {
        return 0;
    }
    nint n = 0;
    foreach (var (_, v) in range(s)) {
        n += protowire.SizeVarint((uint64)v);
    }
    var evalᴛ1 = protowire.SizeBytes(n);
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendUint32PackedSlice(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Uint32Slice().ValueSlot;
    if (len(s) == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, f.wiretag);
    nint n = 0;
    foreach (var (_, v) in range(s)) {
        n += protowire.SizeVarint((uint64)v);
    }
    b = protowire.AppendVarint(b, (uint64)n);
    foreach (var (_, v) in range(s)) {
        b = protowire.AppendVarint(b, (uint64)v);
    }
    return (b, default);
}

internal static pointerCoderFuncs coderUint32PackedSlice;
internal static void initᴛcoderUint32PackedSlice() { coderUint32PackedSlice = new pointerCoderFuncs(
    size: sizeUint32PackedSlice,
    marshal: appendUint32PackedSlice,
    unmarshal: consumeUint32Slice,
    merge: mergeUint32Slice
); }

internal static nint sizeUint32Value(protoreflect.Value v, nint tagsize, marshalOptions opts) {
    return tagsize + protowire.SizeVarint((uint64)(uint32)v.Uint());
}

internal static (slice<byte>, error) appendUint32Value(slice<byte> b, protoreflect.Value v, uint64 wiretag, marshalOptions opts) {
    b = protowire.AppendVarint(b, wiretag);
    b = protowire.AppendVarint(b, (uint64)(uint32)v.Uint());
    return (b, default);
}

internal static (protoreflect.Value, unmarshalOutput @out, error err) consumeUint32Value(slice<byte> b, protoreflect.Value _Δp1, protowire.Number _Δp2, protowire.Type wtyp, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.VarintType) {
        return (new protoreflect.Value(), @out, errUnknown);
    }
    uint64 v = default;
    nint n = default;
    if (len(b) >= 1 && b[0] < 0x80) {
        v = (uint64)b[0];
        n = 1;
    } else if (len(b) >= 2 && b[1] < 128) {
        v = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
        n = 2;
    } else {
        (v, n) = protowire.ConsumeVarint(b);
    }
    if (n < 0) {
        return (new protoreflect.Value(), @out, errDecode);
    }
    @out.n = n;
    return (protoreflect.ValueOfUint32((uint32)v), @out, default);
}

internal static valueCoderFuncs coderUint32Value;
internal static void initᴛcoderUint32Value() { coderUint32Value = new valueCoderFuncs(
    size: sizeUint32Value,
    marshal: appendUint32Value,
    unmarshal: consumeUint32Value,
    merge: mergeScalarValue
); }

internal static nint /*size*/ sizeUint32SliceValue(protoreflect.Value listv, nint tagsize, marshalOptions opts) {
    nint size = default;

    var list = listv.List();
    for ((nint i, nint llen) = (0, list.Len()); i < llen; i++) {
        var v = list.Get(i);
        size += tagsize + protowire.SizeVarint((uint64)(uint32)v.Uint());
    }
    return size;
}

internal static (slice<byte>, error) appendUint32SliceValue(slice<byte> b, protoreflect.Value listv, uint64 wiretag, marshalOptions opts) {
    var list = listv.List();
    for ((nint i, nint llen) = (0, list.Len()); i < llen; i++) {
        var v = list.Get(i);
        b = protowire.AppendVarint(b, wiretag);
        b = protowire.AppendVarint(b, (uint64)(uint32)v.Uint());
    }
    return (b, default);
}

internal static (protoreflect.Value, unmarshalOutput @out, error err) consumeUint32SliceValue(slice<byte> b, protoreflect.Value listv, protowire.Number _, protowire.Type wtyp, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    var list = listv.List();
    if (wtyp == protowire.BytesType) {
        var (bΔ1, nΔ1) = protowire.ConsumeBytes(b);
        if (nΔ1 < 0) {
            return (new protoreflect.Value(), @out, errDecode);
        }
        while (len(bΔ1) > 0) {
            uint64 vΔ1 = default;
            nint nΔ2 = default;
            if (len(bΔ1) >= 1 && bΔ1[0] < 0x80) {
                vΔ1 = (uint64)bΔ1[0];
                nΔ2 = 1;
            } else if (len(bΔ1) >= 2 && bΔ1[1] < 128) {
                vΔ1 = (uint64)((byte)(bΔ1[0] & 0x7f)) + ((uint64)bΔ1[1] << 7);
                nΔ2 = 2;
            } else {
                (vΔ1, nΔ2) = protowire.ConsumeVarint(bΔ1);
            }
            if (nΔ2 < 0) {
                return (new protoreflect.Value(), @out, errDecode);
            }
            list.Append(protoreflect.ValueOfUint32((uint32)vΔ1));
            bΔ1 = bΔ1.slice(nΔ2);
        }
        @out.n = nΔ1;
        return (listv, @out, default);
    }
    if (wtyp != protowire.VarintType) {
        return (new protoreflect.Value(), @out, errUnknown);
    }
    uint64 v = default;
    nint n = default;
    if (len(b) >= 1 && b[0] < 0x80) {
        v = (uint64)b[0];
        n = 1;
    } else if (len(b) >= 2 && b[1] < 128) {
        v = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
        n = 2;
    } else {
        (v, n) = protowire.ConsumeVarint(b);
    }
    if (n < 0) {
        return (new protoreflect.Value(), @out, errDecode);
    }
    list.Append(protoreflect.ValueOfUint32((uint32)v));
    @out.n = n;
    return (listv, @out, default);
}

internal static valueCoderFuncs coderUint32SliceValue;
internal static void initᴛcoderUint32SliceValue() { coderUint32SliceValue = new valueCoderFuncs(
    size: sizeUint32SliceValue,
    marshal: appendUint32SliceValue,
    unmarshal: consumeUint32SliceValue,
    merge: mergeListValue
); }

internal static nint /*size*/ sizeUint32PackedSliceValue(protoreflect.Value listv, nint tagsize, marshalOptions opts) {
    var list = listv.List();
    nint llen = list.Len();
    if (llen == 0) {
        return 0;
    }
    nint n = 0;
    for ((nint i, nint llenΔ1) = (0, llen); i < llenΔ1; i++) {
        var v = list.Get(i);
        n += protowire.SizeVarint((uint64)(uint32)v.Uint());
    }
    return tagsize + protowire.SizeBytes(n);
}

internal static (slice<byte>, error) appendUint32PackedSliceValue(slice<byte> b, protoreflect.Value listv, uint64 wiretag, marshalOptions opts) {
    var list = listv.List();
    nint llen = list.Len();
    if (llen == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, wiretag);
    nint n = 0;
    for (nint i = 0; i < llen; i++) {
        var v = list.Get(i);
        n += protowire.SizeVarint((uint64)(uint32)v.Uint());
    }
    b = protowire.AppendVarint(b, (uint64)n);
    for (nint i = 0; i < llen; i++) {
        var v = list.Get(i);
        b = protowire.AppendVarint(b, (uint64)(uint32)v.Uint());
    }
    return (b, default);
}

internal static valueCoderFuncs coderUint32PackedSliceValue;
internal static void initᴛcoderUint32PackedSliceValue() { coderUint32PackedSliceValue = new valueCoderFuncs(
    size: sizeUint32PackedSliceValue,
    marshal: appendUint32PackedSliceValue,
    unmarshal: consumeUint32SliceValue,
    merge: mergeListValue
); }

internal static nint /*size*/ sizeInt64(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Int64().Value;
    var evalᴛ1 = protowire.SizeVarint((uint64)v);
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendInt64(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Int64().Value;
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendVarint(b, (uint64)v);
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeInt64(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.VarintType) {
        return (@out, errUnknown);
    }
    uint64 v = default;
    nint n = default;
    if (len(b) >= 1 && b[0] < 0x80) {
        v = (uint64)b[0];
        n = 1;
    } else if (len(b) >= 2 && b[1] < 128) {
        v = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
        n = 2;
    } else {
        (v, n) = protowire.ConsumeVarint(b);
    }
    if (n < 0) {
        return (@out, errDecode);
    }
    p.Int64().Value = (int64)v;
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderInt64;
internal static void initᴛcoderInt64() { coderInt64 = new pointerCoderFuncs(
    size: sizeInt64,
    marshal: appendInt64,
    unmarshal: consumeInt64,
    merge: mergeInt64
); }

internal static nint /*size*/ sizeInt64NoZero(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Int64().Value;
    if (v == 0) {
        return 0;
    }
    var evalᴛ1 = protowire.SizeVarint((uint64)v);
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendInt64NoZero(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Int64().Value;
    if (v == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendVarint(b, (uint64)v);
    return (b, default);
}

internal static pointerCoderFuncs coderInt64NoZero;
internal static void initᴛcoderInt64NoZero() { coderInt64NoZero = new pointerCoderFuncs(
    size: sizeInt64NoZero,
    marshal: appendInt64NoZero,
    unmarshal: consumeInt64,
    merge: mergeInt64NoZero
); }

internal static nint /*size*/ sizeInt64Ptr(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = (p.Int64Ptr().ValueSlot).Value;
    var evalᴛ1 = protowire.SizeVarint((uint64)v);
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendInt64Ptr(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = (p.Int64Ptr().ValueSlot).Value;
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendVarint(b, (uint64)v);
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeInt64Ptr(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.VarintType) {
        return (@out, errUnknown);
    }
    uint64 v = default;
    nint n = default;
    if (len(b) >= 1 && b[0] < 0x80) {
        v = (uint64)b[0];
        n = 1;
    } else if (len(b) >= 2 && b[1] < 128) {
        v = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
        n = 2;
    } else {
        (v, n) = protowire.ConsumeVarint(b);
    }
    if (n < 0) {
        return (@out, errDecode);
    }
    var vp = p.Int64Ptr();
    if (vp.ValueSlot == nil) {
        global::go.golib.HeaderStore.StoreSlot(vp, @new<int64>());
    }
    (vp.ValueSlot).Value = (int64)v;
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderInt64Ptr;
internal static void initᴛcoderInt64Ptr() { coderInt64Ptr = new pointerCoderFuncs(
    size: sizeInt64Ptr,
    marshal: appendInt64Ptr,
    unmarshal: consumeInt64Ptr,
    merge: mergeInt64Ptr
); }

internal static nint /*size*/ sizeInt64Slice(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    nint size = default;
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Int64Slice().ValueSlot;
    foreach (var (_, v) in range(s)) {
        var evalᴛ1 = protowire.SizeVarint((uint64)v);
        size += f.tagsize + evalᴛ1;
    }
    return size;
}

internal static (slice<byte>, error) appendInt64Slice(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Int64Slice().ValueSlot;
    foreach (var (_, v) in range(s)) {
        b = protowire.AppendVarint(b, f.wiretag);
        b = protowire.AppendVarint(b, (uint64)v);
    }
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeInt64Slice(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    var sp = p.Int64Slice();
    if (wtyp == protowire.BytesType) {
        var (bΔ1, nΔ1) = protowire.ConsumeBytes(b);
        if (nΔ1 < 0) {
            return (@out, errDecode);
        }
        nint count = 0;
        foreach (var (_, vΔ1) in range(bΔ1)) {
            if (vΔ1 < 0x80) {
                count++;
            }
        }
        if (count > 0) {
            p.growInt64Slice(count);
        }
        var s = sp.ValueSlot;
        while (len(bΔ1) > 0) {
            uint64 vΔ2 = default;
            nint nΔ2 = default;
            if (len(bΔ1) >= 1 && bΔ1[0] < 0x80) {
                vΔ2 = (uint64)bΔ1[0];
                nΔ2 = 1;
            } else if (len(bΔ1) >= 2 && bΔ1[1] < 128) {
                vΔ2 = (uint64)((byte)(bΔ1[0] & 0x7f)) + ((uint64)bΔ1[1] << 7);
                nΔ2 = 2;
            } else {
                (vΔ2, nΔ2) = protowire.ConsumeVarint(bΔ1);
            }
            if (nΔ2 < 0) {
                return (@out, errDecode);
            }
            s = append(s, (int64)vΔ2);
            bΔ1 = bΔ1.slice(nΔ2);
        }
        sp.ValueSlot = s;
        @out.n = nΔ1;
        return (@out, default);
    }
    if (wtyp != protowire.VarintType) {
        return (@out, errUnknown);
    }
    uint64 v = default;
    nint n = default;
    if (len(b) >= 1 && b[0] < 0x80) {
        v = (uint64)b[0];
        n = 1;
    } else if (len(b) >= 2 && b[1] < 128) {
        v = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
        n = 2;
    } else {
        (v, n) = protowire.ConsumeVarint(b);
    }
    if (n < 0) {
        return (@out, errDecode);
    }
    sp.ValueSlot = append(sp.ValueSlot, (int64)v);
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderInt64Slice;
internal static void initᴛcoderInt64Slice() { coderInt64Slice = new pointerCoderFuncs(
    size: sizeInt64Slice,
    marshal: appendInt64Slice,
    unmarshal: consumeInt64Slice,
    merge: mergeInt64Slice
); }

internal static nint /*size*/ sizeInt64PackedSlice(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Int64Slice().ValueSlot;
    if (len(s) == 0) {
        return 0;
    }
    nint n = 0;
    foreach (var (_, v) in range(s)) {
        n += protowire.SizeVarint((uint64)v);
    }
    var evalᴛ1 = protowire.SizeBytes(n);
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendInt64PackedSlice(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Int64Slice().ValueSlot;
    if (len(s) == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, f.wiretag);
    nint n = 0;
    foreach (var (_, v) in range(s)) {
        n += protowire.SizeVarint((uint64)v);
    }
    b = protowire.AppendVarint(b, (uint64)n);
    foreach (var (_, v) in range(s)) {
        b = protowire.AppendVarint(b, (uint64)v);
    }
    return (b, default);
}

internal static pointerCoderFuncs coderInt64PackedSlice;
internal static void initᴛcoderInt64PackedSlice() { coderInt64PackedSlice = new pointerCoderFuncs(
    size: sizeInt64PackedSlice,
    marshal: appendInt64PackedSlice,
    unmarshal: consumeInt64Slice,
    merge: mergeInt64Slice
); }

internal static nint sizeInt64Value(protoreflect.Value v, nint tagsize, marshalOptions opts) {
    return tagsize + protowire.SizeVarint((uint64)v.Int());
}

internal static (slice<byte>, error) appendInt64Value(slice<byte> b, protoreflect.Value v, uint64 wiretag, marshalOptions opts) {
    b = protowire.AppendVarint(b, wiretag);
    b = protowire.AppendVarint(b, (uint64)v.Int());
    return (b, default);
}

internal static (protoreflect.Value, unmarshalOutput @out, error err) consumeInt64Value(slice<byte> b, protoreflect.Value _Δp1, protowire.Number _Δp2, protowire.Type wtyp, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.VarintType) {
        return (new protoreflect.Value(), @out, errUnknown);
    }
    uint64 v = default;
    nint n = default;
    if (len(b) >= 1 && b[0] < 0x80) {
        v = (uint64)b[0];
        n = 1;
    } else if (len(b) >= 2 && b[1] < 128) {
        v = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
        n = 2;
    } else {
        (v, n) = protowire.ConsumeVarint(b);
    }
    if (n < 0) {
        return (new protoreflect.Value(), @out, errDecode);
    }
    @out.n = n;
    return (protoreflect.ValueOfInt64((int64)v), @out, default);
}

internal static valueCoderFuncs coderInt64Value;
internal static void initᴛcoderInt64Value() { coderInt64Value = new valueCoderFuncs(
    size: sizeInt64Value,
    marshal: appendInt64Value,
    unmarshal: consumeInt64Value,
    merge: mergeScalarValue
); }

internal static nint /*size*/ sizeInt64SliceValue(protoreflect.Value listv, nint tagsize, marshalOptions opts) {
    nint size = default;

    var list = listv.List();
    for ((nint i, nint llen) = (0, list.Len()); i < llen; i++) {
        var v = list.Get(i);
        size += tagsize + protowire.SizeVarint((uint64)v.Int());
    }
    return size;
}

internal static (slice<byte>, error) appendInt64SliceValue(slice<byte> b, protoreflect.Value listv, uint64 wiretag, marshalOptions opts) {
    var list = listv.List();
    for ((nint i, nint llen) = (0, list.Len()); i < llen; i++) {
        var v = list.Get(i);
        b = protowire.AppendVarint(b, wiretag);
        b = protowire.AppendVarint(b, (uint64)v.Int());
    }
    return (b, default);
}

internal static (protoreflect.Value, unmarshalOutput @out, error err) consumeInt64SliceValue(slice<byte> b, protoreflect.Value listv, protowire.Number _, protowire.Type wtyp, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    var list = listv.List();
    if (wtyp == protowire.BytesType) {
        var (bΔ1, nΔ1) = protowire.ConsumeBytes(b);
        if (nΔ1 < 0) {
            return (new protoreflect.Value(), @out, errDecode);
        }
        while (len(bΔ1) > 0) {
            uint64 vΔ1 = default;
            nint nΔ2 = default;
            if (len(bΔ1) >= 1 && bΔ1[0] < 0x80) {
                vΔ1 = (uint64)bΔ1[0];
                nΔ2 = 1;
            } else if (len(bΔ1) >= 2 && bΔ1[1] < 128) {
                vΔ1 = (uint64)((byte)(bΔ1[0] & 0x7f)) + ((uint64)bΔ1[1] << 7);
                nΔ2 = 2;
            } else {
                (vΔ1, nΔ2) = protowire.ConsumeVarint(bΔ1);
            }
            if (nΔ2 < 0) {
                return (new protoreflect.Value(), @out, errDecode);
            }
            list.Append(protoreflect.ValueOfInt64((int64)vΔ1));
            bΔ1 = bΔ1.slice(nΔ2);
        }
        @out.n = nΔ1;
        return (listv, @out, default);
    }
    if (wtyp != protowire.VarintType) {
        return (new protoreflect.Value(), @out, errUnknown);
    }
    uint64 v = default;
    nint n = default;
    if (len(b) >= 1 && b[0] < 0x80) {
        v = (uint64)b[0];
        n = 1;
    } else if (len(b) >= 2 && b[1] < 128) {
        v = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
        n = 2;
    } else {
        (v, n) = protowire.ConsumeVarint(b);
    }
    if (n < 0) {
        return (new protoreflect.Value(), @out, errDecode);
    }
    list.Append(protoreflect.ValueOfInt64((int64)v));
    @out.n = n;
    return (listv, @out, default);
}

internal static valueCoderFuncs coderInt64SliceValue;
internal static void initᴛcoderInt64SliceValue() { coderInt64SliceValue = new valueCoderFuncs(
    size: sizeInt64SliceValue,
    marshal: appendInt64SliceValue,
    unmarshal: consumeInt64SliceValue,
    merge: mergeListValue
); }

internal static nint /*size*/ sizeInt64PackedSliceValue(protoreflect.Value listv, nint tagsize, marshalOptions opts) {
    var list = listv.List();
    nint llen = list.Len();
    if (llen == 0) {
        return 0;
    }
    nint n = 0;
    for ((nint i, nint llenΔ1) = (0, llen); i < llenΔ1; i++) {
        var v = list.Get(i);
        n += protowire.SizeVarint((uint64)v.Int());
    }
    return tagsize + protowire.SizeBytes(n);
}

internal static (slice<byte>, error) appendInt64PackedSliceValue(slice<byte> b, protoreflect.Value listv, uint64 wiretag, marshalOptions opts) {
    var list = listv.List();
    nint llen = list.Len();
    if (llen == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, wiretag);
    nint n = 0;
    for (nint i = 0; i < llen; i++) {
        var v = list.Get(i);
        n += protowire.SizeVarint((uint64)v.Int());
    }
    b = protowire.AppendVarint(b, (uint64)n);
    for (nint i = 0; i < llen; i++) {
        var v = list.Get(i);
        b = protowire.AppendVarint(b, (uint64)v.Int());
    }
    return (b, default);
}

internal static valueCoderFuncs coderInt64PackedSliceValue;
internal static void initᴛcoderInt64PackedSliceValue() { coderInt64PackedSliceValue = new valueCoderFuncs(
    size: sizeInt64PackedSliceValue,
    marshal: appendInt64PackedSliceValue,
    unmarshal: consumeInt64SliceValue,
    merge: mergeListValue
); }

internal static nint /*size*/ sizeSint64(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Int64().Value;
    var evalᴛ1 = protowire.EncodeZigZag(v);
    var evalᴛ2 = protowire.SizeVarint(evalᴛ1);
    return f.tagsize + evalᴛ2;
}

internal static (slice<byte>, error) appendSint64(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Int64().Value;
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendVarint(b, protowire.EncodeZigZag(v));
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeSint64(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.VarintType) {
        return (@out, errUnknown);
    }
    uint64 v = default;
    nint n = default;
    if (len(b) >= 1 && b[0] < 0x80) {
        v = (uint64)b[0];
        n = 1;
    } else if (len(b) >= 2 && b[1] < 128) {
        v = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
        n = 2;
    } else {
        (v, n) = protowire.ConsumeVarint(b);
    }
    if (n < 0) {
        return (@out, errDecode);
    }
    p.Int64().Value = protowire.DecodeZigZag(v);
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderSint64;
internal static void initᴛcoderSint64() { coderSint64 = new pointerCoderFuncs(
    size: sizeSint64,
    marshal: appendSint64,
    unmarshal: consumeSint64,
    merge: mergeInt64
); }

internal static nint /*size*/ sizeSint64NoZero(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Int64().Value;
    if (v == 0) {
        return 0;
    }
    var evalᴛ1 = protowire.EncodeZigZag(v);
    var evalᴛ2 = protowire.SizeVarint(evalᴛ1);
    return f.tagsize + evalᴛ2;
}

internal static (slice<byte>, error) appendSint64NoZero(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Int64().Value;
    if (v == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendVarint(b, protowire.EncodeZigZag(v));
    return (b, default);
}

internal static pointerCoderFuncs coderSint64NoZero;
internal static void initᴛcoderSint64NoZero() { coderSint64NoZero = new pointerCoderFuncs(
    size: sizeSint64NoZero,
    marshal: appendSint64NoZero,
    unmarshal: consumeSint64,
    merge: mergeInt64NoZero
); }

internal static nint /*size*/ sizeSint64Ptr(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = (p.Int64Ptr().ValueSlot).Value;
    var evalᴛ1 = protowire.EncodeZigZag(v);
    var evalᴛ2 = protowire.SizeVarint(evalᴛ1);
    return f.tagsize + evalᴛ2;
}

internal static (slice<byte>, error) appendSint64Ptr(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = (p.Int64Ptr().ValueSlot).Value;
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendVarint(b, protowire.EncodeZigZag(v));
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeSint64Ptr(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.VarintType) {
        return (@out, errUnknown);
    }
    uint64 v = default;
    nint n = default;
    if (len(b) >= 1 && b[0] < 0x80) {
        v = (uint64)b[0];
        n = 1;
    } else if (len(b) >= 2 && b[1] < 128) {
        v = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
        n = 2;
    } else {
        (v, n) = protowire.ConsumeVarint(b);
    }
    if (n < 0) {
        return (@out, errDecode);
    }
    var vp = p.Int64Ptr();
    if (vp.ValueSlot == nil) {
        global::go.golib.HeaderStore.StoreSlot(vp, @new<int64>());
    }
    var evalᴛ1 = protowire.DecodeZigZag(v);
    (vp.ValueSlot).Value = evalᴛ1;
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderSint64Ptr;
internal static void initᴛcoderSint64Ptr() { coderSint64Ptr = new pointerCoderFuncs(
    size: sizeSint64Ptr,
    marshal: appendSint64Ptr,
    unmarshal: consumeSint64Ptr,
    merge: mergeInt64Ptr
); }

internal static nint /*size*/ sizeSint64Slice(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    nint size = default;
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Int64Slice().ValueSlot;
    foreach (var (_, v) in range(s)) {
        var evalᴛ1 = protowire.EncodeZigZag(v);
        var evalᴛ2 = protowire.SizeVarint(evalᴛ1);
        size += f.tagsize + evalᴛ2;
    }
    return size;
}

internal static (slice<byte>, error) appendSint64Slice(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Int64Slice().ValueSlot;
    foreach (var (_, v) in range(s)) {
        b = protowire.AppendVarint(b, f.wiretag);
        b = protowire.AppendVarint(b, protowire.EncodeZigZag(v));
    }
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeSint64Slice(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    var sp = p.Int64Slice();
    if (wtyp == protowire.BytesType) {
        var (bΔ1, nΔ1) = protowire.ConsumeBytes(b);
        if (nΔ1 < 0) {
            return (@out, errDecode);
        }
        nint count = 0;
        foreach (var (_, vΔ1) in range(bΔ1)) {
            if (vΔ1 < 0x80) {
                count++;
            }
        }
        if (count > 0) {
            p.growInt64Slice(count);
        }
        var s = sp.ValueSlot;
        while (len(bΔ1) > 0) {
            uint64 vΔ2 = default;
            nint nΔ2 = default;
            if (len(bΔ1) >= 1 && bΔ1[0] < 0x80) {
                vΔ2 = (uint64)bΔ1[0];
                nΔ2 = 1;
            } else if (len(bΔ1) >= 2 && bΔ1[1] < 128) {
                vΔ2 = (uint64)((byte)(bΔ1[0] & 0x7f)) + ((uint64)bΔ1[1] << 7);
                nΔ2 = 2;
            } else {
                (vΔ2, nΔ2) = protowire.ConsumeVarint(bΔ1);
            }
            if (nΔ2 < 0) {
                return (@out, errDecode);
            }
            s = append(s, protowire.DecodeZigZag(vΔ2));
            bΔ1 = bΔ1.slice(nΔ2);
        }
        sp.ValueSlot = s;
        @out.n = nΔ1;
        return (@out, default);
    }
    if (wtyp != protowire.VarintType) {
        return (@out, errUnknown);
    }
    uint64 v = default;
    nint n = default;
    if (len(b) >= 1 && b[0] < 0x80) {
        v = (uint64)b[0];
        n = 1;
    } else if (len(b) >= 2 && b[1] < 128) {
        v = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
        n = 2;
    } else {
        (v, n) = protowire.ConsumeVarint(b);
    }
    if (n < 0) {
        return (@out, errDecode);
    }
    var evalᴛ1 = protowire.DecodeZigZag(v);
    sp.ValueSlot = append(sp.ValueSlot, evalᴛ1);
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderSint64Slice;
internal static void initᴛcoderSint64Slice() { coderSint64Slice = new pointerCoderFuncs(
    size: sizeSint64Slice,
    marshal: appendSint64Slice,
    unmarshal: consumeSint64Slice,
    merge: mergeInt64Slice
); }

internal static nint /*size*/ sizeSint64PackedSlice(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Int64Slice().ValueSlot;
    if (len(s) == 0) {
        return 0;
    }
    nint n = 0;
    foreach (var (_, v) in range(s)) {
        n += protowire.SizeVarint(protowire.EncodeZigZag(v));
    }
    var evalᴛ1 = protowire.SizeBytes(n);
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendSint64PackedSlice(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Int64Slice().ValueSlot;
    if (len(s) == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, f.wiretag);
    nint n = 0;
    foreach (var (_, v) in range(s)) {
        n += protowire.SizeVarint(protowire.EncodeZigZag(v));
    }
    b = protowire.AppendVarint(b, (uint64)n);
    foreach (var (_, v) in range(s)) {
        b = protowire.AppendVarint(b, protowire.EncodeZigZag(v));
    }
    return (b, default);
}

internal static pointerCoderFuncs coderSint64PackedSlice;
internal static void initᴛcoderSint64PackedSlice() { coderSint64PackedSlice = new pointerCoderFuncs(
    size: sizeSint64PackedSlice,
    marshal: appendSint64PackedSlice,
    unmarshal: consumeSint64Slice,
    merge: mergeInt64Slice
); }

internal static nint sizeSint64Value(protoreflect.Value v, nint tagsize, marshalOptions opts) {
    return tagsize + protowire.SizeVarint(protowire.EncodeZigZag(v.Int()));
}

internal static (slice<byte>, error) appendSint64Value(slice<byte> b, protoreflect.Value v, uint64 wiretag, marshalOptions opts) {
    b = protowire.AppendVarint(b, wiretag);
    b = protowire.AppendVarint(b, protowire.EncodeZigZag(v.Int()));
    return (b, default);
}

internal static (protoreflect.Value, unmarshalOutput @out, error err) consumeSint64Value(slice<byte> b, protoreflect.Value _Δp1, protowire.Number _Δp2, protowire.Type wtyp, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.VarintType) {
        return (new protoreflect.Value(), @out, errUnknown);
    }
    uint64 v = default;
    nint n = default;
    if (len(b) >= 1 && b[0] < 0x80) {
        v = (uint64)b[0];
        n = 1;
    } else if (len(b) >= 2 && b[1] < 128) {
        v = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
        n = 2;
    } else {
        (v, n) = protowire.ConsumeVarint(b);
    }
    if (n < 0) {
        return (new protoreflect.Value(), @out, errDecode);
    }
    @out.n = n;
    return (protoreflect.ValueOfInt64(protowire.DecodeZigZag(v)), @out, default);
}

internal static valueCoderFuncs coderSint64Value;
internal static void initᴛcoderSint64Value() { coderSint64Value = new valueCoderFuncs(
    size: sizeSint64Value,
    marshal: appendSint64Value,
    unmarshal: consumeSint64Value,
    merge: mergeScalarValue
); }

internal static nint /*size*/ sizeSint64SliceValue(protoreflect.Value listv, nint tagsize, marshalOptions opts) {
    nint size = default;

    var list = listv.List();
    for ((nint i, nint llen) = (0, list.Len()); i < llen; i++) {
        var v = list.Get(i);
        size += tagsize + protowire.SizeVarint(protowire.EncodeZigZag(v.Int()));
    }
    return size;
}

internal static (slice<byte>, error) appendSint64SliceValue(slice<byte> b, protoreflect.Value listv, uint64 wiretag, marshalOptions opts) {
    var list = listv.List();
    for ((nint i, nint llen) = (0, list.Len()); i < llen; i++) {
        var v = list.Get(i);
        b = protowire.AppendVarint(b, wiretag);
        b = protowire.AppendVarint(b, protowire.EncodeZigZag(v.Int()));
    }
    return (b, default);
}

internal static (protoreflect.Value, unmarshalOutput @out, error err) consumeSint64SliceValue(slice<byte> b, protoreflect.Value listv, protowire.Number _, protowire.Type wtyp, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    var list = listv.List();
    if (wtyp == protowire.BytesType) {
        var (bΔ1, nΔ1) = protowire.ConsumeBytes(b);
        if (nΔ1 < 0) {
            return (new protoreflect.Value(), @out, errDecode);
        }
        while (len(bΔ1) > 0) {
            uint64 vΔ1 = default;
            nint nΔ2 = default;
            if (len(bΔ1) >= 1 && bΔ1[0] < 0x80) {
                vΔ1 = (uint64)bΔ1[0];
                nΔ2 = 1;
            } else if (len(bΔ1) >= 2 && bΔ1[1] < 128) {
                vΔ1 = (uint64)((byte)(bΔ1[0] & 0x7f)) + ((uint64)bΔ1[1] << 7);
                nΔ2 = 2;
            } else {
                (vΔ1, nΔ2) = protowire.ConsumeVarint(bΔ1);
            }
            if (nΔ2 < 0) {
                return (new protoreflect.Value(), @out, errDecode);
            }
            list.Append(protoreflect.ValueOfInt64(protowire.DecodeZigZag(vΔ1)));
            bΔ1 = bΔ1.slice(nΔ2);
        }
        @out.n = nΔ1;
        return (listv, @out, default);
    }
    if (wtyp != protowire.VarintType) {
        return (new protoreflect.Value(), @out, errUnknown);
    }
    uint64 v = default;
    nint n = default;
    if (len(b) >= 1 && b[0] < 0x80) {
        v = (uint64)b[0];
        n = 1;
    } else if (len(b) >= 2 && b[1] < 128) {
        v = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
        n = 2;
    } else {
        (v, n) = protowire.ConsumeVarint(b);
    }
    if (n < 0) {
        return (new protoreflect.Value(), @out, errDecode);
    }
    list.Append(protoreflect.ValueOfInt64(protowire.DecodeZigZag(v)));
    @out.n = n;
    return (listv, @out, default);
}

internal static valueCoderFuncs coderSint64SliceValue;
internal static void initᴛcoderSint64SliceValue() { coderSint64SliceValue = new valueCoderFuncs(
    size: sizeSint64SliceValue,
    marshal: appendSint64SliceValue,
    unmarshal: consumeSint64SliceValue,
    merge: mergeListValue
); }

internal static nint /*size*/ sizeSint64PackedSliceValue(protoreflect.Value listv, nint tagsize, marshalOptions opts) {
    var list = listv.List();
    nint llen = list.Len();
    if (llen == 0) {
        return 0;
    }
    nint n = 0;
    for ((nint i, nint llenΔ1) = (0, llen); i < llenΔ1; i++) {
        var v = list.Get(i);
        n += protowire.SizeVarint(protowire.EncodeZigZag(v.Int()));
    }
    return tagsize + protowire.SizeBytes(n);
}

internal static (slice<byte>, error) appendSint64PackedSliceValue(slice<byte> b, protoreflect.Value listv, uint64 wiretag, marshalOptions opts) {
    var list = listv.List();
    nint llen = list.Len();
    if (llen == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, wiretag);
    nint n = 0;
    for (nint i = 0; i < llen; i++) {
        var v = list.Get(i);
        n += protowire.SizeVarint(protowire.EncodeZigZag(v.Int()));
    }
    b = protowire.AppendVarint(b, (uint64)n);
    for (nint i = 0; i < llen; i++) {
        var v = list.Get(i);
        b = protowire.AppendVarint(b, protowire.EncodeZigZag(v.Int()));
    }
    return (b, default);
}

internal static valueCoderFuncs coderSint64PackedSliceValue;
internal static void initᴛcoderSint64PackedSliceValue() { coderSint64PackedSliceValue = new valueCoderFuncs(
    size: sizeSint64PackedSliceValue,
    marshal: appendSint64PackedSliceValue,
    unmarshal: consumeSint64SliceValue,
    merge: mergeListValue
); }

internal static nint /*size*/ sizeUint64(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Uint64().Value;
    var evalᴛ1 = protowire.SizeVarint(v);
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendUint64(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Uint64().Value;
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendVarint(b, v);
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeUint64(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.VarintType) {
        return (@out, errUnknown);
    }
    uint64 v = default;
    nint n = default;
    if (len(b) >= 1 && b[0] < 0x80) {
        v = (uint64)b[0];
        n = 1;
    } else if (len(b) >= 2 && b[1] < 128) {
        v = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
        n = 2;
    } else {
        (v, n) = protowire.ConsumeVarint(b);
    }
    if (n < 0) {
        return (@out, errDecode);
    }
    p.Uint64().Value = v;
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderUint64;
internal static void initᴛcoderUint64() { coderUint64 = new pointerCoderFuncs(
    size: sizeUint64,
    marshal: appendUint64,
    unmarshal: consumeUint64,
    merge: mergeUint64
); }

internal static nint /*size*/ sizeUint64NoZero(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Uint64().Value;
    if (v == 0) {
        return 0;
    }
    var evalᴛ1 = protowire.SizeVarint(v);
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendUint64NoZero(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Uint64().Value;
    if (v == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendVarint(b, v);
    return (b, default);
}

internal static pointerCoderFuncs coderUint64NoZero;
internal static void initᴛcoderUint64NoZero() { coderUint64NoZero = new pointerCoderFuncs(
    size: sizeUint64NoZero,
    marshal: appendUint64NoZero,
    unmarshal: consumeUint64,
    merge: mergeUint64NoZero
); }

internal static nint /*size*/ sizeUint64Ptr(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = (p.Uint64Ptr().ValueSlot).Value;
    var evalᴛ1 = protowire.SizeVarint(v);
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendUint64Ptr(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = (p.Uint64Ptr().ValueSlot).Value;
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendVarint(b, v);
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeUint64Ptr(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.VarintType) {
        return (@out, errUnknown);
    }
    uint64 v = default;
    nint n = default;
    if (len(b) >= 1 && b[0] < 0x80) {
        v = (uint64)b[0];
        n = 1;
    } else if (len(b) >= 2 && b[1] < 128) {
        v = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
        n = 2;
    } else {
        (v, n) = protowire.ConsumeVarint(b);
    }
    if (n < 0) {
        return (@out, errDecode);
    }
    var vp = p.Uint64Ptr();
    if (vp.ValueSlot == nil) {
        global::go.golib.HeaderStore.StoreSlot(vp, @new<uint64>());
    }
    (vp.ValueSlot).Value = v;
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderUint64Ptr;
internal static void initᴛcoderUint64Ptr() { coderUint64Ptr = new pointerCoderFuncs(
    size: sizeUint64Ptr,
    marshal: appendUint64Ptr,
    unmarshal: consumeUint64Ptr,
    merge: mergeUint64Ptr
); }

internal static nint /*size*/ sizeUint64Slice(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    nint size = default;
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Uint64Slice().ValueSlot;
    foreach (var (_, v) in range(s)) {
        var evalᴛ1 = protowire.SizeVarint(v);
        size += f.tagsize + evalᴛ1;
    }
    return size;
}

internal static (slice<byte>, error) appendUint64Slice(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Uint64Slice().ValueSlot;
    foreach (var (_, v) in range(s)) {
        b = protowire.AppendVarint(b, f.wiretag);
        b = protowire.AppendVarint(b, v);
    }
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeUint64Slice(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    var sp = p.Uint64Slice();
    if (wtyp == protowire.BytesType) {
        var (bΔ1, nΔ1) = protowire.ConsumeBytes(b);
        if (nΔ1 < 0) {
            return (@out, errDecode);
        }
        nint count = 0;
        foreach (var (_, vΔ1) in range(bΔ1)) {
            if (vΔ1 < 0x80) {
                count++;
            }
        }
        if (count > 0) {
            p.growUint64Slice(count);
        }
        var s = sp.ValueSlot;
        while (len(bΔ1) > 0) {
            uint64 vΔ2 = default;
            nint nΔ2 = default;
            if (len(bΔ1) >= 1 && bΔ1[0] < 0x80) {
                vΔ2 = (uint64)bΔ1[0];
                nΔ2 = 1;
            } else if (len(bΔ1) >= 2 && bΔ1[1] < 128) {
                vΔ2 = (uint64)((byte)(bΔ1[0] & 0x7f)) + ((uint64)bΔ1[1] << 7);
                nΔ2 = 2;
            } else {
                (vΔ2, nΔ2) = protowire.ConsumeVarint(bΔ1);
            }
            if (nΔ2 < 0) {
                return (@out, errDecode);
            }
            s = append(s, vΔ2);
            bΔ1 = bΔ1.slice(nΔ2);
        }
        sp.ValueSlot = s;
        @out.n = nΔ1;
        return (@out, default);
    }
    if (wtyp != protowire.VarintType) {
        return (@out, errUnknown);
    }
    uint64 v = default;
    nint n = default;
    if (len(b) >= 1 && b[0] < 0x80) {
        v = (uint64)b[0];
        n = 1;
    } else if (len(b) >= 2 && b[1] < 128) {
        v = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
        n = 2;
    } else {
        (v, n) = protowire.ConsumeVarint(b);
    }
    if (n < 0) {
        return (@out, errDecode);
    }
    sp.ValueSlot = append(sp.ValueSlot, v);
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderUint64Slice;
internal static void initᴛcoderUint64Slice() { coderUint64Slice = new pointerCoderFuncs(
    size: sizeUint64Slice,
    marshal: appendUint64Slice,
    unmarshal: consumeUint64Slice,
    merge: mergeUint64Slice
); }

internal static nint /*size*/ sizeUint64PackedSlice(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Uint64Slice().ValueSlot;
    if (len(s) == 0) {
        return 0;
    }
    nint n = 0;
    foreach (var (_, v) in range(s)) {
        n += protowire.SizeVarint(v);
    }
    var evalᴛ1 = protowire.SizeBytes(n);
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendUint64PackedSlice(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Uint64Slice().ValueSlot;
    if (len(s) == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, f.wiretag);
    nint n = 0;
    foreach (var (_, v) in range(s)) {
        n += protowire.SizeVarint(v);
    }
    b = protowire.AppendVarint(b, (uint64)n);
    foreach (var (_, v) in range(s)) {
        b = protowire.AppendVarint(b, v);
    }
    return (b, default);
}

internal static pointerCoderFuncs coderUint64PackedSlice;
internal static void initᴛcoderUint64PackedSlice() { coderUint64PackedSlice = new pointerCoderFuncs(
    size: sizeUint64PackedSlice,
    marshal: appendUint64PackedSlice,
    unmarshal: consumeUint64Slice,
    merge: mergeUint64Slice
); }

internal static nint sizeUint64Value(protoreflect.Value v, nint tagsize, marshalOptions opts) {
    return tagsize + protowire.SizeVarint(v.Uint());
}

internal static (slice<byte>, error) appendUint64Value(slice<byte> b, protoreflect.Value v, uint64 wiretag, marshalOptions opts) {
    b = protowire.AppendVarint(b, wiretag);
    b = protowire.AppendVarint(b, v.Uint());
    return (b, default);
}

internal static (protoreflect.Value, unmarshalOutput @out, error err) consumeUint64Value(slice<byte> b, protoreflect.Value _Δp1, protowire.Number _Δp2, protowire.Type wtyp, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.VarintType) {
        return (new protoreflect.Value(), @out, errUnknown);
    }
    uint64 v = default;
    nint n = default;
    if (len(b) >= 1 && b[0] < 0x80) {
        v = (uint64)b[0];
        n = 1;
    } else if (len(b) >= 2 && b[1] < 128) {
        v = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
        n = 2;
    } else {
        (v, n) = protowire.ConsumeVarint(b);
    }
    if (n < 0) {
        return (new protoreflect.Value(), @out, errDecode);
    }
    @out.n = n;
    return (protoreflect.ValueOfUint64(v), @out, default);
}

internal static valueCoderFuncs coderUint64Value;
internal static void initᴛcoderUint64Value() { coderUint64Value = new valueCoderFuncs(
    size: sizeUint64Value,
    marshal: appendUint64Value,
    unmarshal: consumeUint64Value,
    merge: mergeScalarValue
); }

internal static nint /*size*/ sizeUint64SliceValue(protoreflect.Value listv, nint tagsize, marshalOptions opts) {
    nint size = default;

    var list = listv.List();
    for ((nint i, nint llen) = (0, list.Len()); i < llen; i++) {
        var v = list.Get(i);
        size += tagsize + protowire.SizeVarint(v.Uint());
    }
    return size;
}

internal static (slice<byte>, error) appendUint64SliceValue(slice<byte> b, protoreflect.Value listv, uint64 wiretag, marshalOptions opts) {
    var list = listv.List();
    for ((nint i, nint llen) = (0, list.Len()); i < llen; i++) {
        var v = list.Get(i);
        b = protowire.AppendVarint(b, wiretag);
        b = protowire.AppendVarint(b, v.Uint());
    }
    return (b, default);
}

internal static (protoreflect.Value, unmarshalOutput @out, error err) consumeUint64SliceValue(slice<byte> b, protoreflect.Value listv, protowire.Number _, protowire.Type wtyp, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    var list = listv.List();
    if (wtyp == protowire.BytesType) {
        var (bΔ1, nΔ1) = protowire.ConsumeBytes(b);
        if (nΔ1 < 0) {
            return (new protoreflect.Value(), @out, errDecode);
        }
        while (len(bΔ1) > 0) {
            uint64 vΔ1 = default;
            nint nΔ2 = default;
            if (len(bΔ1) >= 1 && bΔ1[0] < 0x80) {
                vΔ1 = (uint64)bΔ1[0];
                nΔ2 = 1;
            } else if (len(bΔ1) >= 2 && bΔ1[1] < 128) {
                vΔ1 = (uint64)((byte)(bΔ1[0] & 0x7f)) + ((uint64)bΔ1[1] << 7);
                nΔ2 = 2;
            } else {
                (vΔ1, nΔ2) = protowire.ConsumeVarint(bΔ1);
            }
            if (nΔ2 < 0) {
                return (new protoreflect.Value(), @out, errDecode);
            }
            list.Append(protoreflect.ValueOfUint64(vΔ1));
            bΔ1 = bΔ1.slice(nΔ2);
        }
        @out.n = nΔ1;
        return (listv, @out, default);
    }
    if (wtyp != protowire.VarintType) {
        return (new protoreflect.Value(), @out, errUnknown);
    }
    uint64 v = default;
    nint n = default;
    if (len(b) >= 1 && b[0] < 0x80) {
        v = (uint64)b[0];
        n = 1;
    } else if (len(b) >= 2 && b[1] < 128) {
        v = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
        n = 2;
    } else {
        (v, n) = protowire.ConsumeVarint(b);
    }
    if (n < 0) {
        return (new protoreflect.Value(), @out, errDecode);
    }
    list.Append(protoreflect.ValueOfUint64(v));
    @out.n = n;
    return (listv, @out, default);
}

internal static valueCoderFuncs coderUint64SliceValue;
internal static void initᴛcoderUint64SliceValue() { coderUint64SliceValue = new valueCoderFuncs(
    size: sizeUint64SliceValue,
    marshal: appendUint64SliceValue,
    unmarshal: consumeUint64SliceValue,
    merge: mergeListValue
); }

internal static nint /*size*/ sizeUint64PackedSliceValue(protoreflect.Value listv, nint tagsize, marshalOptions opts) {
    var list = listv.List();
    nint llen = list.Len();
    if (llen == 0) {
        return 0;
    }
    nint n = 0;
    for ((nint i, nint llenΔ1) = (0, llen); i < llenΔ1; i++) {
        var v = list.Get(i);
        n += protowire.SizeVarint(v.Uint());
    }
    return tagsize + protowire.SizeBytes(n);
}

internal static (slice<byte>, error) appendUint64PackedSliceValue(slice<byte> b, protoreflect.Value listv, uint64 wiretag, marshalOptions opts) {
    var list = listv.List();
    nint llen = list.Len();
    if (llen == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, wiretag);
    nint n = 0;
    for (nint i = 0; i < llen; i++) {
        var v = list.Get(i);
        n += protowire.SizeVarint(v.Uint());
    }
    b = protowire.AppendVarint(b, (uint64)n);
    for (nint i = 0; i < llen; i++) {
        var v = list.Get(i);
        b = protowire.AppendVarint(b, v.Uint());
    }
    return (b, default);
}

internal static valueCoderFuncs coderUint64PackedSliceValue;
internal static void initᴛcoderUint64PackedSliceValue() { coderUint64PackedSliceValue = new valueCoderFuncs(
    size: sizeUint64PackedSliceValue,
    marshal: appendUint64PackedSliceValue,
    unmarshal: consumeUint64SliceValue,
    merge: mergeListValue
); }

internal static nint /*size*/ sizeSfixed32(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var evalᴛ1 = protowire.SizeFixed32();
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendSfixed32(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Int32().Value;
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendFixed32(b, (uint32)v);
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeSfixed32(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.Fixed32Type) {
        return (@out, errUnknown);
    }
    var (v, n) = protowire.ConsumeFixed32(b);
    if (n < 0) {
        return (@out, errDecode);
    }
    p.Int32().Value = (int32)v;
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderSfixed32;
internal static void initᴛcoderSfixed32() { coderSfixed32 = new pointerCoderFuncs(
    size: sizeSfixed32,
    marshal: appendSfixed32,
    unmarshal: consumeSfixed32,
    merge: mergeInt32
); }

internal static nint /*size*/ sizeSfixed32NoZero(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Int32().Value;
    if (v == 0) {
        return 0;
    }
    var evalᴛ1 = protowire.SizeFixed32();
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendSfixed32NoZero(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Int32().Value;
    if (v == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendFixed32(b, (uint32)v);
    return (b, default);
}

internal static pointerCoderFuncs coderSfixed32NoZero;
internal static void initᴛcoderSfixed32NoZero() { coderSfixed32NoZero = new pointerCoderFuncs(
    size: sizeSfixed32NoZero,
    marshal: appendSfixed32NoZero,
    unmarshal: consumeSfixed32,
    merge: mergeInt32NoZero
); }

internal static nint /*size*/ sizeSfixed32Ptr(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var evalᴛ1 = protowire.SizeFixed32();
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendSfixed32Ptr(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = (p.Int32Ptr().ValueSlot).Value;
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendFixed32(b, (uint32)v);
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeSfixed32Ptr(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.Fixed32Type) {
        return (@out, errUnknown);
    }
    var (v, n) = protowire.ConsumeFixed32(b);
    if (n < 0) {
        return (@out, errDecode);
    }
    var vp = p.Int32Ptr();
    if (vp.ValueSlot == nil) {
        global::go.golib.HeaderStore.StoreSlot(vp, @new<int32>());
    }
    (vp.ValueSlot).Value = (int32)v;
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderSfixed32Ptr;
internal static void initᴛcoderSfixed32Ptr() { coderSfixed32Ptr = new pointerCoderFuncs(
    size: sizeSfixed32Ptr,
    marshal: appendSfixed32Ptr,
    unmarshal: consumeSfixed32Ptr,
    merge: mergeInt32Ptr
); }

internal static nint /*size*/ sizeSfixed32Slice(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    nint size = default;
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Int32Slice().ValueSlot;
    var evalᴛ1 = len(s);
    var evalᴛ2 = protowire.SizeFixed32();
    size = evalᴛ1 * (f.tagsize + evalᴛ2);
    return size;
}

internal static (slice<byte>, error) appendSfixed32Slice(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Int32Slice().ValueSlot;
    foreach (var (_, v) in range(s)) {
        b = protowire.AppendVarint(b, f.wiretag);
        b = protowire.AppendFixed32(b, (uint32)v);
    }
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeSfixed32Slice(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    var sp = p.Int32Slice();
    if (wtyp == protowire.BytesType) {
        var (bΔ1, nΔ1) = protowire.ConsumeBytes(b);
        if (nΔ1 < 0) {
            return (@out, errDecode);
        }
        nint count = len(bΔ1) / protowire.SizeFixed32();
        if (count > 0) {
            p.growInt32Slice(count);
        }
        var s = sp.ValueSlot;
        while (len(bΔ1) > 0) {
            var (vΔ1, nΔ2) = protowire.ConsumeFixed32(bΔ1);
            if (nΔ2 < 0) {
                return (@out, errDecode);
            }
            s = append(s, (int32)vΔ1);
            bΔ1 = bΔ1.slice(nΔ2);
        }
        sp.ValueSlot = s;
        @out.n = nΔ1;
        return (@out, default);
    }
    if (wtyp != protowire.Fixed32Type) {
        return (@out, errUnknown);
    }
    var (v, n) = protowire.ConsumeFixed32(b);
    if (n < 0) {
        return (@out, errDecode);
    }
    sp.ValueSlot = append(sp.ValueSlot, (int32)v);
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderSfixed32Slice;
internal static void initᴛcoderSfixed32Slice() { coderSfixed32Slice = new pointerCoderFuncs(
    size: sizeSfixed32Slice,
    marshal: appendSfixed32Slice,
    unmarshal: consumeSfixed32Slice,
    merge: mergeInt32Slice
); }

internal static nint /*size*/ sizeSfixed32PackedSlice(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Int32Slice().ValueSlot;
    if (len(s) == 0) {
        return 0;
    }
    nint n = len(s) * protowire.SizeFixed32();
    var evalᴛ1 = protowire.SizeBytes(n);
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendSfixed32PackedSlice(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Int32Slice().ValueSlot;
    if (len(s) == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, f.wiretag);
    nint n = len(s) * protowire.SizeFixed32();
    b = protowire.AppendVarint(b, (uint64)n);
    foreach (var (_, v) in range(s)) {
        b = protowire.AppendFixed32(b, (uint32)v);
    }
    return (b, default);
}

internal static pointerCoderFuncs coderSfixed32PackedSlice;
internal static void initᴛcoderSfixed32PackedSlice() { coderSfixed32PackedSlice = new pointerCoderFuncs(
    size: sizeSfixed32PackedSlice,
    marshal: appendSfixed32PackedSlice,
    unmarshal: consumeSfixed32Slice,
    merge: mergeInt32Slice
); }

internal static nint sizeSfixed32Value(protoreflect.Value v, nint tagsize, marshalOptions opts) {
    return tagsize + protowire.SizeFixed32();
}

internal static (slice<byte>, error) appendSfixed32Value(slice<byte> b, protoreflect.Value v, uint64 wiretag, marshalOptions opts) {
    b = protowire.AppendVarint(b, wiretag);
    b = protowire.AppendFixed32(b, (uint32)v.Int());
    return (b, default);
}

internal static (protoreflect.Value, unmarshalOutput @out, error err) consumeSfixed32Value(slice<byte> b, protoreflect.Value _Δp1, protowire.Number _Δp2, protowire.Type wtyp, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.Fixed32Type) {
        return (new protoreflect.Value(), @out, errUnknown);
    }
    var (v, n) = protowire.ConsumeFixed32(b);
    if (n < 0) {
        return (new protoreflect.Value(), @out, errDecode);
    }
    @out.n = n;
    return (protoreflect.ValueOfInt32((int32)v), @out, default);
}

internal static valueCoderFuncs coderSfixed32Value;
internal static void initᴛcoderSfixed32Value() { coderSfixed32Value = new valueCoderFuncs(
    size: sizeSfixed32Value,
    marshal: appendSfixed32Value,
    unmarshal: consumeSfixed32Value,
    merge: mergeScalarValue
); }

internal static partial nint /*size*/ sizeSfixed32SliceValue(protoreflect.Value listv, nint tagsize, marshalOptions opts) {
    nint size = default;

    var list = listv.List();
    size = list.Len() * (tagsize + protowire.SizeFixed32());
    return size;
}

internal static (slice<byte>, error) appendSfixed32SliceValue(slice<byte> b, protoreflect.Value listv, uint64 wiretag, marshalOptions opts) {
    var list = listv.List();
    for ((nint i, nint llen) = (0, list.Len()); i < llen; i++) {
        var v = list.Get(i);
        b = protowire.AppendVarint(b, wiretag);
        b = protowire.AppendFixed32(b, (uint32)v.Int());
    }
    return (b, default);
}

internal static (protoreflect.Value, unmarshalOutput @out, error err) consumeSfixed32SliceValue(slice<byte> b, protoreflect.Value listv, protowire.Number _, protowire.Type wtyp, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    var list = listv.List();
    if (wtyp == protowire.BytesType) {
        var (bΔ1, nΔ1) = protowire.ConsumeBytes(b);
        if (nΔ1 < 0) {
            return (new protoreflect.Value(), @out, errDecode);
        }
        while (len(bΔ1) > 0) {
            var (vΔ1, nΔ2) = protowire.ConsumeFixed32(bΔ1);
            if (nΔ2 < 0) {
                return (new protoreflect.Value(), @out, errDecode);
            }
            list.Append(protoreflect.ValueOfInt32((int32)vΔ1));
            bΔ1 = bΔ1.slice(nΔ2);
        }
        @out.n = nΔ1;
        return (listv, @out, default);
    }
    if (wtyp != protowire.Fixed32Type) {
        return (new protoreflect.Value(), @out, errUnknown);
    }
    var (v, n) = protowire.ConsumeFixed32(b);
    if (n < 0) {
        return (new protoreflect.Value(), @out, errDecode);
    }
    list.Append(protoreflect.ValueOfInt32((int32)v));
    @out.n = n;
    return (listv, @out, default);
}

internal static valueCoderFuncs coderSfixed32SliceValue;
internal static void initᴛcoderSfixed32SliceValue() { coderSfixed32SliceValue = new valueCoderFuncs(
    size: sizeSfixed32SliceValue,
    marshal: appendSfixed32SliceValue,
    unmarshal: consumeSfixed32SliceValue,
    merge: mergeListValue
); }

internal static partial nint /*size*/ sizeSfixed32PackedSliceValue(protoreflect.Value listv, nint tagsize, marshalOptions opts) {
    var list = listv.List();
    nint llen = list.Len();
    if (llen == 0) {
        return 0;
    }
    nint n = llen * protowire.SizeFixed32();
    return tagsize + protowire.SizeBytes(n);
}

internal static (slice<byte>, error) appendSfixed32PackedSliceValue(slice<byte> b, protoreflect.Value listv, uint64 wiretag, marshalOptions opts) {
    var list = listv.List();
    nint llen = list.Len();
    if (llen == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, wiretag);
    nint n = llen * protowire.SizeFixed32();
    b = protowire.AppendVarint(b, (uint64)n);
    for (nint i = 0; i < llen; i++) {
        var v = list.Get(i);
        b = protowire.AppendFixed32(b, (uint32)v.Int());
    }
    return (b, default);
}

internal static valueCoderFuncs coderSfixed32PackedSliceValue;
internal static void initᴛcoderSfixed32PackedSliceValue() { coderSfixed32PackedSliceValue = new valueCoderFuncs(
    size: sizeSfixed32PackedSliceValue,
    marshal: appendSfixed32PackedSliceValue,
    unmarshal: consumeSfixed32SliceValue,
    merge: mergeListValue
); }

internal static nint /*size*/ sizeFixed32(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var evalᴛ1 = protowire.SizeFixed32();
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendFixed32(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Uint32().Value;
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendFixed32(b, v);
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeFixed32(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.Fixed32Type) {
        return (@out, errUnknown);
    }
    var (v, n) = protowire.ConsumeFixed32(b);
    if (n < 0) {
        return (@out, errDecode);
    }
    p.Uint32().Value = v;
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderFixed32;
internal static void initᴛcoderFixed32() { coderFixed32 = new pointerCoderFuncs(
    size: sizeFixed32,
    marshal: appendFixed32,
    unmarshal: consumeFixed32,
    merge: mergeUint32
); }

internal static nint /*size*/ sizeFixed32NoZero(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Uint32().Value;
    if (v == 0) {
        return 0;
    }
    var evalᴛ1 = protowire.SizeFixed32();
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendFixed32NoZero(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Uint32().Value;
    if (v == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendFixed32(b, v);
    return (b, default);
}

internal static pointerCoderFuncs coderFixed32NoZero;
internal static void initᴛcoderFixed32NoZero() { coderFixed32NoZero = new pointerCoderFuncs(
    size: sizeFixed32NoZero,
    marshal: appendFixed32NoZero,
    unmarshal: consumeFixed32,
    merge: mergeUint32NoZero
); }

internal static nint /*size*/ sizeFixed32Ptr(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var evalᴛ1 = protowire.SizeFixed32();
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendFixed32Ptr(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = (p.Uint32Ptr().ValueSlot).Value;
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendFixed32(b, v);
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeFixed32Ptr(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.Fixed32Type) {
        return (@out, errUnknown);
    }
    var (v, n) = protowire.ConsumeFixed32(b);
    if (n < 0) {
        return (@out, errDecode);
    }
    var vp = p.Uint32Ptr();
    if (vp.ValueSlot == nil) {
        global::go.golib.HeaderStore.StoreSlot(vp, @new<uint32>());
    }
    (vp.ValueSlot).Value = v;
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderFixed32Ptr;
internal static void initᴛcoderFixed32Ptr() { coderFixed32Ptr = new pointerCoderFuncs(
    size: sizeFixed32Ptr,
    marshal: appendFixed32Ptr,
    unmarshal: consumeFixed32Ptr,
    merge: mergeUint32Ptr
); }

internal static nint /*size*/ sizeFixed32Slice(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    nint size = default;
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Uint32Slice().ValueSlot;
    var evalᴛ1 = len(s);
    var evalᴛ2 = protowire.SizeFixed32();
    size = evalᴛ1 * (f.tagsize + evalᴛ2);
    return size;
}

internal static (slice<byte>, error) appendFixed32Slice(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Uint32Slice().ValueSlot;
    foreach (var (_, v) in range(s)) {
        b = protowire.AppendVarint(b, f.wiretag);
        b = protowire.AppendFixed32(b, v);
    }
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeFixed32Slice(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    var sp = p.Uint32Slice();
    if (wtyp == protowire.BytesType) {
        var (bΔ1, nΔ1) = protowire.ConsumeBytes(b);
        if (nΔ1 < 0) {
            return (@out, errDecode);
        }
        nint count = len(bΔ1) / protowire.SizeFixed32();
        if (count > 0) {
            p.growUint32Slice(count);
        }
        var s = sp.ValueSlot;
        while (len(bΔ1) > 0) {
            var (vΔ1, nΔ2) = protowire.ConsumeFixed32(bΔ1);
            if (nΔ2 < 0) {
                return (@out, errDecode);
            }
            s = append(s, vΔ1);
            bΔ1 = bΔ1.slice(nΔ2);
        }
        sp.ValueSlot = s;
        @out.n = nΔ1;
        return (@out, default);
    }
    if (wtyp != protowire.Fixed32Type) {
        return (@out, errUnknown);
    }
    var (v, n) = protowire.ConsumeFixed32(b);
    if (n < 0) {
        return (@out, errDecode);
    }
    sp.ValueSlot = append(sp.ValueSlot, v);
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderFixed32Slice;
internal static void initᴛcoderFixed32Slice() { coderFixed32Slice = new pointerCoderFuncs(
    size: sizeFixed32Slice,
    marshal: appendFixed32Slice,
    unmarshal: consumeFixed32Slice,
    merge: mergeUint32Slice
); }

internal static nint /*size*/ sizeFixed32PackedSlice(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Uint32Slice().ValueSlot;
    if (len(s) == 0) {
        return 0;
    }
    nint n = len(s) * protowire.SizeFixed32();
    var evalᴛ1 = protowire.SizeBytes(n);
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendFixed32PackedSlice(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Uint32Slice().ValueSlot;
    if (len(s) == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, f.wiretag);
    nint n = len(s) * protowire.SizeFixed32();
    b = protowire.AppendVarint(b, (uint64)n);
    foreach (var (_, v) in range(s)) {
        b = protowire.AppendFixed32(b, v);
    }
    return (b, default);
}

internal static pointerCoderFuncs coderFixed32PackedSlice;
internal static void initᴛcoderFixed32PackedSlice() { coderFixed32PackedSlice = new pointerCoderFuncs(
    size: sizeFixed32PackedSlice,
    marshal: appendFixed32PackedSlice,
    unmarshal: consumeFixed32Slice,
    merge: mergeUint32Slice
); }

internal static nint sizeFixed32Value(protoreflect.Value v, nint tagsize, marshalOptions opts) {
    return tagsize + protowire.SizeFixed32();
}

internal static (slice<byte>, error) appendFixed32Value(slice<byte> b, protoreflect.Value v, uint64 wiretag, marshalOptions opts) {
    b = protowire.AppendVarint(b, wiretag);
    b = protowire.AppendFixed32(b, (uint32)v.Uint());
    return (b, default);
}

internal static (protoreflect.Value, unmarshalOutput @out, error err) consumeFixed32Value(slice<byte> b, protoreflect.Value _Δp1, protowire.Number _Δp2, protowire.Type wtyp, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.Fixed32Type) {
        return (new protoreflect.Value(), @out, errUnknown);
    }
    var (v, n) = protowire.ConsumeFixed32(b);
    if (n < 0) {
        return (new protoreflect.Value(), @out, errDecode);
    }
    @out.n = n;
    return (protoreflect.ValueOfUint32((uint32)v), @out, default);
}

internal static valueCoderFuncs coderFixed32Value;
internal static void initᴛcoderFixed32Value() { coderFixed32Value = new valueCoderFuncs(
    size: sizeFixed32Value,
    marshal: appendFixed32Value,
    unmarshal: consumeFixed32Value,
    merge: mergeScalarValue
); }

internal static partial nint /*size*/ sizeFixed32SliceValue(protoreflect.Value listv, nint tagsize, marshalOptions opts) {
    nint size = default;

    var list = listv.List();
    size = list.Len() * (tagsize + protowire.SizeFixed32());
    return size;
}

internal static (slice<byte>, error) appendFixed32SliceValue(slice<byte> b, protoreflect.Value listv, uint64 wiretag, marshalOptions opts) {
    var list = listv.List();
    for ((nint i, nint llen) = (0, list.Len()); i < llen; i++) {
        var v = list.Get(i);
        b = protowire.AppendVarint(b, wiretag);
        b = protowire.AppendFixed32(b, (uint32)v.Uint());
    }
    return (b, default);
}

internal static (protoreflect.Value, unmarshalOutput @out, error err) consumeFixed32SliceValue(slice<byte> b, protoreflect.Value listv, protowire.Number _, protowire.Type wtyp, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    var list = listv.List();
    if (wtyp == protowire.BytesType) {
        var (bΔ1, nΔ1) = protowire.ConsumeBytes(b);
        if (nΔ1 < 0) {
            return (new protoreflect.Value(), @out, errDecode);
        }
        while (len(bΔ1) > 0) {
            var (vΔ1, nΔ2) = protowire.ConsumeFixed32(bΔ1);
            if (nΔ2 < 0) {
                return (new protoreflect.Value(), @out, errDecode);
            }
            list.Append(protoreflect.ValueOfUint32((uint32)vΔ1));
            bΔ1 = bΔ1.slice(nΔ2);
        }
        @out.n = nΔ1;
        return (listv, @out, default);
    }
    if (wtyp != protowire.Fixed32Type) {
        return (new protoreflect.Value(), @out, errUnknown);
    }
    var (v, n) = protowire.ConsumeFixed32(b);
    if (n < 0) {
        return (new protoreflect.Value(), @out, errDecode);
    }
    list.Append(protoreflect.ValueOfUint32((uint32)v));
    @out.n = n;
    return (listv, @out, default);
}

internal static valueCoderFuncs coderFixed32SliceValue;
internal static void initᴛcoderFixed32SliceValue() { coderFixed32SliceValue = new valueCoderFuncs(
    size: sizeFixed32SliceValue,
    marshal: appendFixed32SliceValue,
    unmarshal: consumeFixed32SliceValue,
    merge: mergeListValue
); }

internal static partial nint /*size*/ sizeFixed32PackedSliceValue(protoreflect.Value listv, nint tagsize, marshalOptions opts) {
    var list = listv.List();
    nint llen = list.Len();
    if (llen == 0) {
        return 0;
    }
    nint n = llen * protowire.SizeFixed32();
    return tagsize + protowire.SizeBytes(n);
}

internal static (slice<byte>, error) appendFixed32PackedSliceValue(slice<byte> b, protoreflect.Value listv, uint64 wiretag, marshalOptions opts) {
    var list = listv.List();
    nint llen = list.Len();
    if (llen == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, wiretag);
    nint n = llen * protowire.SizeFixed32();
    b = protowire.AppendVarint(b, (uint64)n);
    for (nint i = 0; i < llen; i++) {
        var v = list.Get(i);
        b = protowire.AppendFixed32(b, (uint32)v.Uint());
    }
    return (b, default);
}

internal static valueCoderFuncs coderFixed32PackedSliceValue;
internal static void initᴛcoderFixed32PackedSliceValue() { coderFixed32PackedSliceValue = new valueCoderFuncs(
    size: sizeFixed32PackedSliceValue,
    marshal: appendFixed32PackedSliceValue,
    unmarshal: consumeFixed32SliceValue,
    merge: mergeListValue
); }

internal static nint /*size*/ sizeFloat(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var evalᴛ1 = protowire.SizeFixed32();
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendFloat(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Float32().Value;
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendFixed32(b, math.Float32bits(v));
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeFloat(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.Fixed32Type) {
        return (@out, errUnknown);
    }
    var (v, n) = protowire.ConsumeFixed32(b);
    if (n < 0) {
        return (@out, errDecode);
    }
    p.Float32().Value = math.Float32frombits(v);
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderFloat;
internal static void initᴛcoderFloat() { coderFloat = new pointerCoderFuncs(
    size: sizeFloat,
    marshal: appendFloat,
    unmarshal: consumeFloat,
    merge: mergeFloat32
); }

internal static nint /*size*/ sizeFloatNoZero(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Float32().Value;
    if (v == 0F && !math.Signbit((float64)v)) {
        return 0;
    }
    var evalᴛ1 = protowire.SizeFixed32();
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendFloatNoZero(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Float32().Value;
    if (v == 0F && !math.Signbit((float64)v)) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendFixed32(b, math.Float32bits(v));
    return (b, default);
}

internal static pointerCoderFuncs coderFloatNoZero;
internal static void initᴛcoderFloatNoZero() { coderFloatNoZero = new pointerCoderFuncs(
    size: sizeFloatNoZero,
    marshal: appendFloatNoZero,
    unmarshal: consumeFloat,
    merge: mergeFloat32NoZero
); }

internal static nint /*size*/ sizeFloatPtr(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var evalᴛ1 = protowire.SizeFixed32();
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendFloatPtr(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = (p.Float32Ptr().ValueSlot).Value;
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendFixed32(b, math.Float32bits(v));
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeFloatPtr(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.Fixed32Type) {
        return (@out, errUnknown);
    }
    var (v, n) = protowire.ConsumeFixed32(b);
    if (n < 0) {
        return (@out, errDecode);
    }
    var vp = p.Float32Ptr();
    if (vp.ValueSlot == nil) {
        global::go.golib.HeaderStore.StoreSlot(vp, @new<float32>());
    }
    var evalᴛ1 = math.Float32frombits(v);
    (vp.ValueSlot).Value = evalᴛ1;
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderFloatPtr;
internal static void initᴛcoderFloatPtr() { coderFloatPtr = new pointerCoderFuncs(
    size: sizeFloatPtr,
    marshal: appendFloatPtr,
    unmarshal: consumeFloatPtr,
    merge: mergeFloat32Ptr
); }

internal static nint /*size*/ sizeFloatSlice(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    nint size = default;
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Float32Slice().ValueSlot;
    var evalᴛ1 = len(s);
    var evalᴛ2 = protowire.SizeFixed32();
    size = evalᴛ1 * (f.tagsize + evalᴛ2);
    return size;
}

internal static (slice<byte>, error) appendFloatSlice(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Float32Slice().ValueSlot;
    foreach (var (_, v) in range(s)) {
        b = protowire.AppendVarint(b, f.wiretag);
        b = protowire.AppendFixed32(b, math.Float32bits(v));
    }
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeFloatSlice(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    var sp = p.Float32Slice();
    if (wtyp == protowire.BytesType) {
        var (bΔ1, nΔ1) = protowire.ConsumeBytes(b);
        if (nΔ1 < 0) {
            return (@out, errDecode);
        }
        nint count = len(bΔ1) / protowire.SizeFixed32();
        if (count > 0) {
            p.growFloat32Slice(count);
        }
        var s = sp.ValueSlot;
        while (len(bΔ1) > 0) {
            var (vΔ1, nΔ2) = protowire.ConsumeFixed32(bΔ1);
            if (nΔ2 < 0) {
                return (@out, errDecode);
            }
            s = append(s, math.Float32frombits(vΔ1));
            bΔ1 = bΔ1.slice(nΔ2);
        }
        sp.ValueSlot = s;
        @out.n = nΔ1;
        return (@out, default);
    }
    if (wtyp != protowire.Fixed32Type) {
        return (@out, errUnknown);
    }
    var (v, n) = protowire.ConsumeFixed32(b);
    if (n < 0) {
        return (@out, errDecode);
    }
    var evalᴛ1 = math.Float32frombits(v);
    sp.ValueSlot = append(sp.ValueSlot, evalᴛ1);
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderFloatSlice;
internal static void initᴛcoderFloatSlice() { coderFloatSlice = new pointerCoderFuncs(
    size: sizeFloatSlice,
    marshal: appendFloatSlice,
    unmarshal: consumeFloatSlice,
    merge: mergeFloat32Slice
); }

internal static nint /*size*/ sizeFloatPackedSlice(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Float32Slice().ValueSlot;
    if (len(s) == 0) {
        return 0;
    }
    nint n = len(s) * protowire.SizeFixed32();
    var evalᴛ1 = protowire.SizeBytes(n);
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendFloatPackedSlice(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Float32Slice().ValueSlot;
    if (len(s) == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, f.wiretag);
    nint n = len(s) * protowire.SizeFixed32();
    b = protowire.AppendVarint(b, (uint64)n);
    foreach (var (_, v) in range(s)) {
        b = protowire.AppendFixed32(b, math.Float32bits(v));
    }
    return (b, default);
}

internal static pointerCoderFuncs coderFloatPackedSlice;
internal static void initᴛcoderFloatPackedSlice() { coderFloatPackedSlice = new pointerCoderFuncs(
    size: sizeFloatPackedSlice,
    marshal: appendFloatPackedSlice,
    unmarshal: consumeFloatSlice,
    merge: mergeFloat32Slice
); }

internal static nint sizeFloatValue(protoreflect.Value v, nint tagsize, marshalOptions opts) {
    return tagsize + protowire.SizeFixed32();
}

internal static (slice<byte>, error) appendFloatValue(slice<byte> b, protoreflect.Value v, uint64 wiretag, marshalOptions opts) {
    b = protowire.AppendVarint(b, wiretag);
    b = protowire.AppendFixed32(b, math.Float32bits((float32)v.Float()));
    return (b, default);
}

internal static (protoreflect.Value, unmarshalOutput @out, error err) consumeFloatValue(slice<byte> b, protoreflect.Value _Δp1, protowire.Number _Δp2, protowire.Type wtyp, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.Fixed32Type) {
        return (new protoreflect.Value(), @out, errUnknown);
    }
    var (v, n) = protowire.ConsumeFixed32(b);
    if (n < 0) {
        return (new protoreflect.Value(), @out, errDecode);
    }
    @out.n = n;
    return (protoreflect.ValueOfFloat32(math.Float32frombits((uint32)v)), @out, default);
}

internal static valueCoderFuncs coderFloatValue;
internal static void initᴛcoderFloatValue() { coderFloatValue = new valueCoderFuncs(
    size: sizeFloatValue,
    marshal: appendFloatValue,
    unmarshal: consumeFloatValue,
    merge: mergeScalarValue
); }

internal static partial nint /*size*/ sizeFloatSliceValue(protoreflect.Value listv, nint tagsize, marshalOptions opts) {
    nint size = default;

    var list = listv.List();
    size = list.Len() * (tagsize + protowire.SizeFixed32());
    return size;
}

internal static (slice<byte>, error) appendFloatSliceValue(slice<byte> b, protoreflect.Value listv, uint64 wiretag, marshalOptions opts) {
    var list = listv.List();
    for ((nint i, nint llen) = (0, list.Len()); i < llen; i++) {
        var v = list.Get(i);
        b = protowire.AppendVarint(b, wiretag);
        b = protowire.AppendFixed32(b, math.Float32bits((float32)v.Float()));
    }
    return (b, default);
}

internal static (protoreflect.Value, unmarshalOutput @out, error err) consumeFloatSliceValue(slice<byte> b, protoreflect.Value listv, protowire.Number _, protowire.Type wtyp, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    var list = listv.List();
    if (wtyp == protowire.BytesType) {
        var (bΔ1, nΔ1) = protowire.ConsumeBytes(b);
        if (nΔ1 < 0) {
            return (new protoreflect.Value(), @out, errDecode);
        }
        while (len(bΔ1) > 0) {
            var (vΔ1, nΔ2) = protowire.ConsumeFixed32(bΔ1);
            if (nΔ2 < 0) {
                return (new protoreflect.Value(), @out, errDecode);
            }
            list.Append(protoreflect.ValueOfFloat32(math.Float32frombits((uint32)vΔ1)));
            bΔ1 = bΔ1.slice(nΔ2);
        }
        @out.n = nΔ1;
        return (listv, @out, default);
    }
    if (wtyp != protowire.Fixed32Type) {
        return (new protoreflect.Value(), @out, errUnknown);
    }
    var (v, n) = protowire.ConsumeFixed32(b);
    if (n < 0) {
        return (new protoreflect.Value(), @out, errDecode);
    }
    list.Append(protoreflect.ValueOfFloat32(math.Float32frombits((uint32)v)));
    @out.n = n;
    return (listv, @out, default);
}

internal static valueCoderFuncs coderFloatSliceValue;
internal static void initᴛcoderFloatSliceValue() { coderFloatSliceValue = new valueCoderFuncs(
    size: sizeFloatSliceValue,
    marshal: appendFloatSliceValue,
    unmarshal: consumeFloatSliceValue,
    merge: mergeListValue
); }

internal static partial nint /*size*/ sizeFloatPackedSliceValue(protoreflect.Value listv, nint tagsize, marshalOptions opts) {
    var list = listv.List();
    nint llen = list.Len();
    if (llen == 0) {
        return 0;
    }
    nint n = llen * protowire.SizeFixed32();
    return tagsize + protowire.SizeBytes(n);
}

internal static (slice<byte>, error) appendFloatPackedSliceValue(slice<byte> b, protoreflect.Value listv, uint64 wiretag, marshalOptions opts) {
    var list = listv.List();
    nint llen = list.Len();
    if (llen == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, wiretag);
    nint n = llen * protowire.SizeFixed32();
    b = protowire.AppendVarint(b, (uint64)n);
    for (nint i = 0; i < llen; i++) {
        var v = list.Get(i);
        b = protowire.AppendFixed32(b, math.Float32bits((float32)v.Float()));
    }
    return (b, default);
}

internal static valueCoderFuncs coderFloatPackedSliceValue;
internal static void initᴛcoderFloatPackedSliceValue() { coderFloatPackedSliceValue = new valueCoderFuncs(
    size: sizeFloatPackedSliceValue,
    marshal: appendFloatPackedSliceValue,
    unmarshal: consumeFloatSliceValue,
    merge: mergeListValue
); }

internal static nint /*size*/ sizeSfixed64(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var evalᴛ1 = protowire.SizeFixed64();
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendSfixed64(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Int64().Value;
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendFixed64(b, (uint64)v);
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeSfixed64(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.Fixed64Type) {
        return (@out, errUnknown);
    }
    var (v, n) = protowire.ConsumeFixed64(b);
    if (n < 0) {
        return (@out, errDecode);
    }
    p.Int64().Value = (int64)v;
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderSfixed64;
internal static void initᴛcoderSfixed64() { coderSfixed64 = new pointerCoderFuncs(
    size: sizeSfixed64,
    marshal: appendSfixed64,
    unmarshal: consumeSfixed64,
    merge: mergeInt64
); }

internal static nint /*size*/ sizeSfixed64NoZero(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Int64().Value;
    if (v == 0) {
        return 0;
    }
    var evalᴛ1 = protowire.SizeFixed64();
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendSfixed64NoZero(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Int64().Value;
    if (v == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendFixed64(b, (uint64)v);
    return (b, default);
}

internal static pointerCoderFuncs coderSfixed64NoZero;
internal static void initᴛcoderSfixed64NoZero() { coderSfixed64NoZero = new pointerCoderFuncs(
    size: sizeSfixed64NoZero,
    marshal: appendSfixed64NoZero,
    unmarshal: consumeSfixed64,
    merge: mergeInt64NoZero
); }

internal static nint /*size*/ sizeSfixed64Ptr(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var evalᴛ1 = protowire.SizeFixed64();
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendSfixed64Ptr(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = (p.Int64Ptr().ValueSlot).Value;
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendFixed64(b, (uint64)v);
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeSfixed64Ptr(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.Fixed64Type) {
        return (@out, errUnknown);
    }
    var (v, n) = protowire.ConsumeFixed64(b);
    if (n < 0) {
        return (@out, errDecode);
    }
    var vp = p.Int64Ptr();
    if (vp.ValueSlot == nil) {
        global::go.golib.HeaderStore.StoreSlot(vp, @new<int64>());
    }
    (vp.ValueSlot).Value = (int64)v;
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderSfixed64Ptr;
internal static void initᴛcoderSfixed64Ptr() { coderSfixed64Ptr = new pointerCoderFuncs(
    size: sizeSfixed64Ptr,
    marshal: appendSfixed64Ptr,
    unmarshal: consumeSfixed64Ptr,
    merge: mergeInt64Ptr
); }

internal static nint /*size*/ sizeSfixed64Slice(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    nint size = default;
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Int64Slice().ValueSlot;
    var evalᴛ1 = len(s);
    var evalᴛ2 = protowire.SizeFixed64();
    size = evalᴛ1 * (f.tagsize + evalᴛ2);
    return size;
}

internal static (slice<byte>, error) appendSfixed64Slice(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Int64Slice().ValueSlot;
    foreach (var (_, v) in range(s)) {
        b = protowire.AppendVarint(b, f.wiretag);
        b = protowire.AppendFixed64(b, (uint64)v);
    }
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeSfixed64Slice(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    var sp = p.Int64Slice();
    if (wtyp == protowire.BytesType) {
        var (bΔ1, nΔ1) = protowire.ConsumeBytes(b);
        if (nΔ1 < 0) {
            return (@out, errDecode);
        }
        nint count = len(bΔ1) / protowire.SizeFixed64();
        if (count > 0) {
            p.growInt64Slice(count);
        }
        var s = sp.ValueSlot;
        while (len(bΔ1) > 0) {
            var (vΔ1, nΔ2) = protowire.ConsumeFixed64(bΔ1);
            if (nΔ2 < 0) {
                return (@out, errDecode);
            }
            s = append(s, (int64)vΔ1);
            bΔ1 = bΔ1.slice(nΔ2);
        }
        sp.ValueSlot = s;
        @out.n = nΔ1;
        return (@out, default);
    }
    if (wtyp != protowire.Fixed64Type) {
        return (@out, errUnknown);
    }
    var (v, n) = protowire.ConsumeFixed64(b);
    if (n < 0) {
        return (@out, errDecode);
    }
    sp.ValueSlot = append(sp.ValueSlot, (int64)v);
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderSfixed64Slice;
internal static void initᴛcoderSfixed64Slice() { coderSfixed64Slice = new pointerCoderFuncs(
    size: sizeSfixed64Slice,
    marshal: appendSfixed64Slice,
    unmarshal: consumeSfixed64Slice,
    merge: mergeInt64Slice
); }

internal static nint /*size*/ sizeSfixed64PackedSlice(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Int64Slice().ValueSlot;
    if (len(s) == 0) {
        return 0;
    }
    nint n = len(s) * protowire.SizeFixed64();
    var evalᴛ1 = protowire.SizeBytes(n);
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendSfixed64PackedSlice(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Int64Slice().ValueSlot;
    if (len(s) == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, f.wiretag);
    nint n = len(s) * protowire.SizeFixed64();
    b = protowire.AppendVarint(b, (uint64)n);
    foreach (var (_, v) in range(s)) {
        b = protowire.AppendFixed64(b, (uint64)v);
    }
    return (b, default);
}

internal static pointerCoderFuncs coderSfixed64PackedSlice;
internal static void initᴛcoderSfixed64PackedSlice() { coderSfixed64PackedSlice = new pointerCoderFuncs(
    size: sizeSfixed64PackedSlice,
    marshal: appendSfixed64PackedSlice,
    unmarshal: consumeSfixed64Slice,
    merge: mergeInt64Slice
); }

internal static nint sizeSfixed64Value(protoreflect.Value v, nint tagsize, marshalOptions opts) {
    return tagsize + protowire.SizeFixed64();
}

internal static (slice<byte>, error) appendSfixed64Value(slice<byte> b, protoreflect.Value v, uint64 wiretag, marshalOptions opts) {
    b = protowire.AppendVarint(b, wiretag);
    b = protowire.AppendFixed64(b, (uint64)v.Int());
    return (b, default);
}

internal static (protoreflect.Value, unmarshalOutput @out, error err) consumeSfixed64Value(slice<byte> b, protoreflect.Value _Δp1, protowire.Number _Δp2, protowire.Type wtyp, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.Fixed64Type) {
        return (new protoreflect.Value(), @out, errUnknown);
    }
    var (v, n) = protowire.ConsumeFixed64(b);
    if (n < 0) {
        return (new protoreflect.Value(), @out, errDecode);
    }
    @out.n = n;
    return (protoreflect.ValueOfInt64((int64)v), @out, default);
}

internal static valueCoderFuncs coderSfixed64Value;
internal static void initᴛcoderSfixed64Value() { coderSfixed64Value = new valueCoderFuncs(
    size: sizeSfixed64Value,
    marshal: appendSfixed64Value,
    unmarshal: consumeSfixed64Value,
    merge: mergeScalarValue
); }

internal static partial nint /*size*/ sizeSfixed64SliceValue(protoreflect.Value listv, nint tagsize, marshalOptions opts) {
    nint size = default;

    var list = listv.List();
    size = list.Len() * (tagsize + protowire.SizeFixed64());
    return size;
}

internal static (slice<byte>, error) appendSfixed64SliceValue(slice<byte> b, protoreflect.Value listv, uint64 wiretag, marshalOptions opts) {
    var list = listv.List();
    for ((nint i, nint llen) = (0, list.Len()); i < llen; i++) {
        var v = list.Get(i);
        b = protowire.AppendVarint(b, wiretag);
        b = protowire.AppendFixed64(b, (uint64)v.Int());
    }
    return (b, default);
}

internal static (protoreflect.Value, unmarshalOutput @out, error err) consumeSfixed64SliceValue(slice<byte> b, protoreflect.Value listv, protowire.Number _, protowire.Type wtyp, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    var list = listv.List();
    if (wtyp == protowire.BytesType) {
        var (bΔ1, nΔ1) = protowire.ConsumeBytes(b);
        if (nΔ1 < 0) {
            return (new protoreflect.Value(), @out, errDecode);
        }
        while (len(bΔ1) > 0) {
            var (vΔ1, nΔ2) = protowire.ConsumeFixed64(bΔ1);
            if (nΔ2 < 0) {
                return (new protoreflect.Value(), @out, errDecode);
            }
            list.Append(protoreflect.ValueOfInt64((int64)vΔ1));
            bΔ1 = bΔ1.slice(nΔ2);
        }
        @out.n = nΔ1;
        return (listv, @out, default);
    }
    if (wtyp != protowire.Fixed64Type) {
        return (new protoreflect.Value(), @out, errUnknown);
    }
    var (v, n) = protowire.ConsumeFixed64(b);
    if (n < 0) {
        return (new protoreflect.Value(), @out, errDecode);
    }
    list.Append(protoreflect.ValueOfInt64((int64)v));
    @out.n = n;
    return (listv, @out, default);
}

internal static valueCoderFuncs coderSfixed64SliceValue;
internal static void initᴛcoderSfixed64SliceValue() { coderSfixed64SliceValue = new valueCoderFuncs(
    size: sizeSfixed64SliceValue,
    marshal: appendSfixed64SliceValue,
    unmarshal: consumeSfixed64SliceValue,
    merge: mergeListValue
); }

internal static partial nint /*size*/ sizeSfixed64PackedSliceValue(protoreflect.Value listv, nint tagsize, marshalOptions opts) {
    var list = listv.List();
    nint llen = list.Len();
    if (llen == 0) {
        return 0;
    }
    nint n = llen * protowire.SizeFixed64();
    return tagsize + protowire.SizeBytes(n);
}

internal static (slice<byte>, error) appendSfixed64PackedSliceValue(slice<byte> b, protoreflect.Value listv, uint64 wiretag, marshalOptions opts) {
    var list = listv.List();
    nint llen = list.Len();
    if (llen == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, wiretag);
    nint n = llen * protowire.SizeFixed64();
    b = protowire.AppendVarint(b, (uint64)n);
    for (nint i = 0; i < llen; i++) {
        var v = list.Get(i);
        b = protowire.AppendFixed64(b, (uint64)v.Int());
    }
    return (b, default);
}

internal static valueCoderFuncs coderSfixed64PackedSliceValue;
internal static void initᴛcoderSfixed64PackedSliceValue() { coderSfixed64PackedSliceValue = new valueCoderFuncs(
    size: sizeSfixed64PackedSliceValue,
    marshal: appendSfixed64PackedSliceValue,
    unmarshal: consumeSfixed64SliceValue,
    merge: mergeListValue
); }

internal static nint /*size*/ sizeFixed64(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var evalᴛ1 = protowire.SizeFixed64();
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendFixed64(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Uint64().Value;
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendFixed64(b, v);
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeFixed64(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.Fixed64Type) {
        return (@out, errUnknown);
    }
    var (v, n) = protowire.ConsumeFixed64(b);
    if (n < 0) {
        return (@out, errDecode);
    }
    p.Uint64().Value = v;
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderFixed64;
internal static void initᴛcoderFixed64() { coderFixed64 = new pointerCoderFuncs(
    size: sizeFixed64,
    marshal: appendFixed64,
    unmarshal: consumeFixed64,
    merge: mergeUint64
); }

internal static nint /*size*/ sizeFixed64NoZero(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Uint64().Value;
    if (v == 0) {
        return 0;
    }
    var evalᴛ1 = protowire.SizeFixed64();
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendFixed64NoZero(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Uint64().Value;
    if (v == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendFixed64(b, v);
    return (b, default);
}

internal static pointerCoderFuncs coderFixed64NoZero;
internal static void initᴛcoderFixed64NoZero() { coderFixed64NoZero = new pointerCoderFuncs(
    size: sizeFixed64NoZero,
    marshal: appendFixed64NoZero,
    unmarshal: consumeFixed64,
    merge: mergeUint64NoZero
); }

internal static nint /*size*/ sizeFixed64Ptr(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var evalᴛ1 = protowire.SizeFixed64();
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendFixed64Ptr(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = (p.Uint64Ptr().ValueSlot).Value;
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendFixed64(b, v);
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeFixed64Ptr(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.Fixed64Type) {
        return (@out, errUnknown);
    }
    var (v, n) = protowire.ConsumeFixed64(b);
    if (n < 0) {
        return (@out, errDecode);
    }
    var vp = p.Uint64Ptr();
    if (vp.ValueSlot == nil) {
        global::go.golib.HeaderStore.StoreSlot(vp, @new<uint64>());
    }
    (vp.ValueSlot).Value = v;
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderFixed64Ptr;
internal static void initᴛcoderFixed64Ptr() { coderFixed64Ptr = new pointerCoderFuncs(
    size: sizeFixed64Ptr,
    marshal: appendFixed64Ptr,
    unmarshal: consumeFixed64Ptr,
    merge: mergeUint64Ptr
); }

internal static nint /*size*/ sizeFixed64Slice(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    nint size = default;
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Uint64Slice().ValueSlot;
    var evalᴛ1 = len(s);
    var evalᴛ2 = protowire.SizeFixed64();
    size = evalᴛ1 * (f.tagsize + evalᴛ2);
    return size;
}

internal static (slice<byte>, error) appendFixed64Slice(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Uint64Slice().ValueSlot;
    foreach (var (_, v) in range(s)) {
        b = protowire.AppendVarint(b, f.wiretag);
        b = protowire.AppendFixed64(b, v);
    }
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeFixed64Slice(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    var sp = p.Uint64Slice();
    if (wtyp == protowire.BytesType) {
        var (bΔ1, nΔ1) = protowire.ConsumeBytes(b);
        if (nΔ1 < 0) {
            return (@out, errDecode);
        }
        nint count = len(bΔ1) / protowire.SizeFixed64();
        if (count > 0) {
            p.growUint64Slice(count);
        }
        var s = sp.ValueSlot;
        while (len(bΔ1) > 0) {
            var (vΔ1, nΔ2) = protowire.ConsumeFixed64(bΔ1);
            if (nΔ2 < 0) {
                return (@out, errDecode);
            }
            s = append(s, vΔ1);
            bΔ1 = bΔ1.slice(nΔ2);
        }
        sp.ValueSlot = s;
        @out.n = nΔ1;
        return (@out, default);
    }
    if (wtyp != protowire.Fixed64Type) {
        return (@out, errUnknown);
    }
    var (v, n) = protowire.ConsumeFixed64(b);
    if (n < 0) {
        return (@out, errDecode);
    }
    sp.ValueSlot = append(sp.ValueSlot, v);
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderFixed64Slice;
internal static void initᴛcoderFixed64Slice() { coderFixed64Slice = new pointerCoderFuncs(
    size: sizeFixed64Slice,
    marshal: appendFixed64Slice,
    unmarshal: consumeFixed64Slice,
    merge: mergeUint64Slice
); }

internal static nint /*size*/ sizeFixed64PackedSlice(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Uint64Slice().ValueSlot;
    if (len(s) == 0) {
        return 0;
    }
    nint n = len(s) * protowire.SizeFixed64();
    var evalᴛ1 = protowire.SizeBytes(n);
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendFixed64PackedSlice(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Uint64Slice().ValueSlot;
    if (len(s) == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, f.wiretag);
    nint n = len(s) * protowire.SizeFixed64();
    b = protowire.AppendVarint(b, (uint64)n);
    foreach (var (_, v) in range(s)) {
        b = protowire.AppendFixed64(b, v);
    }
    return (b, default);
}

internal static pointerCoderFuncs coderFixed64PackedSlice;
internal static void initᴛcoderFixed64PackedSlice() { coderFixed64PackedSlice = new pointerCoderFuncs(
    size: sizeFixed64PackedSlice,
    marshal: appendFixed64PackedSlice,
    unmarshal: consumeFixed64Slice,
    merge: mergeUint64Slice
); }

internal static nint sizeFixed64Value(protoreflect.Value v, nint tagsize, marshalOptions opts) {
    return tagsize + protowire.SizeFixed64();
}

internal static (slice<byte>, error) appendFixed64Value(slice<byte> b, protoreflect.Value v, uint64 wiretag, marshalOptions opts) {
    b = protowire.AppendVarint(b, wiretag);
    b = protowire.AppendFixed64(b, v.Uint());
    return (b, default);
}

internal static (protoreflect.Value, unmarshalOutput @out, error err) consumeFixed64Value(slice<byte> b, protoreflect.Value _Δp1, protowire.Number _Δp2, protowire.Type wtyp, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.Fixed64Type) {
        return (new protoreflect.Value(), @out, errUnknown);
    }
    var (v, n) = protowire.ConsumeFixed64(b);
    if (n < 0) {
        return (new protoreflect.Value(), @out, errDecode);
    }
    @out.n = n;
    return (protoreflect.ValueOfUint64(v), @out, default);
}

internal static valueCoderFuncs coderFixed64Value;
internal static void initᴛcoderFixed64Value() { coderFixed64Value = new valueCoderFuncs(
    size: sizeFixed64Value,
    marshal: appendFixed64Value,
    unmarshal: consumeFixed64Value,
    merge: mergeScalarValue
); }

internal static partial nint /*size*/ sizeFixed64SliceValue(protoreflect.Value listv, nint tagsize, marshalOptions opts) {
    nint size = default;

    var list = listv.List();
    size = list.Len() * (tagsize + protowire.SizeFixed64());
    return size;
}

internal static (slice<byte>, error) appendFixed64SliceValue(slice<byte> b, protoreflect.Value listv, uint64 wiretag, marshalOptions opts) {
    var list = listv.List();
    for ((nint i, nint llen) = (0, list.Len()); i < llen; i++) {
        var v = list.Get(i);
        b = protowire.AppendVarint(b, wiretag);
        b = protowire.AppendFixed64(b, v.Uint());
    }
    return (b, default);
}

internal static (protoreflect.Value, unmarshalOutput @out, error err) consumeFixed64SliceValue(slice<byte> b, protoreflect.Value listv, protowire.Number _, protowire.Type wtyp, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    var list = listv.List();
    if (wtyp == protowire.BytesType) {
        var (bΔ1, nΔ1) = protowire.ConsumeBytes(b);
        if (nΔ1 < 0) {
            return (new protoreflect.Value(), @out, errDecode);
        }
        while (len(bΔ1) > 0) {
            var (vΔ1, nΔ2) = protowire.ConsumeFixed64(bΔ1);
            if (nΔ2 < 0) {
                return (new protoreflect.Value(), @out, errDecode);
            }
            list.Append(protoreflect.ValueOfUint64(vΔ1));
            bΔ1 = bΔ1.slice(nΔ2);
        }
        @out.n = nΔ1;
        return (listv, @out, default);
    }
    if (wtyp != protowire.Fixed64Type) {
        return (new protoreflect.Value(), @out, errUnknown);
    }
    var (v, n) = protowire.ConsumeFixed64(b);
    if (n < 0) {
        return (new protoreflect.Value(), @out, errDecode);
    }
    list.Append(protoreflect.ValueOfUint64(v));
    @out.n = n;
    return (listv, @out, default);
}

internal static valueCoderFuncs coderFixed64SliceValue;
internal static void initᴛcoderFixed64SliceValue() { coderFixed64SliceValue = new valueCoderFuncs(
    size: sizeFixed64SliceValue,
    marshal: appendFixed64SliceValue,
    unmarshal: consumeFixed64SliceValue,
    merge: mergeListValue
); }

internal static partial nint /*size*/ sizeFixed64PackedSliceValue(protoreflect.Value listv, nint tagsize, marshalOptions opts) {
    var list = listv.List();
    nint llen = list.Len();
    if (llen == 0) {
        return 0;
    }
    nint n = llen * protowire.SizeFixed64();
    return tagsize + protowire.SizeBytes(n);
}

internal static (slice<byte>, error) appendFixed64PackedSliceValue(slice<byte> b, protoreflect.Value listv, uint64 wiretag, marshalOptions opts) {
    var list = listv.List();
    nint llen = list.Len();
    if (llen == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, wiretag);
    nint n = llen * protowire.SizeFixed64();
    b = protowire.AppendVarint(b, (uint64)n);
    for (nint i = 0; i < llen; i++) {
        var v = list.Get(i);
        b = protowire.AppendFixed64(b, v.Uint());
    }
    return (b, default);
}

internal static valueCoderFuncs coderFixed64PackedSliceValue;
internal static void initᴛcoderFixed64PackedSliceValue() { coderFixed64PackedSliceValue = new valueCoderFuncs(
    size: sizeFixed64PackedSliceValue,
    marshal: appendFixed64PackedSliceValue,
    unmarshal: consumeFixed64SliceValue,
    merge: mergeListValue
); }

internal static nint /*size*/ sizeDouble(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var evalᴛ1 = protowire.SizeFixed64();
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendDouble(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Float64().Value;
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendFixed64(b, math.Float64bits(v));
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeDouble(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.Fixed64Type) {
        return (@out, errUnknown);
    }
    var (v, n) = protowire.ConsumeFixed64(b);
    if (n < 0) {
        return (@out, errDecode);
    }
    p.Float64().Value = math.Float64frombits(v);
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderDouble;
internal static void initᴛcoderDouble() { coderDouble = new pointerCoderFuncs(
    size: sizeDouble,
    marshal: appendDouble,
    unmarshal: consumeDouble,
    merge: mergeFloat64
); }

internal static nint /*size*/ sizeDoubleNoZero(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Float64().Value;
    if (v == 0D && !math.Signbit((float64)v)) {
        return 0;
    }
    var evalᴛ1 = protowire.SizeFixed64();
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendDoubleNoZero(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Float64().Value;
    if (v == 0D && !math.Signbit((float64)v)) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendFixed64(b, math.Float64bits(v));
    return (b, default);
}

internal static pointerCoderFuncs coderDoubleNoZero;
internal static void initᴛcoderDoubleNoZero() { coderDoubleNoZero = new pointerCoderFuncs(
    size: sizeDoubleNoZero,
    marshal: appendDoubleNoZero,
    unmarshal: consumeDouble,
    merge: mergeFloat64NoZero
); }

internal static nint /*size*/ sizeDoublePtr(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var evalᴛ1 = protowire.SizeFixed64();
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendDoublePtr(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = (p.Float64Ptr().ValueSlot).Value;
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendFixed64(b, math.Float64bits(v));
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeDoublePtr(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.Fixed64Type) {
        return (@out, errUnknown);
    }
    var (v, n) = protowire.ConsumeFixed64(b);
    if (n < 0) {
        return (@out, errDecode);
    }
    var vp = p.Float64Ptr();
    if (vp.ValueSlot == nil) {
        global::go.golib.HeaderStore.StoreSlot(vp, @new<float64>());
    }
    var evalᴛ1 = math.Float64frombits(v);
    (vp.ValueSlot).Value = evalᴛ1;
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderDoublePtr;
internal static void initᴛcoderDoublePtr() { coderDoublePtr = new pointerCoderFuncs(
    size: sizeDoublePtr,
    marshal: appendDoublePtr,
    unmarshal: consumeDoublePtr,
    merge: mergeFloat64Ptr
); }

internal static nint /*size*/ sizeDoubleSlice(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    nint size = default;
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Float64Slice().ValueSlot;
    var evalᴛ1 = len(s);
    var evalᴛ2 = protowire.SizeFixed64();
    size = evalᴛ1 * (f.tagsize + evalᴛ2);
    return size;
}

internal static (slice<byte>, error) appendDoubleSlice(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Float64Slice().ValueSlot;
    foreach (var (_, v) in range(s)) {
        b = protowire.AppendVarint(b, f.wiretag);
        b = protowire.AppendFixed64(b, math.Float64bits(v));
    }
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeDoubleSlice(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    var sp = p.Float64Slice();
    if (wtyp == protowire.BytesType) {
        var (bΔ1, nΔ1) = protowire.ConsumeBytes(b);
        if (nΔ1 < 0) {
            return (@out, errDecode);
        }
        nint count = len(bΔ1) / protowire.SizeFixed64();
        if (count > 0) {
            p.growFloat64Slice(count);
        }
        var s = sp.ValueSlot;
        while (len(bΔ1) > 0) {
            var (vΔ1, nΔ2) = protowire.ConsumeFixed64(bΔ1);
            if (nΔ2 < 0) {
                return (@out, errDecode);
            }
            s = append(s, math.Float64frombits(vΔ1));
            bΔ1 = bΔ1.slice(nΔ2);
        }
        sp.ValueSlot = s;
        @out.n = nΔ1;
        return (@out, default);
    }
    if (wtyp != protowire.Fixed64Type) {
        return (@out, errUnknown);
    }
    var (v, n) = protowire.ConsumeFixed64(b);
    if (n < 0) {
        return (@out, errDecode);
    }
    var evalᴛ1 = math.Float64frombits(v);
    sp.ValueSlot = append(sp.ValueSlot, evalᴛ1);
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderDoubleSlice;
internal static void initᴛcoderDoubleSlice() { coderDoubleSlice = new pointerCoderFuncs(
    size: sizeDoubleSlice,
    marshal: appendDoubleSlice,
    unmarshal: consumeDoubleSlice,
    merge: mergeFloat64Slice
); }

internal static nint /*size*/ sizeDoublePackedSlice(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Float64Slice().ValueSlot;
    if (len(s) == 0) {
        return 0;
    }
    nint n = len(s) * protowire.SizeFixed64();
    var evalᴛ1 = protowire.SizeBytes(n);
    return f.tagsize + evalᴛ1;
}

internal static (slice<byte>, error) appendDoublePackedSlice(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.Float64Slice().ValueSlot;
    if (len(s) == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, f.wiretag);
    nint n = len(s) * protowire.SizeFixed64();
    b = protowire.AppendVarint(b, (uint64)n);
    foreach (var (_, v) in range(s)) {
        b = protowire.AppendFixed64(b, math.Float64bits(v));
    }
    return (b, default);
}

internal static pointerCoderFuncs coderDoublePackedSlice;
internal static void initᴛcoderDoublePackedSlice() { coderDoublePackedSlice = new pointerCoderFuncs(
    size: sizeDoublePackedSlice,
    marshal: appendDoublePackedSlice,
    unmarshal: consumeDoubleSlice,
    merge: mergeFloat64Slice
); }

internal static nint sizeDoubleValue(protoreflect.Value v, nint tagsize, marshalOptions opts) {
    return tagsize + protowire.SizeFixed64();
}

internal static (slice<byte>, error) appendDoubleValue(slice<byte> b, protoreflect.Value v, uint64 wiretag, marshalOptions opts) {
    b = protowire.AppendVarint(b, wiretag);
    b = protowire.AppendFixed64(b, math.Float64bits(v.Float()));
    return (b, default);
}

internal static (protoreflect.Value, unmarshalOutput @out, error err) consumeDoubleValue(slice<byte> b, protoreflect.Value _Δp1, protowire.Number _Δp2, protowire.Type wtyp, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.Fixed64Type) {
        return (new protoreflect.Value(), @out, errUnknown);
    }
    var (v, n) = protowire.ConsumeFixed64(b);
    if (n < 0) {
        return (new protoreflect.Value(), @out, errDecode);
    }
    @out.n = n;
    return (protoreflect.ValueOfFloat64(math.Float64frombits(v)), @out, default);
}

internal static valueCoderFuncs coderDoubleValue;
internal static void initᴛcoderDoubleValue() { coderDoubleValue = new valueCoderFuncs(
    size: sizeDoubleValue,
    marshal: appendDoubleValue,
    unmarshal: consumeDoubleValue,
    merge: mergeScalarValue
); }

internal static partial nint /*size*/ sizeDoubleSliceValue(protoreflect.Value listv, nint tagsize, marshalOptions opts) {
    nint size = default;

    var list = listv.List();
    size = list.Len() * (tagsize + protowire.SizeFixed64());
    return size;
}

internal static (slice<byte>, error) appendDoubleSliceValue(slice<byte> b, protoreflect.Value listv, uint64 wiretag, marshalOptions opts) {
    var list = listv.List();
    for ((nint i, nint llen) = (0, list.Len()); i < llen; i++) {
        var v = list.Get(i);
        b = protowire.AppendVarint(b, wiretag);
        b = protowire.AppendFixed64(b, math.Float64bits(v.Float()));
    }
    return (b, default);
}

internal static (protoreflect.Value, unmarshalOutput @out, error err) consumeDoubleSliceValue(slice<byte> b, protoreflect.Value listv, protowire.Number _, protowire.Type wtyp, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    var list = listv.List();
    if (wtyp == protowire.BytesType) {
        var (bΔ1, nΔ1) = protowire.ConsumeBytes(b);
        if (nΔ1 < 0) {
            return (new protoreflect.Value(), @out, errDecode);
        }
        while (len(bΔ1) > 0) {
            var (vΔ1, nΔ2) = protowire.ConsumeFixed64(bΔ1);
            if (nΔ2 < 0) {
                return (new protoreflect.Value(), @out, errDecode);
            }
            list.Append(protoreflect.ValueOfFloat64(math.Float64frombits(vΔ1)));
            bΔ1 = bΔ1.slice(nΔ2);
        }
        @out.n = nΔ1;
        return (listv, @out, default);
    }
    if (wtyp != protowire.Fixed64Type) {
        return (new protoreflect.Value(), @out, errUnknown);
    }
    var (v, n) = protowire.ConsumeFixed64(b);
    if (n < 0) {
        return (new protoreflect.Value(), @out, errDecode);
    }
    list.Append(protoreflect.ValueOfFloat64(math.Float64frombits(v)));
    @out.n = n;
    return (listv, @out, default);
}

internal static valueCoderFuncs coderDoubleSliceValue;
internal static void initᴛcoderDoubleSliceValue() { coderDoubleSliceValue = new valueCoderFuncs(
    size: sizeDoubleSliceValue,
    marshal: appendDoubleSliceValue,
    unmarshal: consumeDoubleSliceValue,
    merge: mergeListValue
); }

internal static partial nint /*size*/ sizeDoublePackedSliceValue(protoreflect.Value listv, nint tagsize, marshalOptions opts) {
    var list = listv.List();
    nint llen = list.Len();
    if (llen == 0) {
        return 0;
    }
    nint n = llen * protowire.SizeFixed64();
    return tagsize + protowire.SizeBytes(n);
}

internal static (slice<byte>, error) appendDoublePackedSliceValue(slice<byte> b, protoreflect.Value listv, uint64 wiretag, marshalOptions opts) {
    var list = listv.List();
    nint llen = list.Len();
    if (llen == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, wiretag);
    nint n = llen * protowire.SizeFixed64();
    b = protowire.AppendVarint(b, (uint64)n);
    for (nint i = 0; i < llen; i++) {
        var v = list.Get(i);
        b = protowire.AppendFixed64(b, math.Float64bits(v.Float()));
    }
    return (b, default);
}

internal static valueCoderFuncs coderDoublePackedSliceValue;
internal static void initᴛcoderDoublePackedSliceValue() { coderDoublePackedSliceValue = new valueCoderFuncs(
    size: sizeDoublePackedSliceValue,
    marshal: appendDoublePackedSliceValue,
    unmarshal: consumeDoubleSliceValue,
    merge: mergeListValue
); }

internal static nint /*size*/ sizeString(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    @string v = p.String().Value;
    var evalᴛ1 = len(v);
    var evalᴛ2 = protowire.SizeBytes(evalᴛ1);
    return f.tagsize + evalᴛ2;
}

internal static (slice<byte>, error) appendString(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    @string v = p.String().Value;
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendString(b, v);
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeString(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.BytesType) {
        return (@out, errUnknown);
    }
    var (v, n) = protowire.ConsumeBytes(b);
    if (n < 0) {
        return (@out, errDecode);
    }
    p.String().Value = (@string)v;
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderString;
internal static void initᴛcoderString() { coderString = new pointerCoderFuncs(
    size: sizeString,
    marshal: appendString,
    unmarshal: consumeString,
    merge: mergeString
); }

internal static (slice<byte>, error) appendStringValidateUTF8(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    @string v = p.String().Value;
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendString(b, v);
    if (!utf8.ValidString(v)) {
        return (b, new errInvalidUTF8());
    }
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeStringValidateUTF8(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.BytesType) {
        return (@out, errUnknown);
    }
    var (v, n) = protowire.ConsumeBytes(b);
    if (n < 0) {
        return (@out, errDecode);
    }
    if (!utf8.Valid(v)) {
        return (@out, new errInvalidUTF8());
    }
    p.String().Value = (@string)v;
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderStringValidateUTF8;
internal static void initᴛcoderStringValidateUTF8() { coderStringValidateUTF8 = new pointerCoderFuncs(
    size: sizeString,
    marshal: appendStringValidateUTF8,
    unmarshal: consumeStringValidateUTF8,
    merge: mergeString
); }

internal static nint /*size*/ sizeStringNoZero(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    @string v = p.String().Value;
    if (len(v) == 0) {
        return 0;
    }
    var evalᴛ1 = len(v);
    var evalᴛ2 = protowire.SizeBytes(evalᴛ1);
    return f.tagsize + evalᴛ2;
}

internal static (slice<byte>, error) appendStringNoZero(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    @string v = p.String().Value;
    if (len(v) == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendString(b, v);
    return (b, default);
}

internal static pointerCoderFuncs coderStringNoZero;
internal static void initᴛcoderStringNoZero() { coderStringNoZero = new pointerCoderFuncs(
    size: sizeStringNoZero,
    marshal: appendStringNoZero,
    unmarshal: consumeString,
    merge: mergeStringNoZero
); }

internal static (slice<byte>, error) appendStringNoZeroValidateUTF8(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    @string v = p.String().Value;
    if (len(v) == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendString(b, v);
    if (!utf8.ValidString(v)) {
        return (b, new errInvalidUTF8());
    }
    return (b, default);
}

internal static pointerCoderFuncs coderStringNoZeroValidateUTF8;
internal static void initᴛcoderStringNoZeroValidateUTF8() { coderStringNoZeroValidateUTF8 = new pointerCoderFuncs(
    size: sizeStringNoZero,
    marshal: appendStringNoZeroValidateUTF8,
    unmarshal: consumeStringValidateUTF8,
    merge: mergeStringNoZero
); }

internal static nint /*size*/ sizeStringPtr(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    @string v = (p.StringPtr().ValueSlot).Value;
    var evalᴛ1 = len(v);
    var evalᴛ2 = protowire.SizeBytes(evalᴛ1);
    return f.tagsize + evalᴛ2;
}

internal static (slice<byte>, error) appendStringPtr(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    @string v = (p.StringPtr().ValueSlot).Value;
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendString(b, v);
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeStringPtr(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.BytesType) {
        return (@out, errUnknown);
    }
    var (v, n) = protowire.ConsumeBytes(b);
    if (n < 0) {
        return (@out, errDecode);
    }
    var vp = p.StringPtr();
    if (vp.ValueSlot == nil) {
        global::go.golib.HeaderStore.StoreSlot(vp, @new<@string>());
    }
    (vp.ValueSlot).Value = (@string)v;
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderStringPtr;
internal static void initᴛcoderStringPtr() { coderStringPtr = new pointerCoderFuncs(
    size: sizeStringPtr,
    marshal: appendStringPtr,
    unmarshal: consumeStringPtr,
    merge: mergeStringPtr
); }

internal static (slice<byte>, error) appendStringPtrValidateUTF8(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    @string v = (p.StringPtr().ValueSlot).Value;
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendString(b, v);
    if (!utf8.ValidString(v)) {
        return (b, new errInvalidUTF8());
    }
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeStringPtrValidateUTF8(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.BytesType) {
        return (@out, errUnknown);
    }
    var (v, n) = protowire.ConsumeBytes(b);
    if (n < 0) {
        return (@out, errDecode);
    }
    if (!utf8.Valid(v)) {
        return (@out, new errInvalidUTF8());
    }
    var vp = p.StringPtr();
    if (vp.ValueSlot == nil) {
        global::go.golib.HeaderStore.StoreSlot(vp, @new<@string>());
    }
    (vp.ValueSlot).Value = (@string)v;
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderStringPtrValidateUTF8;
internal static void initᴛcoderStringPtrValidateUTF8() { coderStringPtrValidateUTF8 = new pointerCoderFuncs(
    size: sizeStringPtr,
    marshal: appendStringPtrValidateUTF8,
    unmarshal: consumeStringPtrValidateUTF8,
    merge: mergeStringPtr
); }

internal static nint /*size*/ sizeStringSlice(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    nint size = default;
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.StringSlice().ValueSlot;
    foreach (var (_, v) in range(s)) {
        var evalᴛ1 = len(v);
        var evalᴛ2 = protowire.SizeBytes(evalᴛ1);
        size += f.tagsize + evalᴛ2;
    }
    return size;
}

internal static (slice<byte>, error) appendStringSlice(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.StringSlice().ValueSlot;
    foreach (var (_, v) in range(s)) {
        b = protowire.AppendVarint(b, f.wiretag);
        b = protowire.AppendString(b, v);
    }
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeStringSlice(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    var sp = p.StringSlice();
    if (wtyp != protowire.BytesType) {
        return (@out, errUnknown);
    }
    var (v, n) = protowire.ConsumeBytes(b);
    if (n < 0) {
        return (@out, errDecode);
    }
    sp.ValueSlot = append(sp.ValueSlot, (@string)v);
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderStringSlice;
internal static void initᴛcoderStringSlice() { coderStringSlice = new pointerCoderFuncs(
    size: sizeStringSlice,
    marshal: appendStringSlice,
    unmarshal: consumeStringSlice,
    merge: mergeStringSlice
); }

internal static (slice<byte>, error) appendStringSliceValidateUTF8(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.StringSlice().ValueSlot;
    foreach (var (_, v) in range(s)) {
        b = protowire.AppendVarint(b, f.wiretag);
        b = protowire.AppendString(b, v);
        if (!utf8.ValidString(v)) {
            return (b, new errInvalidUTF8());
        }
    }
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeStringSliceValidateUTF8(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.BytesType) {
        return (@out, errUnknown);
    }
    var (v, n) = protowire.ConsumeBytes(b);
    if (n < 0) {
        return (@out, errDecode);
    }
    if (!utf8.Valid(v)) {
        return (@out, new errInvalidUTF8());
    }
    var sp = p.StringSlice();
    sp.ValueSlot = append(sp.ValueSlot, (@string)v);
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderStringSliceValidateUTF8;
internal static void initᴛcoderStringSliceValidateUTF8() { coderStringSliceValidateUTF8 = new pointerCoderFuncs(
    size: sizeStringSlice,
    marshal: appendStringSliceValidateUTF8,
    unmarshal: consumeStringSliceValidateUTF8,
    merge: mergeStringSlice
); }

internal static nint sizeStringValue(protoreflect.Value v, nint tagsize, marshalOptions opts) {
    return tagsize + protowire.SizeBytes(len(v.String()));
}

internal static (slice<byte>, error) appendStringValue(slice<byte> b, protoreflect.Value v, uint64 wiretag, marshalOptions opts) {
    b = protowire.AppendVarint(b, wiretag);
    b = protowire.AppendString(b, v.String());
    return (b, default);
}

internal static (protoreflect.Value, unmarshalOutput @out, error err) consumeStringValue(slice<byte> b, protoreflect.Value _Δp1, protowire.Number _Δp2, protowire.Type wtyp, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.BytesType) {
        return (new protoreflect.Value(), @out, errUnknown);
    }
    var (v, n) = protowire.ConsumeBytes(b);
    if (n < 0) {
        return (new protoreflect.Value(), @out, errDecode);
    }
    @out.n = n;
    return (protoreflect.ValueOfString((@string)v), @out, default);
}

internal static valueCoderFuncs coderStringValue;
internal static void initᴛcoderStringValue() { coderStringValue = new valueCoderFuncs(
    size: sizeStringValue,
    marshal: appendStringValue,
    unmarshal: consumeStringValue,
    merge: mergeScalarValue
); }

internal static (slice<byte>, error) appendStringValueValidateUTF8(slice<byte> b, protoreflect.Value v, uint64 wiretag, marshalOptions opts) {
    b = protowire.AppendVarint(b, wiretag);
    b = protowire.AppendString(b, v.String());
    if (!utf8.ValidString(v.String())) {
        return (b, new errInvalidUTF8());
    }
    return (b, default);
}

internal static (protoreflect.Value, unmarshalOutput @out, error err) consumeStringValueValidateUTF8(slice<byte> b, protoreflect.Value _Δp1, protowire.Number _Δp2, protowire.Type wtyp, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.BytesType) {
        return (new protoreflect.Value(), @out, errUnknown);
    }
    var (v, n) = protowire.ConsumeBytes(b);
    if (n < 0) {
        return (new protoreflect.Value(), @out, errDecode);
    }
    if (!utf8.Valid(v)) {
        return (new protoreflect.Value(), @out, new errInvalidUTF8());
    }
    @out.n = n;
    return (protoreflect.ValueOfString((@string)v), @out, default);
}

internal static valueCoderFuncs coderStringValueValidateUTF8;
internal static void initᴛcoderStringValueValidateUTF8() { coderStringValueValidateUTF8 = new valueCoderFuncs(
    size: sizeStringValue,
    marshal: appendStringValueValidateUTF8,
    unmarshal: consumeStringValueValidateUTF8,
    merge: mergeScalarValue
); }

internal static nint /*size*/ sizeStringSliceValue(protoreflect.Value listv, nint tagsize, marshalOptions opts) {
    nint size = default;

    var list = listv.List();
    for ((nint i, nint llen) = (0, list.Len()); i < llen; i++) {
        var v = list.Get(i);
        size += tagsize + protowire.SizeBytes(len(v.String()));
    }
    return size;
}

internal static (slice<byte>, error) appendStringSliceValue(slice<byte> b, protoreflect.Value listv, uint64 wiretag, marshalOptions opts) {
    var list = listv.List();
    for ((nint i, nint llen) = (0, list.Len()); i < llen; i++) {
        var v = list.Get(i);
        b = protowire.AppendVarint(b, wiretag);
        b = protowire.AppendString(b, v.String());
    }
    return (b, default);
}

internal static partial (protoreflect.Value, unmarshalOutput @out, error err) consumeStringSliceValue(slice<byte> b, protoreflect.Value listv, protowire.Number _, protowire.Type wtyp, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    var list = listv.List();
    if (wtyp != protowire.BytesType) {
        return (new protoreflect.Value(), @out, errUnknown);
    }
    var (v, n) = protowire.ConsumeBytes(b);
    if (n < 0) {
        return (new protoreflect.Value(), @out, errDecode);
    }
    list.Append(protoreflect.ValueOfString((@string)v));
    @out.n = n;
    return (listv, @out, default);
}

internal static valueCoderFuncs coderStringSliceValue;
internal static void initᴛcoderStringSliceValue() { coderStringSliceValue = new valueCoderFuncs(
    size: sizeStringSliceValue,
    marshal: appendStringSliceValue,
    unmarshal: consumeStringSliceValue,
    merge: mergeListValue
); }

internal static nint /*size*/ sizeBytes(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Bytes().ValueSlot;
    var evalᴛ1 = len(v);
    var evalᴛ2 = protowire.SizeBytes(evalᴛ1);
    return f.tagsize + evalᴛ2;
}

internal static (slice<byte>, error) appendBytes(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Bytes().ValueSlot;
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendBytes(b, v);
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeBytes(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.BytesType) {
        return (@out, errUnknown);
    }
    var (v, n) = protowire.ConsumeBytes(b);
    if (n < 0) {
        return (@out, errDecode);
    }
    p.Bytes().ValueSlot = appendꓸꓸꓸ(emptyBuf[..], v);
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderBytes;
internal static void initᴛcoderBytes() { coderBytes = new pointerCoderFuncs(
    size: sizeBytes,
    marshal: appendBytes,
    unmarshal: consumeBytes,
    merge: mergeBytes
); }

internal static (slice<byte>, error) appendBytesValidateUTF8(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Bytes().ValueSlot;
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendBytes(b, v);
    if (!utf8.Valid(v)) {
        return (b, new errInvalidUTF8());
    }
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeBytesValidateUTF8(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.BytesType) {
        return (@out, errUnknown);
    }
    var (v, n) = protowire.ConsumeBytes(b);
    if (n < 0) {
        return (@out, errDecode);
    }
    if (!utf8.Valid(v)) {
        return (@out, new errInvalidUTF8());
    }
    p.Bytes().ValueSlot = appendꓸꓸꓸ(emptyBuf[..], v);
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderBytesValidateUTF8;
internal static void initᴛcoderBytesValidateUTF8() { coderBytesValidateUTF8 = new pointerCoderFuncs(
    size: sizeBytes,
    marshal: appendBytesValidateUTF8,
    unmarshal: consumeBytesValidateUTF8,
    merge: mergeBytes
); }

internal static nint /*size*/ sizeBytesNoZero(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Bytes().ValueSlot;
    if (len(v) == 0) {
        return 0;
    }
    var evalᴛ1 = len(v);
    var evalᴛ2 = protowire.SizeBytes(evalᴛ1);
    return f.tagsize + evalᴛ2;
}

internal static (slice<byte>, error) appendBytesNoZero(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Bytes().ValueSlot;
    if (len(v) == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendBytes(b, v);
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeBytesNoZero(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.BytesType) {
        return (@out, errUnknown);
    }
    var (v, n) = protowire.ConsumeBytes(b);
    if (n < 0) {
        return (@out, errDecode);
    }
    p.Bytes().ValueSlot = appendꓸꓸꓸ((slice<byte>)(default), v);
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderBytesNoZero;
internal static void initᴛcoderBytesNoZero() { coderBytesNoZero = new pointerCoderFuncs(
    size: sizeBytesNoZero,
    marshal: appendBytesNoZero,
    unmarshal: consumeBytesNoZero,
    merge: mergeBytesNoZero
); }

internal static (slice<byte>, error) appendBytesNoZeroValidateUTF8(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var v = p.Bytes().ValueSlot;
    if (len(v) == 0) {
        return (b, default);
    }
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendBytes(b, v);
    if (!utf8.Valid(v)) {
        return (b, new errInvalidUTF8());
    }
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeBytesNoZeroValidateUTF8(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.BytesType) {
        return (@out, errUnknown);
    }
    var (v, n) = protowire.ConsumeBytes(b);
    if (n < 0) {
        return (@out, errDecode);
    }
    if (!utf8.Valid(v)) {
        return (@out, new errInvalidUTF8());
    }
    p.Bytes().ValueSlot = appendꓸꓸꓸ((slice<byte>)(default), v);
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderBytesNoZeroValidateUTF8;
internal static void initᴛcoderBytesNoZeroValidateUTF8() { coderBytesNoZeroValidateUTF8 = new pointerCoderFuncs(
    size: sizeBytesNoZero,
    marshal: appendBytesNoZeroValidateUTF8,
    unmarshal: consumeBytesNoZeroValidateUTF8,
    merge: mergeBytesNoZero
); }

internal static nint /*size*/ sizeBytesSlice(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    nint size = default;
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.BytesSlice().ValueSlot;
    foreach (var (_, v) in range(s)) {
        var evalᴛ1 = len(v);
        var evalᴛ2 = protowire.SizeBytes(evalᴛ1);
        size += f.tagsize + evalᴛ2;
    }
    return size;
}

internal static (slice<byte>, error) appendBytesSlice(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.BytesSlice().ValueSlot;
    foreach (var (_, v) in range(s)) {
        b = protowire.AppendVarint(b, f.wiretag);
        b = protowire.AppendBytes(b, v);
    }
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeBytesSlice(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    var sp = p.BytesSlice();
    if (wtyp != protowire.BytesType) {
        return (@out, errUnknown);
    }
    var (v, n) = protowire.ConsumeBytes(b);
    if (n < 0) {
        return (@out, errDecode);
    }
    sp.ValueSlot = append(sp.ValueSlot, appendꓸꓸꓸ(emptyBuf[..], v));
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderBytesSlice;
internal static void initᴛcoderBytesSlice() { coderBytesSlice = new pointerCoderFuncs(
    size: sizeBytesSlice,
    marshal: appendBytesSlice,
    unmarshal: consumeBytesSlice,
    merge: mergeBytesSlice
); }

internal static (slice<byte>, error) appendBytesSliceValidateUTF8(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.BytesSlice().ValueSlot;
    foreach (var (_, v) in range(s)) {
        b = protowire.AppendVarint(b, f.wiretag);
        b = protowire.AppendBytes(b, v);
        if (!utf8.Valid(v)) {
            return (b, new errInvalidUTF8());
        }
    }
    return (b, default);
}

internal static (unmarshalOutput @out, error err) consumeBytesSliceValidateUTF8(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.BytesType) {
        return (@out, errUnknown);
    }
    var (v, n) = protowire.ConsumeBytes(b);
    if (n < 0) {
        return (@out, errDecode);
    }
    if (!utf8.Valid(v)) {
        return (@out, new errInvalidUTF8());
    }
    var sp = p.BytesSlice();
    sp.ValueSlot = append(sp.ValueSlot, appendꓸꓸꓸ(emptyBuf[..], v));
    @out.n = n;
    return (@out, default);
}

internal static pointerCoderFuncs coderBytesSliceValidateUTF8;
internal static void initᴛcoderBytesSliceValidateUTF8() { coderBytesSliceValidateUTF8 = new pointerCoderFuncs(
    size: sizeBytesSlice,
    marshal: appendBytesSliceValidateUTF8,
    unmarshal: consumeBytesSliceValidateUTF8,
    merge: mergeBytesSlice
); }

internal static nint sizeBytesValue(protoreflect.Value v, nint tagsize, marshalOptions opts) {
    return tagsize + protowire.SizeBytes(len(v.Bytes()));
}

internal static (slice<byte>, error) appendBytesValue(slice<byte> b, protoreflect.Value v, uint64 wiretag, marshalOptions opts) {
    b = protowire.AppendVarint(b, wiretag);
    b = protowire.AppendBytes(b, v.Bytes());
    return (b, default);
}

internal static (protoreflect.Value, unmarshalOutput @out, error err) consumeBytesValue(slice<byte> b, protoreflect.Value _Δp1, protowire.Number _Δp2, protowire.Type wtyp, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (wtyp != protowire.BytesType) {
        return (new protoreflect.Value(), @out, errUnknown);
    }
    var (v, n) = protowire.ConsumeBytes(b);
    if (n < 0) {
        return (new protoreflect.Value(), @out, errDecode);
    }
    @out.n = n;
    return (protoreflect.ValueOfBytes(appendꓸꓸꓸ(emptyBuf[..], v)), @out, default);
}

internal static valueCoderFuncs coderBytesValue;
internal static void initᴛcoderBytesValue() { coderBytesValue = new valueCoderFuncs(
    size: sizeBytesValue,
    marshal: appendBytesValue,
    unmarshal: consumeBytesValue,
    merge: mergeBytesValue
); }

internal static nint /*size*/ sizeBytesSliceValue(protoreflect.Value listv, nint tagsize, marshalOptions opts) {
    nint size = default;

    var list = listv.List();
    for ((nint i, nint llen) = (0, list.Len()); i < llen; i++) {
        var v = list.Get(i);
        size += tagsize + protowire.SizeBytes(len(v.Bytes()));
    }
    return size;
}

internal static (slice<byte>, error) appendBytesSliceValue(slice<byte> b, protoreflect.Value listv, uint64 wiretag, marshalOptions opts) {
    var list = listv.List();
    for ((nint i, nint llen) = (0, list.Len()); i < llen; i++) {
        var v = list.Get(i);
        b = protowire.AppendVarint(b, wiretag);
        b = protowire.AppendBytes(b, v.Bytes());
    }
    return (b, default);
}

internal static partial (protoreflect.Value, unmarshalOutput @out, error err) consumeBytesSliceValue(slice<byte> b, protoreflect.Value listv, protowire.Number _, protowire.Type wtyp, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    var list = listv.List();
    if (wtyp != protowire.BytesType) {
        return (new protoreflect.Value(), @out, errUnknown);
    }
    var (v, n) = protowire.ConsumeBytes(b);
    if (n < 0) {
        return (new protoreflect.Value(), @out, errDecode);
    }
    list.Append(protoreflect.ValueOfBytes(appendꓸꓸꓸ(emptyBuf[..], v)));
    @out.n = n;
    return (listv, @out, default);
}

internal static valueCoderFuncs coderBytesSliceValue;
internal static void initᴛcoderBytesSliceValue() { coderBytesSliceValue = new valueCoderFuncs(
    size: sizeBytesSliceValue,
    marshal: appendBytesSliceValue,
    unmarshal: consumeBytesSliceValue,
    merge: mergeBytesListValue
); }

internal static array<byte> emptyBuf = new(0);

[GoLazy] partial class lazyᴛwireTypes { internal static map<protoreflect.Kind, protowire.Type> wireTypes = new map<protoreflect.Kind, protowire.Type>{
    [protoreflect.BoolKind] = protowire.VarintType,
    [protoreflect.EnumKind] = protowire.VarintType,
    [protoreflect.Int32Kind] = protowire.VarintType,
    [protoreflect.Sint32Kind] = protowire.VarintType,
    [protoreflect.Uint32Kind] = protowire.VarintType,
    [protoreflect.Int64Kind] = protowire.VarintType,
    [protoreflect.Sint64Kind] = protowire.VarintType,
    [protoreflect.Uint64Kind] = protowire.VarintType,
    [protoreflect.Sfixed32Kind] = protowire.Fixed32Type,
    [protoreflect.Fixed32Kind] = protowire.Fixed32Type,
    [protoreflect.FloatKind] = protowire.Fixed32Type,
    [protoreflect.Sfixed64Kind] = protowire.Fixed64Type,
    [protoreflect.Fixed64Kind] = protowire.Fixed64Type,
    [protoreflect.DoubleKind] = protowire.Fixed64Type,
    [protoreflect.StringKind] = protowire.BytesType,
    [protoreflect.BytesKind] = protowire.BytesType,
    [protoreflect.MessageKind] = protowire.BytesType,
    [protoreflect.GroupKind] = protowire.StartGroupType
}; }

} // end impl_package
