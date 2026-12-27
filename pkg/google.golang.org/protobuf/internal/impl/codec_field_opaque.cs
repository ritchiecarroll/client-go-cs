// Copyright 2024 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using fmt = fmt_package;
using reflect = reflect_package;
using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;
using errors = global::go.google.golang.org.protobuf.@internal.errors_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.encoding;
using global::go.google.golang.org.protobuf.reflect;

partial class impl_package {

internal static (ж<MessageInfo>, pointerCoderFuncs) makeOpaqueMessageFieldCoder(protoreflect.FieldDescriptor fd, reflect.Type ft) {
    var mi = getMessageInfo(ft);
    if (mi == nil) {
        throw panic(fmt.Sprintf("invalid field: %v: unsupported message type %v"u8, fd.FullName(), ft));
    }
    switch (fd.Kind()) {
    case var ᴛ when ᴛ == protoreflect.MessageKind: {
        return (mi, new pointerCoderFuncs(
            size: sizeOpaqueMessage,
            marshal: appendOpaqueMessage,
            unmarshal: consumeOpaqueMessage,
            isInit: isInitOpaqueMessage,
            merge: mergeOpaqueMessage
        ));
    }
    case var ᴛ when ᴛ == protoreflect.GroupKind: {
        return (mi, new pointerCoderFuncs(
            size: sizeOpaqueGroup,
            marshal: appendOpaqueGroup,
            unmarshal: consumeOpaqueGroup,
            isInit: isInitOpaqueMessage,
            merge: mergeOpaqueMessage
        ));
    }}

    throw panic("unexpected field kind");
}

internal static nint /*size*/ sizeOpaqueMessage(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var evalᴛ1 = p.AtomicGetPointer();
    return protowire.SizeBytes(f.mi.sizePointer(evalᴛ1, opts)) + f.tagsize;
}

internal static (slice<byte>, error) appendOpaqueMessage(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var mp = p.AtomicGetPointer();
    nint calculatedSize = f.mi.sizePointer(mp, opts);
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendVarint(b, (uint64)calculatedSize);
    nint before = len(b);
    (b, var err) = f.mi.marshalAppendPointer(b, mp, opts);
    nint measuredSize = len(b) - before; if (calculatedSize != measuredSize && err == nil) {
        return (default, errors.MismatchedSizeCalculation(calculatedSize, measuredSize));
    }
    return (b, err);
}

internal static partial (unmarshalOutput @out, error err) consumeOpaqueMessage(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> Ꮡf, unmarshalOptions opts) {
    unmarshalOutput @out = default;
    error err = default;
    ref var f = ref Ꮡf.DerefOrNull();

    if (wtyp != protowire.BytesType) {
        return (@out, errUnknown);
    }
    var (v, n) = protowire.ConsumeBytes(b);
    if (n < 0) {
        return (@out, errDecode);
    }
    var mp = p.AtomicGetPointer();
    if (mp.IsNil()) {
        mp = p.AtomicSetPointerIfNil(pointerOfValue(reflect.New(f.mi.GoReflectType.Elem())));
    }
    (var o, err) = f.mi.unmarshalPointer(v, mp, 0, opts);
    if (err != nil) {
        return (@out, err);
    }
    @out.n = n;
    @out.initialized = o.initialized;
    return (@out, default);
}

internal static error isInitOpaqueMessage(pointer p, ж<coderFieldInfo> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    var mp = p.AtomicGetPointer();
    if (mp.IsNil()) {
        return default;
    }
    return f.mi.checkInitializedPointer(mp);
}

internal static partial void mergeOpaqueMessage(pointer dst, pointer src, ж<coderFieldInfo> Ꮡf, mergeOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var dstmp = dst.AtomicGetPointer();
    if (dstmp.IsNil()) {
        dstmp = dst.AtomicSetPointerIfNil(pointerOfValue(reflect.New(f.mi.GoReflectType.Elem())));
    }
    var evalᴛ1 = src.AtomicGetPointer();
    f.mi.mergePointer(dstmp, evalᴛ1, opts);
}

internal static nint /*size*/ sizeOpaqueGroup(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var evalᴛ1 = p.AtomicGetPointer();
    var evalᴛ2 = f.mi.sizePointer(evalᴛ1, opts);
    return 2 * f.tagsize + evalᴛ2;
}

internal static (slice<byte>, error) appendOpaqueGroup(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    b = protowire.AppendVarint(b, f.wiretag);
    var evalᴛ1 = p.AtomicGetPointer();
    (b, var err) = f.mi.marshalAppendPointer(b, evalᴛ1, opts);
    b = protowire.AppendVarint(b, f.wiretag + 1);
    return (b, err);
}

internal static partial (unmarshalOutput @out, error err) consumeOpaqueGroup(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> Ꮡf, unmarshalOptions opts) {
    unmarshalOutput @out = default;
    ref var f = ref Ꮡf.DerefOrNull();

    if (wtyp != protowire.StartGroupType) {
        return (@out, errUnknown);
    }
    var mp = p.AtomicGetPointer();
    if (mp.IsNil()) {
        mp = p.AtomicSetPointerIfNil(pointerOfValue(reflect.New(f.mi.GoReflectType.Elem())));
    }
    var (o, e) = f.mi.unmarshalPointer(b, mp, f.num, opts);
    return (o, e);
}

internal static (ж<MessageInfo>, pointerCoderFuncs) makeOpaqueRepeatedMessageFieldCoder(protoreflect.FieldDescriptor fd, reflect.Type ft) {
    if (ft.Kind() != reflect.Ptr || ft.Elem().Kind() != reflect.Slice) {
        throw panic(fmt.Sprintf("invalid field: %v: unsupported type for opaque repeated message: %v"u8, fd.FullName(), ft));
    }
    var mt = ft.Elem().Elem();
    var mi = getMessageInfo(mt);
    if (mi == nil) {
        throw panic(fmt.Sprintf("invalid field: %v: unsupported message type %v"u8, fd.FullName(), mt));
    }
    switch (fd.Kind()) {
    case var ᴛ when ᴛ == protoreflect.MessageKind: {
        return (mi, new pointerCoderFuncs(
            size: sizeOpaqueMessageSlice,
            marshal: appendOpaqueMessageSlice,
            unmarshal: consumeOpaqueMessageSlice,
            isInit: isInitOpaqueMessageSlice,
            merge: mergeOpaqueMessageSlice
        ));
    }
    case var ᴛ when ᴛ == protoreflect.GroupKind: {
        return (mi, new pointerCoderFuncs(
            size: sizeOpaqueGroupSlice,
            marshal: appendOpaqueGroupSlice,
            unmarshal: consumeOpaqueGroupSlice,
            isInit: isInitOpaqueMessageSlice,
            merge: mergeOpaqueMessageSlice
        ));
    }}

    throw panic("unexpected field kind");
}

internal static nint /*size*/ sizeOpaqueMessageSlice(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.AtomicGetPointer().PointerSlice();
    nint n = 0;
    foreach (var (_, v) in range(s)) {
        n += protowire.SizeBytes(f.mi.sizePointer(v, opts)) + f.tagsize;
    }
    return n;
}

internal static (slice<byte>, error) appendOpaqueMessageSlice(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.AtomicGetPointer().PointerSlice();
    error err = default;
    foreach (var (_, v) in range(s)) {
        b = protowire.AppendVarint(b, f.wiretag);
        nint siz = f.mi.sizePointer(v, opts);
        b = protowire.AppendVarint(b, (uint64)siz);
        nint before = len(b);
        (b, err) = f.mi.marshalAppendPointer(b, v, opts);
        if (err != nil) {
            return (b, err);
        }
        nint measuredSize = len(b) - before; if (siz != measuredSize) {
            return (default, errors.MismatchedSizeCalculation(siz, measuredSize));
        }
    }
    return (b, default);
}

internal static partial (unmarshalOutput @out, error err) consumeOpaqueMessageSlice(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> Ꮡf, unmarshalOptions opts) {
    unmarshalOutput @out = default;
    error err = default;
    ref var f = ref Ꮡf.DerefOrNull();

    if (wtyp != protowire.BytesType) {
        return (@out, errUnknown);
    }
    var (v, n) = protowire.ConsumeBytes(b);
    if (n < 0) {
        return (@out, errDecode);
    }
    var mp = pointerOfValue(reflect.New(f.mi.GoReflectType.Elem()));
    (var o, err) = f.mi.unmarshalPointer(v, mp, 0, opts);
    if (err != nil) {
        return (@out, err);
    }
    var sp = p.AtomicGetPointer();
    if (sp.IsNil()) {
        sp = p.AtomicSetPointerIfNil(pointerOfValue(reflect.New(f.ft.Elem())));
    }
    sp.AppendPointerSlice(mp);
    @out.n = n;
    @out.initialized = o.initialized;
    return (@out, default);
}

internal static error isInitOpaqueMessageSlice(pointer p, ж<coderFieldInfo> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    var sp = p.AtomicGetPointer();
    if (sp.IsNil()) {
        return default;
    }
    var s = sp.PointerSlice();
    foreach (var (_, v) in range(s)) {
        var err = f.mi.checkInitializedPointer(v); if (err != nil) {
            return err;
        }
    }
    return default;
}

internal static void mergeOpaqueMessageSlice(pointer dst, pointer src, ж<coderFieldInfo> Ꮡf, mergeOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var ds = dst.AtomicGetPointer();
    if (ds.IsNil()) {
        ds = dst.AtomicSetPointerIfNil(pointerOfValue(reflect.New(f.ft.Elem())));
    }
    foreach (var (_, sp) in range(src.AtomicGetPointer().PointerSlice())) {
        var dm = pointerOfValue(reflect.New(f.mi.GoReflectType.Elem()));
        f.mi.mergePointer(dm, sp, opts);
        ds.AppendPointerSlice(dm);
    }
}

internal static nint /*size*/ sizeOpaqueGroupSlice(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.AtomicGetPointer().PointerSlice();
    nint n = 0;
    foreach (var (_, v) in range(s)) {
        var evalᴛ1 = f.mi.sizePointer(v, opts);
        n += 2 * f.tagsize + evalᴛ1;
    }
    return n;
}

internal static (slice<byte>, error) appendOpaqueGroupSlice(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.AtomicGetPointer().PointerSlice();
    error err = default;
    foreach (var (_, v) in range(s)) {
        b = protowire.AppendVarint(b, f.wiretag);
        (b, err) = f.mi.marshalAppendPointer(b, v, opts);
        if (err != nil) {
            return (b, err);
        }
        b = protowire.AppendVarint(b, f.wiretag + 1);
    }
    return (b, default);
}

internal static partial (unmarshalOutput @out, error err) consumeOpaqueGroupSlice(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> Ꮡf, unmarshalOptions opts) {
    unmarshalOutput @out = default;
    error err = default;
    ref var f = ref Ꮡf.DerefOrNull();

    if (wtyp != protowire.StartGroupType) {
        return (@out, errUnknown);
    }
    var mp = pointerOfValue(reflect.New(f.mi.GoReflectType.Elem()));
    (@out, err) = f.mi.unmarshalPointer(b, mp, f.num, opts);
    if (err != nil) {
        return (@out, err);
    }
    var sp = p.AtomicGetPointer();
    if (sp.IsNil()) {
        sp = p.AtomicSetPointerIfNil(pointerOfValue(reflect.New(f.ft.Elem())));
    }
    sp.AppendPointerSlice(mp);
    return (@out, err);
}

} // end impl_package
