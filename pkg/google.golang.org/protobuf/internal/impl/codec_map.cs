// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using reflect = reflect_package;
using sort = sort_package;
using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;
using errors = global::go.google.golang.org.protobuf.@internal.errors_package;
using genid = global::go.google.golang.org.protobuf.@internal.genid_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.encoding;
using global::go.google.golang.org.protobuf.reflect;

partial class impl_package {

partial struct mapInfo {
    internal reflect.Type goType;
    internal uint64 keyWiretag;
    internal uint64 valWiretag;
    internal valueCoderFuncs keyFuncs;
    internal valueCoderFuncs valFuncs;
    internal protoreflect.Value keyZero;
    internal protoreflect.Kind keyKind;
    internal ж<mapConverter> conv;
}

internal static (ж<MessageInfo> valueMessage, pointerCoderFuncs funcs) encoderFuncsForMap(protoreflect.FieldDescriptor fd, reflect.Type ft) {
    ж<MessageInfo> valueMessage = default;
    pointerCoderFuncs funcs = default;

    var keyField = fd.MapKey();
    var valField = fd.MapValue();
    var evalᴛ1 = keyField.Kind();
    ref var keyWiretag = ref heap<uint64>(protowire.EncodeTag(1, wireTypes[evalᴛ1]), out var ᏑkeyWiretag);
    var evalᴛ2 = valField.Kind();
    ref var valWiretag = ref heap<uint64>(protowire.EncodeTag(2, wireTypes[evalᴛ2]), out var ᏑvalWiretag);
    ref var keyFuncs = ref heap<valueCoderFuncs>(encoderFuncsForValue(keyField), out var ᏑkeyFuncs);
    ref var valFuncs = ref heap<valueCoderFuncs>(encoderFuncsForValue(valField), out var ᏑvalFuncs);
    var conv = newMapConverter(ft, fd);

    var mapi = Ꮡ(new mapInfo(
        goType: ft,
        keyWiretag: keyWiretag,
        valWiretag: valWiretag,
        keyFuncs: keyFuncs,
        valFuncs: valFuncs,
        keyZero: keyField.Default(),
        keyKind: keyField.Kind(),
        conv: conv
    ));
    if (valField.Kind() == protoreflect.MessageKind) {
        valueMessage = getMessageInfo(ft.Elem());
    }

        var mapiʗ1 = mapi;

        var mapiʗ2 = mapi;

        var mapiʗ3 = mapi;
    funcs = new pointerCoderFuncs(
        size: [GoFunc("encoderFuncsForMap.func1")] (pointer p, ж<coderFieldInfo> f, marshalOptions opts) => sizeMap(p.AsValueOf(ft).Elem(), ref (mapiʗ1).DerefOrNull(), ref (f).DerefOrNull(), opts),
        marshal: [GoFunc("encoderFuncsForMap.func2")] (slice<byte> b, pointer p, ж<coderFieldInfo> f, marshalOptions opts) => appendMap(b, p.AsValueOf(ft).Elem(), ref (mapiʗ2).DerefOrNull(), ref (f).DerefOrNull(), opts),
        unmarshal: [GoFunc("encoderFuncsForMap.func3")] (slice<byte> b, pointer p, protowire.Type wtyp, ж<coderFieldInfo> f, unmarshalOptions opts) => {
            var mp = p.AsValueOf(ft);
            if (mp.Elem().IsNil()) {
                mp.Elem().Set(reflect.MakeMap(mapiʗ3.goType));
            }
            if (f.mi == nil) {
                return consumeMap(b, mp.Elem(), wtyp, ref (mapiʗ3).DerefOrNull(), ref (f).DerefOrNull(), opts);
            } else {
                return consumeMapOfMessage(b, mp.Elem(), wtyp, ref (mapiʗ3).DerefOrNull(), ref (f).DerefOrNull(), opts);
            }
        }
    );
    switch (valField.Kind()) {
    case var ᴛ when ᴛ == protoreflect.MessageKind: {
        funcs.merge = mergeMapOfMessage;
        break;
    }
    case var ᴛ when ᴛ == protoreflect.BytesKind: {
        funcs.merge = mergeMapOfBytes;
        break;
    }
    default: {
        funcs.merge = mergeMap;
        break;
    }}

    if (valFuncs.isInit != nil) {
        var mapiʗ4 = mapi;
        funcs.isInit = [GoFunc("encoderFuncsForMap.func4")] (pointer p, ж<coderFieldInfo> f) => isInitMap(p.AsValueOf(ft).Elem(), ref (mapiʗ4).DerefOrNull(), ref (f).DerefOrNull());
    }
    return (valueMessage, funcs);
}

internal static UntypedInt mapKeyTagSize => 1;
internal static UntypedInt mapValTagSize => 1;

internal static nint sizeMap(reflect.Value mapv, ref mapInfo mapi, ref coderFieldInfo f, marshalOptions opts) {
    if (mapv.Len() == 0) {
        return 0;
    }
    nint n = 0;
    var iter = mapv.MapRange();
    while (iter.Next()) {
        var evalᴛ1 = iter.Key();
        var key = mapi.conv.keyConv.PBValueOf(evalᴛ1).MapKey();
        var evalᴛ2 = key.Value();
        nint keySize = mapi.keyFuncs.size(evalᴛ2, mapKeyTagSize, opts);
        nint valSize = default;
        var evalᴛ3 = iter.Value();
        var value = mapi.conv.valConv.PBValueOf(evalᴛ3);
        if (f.mi == nil) {
            valSize = mapi.valFuncs.size(value, mapValTagSize, opts);
        } else {
            var p = pointerOfValue(iter.Value());
            valSize += mapValTagSize;
            valSize += protowire.SizeBytes(f.mi.sizePointer(p, opts));
        }
        var evalᴛ4 = protowire.SizeBytes(keySize + valSize);
        n += f.tagsize + evalᴛ4;
    }
    return n;
}

internal static (unmarshalOutput @out, error err) consumeMap(slice<byte> b, reflect.Value mapv, protowire.Type wtyp, ref mapInfo mapi, ref coderFieldInfo f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    opts.depth--; if (opts.depth < 0) {
        return (@out, errRecursionDepth);
    }
    if (wtyp != protowire.BytesType) {
        return (@out, errUnknown);
    }
    (b, var n) = protowire.ConsumeBytes(b);
    if (n < 0) {
        return (@out, errDecode);
    }
    protoreflect.Value key = mapi.keyZero;
    protoreflect.Value val = mapi.conv.valConv.New();
    while (len(b) > 0) {
        var (num, wtypΔ1, nΔ1) = protowire.ConsumeTag(b);
        if (nΔ1 < 0) {
            return (@out, errDecode);
        }
        if (num > protowire.MaxValidNumber) {
            return (@out, errDecode);
        }
        b = b.slice(nΔ1);
        var errΔ1 = errUnknown;
        switch (num) {
        case var ᴛ when ᴛ == genid.MapEntry_Key_field_number: {
            protoreflect.Value v = new(nil);
            unmarshalOutput o = default;
            (v, o, errΔ1) = mapi.keyFuncs.unmarshal(b, key, num, wtypΔ1, opts);
            if (errΔ1 != nil) {
                break;
            }
            key = v;
            nΔ1 = o.n;
            break;
        }
        case var ᴛ when ᴛ == genid.MapEntry_Value_field_number: {
            protoreflect.Value v = new(nil);
            unmarshalOutput o = default;
            (v, o, errΔ1) = mapi.valFuncs.unmarshal(b, val, num, wtypΔ1, opts);
            if (errΔ1 != nil) {
                break;
            }
            val = v;
            nΔ1 = o.n;
            break;
        }}

        if (AreEqual(errΔ1, errUnknown)) {
            nΔ1 = protowire.ConsumeFieldValue(num, wtypΔ1, b);
            if (nΔ1 < 0) {
                return (@out, errDecode);
            }
        } else if (errΔ1 != nil) {
            return (@out, errΔ1);
        }
        b = b.slice(nΔ1);
    }
    mapv.SetMapIndex(mapi.conv.keyConv.GoValueOf(key), mapi.conv.valConv.GoValueOf(val));
    @out.n = n;
    return (@out, default);
}

internal static (unmarshalOutput @out, error err) consumeMapOfMessage(slice<byte> b, reflect.Value mapv, protowire.Type wtyp, ref mapInfo mapi, ref coderFieldInfo f, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    opts.depth--; if (opts.depth < 0) {
        return (@out, errRecursionDepth);
    }
    if (wtyp != protowire.BytesType) {
        return (@out, errUnknown);
    }
    (b, var n) = protowire.ConsumeBytes(b);
    if (n < 0) {
        return (@out, errDecode);
    }
    protoreflect.Value key = mapi.keyZero;
    reflect.Value val = reflect.New(f.mi.GoReflectType.Elem());
    while (len(b) > 0) {
        var (num, wtypΔ1, nΔ1) = protowire.ConsumeTag(b);
        if (nΔ1 < 0) {
            return (@out, errDecode);
        }
        if (num > protowire.MaxValidNumber) {
            return (@out, errDecode);
        }
        b = b.slice(nΔ1);
        var errΔ1 = errUnknown;
        switch (num) {
        case var ᴛ when ᴛ == (protowire.Number)(1): {
            protoreflect.Value v = new(nil);
            unmarshalOutput o = default;
            (v, o, errΔ1) = mapi.keyFuncs.unmarshal(b, key, num, wtypΔ1, opts);
            if (errΔ1 != nil) {
                break;
            }
            key = v;
            nΔ1 = o.n;
            break;
        }
        case var ᴛ when ᴛ == (protowire.Number)(2): {
            if (wtypΔ1 != protowire.BytesType) {
                break;
            }
            slice<byte> v = default;
            (v, nΔ1) = protowire.ConsumeBytes(b);
            if (nΔ1 < 0) {
                return (@out, errDecode);
            }
            unmarshalOutput o = default;
            var evalᴛ1 = pointerOfValue(val);
            (o, errΔ1) = f.mi.unmarshalPointer(v, evalᴛ1, 0, opts);
            if (o.initialized) {
                @out.initialized = true;
            }
            break;
        }}

        if (AreEqual(errΔ1, errUnknown)) {
            nΔ1 = protowire.ConsumeFieldValue(num, wtypΔ1, b);
            if (nΔ1 < 0) {
                return (@out, errDecode);
            }
        } else if (errΔ1 != nil) {
            return (@out, errΔ1);
        }
        b = b.slice(nΔ1);
    }
    mapv.SetMapIndex(mapi.conv.keyConv.GoValueOf(key), val);
    @out.n = n;
    return (@out, default);
}

internal static partial (slice<byte>, error) appendMapItem(slice<byte> b, reflect.Value keyrv, reflect.Value valrv, ref mapInfo mapi, ref coderFieldInfo f, marshalOptions opts) {
    if (f.mi == nil) {
        var key = mapi.conv.keyConv.PBValueOf(keyrv).MapKey();
        var val = mapi.conv.valConv.PBValueOf(valrv);
        nint size = 0;
        var evalᴛ1 = key.Value();
        size += mapi.keyFuncs.size(evalᴛ1, mapKeyTagSize, opts);
        size += mapi.valFuncs.size(val, mapValTagSize, opts);
        b = protowire.AppendVarint(b, (uint64)size);
        nint before = len(b);
        var evalᴛ2 = key.Value();
        var (bΔ1, err) = mapi.keyFuncs.marshal(b, evalᴛ2, mapi.keyWiretag, opts);
        if (err != nil) {
            return (default, err);
        }
        (bΔ1, err) = mapi.valFuncs.marshal(bΔ1, val, mapi.valWiretag, opts);
        nint measuredSize = len(bΔ1) - before; if (size != measuredSize && err == nil) {
            return (default, errors.MismatchedSizeCalculation(size, measuredSize));
        }
        return (bΔ1, err);
    } else {
        var key = mapi.conv.keyConv.PBValueOf(keyrv).MapKey();
        var val = pointerOfValue(valrv);
        nint valSize = f.mi.sizePointer(val, opts);
        nint size = 0;
        var evalᴛ3 = key.Value();
        size += mapi.keyFuncs.size(evalᴛ3, mapKeyTagSize, opts);
        size += (nint)mapValTagSize + protowire.SizeBytes(valSize);
        b = protowire.AppendVarint(b, (uint64)size);
        var evalᴛ4 = key.Value();
        var (bΔ2, err) = mapi.keyFuncs.marshal(b, evalᴛ4, mapi.keyWiretag, opts);
        if (err != nil) {
            return (default, err);
        }
        bΔ2 = protowire.AppendVarint(bΔ2, mapi.valWiretag);
        bΔ2 = protowire.AppendVarint(bΔ2, (uint64)valSize);
        nint before = len(bΔ2);
        (bΔ2, err) = f.mi.marshalAppendPointer(bΔ2, val, opts);
        nint measuredSize = len(bΔ2) - before; if (valSize != measuredSize && err == nil) {
            return (default, errors.MismatchedSizeCalculation(valSize, measuredSize));
        }
        return (bΔ2, err);
    }
}

internal static (slice<byte>, error) appendMap(slice<byte> b, reflect.Value mapv, ref mapInfo mapi, ref coderFieldInfo f, marshalOptions opts) {
    if (mapv.Len() == 0) {
        return (b, default);
    }
    if (opts.Deterministic()) {
        return appendMapDeterministic(b, mapv, ref mapi, ref f, opts);
    }
    var iter = mapv.MapRange();
    while (iter.Next()) {
        error err = default;
        b = protowire.AppendVarint(b, f.wiretag);
        (b, err) = appendMapItem(b, iter.Key(), iter.Value(), ref mapi, ref f, opts);
        if (err != nil) {
            return (b, err);
        }
    }
    return (b, default);
}

internal static (slice<byte>, error) appendMapDeterministic(slice<byte> b, reflect.Value mapv, ref mapInfo mapi, ref coderFieldInfo f, marshalOptions opts) {
    var keys = mapv.MapKeys();
    var keysʗ1 = keys;
    sort.Slice(keys, [GoFunc("appendMapDeterministic.func1")] (nint i, nint j) => {
        switch (keysʗ1[i].Kind()) {
        case var ᴛ when ᴛ == reflect.Bool: {
            return !keysʗ1[i].Bool() && keysʗ1[j].Bool();
        }
        case var ᴛ when ᴛ == reflect.Int || ᴛ == reflect.Int8 || ᴛ == reflect.Int16 || ᴛ == reflect.Int32 || ᴛ == reflect.Int64: {
            return keysʗ1[i].Int() < keysʗ1[j].Int();
        }
        case var ᴛ when ᴛ == reflect.Uint || ᴛ == reflect.Uint8 || ᴛ == reflect.Uint16 || ᴛ == reflect.Uint32 || ᴛ == reflect.Uint64 || ᴛ == reflect.Uintptr: {
            return keysʗ1[i].Uint() < keysʗ1[j].Uint();
        }
        case var ᴛ when ᴛ == reflect.Float32 || ᴛ == reflect.Float64: {
            return keysʗ1[i].Float() < keysʗ1[j].Float();
        }
        case var ᴛ when ᴛ == reflect.String: {
            return keysʗ1[i].String() < keysʗ1[j].String();
        }
        default: {
            throw panic("invalid kind: " + keysʗ1[i].Kind().String());
            break;
        }}

    });
    foreach (var (_, key) in range(keys)) {
        error err = default;
        b = protowire.AppendVarint(b, f.wiretag);
        (b, err) = appendMapItem(b, key, mapv.MapIndex(key), ref mapi, ref f, opts);
        if (err != nil) {
            return (b, err);
        }
    }
    return (b, default);
}

internal static error isInitMap(reflect.Value mapv, ref mapInfo mapi, ref coderFieldInfo f) {
    var mi = f.mi; if (mi != nil) {
        mi.init();
        if (!mi.needsInitCheck) {
            return default;
        }
        var iter = mapv.MapRange();
        while (iter.Next()) {
            var val = pointerOfValue(iter.Value());
            var err = mi.checkInitializedPointer(val); if (err != nil) {
                return err;
            }
        }
    } else {
        var iter = mapv.MapRange();
        while (iter.Next()) {
            var evalᴛ1 = iter.Value();
            var val = mapi.conv.valConv.PBValueOf(evalᴛ1);
            var err = mapi.valFuncs.isInit(val); if (err != nil) {
                return err;
            }
        }
    }
    return default;
}

internal static void mergeMap(pointer dst, pointer src, ж<coderFieldInfo> Ꮡf, mergeOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var dstm = dst.AsValueOf(f.ft).Elem();
    var srcm = src.AsValueOf(f.ft).Elem();
    if (srcm.Len() == 0) {
        return;
    }
    if (dstm.IsNil()) {
        dstm.Set(reflect.MakeMap(f.ft));
    }
    var iter = srcm.MapRange();
    while (iter.Next()) {
        dstm.SetMapIndex(iter.Key(), iter.Value());
    }
}

internal static void mergeMapOfBytes(pointer dst, pointer src, ж<coderFieldInfo> Ꮡf, mergeOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var dstm = dst.AsValueOf(f.ft).Elem();
    var srcm = src.AsValueOf(f.ft).Elem();
    if (srcm.Len() == 0) {
        return;
    }
    if (dstm.IsNil()) {
        dstm.Set(reflect.MakeMap(f.ft));
    }
    var iter = srcm.MapRange();
    while (iter.Next()) {
        dstm.SetMapIndex(iter.Key(), reflect.ValueOf(appendꓸꓸꓸ(emptyBuf[..], iter.Value().Bytes())));
    }
}

internal static void mergeMapOfMessage(pointer dst, pointer src, ж<coderFieldInfo> Ꮡf, mergeOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    var dstm = dst.AsValueOf(f.ft).Elem();
    var srcm = src.AsValueOf(f.ft).Elem();
    if (srcm.Len() == 0) {
        return;
    }
    if (dstm.IsNil()) {
        dstm.Set(reflect.MakeMap(f.ft));
    }
    var iter = srcm.MapRange();
    while (iter.Next()) {
        var val = reflect.New(f.ft.Elem().Elem());
        if (f.mi != nil) {
            var evalᴛ1 = pointerOfValue(val);
            var evalᴛ2 = iter.Value();
            var evalᴛ3 = pointerOfValue(evalᴛ2);
            f.mi.mergePointer(evalᴛ1, evalᴛ3, opts);
        } else {
            opts.Merge(asMessage(val), asMessage(iter.Value()));
        }
        dstm.SetMapIndex(iter.Key(), val);
    }
}

} // end impl_package
