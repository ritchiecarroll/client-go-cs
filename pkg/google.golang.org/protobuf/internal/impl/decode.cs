// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using bits = global::go.math.bits_package;
using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;
using errors = global::go.google.golang.org.protobuf.@internal.errors_package;
using flags = global::go.google.golang.org.protobuf.@internal.flags_package;
using proto = global::go.google.golang.org.protobuf.proto_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using protoregistry = global::go.google.golang.org.protobuf.reflect.protoregistry_package;
using protoiface = global::go.google.golang.org.protobuf.runtime.protoiface_package;
using global::go.google.golang.org.protobuf;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.encoding;
using global::go.google.golang.org.protobuf.reflect;
using global::go.google.golang.org.protobuf.runtime;
using global::go.math;

partial class impl_package {

internal static error errDecode;
internal static void initᴛerrDecode() { errDecode = errors.New("cannot parse invalid wire-format data"); }
internal static error errRecursionDepth;
internal static void initᴛerrRecursionDepth() { errRecursionDepth = errors.New("exceeded maximum recursion depth"); }


partial struct unmarshalOptions {
    internal protoifaceꓸUnmarshalInputFlags flags;
    internal google.golang.org.protobuf.reflect.protoreflect_package.unmarshalInputᴛ1_Resolver resolver;
    internal nint depth;
}

internal static proto.UnmarshalOptions Options⁔(/*this*/ unmarshalOptions o) {
    return new proto.UnmarshalOptions(
        Merge: true,
        AllowPartial: true,
        DiscardUnknown: o.DiscardUnknown(),
        Resolver: o.resolver,

        NoLazyDecoding: o.NoLazyDecoding()
    );
}

internal static bool DiscardUnknown⁔(/*this*/ unmarshalOptions o) {
    return (protoifaceꓸUnmarshalInputFlags)(o.flags & protoiface.UnmarshalDiscardUnknown) != 0;
}

internal static bool AliasBuffer⁔(/*this*/ unmarshalOptions o) { return (protoifaceꓸUnmarshalInputFlags)(o.flags & protoiface.UnmarshalAliasBuffer) != 0; }
internal static bool Validated⁔(/*this*/ unmarshalOptions o) { return (protoifaceꓸUnmarshalInputFlags)(o.flags & protoiface.UnmarshalValidated) != 0; }
internal static bool NoLazyDecoding⁔(/*this*/ unmarshalOptions o) {
    return (protoifaceꓸUnmarshalInputFlags)(o.flags & protoiface.UnmarshalNoLazyDecoding) != 0;
}

internal static bool CanBeLazy⁔(/*this*/ unmarshalOptions o) {
    if (!AreEqual(o.resolver, protoregistry.GlobalTypes)) {
        return false;
    }
    return ((protoifaceꓸUnmarshalInputFlags)(o.flags & unchecked((uint8)(~((protoifaceꓸUnmarshalInputFlags)((protoifaceꓸUnmarshalInputFlags)(protoiface.UnmarshalAliasBuffer | protoiface.UnmarshalValidated) | protoiface.UnmarshalCheckRequired)))))) == 0;
}

internal static unmarshalOptions lazyUnmarshalOptions;
internal static void initᴛlazyUnmarshalOptions() { lazyUnmarshalOptions = new unmarshalOptions(
    resolver: new protoregistry_TypesжunmarshalInputᴛ1_Resolver(protoregistry.GlobalTypes),

    flags: (protoifaceꓸUnmarshalInputFlags)(protoiface.UnmarshalAliasBuffer | protoiface.UnmarshalValidated),

    depth: protowire.DefaultRecursionLimit
); }

partial struct unmarshalOutput {
    internal nint n;
    internal bool initialized;
}

internal static (protoifaceꓸUnmarshalOutput, error) unmarshal⁔(/*this*/ ж<MessageInfo> Ꮡmi, protoifaceꓸUnmarshalInput @in) {
    pointer p = default;
    var (ms, ok) = @in.Message._<ж<messageState>>(ᐧ); if (ok) {
        p = ms.pointer();
    } else {
        p = @in.Message._<ж<messageReflectWrapper>>().pointer();
    }
    var (@out, err) = Ꮡmi.unmarshalPointer(@in.Buf, p, 0, new unmarshalOptions(
        flags: @in.Flags,
        resolver: @in.Resolver,
        depth: @in.Depth
    ));
    protoifaceꓸUnmarshalOutputFlags flags = default;
    if (@out.initialized) {
        flags |= (protoifaceꓸUnmarshalOutputFlags)(protoiface.UnmarshalInitialized);
    }
    return (new protoifaceꓸUnmarshalOutput(
        Flags: flags
    ), err);
}

internal static error errUnknown;
internal static void initᴛerrUnknown() { errUnknown = errors.New("unknown"); }

internal static (unmarshalOutput @out, error err) unmarshalPointer⁔(/*this*/ ж<MessageInfo> Ꮡmi, slice<byte> b, pointer p, protowire.Number groupTag, unmarshalOptions opts) {
    unmarshalOutput @out = default;
    ref var mi = ref Ꮡmi.DerefOrNull();

    Ꮡmi.init();
    opts.depth--; if (opts.depth < 0) {
        return (@out, errRecursionDepth);
    }
    if (flags.ProtoLegacy && mi.isMessageSet) {
        return unmarshalMessageSet(Ꮡmi, b, p, opts);
    }

    var lazyDecoding = LazyEnabled();
    if (opts.NoLazyDecoding()) {
        lazyDecoding = false;
    }
    if (mi.lazyOffset.IsValid() && lazyDecoding) {
        return mi.unmarshalPointerLazy(b, p, groupTag, opts);
    }
    return mi.unmarshalPointerEager(b, p, groupTag, opts);
}

internal static (unmarshalOutput @out, error err) unmarshalPointerEager⁔(/*this*/ ref MessageInfo mi, slice<byte> b, pointer p, protowire.Number groupTag, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    var initialized = true;
    uint64 requiredMask = default;
    ж<map<int32, ExtensionField>> exts = default;

    presence presence = default;
    if (mi.presenceOffset.IsValid()) {
        presence = p.Apply(mi.presenceOffset).PresenceInfo();
    }

    nint start = len(b);
    while (len(b) > 0) {
        uint64 tag = default;
        if (b[0] < 0x80) {
            tag = (uint64)b[0];
            b = b[1..];
        } else if (len(b) >= 2 && b[1] < 128) {
            tag = (uint64)((byte)(b[0] & 0x7f)) + ((uint64)b[1] << 7);
            b = b[2..];
        } else {
            nint nΔ1 = default;
            (tag, nΔ1) = protowire.ConsumeVarint(b);
            if (nΔ1 < 0) {
                return (@out, errDecode);
            }
            b = b.slice(nΔ1);
        }
        protowire.Number num = default;
        var nΔ2 = tag >> 3; if (nΔ2 < (uint64)protowire.MinValidNumber || nΔ2 > (uint64)protowire.MaxValidNumber) {
            return (@out, errDecode);
        } else {
            num = (protowire.Number)(int32)nΔ2;
        }
        var wtyp = (protowire.Type)(int8)((tag & 7));

        if (wtyp == protowire.EndGroupType) {
            if (num != groupTag) {
                return (@out, errDecode);
            }
            groupTag = 0;
            break;
        }

        ж<coderFieldInfo> f = default;
        if ((nint)num < len(mi.denseCoderFields)) {
            f = mi.denseCoderFields[num];
        } else {
            f = mi.coderFields[num];
        }
        nint n = default;
        var errΔ1 = errUnknown;
        switch (ᐧ) {
        case {} when f != nil: {
            if (f.funcs.unmarshal == nil) {
                break;
            }
            unmarshalOutput o = default;
            var evalᴛ1 = p.Apply(f.offset);
            (o, errΔ1) = f.funcs.unmarshal(b, evalᴛ1, wtyp, f, opts);
            n = o.n;
            if (errΔ1 != nil) {
                break;
            }
            requiredMask |= (uint64)(f.validation.requiredBit);
            if (f.funcs.isInit != nil && !o.initialized) {
                initialized = false;
            }

            if (f.presenceIndex != noPresence) {
                presence.SetPresentUnatomic(f.presenceIndex, mi.presenceSize);
            }
            break;
        }
        default: {
            if (exts == nil && mi.extensionOffset.IsValid()) {
                exts = p.Apply(mi.extensionOffset).Extensions();
                if (exts.ValueSlot == nil) {
                    exts.ValueSlot = new map<int32, ExtensionField>();
                }
            }
            if (exts == nil) {
                break;
            }
            unmarshalOutput o = default;
            (o, errΔ1) = mi.unmarshalExtension(b, num, wtyp, exts.ValueSlot, opts);
            if (errΔ1 != nil) {
                break;
            }
            n = o.n;
            if (!o.initialized) {
                initialized = false;
            }
            break;
        }}

        if (errΔ1 != nil) {
            if (!AreEqual(errΔ1, errUnknown)) {
                return (@out, errΔ1);
            }
            n = protowire.ConsumeFieldValue(num, wtyp, b);
            if (n < 0) {
                return (@out, errDecode);
            }
            if (!opts.DiscardUnknown() && mi.unknownOffset.IsValid()) {
                var u = mi.mutableUnknownBytes(p);
                u.ValueSlot = protowire.AppendTag(u.ValueSlot, num, wtyp);
                u.ValueSlot = appendꓸꓸꓸ(u.ValueSlot, b.slice(0, n));
            }
        }
        b = b.slice(n);
    }
    if (groupTag != 0) {
        return (@out, errDecode);
    }
    if (mi.numRequiredFields > 0 && bits.OnesCount64(requiredMask) != (nint)mi.numRequiredFields) {
        initialized = false;
    }
    if (initialized) {
        @out.initialized = true;
    }
    @out.n = start - len(b);
    return (@out, default);
}

internal static (unmarshalOutput @out, error err) unmarshalExtension⁔(/*this*/ ref MessageInfo mi, slice<byte> b, protowire.Number num, protowire.Type wtyp, map<int32, ExtensionField> exts, unmarshalOptions opts) {
    unmarshalOutput @out = default;
    error err = default;

    ref var x = ref heap<ExtensionField>(exts[(int32)num], out var Ꮡx);
    var xt = x.Type();
    if (xt == nil) {
        error errΔ1 = default;
        (xt, errΔ1) = opts.resolver.FindExtensionByNumber(mi.Desc.FullName(), num);
        if (errΔ1 != nil) {
            if (AreEqual(errΔ1, protoregistry.NotFound)) {
                return (@out, errUnknown);
            }
            return (@out, errors.New("%v: unable to resolve extension %v: %v", mi.Desc.FullName(), num, errΔ1));
        }
    }
    var xi = getExtensionFieldInfo(xt);
    if (xi.funcs.unmarshal == nil) {
        return (@out, errUnknown);
    }
    if (flags.LazyUnmarshalExtensions) {
        if (opts.CanBeLazy() && x.canLazy(xt)) {
            var (outΔ1, valid) = skipExtension(b, ref (xi).DerefOrNull(), num, wtyp, opts);
            switch (valid) {
            case var ᴛ when ᴛ == ValidationValid: {
                if (outΔ1.initialized) {
                    x.appendLazyBytes(xt, xi, num, wtyp, b.slice(0, outΔ1.n));
                    exts[(int32)num] = x;
                    return (outΔ1, default);
                }
                break;
            }
            case var ᴛ when ᴛ == ValidationInvalid: {
                return (outΔ1, errDecode);
            }
            case var ᴛ when ᴛ == ValidationUnknown: {
                break;
            }}

        }
    }
    var ival = Ꮡx.Value();
    if (!ival.IsValid() && xi.unmarshalNeedsValue) {
        ival = xt.New();
    }
    (var v, @out, err) = xi.funcs.unmarshal(b, ival, num, wtyp, opts);
    if (err != nil) {
        return (@out, err);
    }
    if (xi.funcs.isInit == nil) {
        @out.initialized = true;
    }
    x.Set(xt, v);
    exts[(int32)num] = x;
    return (@out, default);
}

internal static (unmarshalOutput @out, ValidationStatus) skipExtension(slice<byte> b, ref extensionFieldInfo xi, protowire.Number num, protowire.Type wtyp, unmarshalOptions opts) {
    unmarshalOutput @out = default;

    if (xi.validation.mi == nil) {
        return (@out, ValidationUnknown);
    }
    xi.validation.mi.init();
    switch (xi.validation.typ) {
    case var ᴛ when ᴛ == validationTypeMessage: {
        if (wtyp != protowire.BytesType) {
            return (@out, ValidationUnknown);
        }
        var (v, n) = protowire.ConsumeBytes(b);
        if (n < 0) {
            return (@out, ValidationUnknown);
        }

        if (opts.Validated()) {
            @out.initialized = true;
            @out.n = n;
            return (@out, ValidationValid);
        }

        var (outΔ2, st) = xi.validation.mi.validate(v, 0, opts);
        outΔ2.n = n;
        return (outΔ2, st);
    }
    case var ᴛ when ᴛ == validationTypeGroup: {
        if (wtyp != protowire.StartGroupType) {
            return (@out, ValidationUnknown);
        }
        var (outΔ3, st) = xi.validation.mi.validate(b, num, opts);
        return (outΔ3, st);
    }
    default: {
        return (@out, ValidationUnknown);
    }}

}

} // end impl_package
