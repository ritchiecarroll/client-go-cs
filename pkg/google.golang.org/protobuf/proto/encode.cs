// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf;

using errors = errors_package;
using fmt = fmt_package;
using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;
using messageset = global::go.google.golang.org.protobuf.@internal.encoding.messageset_package;
using order = global::go.google.golang.org.protobuf.@internal.order_package;
using pragma = global::go.google.golang.org.protobuf.@internal.pragma_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using protoiface = global::go.google.golang.org.protobuf.runtime.protoiface_package;
using protoerrors = global::go.google.golang.org.protobuf.@internal.errors_package;
using System.Runtime.InteropServices;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.@internal.encoding;
using global::go.google.golang.org.protobuf.encoding;
using global::go.google.golang.org.protobuf.reflect;
using global::go.google.golang.org.protobuf.runtime;

partial class proto_package {

[StructLayout(LayoutKind.Explicit, Size = 3)] partial struct MarshalOptions {
    [FieldOffset(0)] /*embed*/ public readonly global::go.google.golang.org.protobuf.@internal.pragma_package.NoUnkeyedLiterals NoUnkeyedLiterals;
    [FieldOffset(0)] public bool AllowPartial;
    [FieldOffset(1)] public bool Deterministic;
    [FieldOffset(2)] public bool UseCachedSize;
}

internal static protoifaceꓸMarshalInputFlags flags⁔(/*this*/ MarshalOptions o) {
    protoifaceꓸMarshalInputFlags flags = default;

    if (o.Deterministic) {
        flags |= (protoifaceꓸMarshalInputFlags)(protoiface.MarshalDeterministic);
    }

    if (o.UseCachedSize) {
        flags |= (protoifaceꓸMarshalInputFlags)(protoiface.MarshalUseCachedSize);
    }

    return flags;
}

public static partial (slice<byte>, error) Marshal(Message m) {
    if (m == nil) {
        return (default, default);
    }

    var (@out, err) = new MarshalOptions().marshal(default, m.ProtoReflect());
    if (len(@out.Buf) == 0 && err == nil) {
        @out.Buf = emptyBytesForMessage(m);
    }
    return (@out.Buf, err);
}

internal static partial (slice<byte>, error) Marshal⁔(/*this*/ MarshalOptions o, Message m) {
    if (m == nil) {
        return (default, default);
    }

    var (@out, err) = o.marshal(default, m.ProtoReflect());
    if (len(@out.Buf) == 0 && err == nil) {
        @out.Buf = emptyBytesForMessage(m);
    }
    return (@out.Buf, err);
}

internal static partial slice<byte> emptyBytesForMessage(Message m) {
    if (m == nil || !m.ProtoReflect().IsValid()) {
        return default;
    }
    return emptyBuf[..];
}

internal static partial (slice<byte>, error) MarshalAppend⁔(/*this*/ MarshalOptions o, slice<byte> b, Message m) {
    if (m == nil) {
        return (b, default);
    }

    var (@out, err) = o.marshal(b, m.ProtoReflect());
    return (@out.Buf, err);
}

internal static partial (protoifaceꓸMarshalOutput, error) MarshalState⁔(/*this*/ MarshalOptions o, protoifaceꓸMarshalInput @in) {
    return o.marshal(@in.Buf, @in.Message);
}

internal static partial (protoifaceꓸMarshalOutput @out, error err) marshal⁔(/*this*/ MarshalOptions o, slice<byte> b, protoreflect.Message m) {
    protoifaceꓸMarshalOutput @out = new(nil);
    error err = default;

    var allowPartial = o.AllowPartial;
    o.AllowPartial = true;
    var methods = protoMethods(m); if (methods != nil && (~methods).Marshal != nil && !(o.Deterministic && (protoifaceꓸSupportFlags)((~methods).Flags & protoiface.SupportMarshalDeterministic) == 0)) {
        var @in = new protoifaceꓸMarshalInput(
            Message: m,
            Buf: b,
            Flags: o.flags()
        );
        if ((~methods).Size != nil) {
            var sout = (~methods).Size(new protoifaceꓸSizeInput(
                Message: m,
                Flags: @in.Flags
            ));
            if (cap(b) < len(b) + sout.Size) {
                @in.Buf = new slice<byte>(len(b), growcap(cap(b), len(b) + sout.Size));
                copy(@in.Buf, b);
            }
            @in.Flags |= (protoifaceꓸMarshalInputFlags)(protoiface.MarshalUseCachedSize);
        }
        (@out, err) = (~methods).Marshal(@in);
    } else {
        (@out.Buf, err) = o.marshalMessageSlow(b, m);
    }
    if (err != nil) {
        ref var mismatch = ref heap<ж<protoerrors.SizeMismatchError>>(out var Ꮡmismatch);
        if (errors.As(err, Ꮡmismatch)) {
            return (@out, fmt.Errorf("marshaling %s: %v"u8, (@string)m.Descriptor().FullName(), err));
        }
        return (@out, err);
    }
    if (allowPartial) {
        return (@out, default);
    }
    return (@out, checkInitialized(m));
}

internal static (slice<byte>, error) marshalMessage⁔(/*this*/ MarshalOptions o, slice<byte> b, protoreflect.Message m) {
    var (@out, err) = o.marshal(b, m);
    return (@out.Buf, err);
}

internal static nint /*newcap*/ growcap(nint oldcap, nint wantcap) {
    nint newcap = default;

    if (wantcap > oldcap * 2) {
        newcap = wantcap;
    } else if (oldcap < 1024) {
        newcap = oldcap * 2;
    } else {
        newcap = oldcap;
        while (0 < newcap && newcap < wantcap) {
            newcap += newcap / 4;
        }
        if (newcap <= 0) {
            newcap = wantcap;
        }
    }
    return newcap;
}

internal static (slice<byte>, error) marshalMessageSlow⁔(/*this*/ MarshalOptions o, slice<byte> b, protoreflect.Message m) {
    if (messageset.IsMessageSet(m.Descriptor())) {
        return o.marshalMessageSet(b, m);
    }
    var fieldOrder = order.AnyFieldOrder;
    if (o.Deterministic) {
        fieldOrder = order.LegacyFieldOrder;
    }
    ref var err = ref heap<error>(out var Ꮡerr);
    var oʗ1 = o;
    order.RangeFields(protoreflect_MessageᴠFieldRanger.ᐧFrom(m), fieldOrder, [GoFunc("MarshalOptions.marshalMessageSlow.func1")] (protoreflect.FieldDescriptor fd, protoreflect.Value v) => {
        (b, Ꮡerr.ValueSlot) = oʗ1.marshalField(b, fd, v);
        return Ꮡerr.ValueSlot == nil;
    });
    if (err != nil) {
        return (b, err);
    }
    var evalᴛ1 = m.GetUnknown();
    b = appendꓸꓸꓸ(b, evalᴛ1);
    return (b, default);
}

internal static (slice<byte>, error) marshalField⁔(/*this*/ MarshalOptions o, slice<byte> b, protoreflect.FieldDescriptor fd, protoreflect.Value value) {
    switch (ᐧ) {
    case {} when fd.IsList(): {
        return o.marshalList(b, fd, value.List());
    }
    case {} when fd.IsMap(): {
        return o.marshalMap(b, fd, value.Map());
    }
    default: {
        var evalᴛ1 = fd.Number();
        var evalᴛ2 = fd.Kind();
        b = protowire.AppendTag(b, evalᴛ1, wireTypes[evalᴛ2]);
        return o.marshalSingular(b, fd, value);
    }}

}

internal static (slice<byte>, error) marshalList⁔(/*this*/ MarshalOptions o, slice<byte> b, protoreflect.FieldDescriptor fd, protoreflect.List list) {
    if (fd.IsPacked() && list.Len() > 0) {
        b = protowire.AppendTag(b, fd.Number(), protowire.BytesType);
        var (bΔ1, pos) = appendSpeculativeLength(b);
        for ((nint i, nint llen) = (0, list.Len()); i < llen; i++) {
            error err = default;
            (bΔ1, err) = o.marshalSingular(bΔ1, fd, list.Get(i));
            if (err != nil) {
                return (bΔ1, err);
            }
        }
        bΔ1 = finishSpeculativeLength(bΔ1, pos);
        return (bΔ1, default);
    }

    var kind = fd.Kind();
    for ((nint i, nint llen) = (0, list.Len()); i < llen; i++) {
        error err = default;
        b = protowire.AppendTag(b, fd.Number(), wireTypes[kind]);
        (b, err) = o.marshalSingular(b, fd, list.Get(i));
        if (err != nil) {
            return (b, err);
        }
    }
    return (b, default);
}

internal static (slice<byte>, error) marshalMap⁔(/*this*/ MarshalOptions o, slice<byte> b, protoreflect.FieldDescriptor fd, protoreflect.Map mapv) {
    var keyf = fd.MapKey();
    var valf = fd.MapValue();
    var keyOrder = order.AnyKeyOrder;
    if (o.Deterministic) {
        keyOrder = order.GenericKeyOrder;
    }
    ref var err = ref heap<error>(out var Ꮡerr);
    var keyfʗ1 = keyf;
    var oʗ1 = o;
    var valfʗ1 = valf;
    order.RangeEntries(protoreflect_MapᴠEntryRanger.ᐧFrom(mapv), keyOrder, [GoFunc("MarshalOptions.marshalMap.func1")] (protoreflect.MapKey key, protoreflect.Value value) => {
        var evalᴛ1 = fd.Number();
        b = protowire.AppendTag(b, evalᴛ1, protowire.BytesType);
        nint pos = default;
        (b, pos) = appendSpeculativeLength(b);

        var evalᴛ2 = key.Value();
        (b, Ꮡerr.ValueSlot) = oʗ1.marshalField(b, keyfʗ1, evalᴛ2);
        if (Ꮡerr.ValueSlot != nil) {
            return false;
        }
        (b, Ꮡerr.ValueSlot) = oʗ1.marshalField(b, valfʗ1, value);
        if (Ꮡerr.ValueSlot != nil) {
            return false;
        }
        b = finishSpeculativeLength(b, pos);
        return true;
    });
    return (b, err);
}

internal static UntypedInt speculativeLength => 1;

internal static (slice<byte>, nint) appendSpeculativeLength(slice<byte> b) {
    nint pos = len(b);
    b = append(b, "\x00\x00\x00\x00"u8[..(int)(speculativeLength)]);
    return (b, pos);
}

internal static slice<byte> finishSpeculativeLength(slice<byte> b, nint pos) {
    nint mlen = len(b) - pos - (nint)speculativeLength;
    nint msiz = protowire.SizeVarint((uint64)mlen);
    if (msiz != speculativeLength) {
        for (nint i = 0; i < msiz - (nint)speculativeLength; i++) {
            b = append(b, (byte)0);
        }
        copy(b.slice(pos + msiz), b.slice(pos + (nint)speculativeLength));
        b = b.slice(0, pos + msiz + mlen);
    }
    protowire.AppendVarint(b.slice(0, pos), (uint64)mlen);
    return b;
}

} // end proto_package
