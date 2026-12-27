// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using reflect = reflect_package;
using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;
using errors = global::go.google.golang.org.protobuf.@internal.errors_package;
using proto = global::go.google.golang.org.protobuf.proto_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using protoiface = global::go.google.golang.org.protobuf.runtime.protoiface_package;
using System.Runtime.CompilerServices;
using global::go.google.golang.org.protobuf;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.encoding;
using global::go.google.golang.org.protobuf.reflect;
using global::go.google.golang.org.protobuf.runtime;

partial class impl_package {

partial struct errInvalidUTF8 {
}

internal static @string Error⁔(/*this*/ errInvalidUTF8 _) { return "string field contains invalid UTF-8"; }
internal static bool InvalidUTF8⁔(/*this*/ errInvalidUTF8 _) { return true; }
internal static error Unwrap⁔(/*this*/ errInvalidUTF8 _) { return errors.Error; }

internal static void initOneofFieldCoders⁔(/*this*/ ref MessageInfo mi, protoreflect.OneofDescriptor od, structInfo si) {
    var fs = si.oneofsByName[od.Name()];
    var ft = fs.Type;
    var oneofFields = new map<reflect.Type, ж<coderFieldInfo>>();
    var needIsInit = false;
    var fields = od.Fields();
    for ((nint i, nint lim) = (0, fields.Len()); i < lim; i++) {
        var fd = od.Fields().Get(i);
        var num = fd.Number();
        ref var cf = ref heap<coderFieldInfo>(mi.coderFields[num].Value, out var Ꮡcf);
        var ot = si.oneofWrappersByNumber[num];
        cf.ft = ot.Field(0).Type;
        (cf.mi, cf.funcs) = fieldCoder(fd, cf.ft);
        oneofFields[ot] = Ꮡcf;
        if (cf.funcs.isInit != nil) {
            needIsInit = true;
        }
        var ftʗ1 = ft;
        var otʗ1 = ot;
        mi.coderFields[num].funcs.unmarshal = [GoFunc("(*MessageInfo).initOneofFieldCoders.func1")] (slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) => {
            reflect.Value vw = new(nil);
            var vi = p.AsValueOf(ftʗ1).Elem();
            if (!vi.IsNil() && !vi.Elem().IsNil() && AreEqual(vi.Elem().Elem().Type(), otʗ1)) {
                vw = vi.Elem();
            } else {
                vw = reflect.New(otʗ1);
            }
            var evalᴛ1 = pointerOfValue(vw);
            var evalᴛ2 = evalᴛ1.Apply(zeroOffset);
            var (@out, err) = Ꮡcf.Value.funcs.unmarshal(b, evalᴛ2, wtyp, Ꮡcf, opts);
            if (err != nil) {
                return (@out, err);
            }
            if (Ꮡcf.Value.funcs.isInit == nil) {
                @out.initialized = true;
            }
            vi.Set(vw);
            return (@out, default);
        };
    }
    var ftʗ2 = ft;
    var oneofFieldsʗ1 = oneofFields;
    [GoFunc("(*MessageInfo).initOneofFieldCoders.func2")] (pointer, ж<coderFieldInfo>) getInfo(pointer p) {
        var v = p.AsValueOf(ftʗ2).Elem();
        if (v.IsNil()) {
            return (new pointer(), default);
        }
        v = v.Elem();
        if (v.IsNil()) {
            return (new pointer(), default);
        }
        return (pointerOfValue(v).Apply(zeroOffset), oneofFieldsʗ1[v.Elem().Type()]);
    }
    var evalᴛ3 = od.Fields();
    var evalᴛ4 = evalᴛ3.Get(0);
    var evalᴛ5 = evalᴛ4.Number();
    var first = mi.coderFields[evalᴛ5];
    var getInfoʗ1 = getInfo;
    first.funcs.size = [GoFunc("(*MessageInfo).initOneofFieldCoders.func3")] (pointer p, ж<coderFieldInfo> _, marshalOptions opts) => {
        (p, var info) = getInfoʗ1(p);
        if (info == nil || info.funcs.size == nil) {
            return 0;
        }
        return info.funcs.size(p, info, opts);
    };
    var getInfoʗ2 = getInfo;
    first.funcs.marshal = [GoFunc("(*MessageInfo).initOneofFieldCoders.func4")] (slice<byte>, error) (slice<byte> b, pointer p, ж<coderFieldInfo> _, marshalOptions opts) => {
        (p, var info) = getInfoʗ2(p);
        if (info == nil || info.funcs.marshal == nil) {
            return (b, default);
        }
        return info.funcs.marshal(b, p, info, opts);
    };
    var ftʗ3 = ft;
    var getInfoʗ3 = getInfo;
    first.funcs.merge = [GoFunc("(*MessageInfo).initOneofFieldCoders.func5")] (pointer dst, pointer src, ж<coderFieldInfo> _, mergeOptions opts) => {
        var (srcp, srcinfo) = getInfoʗ3(src);
        if (srcinfo == nil || srcinfo.funcs.merge == nil) {
            return;
        }
        var (dstp, dstinfo) = getInfoʗ3(dst);
        if (dstinfo != srcinfo) {
            dst.AsValueOf(ftʗ3).Elem().Set(reflect.New(src.AsValueOf(ftʗ3).Elem().Elem().Elem().Type()));
            dstp = pointerOfValue(dst.AsValueOf(ftʗ3).Elem().Elem()).Apply(zeroOffset);
        }
        srcinfo.funcs.merge(dstp, srcp, srcinfo, opts);
    };
    if (needIsInit) {
        var getInfoʗ4 = getInfo;
        first.funcs.isInit = [GoFunc("(*MessageInfo).initOneofFieldCoders.func6")] error (pointer p, ж<coderFieldInfo> _) => {
            (p, var info) = getInfoʗ4(p);
            if (info == nil || info.funcs.isInit == nil) {
                return default;
            }
            return info.funcs.isInit(p, info);
        };
    }
}

internal static pointerCoderFuncs makeMessageFieldCoder(protoreflect.FieldDescriptor fd, reflect.Type ft) {
    {
        var mi = getMessageInfo(ft); if (mi != nil) {
            var funcs = new pointerCoderFuncs(
                size: sizeMessageInfo,
                marshal: appendMessageInfo,
                unmarshal: consumeMessageInfo,
                merge: mergeMessage
            );
            if (needsInitCheck(mi.Desc)) {
                funcs.isInit = isInitMessageInfo;
            }
            return funcs;
        } else {
            return new pointerCoderFuncs(
                size: [GoFunc("makeMessageFieldCoder.func1")] (pointer p, ж<coderFieldInfo> f, marshalOptions opts) => {
                    var m = asMessage(p.AsValueOf(ft).Elem());
                    return sizeMessage(m, f.tagsize, opts);
                },
                marshal: [GoFunc("makeMessageFieldCoder.func2")] (slice<byte> b, pointer p, ж<coderFieldInfo> f, marshalOptions opts) => {
                    var m = asMessage(p.AsValueOf(ft).Elem());
                    return appendMessage(b, m, f.wiretag, opts);
                },
                unmarshal: [GoFunc("makeMessageFieldCoder.func3")] (slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) => {
                    var mp = p.AsValueOf(ft).Elem();
                    if (mp.IsNil()) {
                        mp.Set(reflect.New(ft.Elem()));
                    }
                    return consumeMessage(b, asMessage(mp), wtyp, opts);
                },
                isInit: [GoFunc("makeMessageFieldCoder.func4")] (pointer p, ж<coderFieldInfo> f) => {
                    var m = asMessage(p.AsValueOf(ft).Elem());
                    return proto.CheckInitialized(m);
                },
                merge: mergeMessage
            );
        }
    }
}

internal static nint sizeMessageInfo(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var evalᴛ1 = p.Elem();
    return protowire.SizeBytes(f.mi.sizePointer(evalᴛ1, opts)) + f.tagsize;
}

internal static (slice<byte>, error) appendMessageInfo(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var evalᴛ1 = p.Elem();
    nint calculatedSize = f.mi.sizePointer(evalᴛ1, opts);
    b = protowire.AppendVarint(b, f.wiretag);
    b = protowire.AppendVarint(b, (uint64)calculatedSize);
    nint before = len(b);
    var evalᴛ2 = p.Elem();
    (b, var err) = f.mi.marshalAppendPointer(b, evalᴛ2, opts);
    nint measuredSize = len(b) - before; if (calculatedSize != measuredSize && err == nil) {
        return (default, errors.MismatchedSizeCalculation(calculatedSize, measuredSize));
    }
    return (b, err);
}

internal static partial (unmarshalOutput @out, error err) consumeMessageInfo(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> Ꮡf, unmarshalOptions opts) {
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
    if (p.Elem().IsNil()) {
        p.SetPointer(pointerOfValue(reflect.New(f.mi.GoReflectType.Elem())));
    }
    var evalᴛ1 = p.Elem();
    (var o, err) = f.mi.unmarshalPointer(v, evalᴛ1, 0, opts);
    if (err != nil) {
        return (@out, err);
    }
    @out.n = n;
    @out.initialized = o.initialized;
    return (@out, default);
}

internal static error isInitMessageInfo(pointer p, ж<coderFieldInfo> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    var evalᴛ1 = p.Elem();
    return f.mi.checkInitializedPointer(evalᴛ1);
}

internal static nint sizeMessage(protoreflect.ProtoMessage m, nint tagsize, marshalOptions opts) {
    return protowire.SizeBytes(opts.Options().Size(m)) + tagsize;
}

internal static (slice<byte>, error) appendMessage(slice<byte> b, protoreflect.ProtoMessage m, uint64 wiretag, marshalOptions opts) {
    var mopts = opts.Options();
    nint calculatedSize = mopts.Size(m);
    b = protowire.AppendVarint(b, wiretag);
    b = protowire.AppendVarint(b, (uint64)calculatedSize);
    nint before = len(b);
    (b, var err) = mopts.MarshalAppend(b, m);
    nint measuredSize = len(b) - before; if (calculatedSize != measuredSize && err == nil) {
        return (default, errors.MismatchedSizeCalculation(calculatedSize, measuredSize));
    }
    return (b, err);
}

internal static partial (unmarshalOutput @out, error err) consumeMessage(slice<byte> b, protoreflect.ProtoMessage m, protowire.Type wtyp, unmarshalOptions opts) {
    unmarshalOutput @out = default;
    error err = default;

    if (wtyp != protowire.BytesType) {
        return (@out, errUnknown);
    }
    var (v, n) = protowire.ConsumeBytes(b);
    if (n < 0) {
        return (@out, errDecode);
    }
    (var o, err) = opts.Options().UnmarshalState(new protoifaceꓸUnmarshalInput(
        Buf: v,
        Message: m.ProtoReflect()
    ));
    if (err != nil) {
        return (@out, err);
    }
    @out.n = n;
    @out.initialized = (protoifaceꓸUnmarshalOutputFlags)(o.Flags & protoiface.UnmarshalInitialized) != 0;
    return (@out, default);
}

internal static partial nint sizeMessageValue(protoreflect.Value v, nint tagsize, marshalOptions opts) {
    var m = v.Message().Interface();
    return sizeMessage(m, tagsize, opts);
}

internal static partial (slice<byte>, error) appendMessageValue(slice<byte> b, protoreflect.Value v, uint64 wiretag, marshalOptions opts) {
    var m = v.Message().Interface();
    return appendMessage(b, m, wiretag, opts);
}

internal static partial (protoreflect.Value, unmarshalOutput, error) consumeMessageValue(slice<byte> b, protoreflect.Value v, protowire.Number _, protowire.Type wtyp, unmarshalOptions opts) {
    var m = v.Message().Interface();
    var (@out, err) = consumeMessage(b, m, wtyp, opts);
    return (v, @out, err);
}

internal static partial error isInitMessageValue(protoreflect.Value v) {
    var m = v.Message().Interface();
    return proto.CheckInitialized(m);
}

internal static valueCoderFuncs coderMessageValue;
internal static void initᴛcoderMessageValue() { coderMessageValue = new valueCoderFuncs(
    size: sizeMessageValue,
    marshal: appendMessageValue,
    unmarshal: consumeMessageValue,
    isInit: isInitMessageValue,
    merge: mergeMessageValue
); }

internal static partial nint sizeGroupValue(protoreflect.Value v, nint tagsize, marshalOptions opts) {
    var m = v.Message().Interface();
    return sizeGroup(m, tagsize, opts);
}

internal static partial (slice<byte>, error) appendGroupValue(slice<byte> b, protoreflect.Value v, uint64 wiretag, marshalOptions opts) {
    var m = v.Message().Interface();
    return appendGroup(b, m, wiretag, opts);
}

internal static partial (protoreflect.Value, unmarshalOutput, error) consumeGroupValue(slice<byte> b, protoreflect.Value v, protowire.Number num, protowire.Type wtyp, unmarshalOptions opts) {
    var m = v.Message().Interface();
    var (@out, err) = consumeGroup(b, m, num, wtyp, opts);
    return (v, @out, err);
}

internal static valueCoderFuncs coderGroupValue;
internal static void initᴛcoderGroupValue() { coderGroupValue = new valueCoderFuncs(
    size: sizeGroupValue,
    marshal: appendGroupValue,
    unmarshal: consumeGroupValue,
    isInit: isInitMessageValue,
    merge: mergeMessageValue
); }

internal static pointerCoderFuncs makeGroupFieldCoder(protoreflect.FieldDescriptor fd, reflect.Type ft) {
    var num = fd.Number();
    {
        var mi = getMessageInfo(ft); if (mi != nil) {
            var funcs = new pointerCoderFuncs(
                size: sizeGroupType,
                marshal: appendGroupType,
                unmarshal: consumeGroupType,
                merge: mergeMessage
            );
            if (needsInitCheck(mi.Desc)) {
                funcs.isInit = isInitMessageInfo;
            }
            return funcs;
        } else {
            return new pointerCoderFuncs(
                size: [GoFunc("makeGroupFieldCoder.func1")] (pointer p, ж<coderFieldInfo> f, marshalOptions opts) => {
                    var m = asMessage(p.AsValueOf(ft).Elem());
                    return sizeGroup(m, f.tagsize, opts);
                },
                marshal: [GoFunc("makeGroupFieldCoder.func2")] (slice<byte> b, pointer p, ж<coderFieldInfo> f, marshalOptions opts) => {
                    var m = asMessage(p.AsValueOf(ft).Elem());
                    return appendGroup(b, m, f.wiretag, opts);
                },
                unmarshal: [GoFunc("makeGroupFieldCoder.func3")] (slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) => {
                    var mp = p.AsValueOf(ft).Elem();
                    if (mp.IsNil()) {
                        mp.Set(reflect.New(ft.Elem()));
                    }
                    return consumeGroup(b, asMessage(mp), num, wtyp, opts);
                },
                isInit: [GoFunc("makeGroupFieldCoder.func4")] (pointer p, ж<coderFieldInfo> f) => {
                    var m = asMessage(p.AsValueOf(ft).Elem());
                    return proto.CheckInitialized(m);
                },
                merge: mergeMessage
            );
        }
    }
}

internal static nint sizeGroupType(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var evalᴛ1 = p.Elem();
    var evalᴛ2 = f.mi.sizePointer(evalᴛ1, opts);
    return 2 * f.tagsize + evalᴛ2;
}

internal static (slice<byte>, error) appendGroupType(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    b = protowire.AppendVarint(b, f.wiretag);
    var evalᴛ1 = p.Elem();
    (b, var err) = f.mi.marshalAppendPointer(b, evalᴛ1, opts);
    b = protowire.AppendVarint(b, f.wiretag + 1);
    return (b, err);
}

internal static partial (unmarshalOutput @out, error err) consumeGroupType(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> Ꮡf, unmarshalOptions opts) {
    unmarshalOutput @out = default;
    ref var f = ref Ꮡf.DerefOrNull();

    if (wtyp != protowire.StartGroupType) {
        return (@out, errUnknown);
    }
    if (p.Elem().IsNil()) {
        p.SetPointer(pointerOfValue(reflect.New(f.mi.GoReflectType.Elem())));
    }
    var evalᴛ1 = p.Elem();
    return f.mi.unmarshalPointer(b, evalᴛ1, f.num, opts);
}

internal static nint sizeGroup(protoreflect.ProtoMessage m, nint tagsize, marshalOptions opts) {
    return 2 * tagsize + opts.Options().Size(m);
}

internal static (slice<byte>, error) appendGroup(slice<byte> b, protoreflect.ProtoMessage m, uint64 wiretag, marshalOptions opts) {
    b = protowire.AppendVarint(b, wiretag);
    (b, var err) = opts.Options().MarshalAppend(b, m);
    b = protowire.AppendVarint(b, wiretag + 1);
    return (b, err);
}

internal static partial (unmarshalOutput @out, error err) consumeGroup(slice<byte> b, protoreflect.ProtoMessage m, protowire.Number num, protowire.Type wtyp, unmarshalOptions opts) {
    unmarshalOutput @out = default;
    error err = default;

    if (wtyp != protowire.StartGroupType) {
        return (@out, errUnknown);
    }
    (b, var n) = protowire.ConsumeGroup(num, b);
    if (n < 0) {
        return (@out, errDecode);
    }
    (var o, err) = opts.Options().UnmarshalState(new protoifaceꓸUnmarshalInput(
        Buf: b,
        Message: m.ProtoReflect()
    ));
    if (err != nil) {
        return (@out, err);
    }
    @out.n = n;
    @out.initialized = (protoifaceꓸUnmarshalOutputFlags)(o.Flags & protoiface.UnmarshalInitialized) != 0;
    return (@out, default);
}

internal static pointerCoderFuncs makeMessageSliceFieldCoder(protoreflect.FieldDescriptor fd, reflect.Type ft) {
    var mi = getMessageInfo(ft); if (mi != nil) {
        var funcs = new pointerCoderFuncs(
            size: sizeMessageSliceInfo,
            marshal: appendMessageSliceInfo,
            unmarshal: consumeMessageSliceInfo,
            merge: mergeMessageSlice
        );
        if (needsInitCheck(mi.Desc)) {
            funcs.isInit = isInitMessageSliceInfo;
        }
        return funcs;
    }
    return new pointerCoderFuncs(
        size: [GoFunc("makeMessageSliceFieldCoder.func1")] (pointer p, ж<coderFieldInfo> f, marshalOptions opts) => sizeMessageSlice(p, ft, f.tagsize, opts),
        marshal: [GoFunc("makeMessageSliceFieldCoder.func2")] (slice<byte> b, pointer p, ж<coderFieldInfo> f, marshalOptions opts) => appendMessageSlice(b, p, f.wiretag, ft, opts),
        unmarshal: [MethodImpl(MethodImplOptions.NoInlining), GoFunc("makeMessageSliceFieldCoder.func3")] (slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) => consumeMessageSlice(b, p, ft, wtyp, opts),
        isInit: [GoFunc("makeMessageSliceFieldCoder.func4")] (pointer p, ж<coderFieldInfo> f) => isInitMessageSlice(p, ft),
        merge: mergeMessageSlice
    );
}

internal static nint sizeMessageSliceInfo(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.PointerSlice();
    nint n = 0;
    foreach (var (_, v) in range(s)) {
        n += protowire.SizeBytes(f.mi.sizePointer(v, opts)) + f.tagsize;
    }
    return n;
}

internal static (slice<byte>, error) appendMessageSliceInfo(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.PointerSlice();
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

internal static partial (unmarshalOutput @out, error err) consumeMessageSliceInfo(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> Ꮡf, unmarshalOptions opts) {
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
    var m = reflect.New(f.mi.GoReflectType.Elem()).Interface();
    var mp = pointerOfIface(m);
    (var o, err) = f.mi.unmarshalPointer(v, mp, 0, opts);
    if (err != nil) {
        return (@out, err);
    }
    p.AppendPointerSlice(mp);
    @out.n = n;
    @out.initialized = o.initialized;
    return (@out, default);
}

internal static error isInitMessageSliceInfo(pointer p, ж<coderFieldInfo> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.PointerSlice();
    foreach (var (_, v) in range(s)) {
        var err = f.mi.checkInitializedPointer(v); if (err != nil) {
            return err;
        }
    }
    return default;
}

internal static nint sizeMessageSlice(pointer p, reflect.Type goType, nint tagsize, marshalOptions opts) {
    var mopts = opts.Options();
    var s = p.PointerSlice();
    nint n = 0;
    foreach (var (_, v) in range(s)) {
        var m = asMessage(v.AsValueOf(goType.Elem()));
        n += protowire.SizeBytes(mopts.Size(m)) + tagsize;
    }
    return n;
}

internal static (slice<byte>, error) appendMessageSlice(slice<byte> b, pointer p, uint64 wiretag, reflect.Type goType, marshalOptions opts) {
    var mopts = opts.Options();
    var s = p.PointerSlice();
    error err = default;
    foreach (var (_, v) in range(s)) {
        var m = asMessage(v.AsValueOf(goType.Elem()));
        b = protowire.AppendVarint(b, wiretag);
        nint siz = mopts.Size(m);
        b = protowire.AppendVarint(b, (uint64)siz);
        nint before = len(b);
        (b, err) = mopts.MarshalAppend(b, m);
        if (err != nil) {
            return (b, err);
        }
        nint measuredSize = len(b) - before; if (siz != measuredSize) {
            return (default, errors.MismatchedSizeCalculation(siz, measuredSize));
        }
    }
    return (b, default);
}

internal static partial (unmarshalOutput @out, error err) consumeMessageSlice(slice<byte> b, pointer p, reflect.Type goType, protowire.Type wtyp, unmarshalOptions opts) {
    unmarshalOutput @out = default;
    error err = default;

    if (wtyp != protowire.BytesType) {
        return (@out, errUnknown);
    }
    var (v, n) = protowire.ConsumeBytes(b);
    if (n < 0) {
        return (@out, errDecode);
    }
    var mp = reflect.New(goType.Elem());
    (var o, err) = opts.Options().UnmarshalState(new protoifaceꓸUnmarshalInput(
        Buf: v,
        Message: asMessage(mp).ProtoReflect()
    ));
    if (err != nil) {
        return (@out, err);
    }
    p.AppendPointerSlice(pointerOfValue(mp));
    @out.n = n;
    @out.initialized = (protoifaceꓸUnmarshalOutputFlags)(o.Flags & protoiface.UnmarshalInitialized) != 0;
    return (@out, default);
}

internal static error isInitMessageSlice(pointer p, reflect.Type goType) {
    var s = p.PointerSlice();
    foreach (var (_, v) in range(s)) {
        var m = asMessage(v.AsValueOf(goType.Elem()));
        var err = proto.CheckInitialized(m); if (err != nil) {
            return err;
        }
    }
    return default;
}

internal static nint sizeMessageSliceValue(protoreflect.Value listv, nint tagsize, marshalOptions opts) {
    var mopts = opts.Options();
    var list = listv.List();
    nint n = 0;
    for ((nint i, nint llen) = (0, list.Len()); i < llen; i++) {
        var m = list.Get(i).Message().Interface();
        n += protowire.SizeBytes(mopts.Size(m)) + tagsize;
    }
    return n;
}

internal static (slice<byte>, error) appendMessageSliceValue(slice<byte> b, protoreflect.Value listv, uint64 wiretag, marshalOptions opts) {
    var list = listv.List();
    var mopts = opts.Options();
    for ((nint i, nint llen) = (0, list.Len()); i < llen; i++) {
        var m = list.Get(i).Message().Interface();
        b = protowire.AppendVarint(b, wiretag);
        nint siz = mopts.Size(m);
        b = protowire.AppendVarint(b, (uint64)siz);
        nint before = len(b);
        error err = default;
        (b, err) = mopts.MarshalAppend(b, m);
        if (err != nil) {
            return (b, err);
        }
        nint measuredSize = len(b) - before; if (siz != measuredSize) {
            return (default, errors.MismatchedSizeCalculation(siz, measuredSize));
        }
    }
    return (b, default);
}

internal static partial (protoreflect.Value, unmarshalOutput @out, error err) consumeMessageSliceValue(slice<byte> b, protoreflect.Value listv, protowire.Number _, protowire.Type wtyp, unmarshalOptions opts) {
    unmarshalOutput @out = default;
    error err = default;

    var list = listv.List();
    if (wtyp != protowire.BytesType) {
        return (new protoreflect.Value(), @out, errUnknown);
    }
    var (v, n) = protowire.ConsumeBytes(b);
    if (n < 0) {
        return (new protoreflect.Value(), @out, errDecode);
    }
    var m = list.NewElement();
    (var o, err) = opts.Options().UnmarshalState(new protoifaceꓸUnmarshalInput(
        Buf: v,
        Message: m.Message()
    ));
    if (err != nil) {
        return (new protoreflect.Value(), @out, err);
    }
    list.Append(m);
    @out.n = n;
    @out.initialized = (protoifaceꓸUnmarshalOutputFlags)(o.Flags & protoiface.UnmarshalInitialized) != 0;
    return (listv, @out, default);
}

internal static error isInitMessageSliceValue(protoreflect.Value listv) {
    var list = listv.List();
    for ((nint i, nint llen) = (0, list.Len()); i < llen; i++) {
        var m = list.Get(i).Message().Interface();
        var err = proto.CheckInitialized(m); if (err != nil) {
            return err;
        }
    }
    return default;
}

internal static valueCoderFuncs coderMessageSliceValue;
internal static void initᴛcoderMessageSliceValue() { coderMessageSliceValue = new valueCoderFuncs(
    size: sizeMessageSliceValue,
    marshal: appendMessageSliceValue,
    unmarshal: consumeMessageSliceValue,
    isInit: isInitMessageSliceValue,
    merge: mergeMessageListValue
); }

internal static nint sizeGroupSliceValue(protoreflect.Value listv, nint tagsize, marshalOptions opts) {
    var mopts = opts.Options();
    var list = listv.List();
    nint n = 0;
    for ((nint i, nint llen) = (0, list.Len()); i < llen; i++) {
        var m = list.Get(i).Message().Interface();
        n += 2 * tagsize + mopts.Size(m);
    }
    return n;
}

internal static (slice<byte>, error) appendGroupSliceValue(slice<byte> b, protoreflect.Value listv, uint64 wiretag, marshalOptions opts) {
    var list = listv.List();
    var mopts = opts.Options();
    for ((nint i, nint llen) = (0, list.Len()); i < llen; i++) {
        var m = list.Get(i).Message().Interface();
        b = protowire.AppendVarint(b, wiretag);
        error err = default;
        (b, err) = mopts.MarshalAppend(b, m);
        if (err != nil) {
            return (b, err);
        }
        b = protowire.AppendVarint(b, wiretag + 1);
    }
    return (b, default);
}

internal static partial (protoreflect.Value, unmarshalOutput @out, error err) consumeGroupSliceValue(slice<byte> b, protoreflect.Value listv, protowire.Number num, protowire.Type wtyp, unmarshalOptions opts) {
    unmarshalOutput @out = default;
    error err = default;

    var list = listv.List();
    if (wtyp != protowire.StartGroupType) {
        return (new protoreflect.Value(), @out, errUnknown);
    }
    (b, var n) = protowire.ConsumeGroup(num, b);
    if (n < 0) {
        return (new protoreflect.Value(), @out, errDecode);
    }
    var m = list.NewElement();
    (var o, err) = opts.Options().UnmarshalState(new protoifaceꓸUnmarshalInput(
        Buf: b,
        Message: m.Message()
    ));
    if (err != nil) {
        return (new protoreflect.Value(), @out, err);
    }
    list.Append(m);
    @out.n = n;
    @out.initialized = (protoifaceꓸUnmarshalOutputFlags)(o.Flags & protoiface.UnmarshalInitialized) != 0;
    return (listv, @out, default);
}

internal static valueCoderFuncs coderGroupSliceValue;
internal static void initᴛcoderGroupSliceValue() { coderGroupSliceValue = new valueCoderFuncs(
    size: sizeGroupSliceValue,
    marshal: appendGroupSliceValue,
    unmarshal: consumeGroupSliceValue,
    isInit: isInitMessageSliceValue,
    merge: mergeMessageListValue
); }

internal static pointerCoderFuncs makeGroupSliceFieldCoder(protoreflect.FieldDescriptor fd, reflect.Type ft) {
    var num = fd.Number();
    var mi = getMessageInfo(ft); if (mi != nil) {
        var funcs = new pointerCoderFuncs(
            size: sizeGroupSliceInfo,
            marshal: appendGroupSliceInfo,
            unmarshal: consumeGroupSliceInfo,
            merge: mergeMessageSlice
        );
        if (needsInitCheck(mi.Desc)) {
            funcs.isInit = isInitMessageSliceInfo;
        }
        return funcs;
    }
    return new pointerCoderFuncs(
        size: [GoFunc("makeGroupSliceFieldCoder.func1")] (pointer p, ж<coderFieldInfo> f, marshalOptions opts) => sizeGroupSlice(p, ft, f.tagsize, opts),
        marshal: [GoFunc("makeGroupSliceFieldCoder.func2")] (slice<byte> b, pointer p, ж<coderFieldInfo> f, marshalOptions opts) => appendGroupSlice(b, p, f.wiretag, ft, opts),
        unmarshal: [MethodImpl(MethodImplOptions.NoInlining), GoFunc("makeGroupSliceFieldCoder.func3")] (slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) => consumeGroupSlice(b, p, num, wtyp, ft, opts),
        isInit: [GoFunc("makeGroupSliceFieldCoder.func4")] (pointer p, ж<coderFieldInfo> f) => isInitMessageSlice(p, ft),
        merge: mergeMessageSlice
    );
}

internal static nint sizeGroupSlice(pointer p, reflect.Type messageType, nint tagsize, marshalOptions opts) {
    var mopts = opts.Options();
    var s = p.PointerSlice();
    nint n = 0;
    foreach (var (_, v) in range(s)) {
        var m = asMessage(v.AsValueOf(messageType.Elem()));
        n += 2 * tagsize + mopts.Size(m);
    }
    return n;
}

internal static (slice<byte>, error) appendGroupSlice(slice<byte> b, pointer p, uint64 wiretag, reflect.Type messageType, marshalOptions opts) {
    var s = p.PointerSlice();
    error err = default;
    foreach (var (_, v) in range(s)) {
        var m = asMessage(v.AsValueOf(messageType.Elem()));
        b = protowire.AppendVarint(b, wiretag);
        (b, err) = opts.Options().MarshalAppend(b, m);
        if (err != nil) {
            return (b, err);
        }
        b = protowire.AppendVarint(b, wiretag + 1);
    }
    return (b, default);
}

internal static partial (unmarshalOutput @out, error err) consumeGroupSlice(slice<byte> b, pointer p, protowire.Number num, protowire.Type wtyp, reflect.Type goType, unmarshalOptions opts) {
    unmarshalOutput @out = default;
    error err = default;

    if (wtyp != protowire.StartGroupType) {
        return (@out, errUnknown);
    }
    (b, var n) = protowire.ConsumeGroup(num, b);
    if (n < 0) {
        return (@out, errDecode);
    }
    var mp = reflect.New(goType.Elem());
    (var o, err) = opts.Options().UnmarshalState(new protoifaceꓸUnmarshalInput(
        Buf: b,
        Message: asMessage(mp).ProtoReflect()
    ));
    if (err != nil) {
        return (@out, err);
    }
    p.AppendPointerSlice(pointerOfValue(mp));
    @out.n = n;
    @out.initialized = (protoifaceꓸUnmarshalOutputFlags)(o.Flags & protoiface.UnmarshalInitialized) != 0;
    return (@out, default);
}

internal static nint sizeGroupSliceInfo(pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.PointerSlice();
    nint n = 0;
    foreach (var (_, v) in range(s)) {
        var evalᴛ1 = f.mi.sizePointer(v, opts);
        n += 2 * f.tagsize + evalᴛ1;
    }
    return n;
}

internal static (slice<byte>, error) appendGroupSliceInfo(slice<byte> b, pointer p, ж<coderFieldInfo> Ꮡf, marshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var s = p.PointerSlice();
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

internal static partial (unmarshalOutput, error) consumeGroupSliceInfo(slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> Ꮡf, unmarshalOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    if (wtyp != protowire.StartGroupType) {
        return (new unmarshalOutput(), errUnknown);
    }
    var m = reflect.New(f.mi.GoReflectType.Elem()).Interface();
    var mp = pointerOfIface(m);
    var (@out, err) = f.mi.unmarshalPointer(b, mp, f.num, opts);
    if (err != nil) {
        return (@out, err);
    }
    p.AppendPointerSlice(mp);
    return (@out, default);
}

internal static partial protoreflect.ProtoMessage asMessage(reflect.Value v) {
    var (m, ok) = v.Interface()._<protoreflect.ProtoMessage>(ᐧ); if (ok) {
        return m;
    }
    return legacyWrapMessage(v).Interface();
}

} // end impl_package
