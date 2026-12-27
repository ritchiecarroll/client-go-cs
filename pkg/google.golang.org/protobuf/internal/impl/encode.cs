// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using math = math_package;
using sort = sort_package;
using atomic = global::go.sync.atomic_package;
using flags = global::go.google.golang.org.protobuf.@internal.flags_package;
using protolazy = global::go.google.golang.org.protobuf.@internal.protolazy_package;
using proto = global::go.google.golang.org.protobuf.proto_package;
using piface = global::go.google.golang.org.protobuf.runtime.protoiface_package;
using global::go.google.golang.org.protobuf;
using global::go.google.golang.org.protobuf.@internal;
using global::go.sync;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;

partial class impl_package {

partial struct marshalOptions {
    internal protoifaceꓸMarshalInputFlags flags;
}

internal static proto.MarshalOptions Options⁔(/*this*/ marshalOptions o) {
    return new proto.MarshalOptions(
        AllowPartial: true,
        Deterministic: o.Deterministic(),
        UseCachedSize: o.UseCachedSize()
    );
}

internal static bool Deterministic⁔(/*this*/ marshalOptions o) { return (protoifaceꓸMarshalInputFlags)(o.flags & piface.MarshalDeterministic) != 0; }
internal static bool UseCachedSize⁔(/*this*/ marshalOptions o) { return (protoifaceꓸMarshalInputFlags)(o.flags & piface.MarshalUseCachedSize) != 0; }

internal static protoifaceꓸSizeOutput size⁔(/*this*/ ж<MessageInfo> Ꮡmi, protoifaceꓸSizeInput @in) {
    pointer p = default;
    var (ms, ok) = @in.Message._<ж<messageState>>(ᐧ); if (ok) {
        p = ms.pointer();
    } else {
        p = @in.Message._<protoreflect.Message, ж<messageReflectWrapper>>().pointer();
    }
    nint size = Ꮡmi.sizePointer(p, new marshalOptions(
        flags: @in.Flags
    ));
    return new protoifaceꓸSizeOutput(Size: size);
}

internal static nint /*size*/ sizePointer⁔(/*this*/ ж<MessageInfo> Ꮡmi, pointer p, marshalOptions opts) {
    ref var mi = ref Ꮡmi.DerefOrNull();

    Ꮡmi.init();
    if (p.IsNil()) {
        return 0;
    }
    if (opts.UseCachedSize() && mi.sizecacheOffset.IsValid()) {
        var sizeΔ1 = atomic.LoadInt32(p.Apply(mi.sizecacheOffset).Int32()); if (sizeΔ1 > 0) {
            return (nint)(sizeΔ1 - 1);
        }
    }
    return Ꮡmi.sizePointerSlow(p, opts);
}

internal static nint /*size*/ sizePointerSlow⁔(/*this*/ ж<MessageInfo> Ꮡmi, pointer p, marshalOptions opts) {
    nint size = default;
    ref var mi = ref Ꮡmi.DerefOrNull();

    if (flags.ProtoLegacy && mi.isMessageSet) {
        size = sizeMessageSet(Ꮡmi, p, opts);
        if (mi.sizecacheOffset.IsValid()) {
            atomic.StoreInt32(p.Apply(mi.sizecacheOffset).Int32(), (int32)(size + 1));
        }
        return size;
    }
    if (mi.extensionOffset.IsValid()) {
        var e = p.Apply(mi.extensionOffset).Extensions();
        size += mi.sizeExtensions(e, opts);
    }

    ж<ж<protolazy.XXX_lazyUnmarshalInfo>> lazy = default;
    presence presence = default;
    if (mi.presenceOffset.IsValid()) {
        presence = p.Apply(mi.presenceOffset).PresenceInfo();
        if (mi.lazyOffset.IsValid()) {
            lazy = p.Apply(mi.lazyOffset).LazyInfoPtr();
        }
    }

    foreach (var (_, f) in range(mi.orderedCoderFields)) {
        if (f.funcs.size == nil) {
            continue;
        }
        var fptr = p.Apply(f.offset);

        if (f.presenceIndex != noPresence) {
            if (!presence.Present(f.presenceIndex)) {
                continue;
            }

            if (f.isLazy && fptr.AtomicGetPointer().IsNil()) {
                if (lazyFields(opts)) {
                    size += (lazy.ValueSlot).SizeField((uint32)f.num);
                    continue;
                } else {
                    mi.lazyUnmarshal(p, f.num);
                }
            }
            size += f.funcs.size(fptr, f, opts);
            continue;
        }

        if (f.isPointer && fptr.Elem().IsNil()) {
            continue;
        }
        size += f.funcs.size(fptr, f, opts);
    }
    if (mi.unknownOffset.IsValid()) {
        var u = mi.getUnknownBytes(p); if (u != nil) {
            size += len(u.ValueSlot);
        }
    }
    if (mi.sizecacheOffset.IsValid()) {
        if (size > (nint)(math.MaxInt32 - 1)) {
            atomic.StoreInt32(p.Apply(mi.sizecacheOffset).Int32(), 0);
        } else {
            atomic.StoreInt32(p.Apply(mi.sizecacheOffset).Int32(), (int32)(size + 1));
        }
    }
    return size;
}

internal static (protoifaceꓸMarshalOutput @out, error err) marshal⁔(/*this*/ ж<MessageInfo> Ꮡmi, protoifaceꓸMarshalInput @in) {
    error err = default;

    pointer p = default;
    var (ms, ok) = @in.Message._<ж<messageState>>(ᐧ); if (ok) {
        p = ms.pointer();
    } else {
        p = @in.Message._<protoreflect.Message, ж<messageReflectWrapper>>().pointer();
    }
    (var b, err) = Ꮡmi.marshalAppendPointer(@in.Buf, p, new marshalOptions(
        flags: @in.Flags
    ));
    return (new protoifaceꓸMarshalOutput(Buf: b), err);
}

internal static (slice<byte>, error) marshalAppendPointer⁔(/*this*/ ж<MessageInfo> Ꮡmi, slice<byte> b, pointer p, marshalOptions opts) {
    ref var mi = ref Ꮡmi.DerefOrNull();

    Ꮡmi.init();
    if (p.IsNil()) {
        return (b, default);
    }
    if (flags.ProtoLegacy && mi.isMessageSet) {
        return marshalMessageSet(Ꮡmi, b, p, opts);
    }
    error err = default;
    if (mi.extensionOffset.IsValid()) {
        var e = p.Apply(mi.extensionOffset).Extensions();
        (b, err) = mi.appendExtensions(b, e, opts);
        if (err != nil) {
            return (b, err);
        }
    }

    ж<ж<protolazy.XXX_lazyUnmarshalInfo>> lazy = default;
    presence presence = default;
    if (mi.presenceOffset.IsValid()) {
        presence = p.Apply(mi.presenceOffset).PresenceInfo();
        if (mi.lazyOffset.IsValid()) {
            lazy = p.Apply(mi.lazyOffset).LazyInfoPtr();
        }
    }

    foreach (var (_, f) in range(mi.orderedCoderFields)) {
        if (f.funcs.marshal == nil) {
            continue;
        }
        var fptr = p.Apply(f.offset);

        if (f.presenceIndex != noPresence) {
            if (!presence.Present(f.presenceIndex)) {
                continue;
            }
            if (f.isLazy) {
                if (f.isPointer && fptr.AtomicGetPointer().IsNil()) {
                    if (lazyFields(opts)) {
                        (b, _) = (lazy.ValueSlot).AppendField(b, (uint32)f.num);
                        continue;
                    } else {
                        mi.lazyUnmarshal(p, f.num);
                    }
                }

                (b, err) = f.funcs.marshal(b, fptr, f, opts);
                if (err != nil) {
                    return (b, err);
                }
                continue;
            } else if (f.isPointer && fptr.Elem().IsNil()) {
                continue;
            }
            (b, err) = f.funcs.marshal(b, fptr, f, opts);
            if (err != nil) {
                return (b, err);
            }
            continue;
        }

        if (f.isPointer && fptr.Elem().IsNil()) {
            continue;
        }
        (b, err) = f.funcs.marshal(b, fptr, f, opts);
        if (err != nil) {
            return (b, err);
        }
    }
    if (mi.unknownOffset.IsValid() && !mi.isMessageSet) {
        var u = mi.getUnknownBytes(p); if (u != nil) {
            b = appendꓸꓸꓸ(b, (u.ValueSlot));
        }
    }
    return (b, default);
}

internal static bool fullyLazyExtensions(marshalOptions opts) {
    return (protoifaceꓸMarshalInputFlags)(opts.flags & piface.MarshalDeterministic) == 0;
}

internal static bool lazyFields(marshalOptions opts) {
    return (protoifaceꓸMarshalInputFlags)(opts.flags & piface.MarshalDeterministic) == 0;
}

internal static nint /*n*/ sizeExtensions⁔(/*this*/ ref MessageInfo mi, ж<map<int32, ExtensionField>> Ꮡext, marshalOptions opts) {
    nint n = default;
    ref var ext = ref Ꮡext.DerefOrNull();

    if (Ꮡext == nil) {
        return 0;
    }
    foreach (var (_, vᴛ1) in ext) {
        ref var x = ref heap(new ExtensionField(), out var Ꮡx);
        x = vᴛ1;

        var xi = getExtensionFieldInfo(x.Type());
        if (xi.funcs.size == nil) {
            continue;
        }
        if (fullyLazyExtensions(opts)) {
            var lb = Ꮡx.lazyBuffer(); if (lb != nil) {
                n += len(lb);
                continue;
            }
        }
        var evalᴛ1 = Ꮡx.Value();
        n += xi.funcs.size(evalᴛ1, xi.tagsize, opts);
    }
    return n;
}

internal static (slice<byte>, error) appendExtensions⁔(/*this*/ ref MessageInfo mi, slice<byte> b, ж<map<int32, ExtensionField>> Ꮡext, marshalOptions opts) {
    ref var ext = ref Ꮡext.DerefOrNull();

    if (Ꮡext == nil) {
        return (b, default);
    }

    switch (len(ext)) {
    case 0: {
        return (b, default);
    }
    case 1: {
        error err = default;
        foreach (var (_, vᴛ1) in ext) {
            ref var x = ref heap(new ExtensionField(), out var Ꮡx);
            x = vᴛ1;

            var xi = getExtensionFieldInfo(x.Type());
            if (fullyLazyExtensions(opts)) {
                var lb = Ꮡx.lazyBuffer(); if (lb != nil) {
                    b = appendꓸꓸꓸ(b, lb);
                    continue;
                }
            }
            var evalᴛ1 = Ꮡx.Value();
            (b, err) = xi.funcs.marshal(b, evalᴛ1, xi.wiretag, opts);
        }
        return (b, err);
    }
    default: {
        var keys = new slice<nint>(0, len(ext));
        foreach (var (k, _) in ext) {
            keys = append(keys, (nint)k);
        }
        sort.Ints(keys);
        error err = default;
        foreach (var (_, k) in range(keys)) {
            ref var x = ref heap<ExtensionField>((ext)[(int32)k], out var Ꮡx);
            var xi = getExtensionFieldInfo(x.Type());
            if (fullyLazyExtensions(opts)) {
                var lb = Ꮡx.lazyBuffer(); if (lb != nil) {
                    b = appendꓸꓸꓸ(b, lb);
                    continue;
                }
            }
            var evalᴛ2 = Ꮡx.Value();
            (b, err) = xi.funcs.marshal(b, evalᴛ2, xi.wiretag, opts);
            if (err != nil) {
                return (b, err);
            }
        }
        return (b, default);
    }}

}

} // end impl_package
