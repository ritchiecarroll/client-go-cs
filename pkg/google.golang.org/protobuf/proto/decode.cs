// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf;

using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;
using messageset = global::go.google.golang.org.protobuf.@internal.encoding.messageset_package;
using errors = global::go.google.golang.org.protobuf.@internal.errors_package;
using genid = global::go.google.golang.org.protobuf.@internal.genid_package;
using pragma = global::go.google.golang.org.protobuf.@internal.pragma_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using protoregistry = global::go.google.golang.org.protobuf.reflect.protoregistry_package;
using protoiface = global::go.google.golang.org.protobuf.runtime.protoiface_package;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.@internal.encoding;
using global::go.google.golang.org.protobuf.encoding;
using global::go.google.golang.org.protobuf.reflect;
using global::go.google.golang.org.protobuf.runtime;

partial class proto_package {


partial struct UnmarshalOptions {
    /*embed*/ public global::go.google.golang.org.protobuf.@internal.pragma_package.NoUnkeyedLiterals NoUnkeyedLiterals;
    public bool Merge;
    public bool AllowPartial;
    public bool DiscardUnknown;
    public google.golang.org.protobuf.reflect.protoreflect_package.unmarshalInputᴛ1_Resolver Resolver;
    public nint RecursionLimit;
    public bool NoLazyDecoding;
}

public static partial error Unmarshal(slice<byte> b, Message m) {
    var (_, err) = new UnmarshalOptions(RecursionLimit: protowire.DefaultRecursionLimit).unmarshal(b, m.ProtoReflect());
    return err;
}

internal static partial error Unmarshal⁔(/*this*/ UnmarshalOptions o, slice<byte> b, Message m) {
    if (o.RecursionLimit == 0) {
        o.RecursionLimit = protowire.DefaultRecursionLimit;
    }
    var (_, err) = o.unmarshal(b, m.ProtoReflect());
    return err;
}

internal static (protoifaceꓸUnmarshalOutput, error) UnmarshalState⁔(/*this*/ UnmarshalOptions o, protoifaceꓸUnmarshalInput @in) {
    if (o.RecursionLimit == 0) {
        o.RecursionLimit = protowire.DefaultRecursionLimit;
    }
    return o.unmarshal(@in.Buf, @in.Message);
}

internal static partial (protoifaceꓸUnmarshalOutput @out, error err) unmarshal⁔(/*this*/ UnmarshalOptions o, slice<byte> b, protoreflect.Message m) {
    protoifaceꓸUnmarshalOutput @out = new(nil);
    error err = default;

    if (o.Resolver == nil) {
        o.Resolver = new protoregistry_TypesжunmarshalInputᴛ1_Resolver(protoregistry.GlobalTypes);
    }
    if (!o.Merge) {
        Reset(m.Interface());
    }
    var allowPartial = o.AllowPartial;
    o.Merge = true;
    o.AllowPartial = true;
    var methods = protoMethods(m);
    if (methods != nil && (~methods).Unmarshal != nil && !(o.DiscardUnknown && (protoifaceꓸSupportFlags)((~methods).Flags & protoiface.SupportUnmarshalDiscardUnknown) == 0)) {
        var @in = new protoifaceꓸUnmarshalInput(
            Message: m,
            Buf: b,
            Resolver: o.Resolver,
            Depth: o.RecursionLimit
        );
        if (o.DiscardUnknown) {
            @in.Flags |= (protoifaceꓸUnmarshalInputFlags)(protoiface.UnmarshalDiscardUnknown);
        }

        if (!allowPartial) {
            @in.Flags |= (protoifaceꓸUnmarshalInputFlags)(protoiface.UnmarshalCheckRequired);
        }
        if (o.NoLazyDecoding) {
            @in.Flags |= (protoifaceꓸUnmarshalInputFlags)(protoiface.UnmarshalNoLazyDecoding);
        }

        (@out, err) = (~methods).Unmarshal(@in);
    } else {
        o.RecursionLimit--; if (o.RecursionLimit < 0) {
            return (@out, errRecursionDepth);
        }
        err = o.unmarshalMessageSlow(b, m);
    }
    if (err != nil) {
        return (@out, err);
    }
    if (allowPartial || ((protoifaceꓸUnmarshalOutputFlags)(@out.Flags & protoiface.UnmarshalInitialized) != 0)) {
        return (@out, default);
    }
    return (@out, checkInitialized(m));
}

internal static error unmarshalMessage⁔(/*this*/ UnmarshalOptions o, slice<byte> b, protoreflect.Message m) {
    var (_, err) = o.unmarshal(b, m);
    return err;
}

internal static error unmarshalMessageSlow⁔(/*this*/ UnmarshalOptions o, slice<byte> b, protoreflect.Message m) {
    var md = m.Descriptor();
    if (messageset.IsMessageSet(md)) {
        return o.unmarshalMessageSet(b, m);
    }
    var fields = md.Fields();
    while (len(b) > 0) {
        var (num, wtyp, tagLen) = protowire.ConsumeTag(b);
        if (tagLen < 0) {
            return errDecode;
        }
        if (num > protowire.MaxValidNumber) {
            return errDecode;
        }

        var fd = fields.ByNumber(num);
        if (fd == nil && md.ExtensionRanges().Has(num)) {
            var (extType, errΔ1) = o.Resolver.FindExtensionByNumber(md.FullName(), num);
            if (errΔ1 != nil && !AreEqual(errΔ1, protoregistry.NotFound)) {
                return errors.New("%v: unable to resolve extension %v: %v", md.FullName(), num, errΔ1);
            }
            if (extType != nil) {
                fd = extType.TypeDescriptor();
            }
        }
        error err = default;
        if (fd == nil) {
            err = errUnknown;
        }

        nint valLen = default;
        switch (ᐧ) {
        case {} when err != nil: {
            break;
        }
        case {} when fd.IsList(): {
            (valLen, err) = o.unmarshalList(b.slice(tagLen), wtyp, m.Mutable(fd).List(), fd);
            break;
        }
        case {} when fd.IsMap(): {
            (valLen, err) = o.unmarshalMap(b.slice(tagLen), wtyp, m.Mutable(fd).Map(), fd);
            break;
        }
        default: {
            (valLen, err) = o.unmarshalSingular(b.slice(tagLen), wtyp, m, fd);
            break;
        }}

        if (err != nil) {
            if (!AreEqual(err, errUnknown)) {
                return err;
            }
            valLen = protowire.ConsumeFieldValue(num, wtyp, b.slice(tagLen));
            if (valLen < 0) {
                return errDecode;
            }
            if (!o.DiscardUnknown) {
                m.SetUnknown(appendꓸꓸꓸ(m.GetUnknown(), b.slice(0, tagLen + valLen)));
            }
        }
        b = b.slice(tagLen + valLen);
    }
    return default;
}

internal static (nint n, error err) unmarshalSingular⁔(/*this*/ UnmarshalOptions o, slice<byte> b, protowire.Type wtyp, protoreflect.Message m, protoreflect.FieldDescriptor fd) {
    nint n = default;
    error err = default;

    (var v, n, err) = o.unmarshalScalar(b, wtyp, fd);
    if (err != nil) {
        return (0, err);
    }
    switch (fd.Kind()) {
    case var ᴛ when ᴛ == protoreflect.GroupKind || ᴛ == protoreflect.MessageKind: {
        var m2 = m.Mutable(fd).Message();
        var errΔ2 = o.unmarshalMessage(v.Bytes(), m2); if (errΔ2 != nil) {
            return (n, errΔ2);
        }
        break;
    }
    default: {
        m.Set(fd, v);
        break;
    }}

    return (n, default);
}

internal static (nint n, error err) unmarshalMap⁔(/*this*/ UnmarshalOptions o, slice<byte> b, protowire.Type wtyp, protoreflect.Map mapv, protoreflect.FieldDescriptor fd) {
    nint n = default;
    error err = default;

    o.RecursionLimit--; if (o.RecursionLimit < 0) {
        return (0, errRecursionDepth);
    }
    if (wtyp != protowire.BytesType) {
        return (0, errUnknown);
    }
    (b, n) = protowire.ConsumeBytes(b);
    if (n < 0) {
        return (0, errDecode);
    }
    protoreflect.FieldDescriptor keyField = fd.MapKey();
    protoreflect.FieldDescriptor valField = fd.MapValue();
    protoreflect.Value key = new(nil);
    protoreflect.Value val = new(nil);
    bool haveKey = default;
    bool haveVal = default;
    switch (valField.Kind()) {
    case var ᴛ when ᴛ == protoreflect.GroupKind || ᴛ == protoreflect.MessageKind: {
        val = mapv.NewValue();
        break;
    }}

    while (len(b) > 0) {
        var (num, wtypΔ1, nΔ1) = protowire.ConsumeTag(b);
        if (nΔ1 < 0) {
            return (0, errDecode);
        }
        if (num > protowire.MaxValidNumber) {
            return (0, errDecode);
        }
        b = b.slice(nΔ1);
        err = errUnknown;
        switch (num) {
        case var ᴛ when ᴛ == genid.MapEntry_Key_field_number: {
            (key, nΔ1, err) = o.unmarshalScalar(b, wtypΔ1, keyField);
            if (err != nil) {
                break;
            }
            haveKey = true;
            break;
        }
        case var ᴛ when ᴛ == genid.MapEntry_Value_field_number: {
            protoreflect.Value v = new(nil);
            (v, nΔ1, err) = o.unmarshalScalar(b, wtypΔ1, valField);
            if (err != nil) {
                break;
            }
            switch (valField.Kind()) {
            case var ᴛ2 when ᴛ2 == protoreflect.GroupKind || ᴛ2 == protoreflect.MessageKind: {
                var errΔ4 = o.unmarshalMessage(v.Bytes(), val.Message()); if (errΔ4 != nil) {
                    return (0, errΔ4);
                }
                break;
            }
            default: {
                val = v;
                break;
            }}

            haveVal = true;
            break;
        }}

        if (AreEqual(err, errUnknown)) {
            nΔ1 = protowire.ConsumeFieldValue(num, wtypΔ1, b);
            if (nΔ1 < 0) {
                return (0, errDecode);
            }
        } else if (err != nil) {
            return (0, err);
        }
        b = b.slice(nΔ1);
    }
    if (!haveKey) {
        key = keyField.Default();
    }
    if (!haveVal) {
        switch (valField.Kind()) {
        case var ᴛ when ᴛ == protoreflect.GroupKind || ᴛ == protoreflect.MessageKind: {
            break;
        }
        default: {
            val = valField.Default();
            break;
        }}

    }
    mapv.Set(key.MapKey(), val);
    return (n, default);
}

internal static error errUnknown = errors.New("BUG: internal error (unknown)");

internal static error errDecode = errors.New("cannot parse invalid wire-format data");

internal static error errRecursionDepth = errors.New("exceeded maximum recursion depth");

} // end proto_package
