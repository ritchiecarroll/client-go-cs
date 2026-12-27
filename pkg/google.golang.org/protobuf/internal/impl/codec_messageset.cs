// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using sort = sort_package;
using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;
using messageset = global::go.google.golang.org.protobuf.@internal.encoding.messageset_package;
using errors = global::go.google.golang.org.protobuf.@internal.errors_package;
using flags = global::go.google.golang.org.protobuf.@internal.flags_package;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.@internal.encoding;
using global::go.google.golang.org.protobuf.encoding;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;

partial class impl_package {

internal static nint /*size*/ sizeMessageSet(ж<MessageInfo> Ꮡmi, pointer p, marshalOptions opts) {
    nint size = default;
    ref var mi = ref Ꮡmi.DerefOrNull();

    if (!flags.ProtoLegacy) {
        return 0;
    }

    var ext = p.Apply(mi.extensionOffset).Extensions().ValueSlot;
    foreach (var (_, vᴛ1) in ext) {
        ref var x = ref heap(new ExtensionField(), out var Ꮡx);
        x = vᴛ1;

        var xi = getExtensionFieldInfo(x.Type());
        if (xi.funcs.size == nil) {
            continue;
        }
        var (num, _) = protowire.DecodeTag(xi.wiretag);
        size += messageset.SizeField(num);
        if (fullyLazyExtensions(opts)) {
            var lb = Ꮡx.lazyBuffer(); if (lb != nil) {
                size += protowire.SizeTag(messageset.FieldMessage) + len(lb) - xi.tagsize;
                continue;
            }
        }
        var evalᴛ1 = Ꮡx.Value();
        var evalᴛ2 = protowire.SizeTag(messageset.FieldMessage);
        size += xi.funcs.size(evalᴛ1, evalᴛ2, opts);
    }

    var u = mi.getUnknownBytes(p); if (u != nil) {
        size += messageset.SizeUnknown(u.ValueSlot);
    }

    return size;
}

internal static (slice<byte>, error) marshalMessageSet(ж<MessageInfo> Ꮡmi, slice<byte> b, pointer p, marshalOptions opts) {
    ref var mi = ref Ꮡmi.DerefOrNull();

    if (!flags.ProtoLegacy) {
        return (b, errors.New("no support for message_set_wire_format"));
    }

    var ext = p.Apply(mi.extensionOffset).Extensions().ValueSlot;
    switch (len(ext)) {
    case 0: {
        break;
    }
    case 1: {
        foreach (var (_, x) in ext) {
            error err = default;
            (b, err) = marshalMessageSetField(ref (Ꮡmi).DerefOrNull(), b, x, opts);
            if (err != nil) {
                return (b, err);
            }
        }
        break;
    }
    default: {
        var keys = new slice<nint>(0, len(ext));
        foreach (var (k, _) in ext) {
            keys = append(keys, (nint)k);
        }
        sort.Ints(keys);
        foreach (var (_, k) in range(keys)) {
            error err = default;
            (b, err) = marshalMessageSetField(ref (Ꮡmi).DerefOrNull(), b, ext[(int32)k], opts);
            if (err != nil) {
                return (b, err);
            }
        }
        break;
    }}

    var u = mi.getUnknownBytes(p); if (u != nil) {
        error err = default;
        (b, err) = messageset.AppendUnknown(b, u.ValueSlot);
        if (err != nil) {
            return (b, err);
        }
    }

    return (b, default);
}

internal static partial (slice<byte>, error) marshalMessageSetField(ref MessageInfo mi, slice<byte> b, ExtensionField xʗp, marshalOptions opts) {
    ref var x = ref heap(xʗp, out var Ꮡx);

    var xi = getExtensionFieldInfo(x.Type());
    var (num, _) = protowire.DecodeTag(xi.wiretag);
    b = messageset.AppendFieldStart(b, num);

    if (fullyLazyExtensions(opts)) {
        var lb = Ꮡx.lazyBuffer(); if (lb != nil) {
            b = protowire.AppendVarint(b, protowire.EncodeTag(messageset.FieldMessage, protowire.BytesType));
            b = appendꓸꓸꓸ(b, lb.slice(xi.tagsize));
            b = messageset.AppendFieldEnd(b);
            return (b, default);
        }
    }

    var evalᴛ1 = Ꮡx.Value();
    var evalᴛ2 = protowire.EncodeTag(messageset.FieldMessage, protowire.BytesType);
    (b, var err) = xi.funcs.marshal(b, evalᴛ1, evalᴛ2, opts);
    if (err != nil) {
        return (b, err);
    }
    b = messageset.AppendFieldEnd(b);
    return (b, default);
}

internal static (unmarshalOutput @out, error err) unmarshalMessageSet(ж<MessageInfo> Ꮡmi, slice<byte> b, pointer p, unmarshalOptions opts) {
    unmarshalOutput @out = default;
    error err = default;
    ref var mi = ref Ꮡmi.DerefOrNull();

    if (!flags.ProtoLegacy) {
        return (@out, errors.New("no support for message_set_wire_format"));
    }

    var ep = p.Apply(mi.extensionOffset).Extensions();
    if (ep.ValueSlot == nil) {
        ep.ValueSlot = new map<int32, ExtensionField>();
    }
    var ext = ep.ValueSlot;
    var initialized = true;
    var extʗ1 = ext;
    var optsʗ1 = opts;
    var pʗ1 = p;
    err = messageset.Unmarshal(b, true, [GoFunc("unmarshalMessageSet.func1")] error (protowire.Number num, slice<byte> v) => {
        var (o, errΔ1) = Ꮡmi.Value.unmarshalExtension(v, num, protowire.BytesType, extʗ1, optsʗ1);
        if (AreEqual(errΔ1, errUnknown)) {
            var u = Ꮡmi.Value.mutableUnknownBytes(pʗ1);
            u.ValueSlot = protowire.AppendTag(u.ValueSlot, num, protowire.BytesType);
            u.ValueSlot = appendꓸꓸꓸ(u.ValueSlot, v);
            return default;
        }
        if (!o.initialized) {
            initialized = false;
        }
        return errΔ1;
    });
    @out.n = len(b);
    @out.initialized = initialized;
    return (@out, err);
}

} // end impl_package
