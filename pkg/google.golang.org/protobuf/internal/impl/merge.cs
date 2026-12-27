// Copyright 2020 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using fmt = fmt_package;
using reflect = reflect_package;
using proto = global::go.google.golang.org.protobuf.proto_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using protoiface = global::go.google.golang.org.protobuf.runtime.protoiface_package;
using global::go.google.golang.org.protobuf;
using global::go.google.golang.org.protobuf.reflect;
using global::go.google.golang.org.protobuf.runtime;
using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;

partial class impl_package {

partial struct mergeOptions {
}

internal static partial void Merge⁔(/*this*/ mergeOptions o, protoreflect.ProtoMessage dst, protoreflect.ProtoMessage src) {
    proto.Merge(dst, src);
}

internal static protoifaceꓸMergeOutput merge⁔(/*this*/ ж<MessageInfo> Ꮡmi, protoifaceꓸMergeInput @in) {
    var (dp, ok) = Ꮡmi.getPointer(@in.Destination);
    if (!ok) {
        return new protoifaceꓸMergeOutput();
    }
    (var sp, ok) = Ꮡmi.getPointer(@in.Source);
    if (!ok) {
        return new protoifaceꓸMergeOutput();
    }
    Ꮡmi.mergePointer(dp, sp, new mergeOptions());
    return new protoifaceꓸMergeOutput(Flags: protoiface.MergeComplete);
}

internal static void mergePointer⁔(/*this*/ ж<MessageInfo> Ꮡmi, pointer dst, pointer src, mergeOptions opts) {
    ref var mi = ref Ꮡmi.DerefOrNull();

    Ꮡmi.init();
    if (dst.IsNil()) {
        throw panic(fmt.Sprintf("invalid value: merging into nil message"u8));
    }
    if (src.IsNil()) {
        return;
    }

    presence presenceSrc = default;
    presence presenceDst = default;
    if (mi.presenceOffset.IsValid()) {
        presenceSrc = src.Apply(mi.presenceOffset).PresenceInfo();
        presenceDst = dst.Apply(mi.presenceOffset).PresenceInfo();
    }

    foreach (var (_, f) in range(mi.orderedCoderFields)) {
        if (f.funcs.merge == nil) {
            continue;
        }
        var sfptr = src.Apply(f.offset);

        if (f.presenceIndex != noPresence) {
            if (!presenceSrc.Present(f.presenceIndex)) {
                continue;
            }
            var dfptr = dst.Apply(f.offset);
            if (f.isLazy) {
                if (sfptr.AtomicGetPointer().IsNil()) {
                    mi.lazyUnmarshal(src, f.num);
                }
                if (presenceDst.Present(f.presenceIndex) && dfptr.AtomicGetPointer().IsNil()) {
                    mi.lazyUnmarshal(dst, f.num);
                }
            }
            var evalᴛ1 = dst.Apply(f.offset);
            f.funcs.merge(evalᴛ1, sfptr, f, opts);
            presenceDst.SetPresentUnatomic(f.presenceIndex, mi.presenceSize);
            continue;
        }

        if (f.isPointer && sfptr.Elem().IsNil()) {
            continue;
        }
        var evalᴛ2 = dst.Apply(f.offset);
        f.funcs.merge(evalᴛ2, sfptr, f, opts);
    }
    if (mi.extensionOffset.IsValid()) {
        var sext = src.Apply(mi.extensionOffset).Extensions();
        var dext = dst.Apply(mi.extensionOffset).Extensions();
        if (dext.ValueSlot == nil) {
            dext.ValueSlot = new map<int32, ExtensionField>();
        }
        foreach (var (num, vᴛ1) in sext.ValueSlot) {
            ref var sx = ref heap(new ExtensionField(), out var Ꮡsx);
            sx = vᴛ1;

            var xt = sx.Type();
            var xi = getExtensionFieldInfo(xt);
            if (xi.funcs.merge == nil) {
                continue;
            }
            ref var dx = ref heap<ExtensionField>((dext.ValueSlot)[num], out var Ꮡdx);
            protoreflect.Value dv = new(nil);
            if (AreEqual(dx.Type(), sx.Type())) {
                dv = Ꮡdx.Value();
            }
            if (!dv.IsValid() && xi.unmarshalNeedsValue) {
                dv = xt.New();
            }
            var evalᴛ3 = Ꮡsx.Value();
            dv = xi.funcs.merge(dv, evalᴛ3, opts);
            dx.Set(sx.Type(), dv);
            (dext.ValueSlot)[num] = dx;
        }
    }
    if (mi.unknownOffset.IsValid()) {
        var su = mi.getUnknownBytes(src);
        if (su != nil && len(su.ValueSlot) > 0) {
            var du = mi.mutableUnknownBytes(dst);
            du.ValueSlot = appendꓸꓸꓸ(du.ValueSlot, su.ValueSlot);
        }
    }
}

internal static protoreflect.Value mergeScalarValue(protoreflect.Value dst, protoreflect.Value src, mergeOptions opts) {
    return src;
}

internal static protoreflect.Value mergeBytesValue(protoreflect.Value dst, protoreflect.Value src, mergeOptions opts) {
    return protoreflect.ValueOfBytes(appendꓸꓸꓸ(emptyBuf[..], src.Bytes()));
}

internal static protoreflect.Value mergeListValue(protoreflect.Value dst, protoreflect.Value src, mergeOptions opts) {
    var dstl = dst.List();
    var srcl = src.List();
    for ((nint i, nint llen) = (0, srcl.Len()); i < llen; i++) {
        dstl.Append(srcl.Get(i));
    }
    return dst;
}

internal static protoreflect.Value mergeBytesListValue(protoreflect.Value dst, protoreflect.Value src, mergeOptions opts) {
    var dstl = dst.List();
    var srcl = src.List();
    for ((nint i, nint llen) = (0, srcl.Len()); i < llen; i++) {
        var sb = srcl.Get(i).Bytes();
        var db = appendꓸꓸꓸ(emptyBuf[..], sb);
        dstl.Append(protoreflect.ValueOfBytes(db));
    }
    return dst;
}

internal static protoreflect.Value mergeMessageListValue(protoreflect.Value dst, protoreflect.Value src, mergeOptions opts) {
    var dstl = dst.List();
    var srcl = src.List();
    for ((nint i, nint llen) = (0, srcl.Len()); i < llen; i++) {
        var sm = srcl.Get(i).Message();
        var dm = proto.Clone(sm.Interface()).ProtoReflect();
        dstl.Append(protoreflect.ValueOfMessage(dm));
    }
    return dst;
}

internal static partial protoreflect.Value mergeMessageValue(protoreflect.Value dst, protoreflect.Value src, mergeOptions opts) {
    opts.Merge(dst.Message().Interface(), src.Message().Interface());
    return dst;
}

internal static partial void mergeMessage(pointer dst, pointer src, ж<coderFieldInfo> Ꮡf, mergeOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    if (f.mi != nil) {
        if (dst.Elem().IsNil()) {
            dst.SetPointer(pointerOfValue(reflect.New(f.mi.GoReflectType.Elem())));
        }
        var evalᴛ1 = dst.Elem();
        var evalᴛ2 = src.Elem();
        f.mi.mergePointer(evalᴛ1, evalᴛ2, opts);
    } else {
        var dm = dst.AsValueOf(f.ft).Elem();
        var sm = src.AsValueOf(f.ft).Elem();
        if (dm.IsNil()) {
            dm.Set(reflect.New(f.ft.Elem()));
        }
        opts.Merge(asMessage(dm), asMessage(sm));
    }
}

internal static void mergeMessageSlice(pointer dst, pointer src, ж<coderFieldInfo> Ꮡf, mergeOptions opts) {
    ref var f = ref Ꮡf.DerefOrNull();

    foreach (var (_, sp) in range(src.PointerSlice())) {
        var dm = reflect.New(f.ft.Elem().Elem());
        if (f.mi != nil) {
            var evalᴛ1 = pointerOfValue(dm);
            f.mi.mergePointer(evalᴛ1, sp, opts);
        } else {
            opts.Merge(asMessage(dm), asMessage(sp.AsValueOf(f.ft.Elem().Elem())));
        }
        dst.AppendPointerSlice(pointerOfValue(dm));
    }
}

internal static void mergeBytes(pointer dst, pointer src, ж<coderFieldInfo> _Δp2, mergeOptions _Δp3) {
    dst.Bytes().ValueSlot = appendꓸꓸꓸ(emptyBuf[..], src.Bytes().ValueSlot);
}

internal static void mergeBytesNoZero(pointer dst, pointer src, ж<coderFieldInfo> _Δp2, mergeOptions _Δp3) {
    var v = src.Bytes().ValueSlot;
    if (len(v) > 0) {
        dst.Bytes().ValueSlot = appendꓸꓸꓸ(emptyBuf[..], v);
    }
}

internal static void mergeBytesSlice(pointer dst, pointer src, ж<coderFieldInfo> _Δp2, mergeOptions _Δp3) {
    var ds = dst.BytesSlice();
    foreach (var (_, v) in range(src.BytesSlice().ValueSlot)) {
        ds.ValueSlot = append(ds.ValueSlot, appendꓸꓸꓸ(emptyBuf[..], v));
    }
}

} // end impl_package
