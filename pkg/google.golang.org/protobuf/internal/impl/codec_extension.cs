// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using sync = sync_package;
using atomic = global::go.sync.atomic_package;
using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;
using errors = global::go.google.golang.org.protobuf.@internal.errors_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.encoding;
using global::go.google.golang.org.protobuf.reflect;
using global::go.sync;

partial class impl_package {

partial struct extensionFieldInfo {
    internal uint64 wiretag;
    internal nint tagsize;
    internal bool unmarshalNeedsValue;
    internal valueCoderFuncs funcs;
    internal validationInfo validation;
}

internal static partial ж<extensionFieldInfo> getExtensionFieldInfo(protoreflect.ExtensionType xt) {
    var (xi, ok) = xt._<ж<ExtensionInfo>>(ᐧ); if (ok) {
        xi.lazyInit();
        return xi.info;
    }
    return makeExtensionFieldInfo(xt.TypeDescriptor());
}

internal static ж<extensionFieldInfo> makeExtensionFieldInfo(protoreflectꓸExtensionDescriptor xd) {
    ref var wiretag = ref heap(new uint64(), out var Ꮡwiretag);
    if (!xd.IsPacked()) {
        var evalᴛ1 = xd.Number();
        var evalᴛ2 = xd.Kind();
        wiretag = protowire.EncodeTag(evalᴛ1, wireTypes[evalᴛ2]);
    } else {
        wiretag = protowire.EncodeTag(xd.Number(), protowire.BytesType);
    }
    var e = Ꮡ(new extensionFieldInfo(
        wiretag: wiretag,
        tagsize: protowire.SizeVarint(wiretag),
        funcs: encoderFuncsForValue(xd)
    ));
    switch (xd.Kind()) {
    case var ᴛ when ᴛ == protoreflect.MessageKind || ᴛ == protoreflect.GroupKind || ᴛ == protoreflect.EnumKind: {
        e.unmarshalNeedsValue = true;
        break;
    }
    default: {
        if (xd.Cardinality() == protoreflect.Repeated) {
            e.unmarshalNeedsValue = true;
        }
        break;
    }}

    return e;
}

partial struct lazyExtensionValue {
    internal uint32 atomicOnce;
    internal sync.Mutex mu;
    internal ж<extensionFieldInfo> xi;
    internal protoreflect.Value value;
    internal slice<byte> b;
}

partial struct ExtensionField {
    internal protoreflect.ExtensionType typ;
    internal protoreflect.Value value;
    internal ж<lazyExtensionValue> lazy;
}

internal static void appendLazyBytes⁔(/*this*/ ref ExtensionField f, protoreflect.ExtensionType xt, ж<extensionFieldInfo> Ꮡxi, protowire.Number num, protowire.Type wtyp, slice<byte> b) {
    ref var xi = ref Ꮡxi.DerefOrNull();

    if (f.lazy == nil) {
        f.lazy = Ꮡ(new lazyExtensionValue(xi: Ꮡxi));
    }
    f.typ = xt;
    f.lazy.xi = Ꮡxi;
    var evalᴛ1 = protowire.AppendTag(f.lazy.b, num, wtyp);
    f.lazy.b = evalᴛ1;
    f.lazy.b = appendꓸꓸꓸ(f.lazy.b, b);
}

internal static bool canLazy⁔(/*this*/ ref ExtensionField f, protoreflect.ExtensionType xt) {
    if (f.typ == nil) {
        return true;
    }
    if (AreEqual(f.typ, xt) && f.lazy != nil && atomic.LoadUint32(f.lazy.ᏑatomicOnce) == 0) {
        return true;
    }
    return false;
}

internal static bool isUnexpandedLazy⁔(/*this*/ ref ExtensionField f) {
    return f.lazy != nil && atomic.LoadUint32(f.lazy.ᏑatomicOnce) == 0;
}

internal static slice<byte> lazyBuffer⁔(/*this*/ ж<ExtensionField> Ꮡf) { GoFrame ᒐ = default; try {
    ref var f = ref Ꮡf.DerefOrNull();

    if (!f.isUnexpandedLazy()) {
        return default;
    }
    f.lazy.Ꮡmu.Lock();
    defer(Ꮡf.Value.lazy.Ꮡmu.Unlock, ref ᒐ);
    return f.lazy.b;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static void lazyInit⁔(/*this*/ ж<ExtensionField> Ꮡf) { GoFrame ᒐ = default; try {
    ref var f = ref Ꮡf.DerefOrNull();

    f.lazy.Ꮡmu.Lock();
    defer(Ꮡf.Value.lazy.Ꮡmu.Unlock, ref ᒐ);
    if (atomic.LoadUint32(f.lazy.ᏑatomicOnce) == 1) {
        return;
    }
    if (f.lazy.xi != nil) {
        var b = f.lazy.b;
        var val = f.typ.New();
        while (len(b) > 0) {
            uint64 tag = default;
            if (b[0] < 0x80) {
                tag = (uint64)b[0];
                b = b[1..];
            } else if (len(b) >= 2 && b[1] < 128) {
                tag = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
                b = b[2..];
            } else {
                nint n = default;
                (tag, n) = protowire.ConsumeVarint(b);
                if (n < 0) {
                    throw panic(errors.New("bad tag in lazy extension decoding"));
                }
                b = b.slice(n);
            }
            var num = (protowire.Number)(int32)((tag >> 3));
            var wtyp = (protowire.Type)(int8)((tag & 7));
            unmarshalOutput @out = default;
            error err = default;
            (val, @out, err) = f.lazy.xi.funcs.unmarshal(b, val, num, wtyp, lazyUnmarshalOptions);
            if (err != nil) {
                throw panic(errors.New("decode failure in lazy extension decoding: %v", err));
            }
            b = b.slice(@out.n);
        }
        f.lazy.value = val;
    } else {
        throw panic("No support for lazy fns for ExtensionField");
    }
    f.lazy.xi = default;
    f.lazy.b = default;
    atomic.StoreUint32(f.lazy.ᏑatomicOnce, 1);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static void Set⁔(/*this*/ ref ExtensionField f, protoreflect.ExtensionType t, protoreflect.Value v) {
    f.typ = t;
    f.value = v;
    f.lazy = default;
}

internal static protoreflect.Value Value⁔(/*this*/ ж<ExtensionField> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    if (f.lazy != nil) {
        if (atomic.LoadUint32(f.lazy.ᏑatomicOnce) == 0) {
            Ꮡf.lazyInit();
        }
        return f.lazy.value;
    }
    return f.value;
}

internal static protoreflect.ExtensionType Type⁔(/*this*/ ExtensionField f) {
    return f.typ;
}

internal static bool IsSet⁔(/*this*/ ExtensionField f) {
    return f.typ != nil;
}

public static bool IsLazy(protoreflect.Message m, protoreflect.FieldDescriptor fd) {
    ж<MessageInfo> mi = default;
    pointer p = default;
    switch (m.type()) {
    case ж<messageState> mΔ1: {
        mi = mΔ1.messageInfo();
        p = mΔ1.pointer();
        break;
    }
    case ж<messageReflectWrapper> mΔ1: {
        mi = mΔ1.messageInfo();
        p = mΔ1.pointer();
        break;
    }
    default: {
        var mΔ1 = m;
        return false;
    }}
    var (xd, ok) = fd._<protoreflect.ExtensionTypeDescriptor>(ᐧ);
    if (!ok) {
        return false;
    }
    var xt = xd.Type();
    var ext = mi.extensionMap(p);
    if (ext == nil) {
        return false;
    }
    var evalᴛ1 = fd.Number();
    ref var f = ref heap<ExtensionField>(out var Ꮡf);
    (f, ok) = (ext.ValueSlot)[(int32)evalᴛ1, ꟷ];
    if (!ok) {
        return false;
    }
    return AreEqual(f.typ, xt) && f.lazy != nil && atomic.LoadUint32(f.lazy.ᏑatomicOnce) == 0;
}

} // end impl_package
