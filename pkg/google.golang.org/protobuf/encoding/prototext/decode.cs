// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.encoding;

using fmt = fmt_package;
using utf8 = unicode.utf8_package;
using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;
using messageset = global::go.google.golang.org.protobuf.@internal.encoding.messageset_package;
using text = global::go.google.golang.org.protobuf.@internal.encoding.text_package;
using errors = global::go.google.golang.org.protobuf.@internal.errors_package;
using flags = global::go.google.golang.org.protobuf.@internal.flags_package;
using genid = global::go.google.golang.org.protobuf.@internal.genid_package;
using pragma = global::go.google.golang.org.protobuf.@internal.pragma_package;
using set = global::go.google.golang.org.protobuf.@internal.set_package;
using strs = global::go.google.golang.org.protobuf.@internal.strs_package;
using proto = global::go.google.golang.org.protobuf.proto_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using protoregistry = global::go.google.golang.org.protobuf.reflect.protoregistry_package;
using global::go.google.golang.org.protobuf;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.@internal.encoding;
using global::go.google.golang.org.protobuf.encoding;
using global::go.google.golang.org.protobuf.reflect;
using unicode;
using ꓸꓸꓸany = variadic<any>;

partial class prototext_package {

public static error Unmarshal(slice<byte> b, protoreflect.ProtoMessage m) {
    return new UnmarshalOptions().Unmarshal(b, m);
}

partial interface UnmarshalOptions_Resolver /*dyn*/ :
    protoregistry.MessageTypeResolver,
    protoregistry.ExtensionTypeResolver
{
}

partial struct UnmarshalOptions {
    /*embed*/ public global::go.google.golang.org.protobuf.@internal.pragma_package.NoUnkeyedLiterals NoUnkeyedLiterals;
    public bool AllowPartial;
    public bool DiscardUnknown;
    public UnmarshalOptions_Resolver Resolver;
    public nint RecursionLimit;
}

internal static error Unmarshal⁔(/*this*/ UnmarshalOptions o, slice<byte> b, protoreflect.ProtoMessage m) {
    if (o.RecursionLimit == 0) {
        o.RecursionLimit = protowire.DefaultRecursionLimit;
    }
    return o.unmarshal(b, m);
}

internal static partial error unmarshal⁔(/*this*/ UnmarshalOptions o, slice<byte> b, protoreflect.ProtoMessage m) {
    proto.Reset(m);

    if (o.Resolver == nil) {
        o.Resolver = new protoregistry_TypesжUnmarshalOptions_Resolver(protoregistry.GlobalTypes);
    }

    var dec = new decoder(text.NewDecoder(b), o);
    var err = dec.unmarshalMessage(m.ProtoReflect(), false); if (err != nil) {
        return err;
    }
    if (o.AllowPartial) {
        return default;
    }
    return proto.CheckInitialized(m);
}

partial struct decoder {
    /*embed*/ public ж<global::go.google.golang.org.protobuf.@internal.encoding.text_package.Decoder> Decoder;
    internal UnmarshalOptions opts;
}

internal static error newError⁔(/*this*/ decoder d, nint pos, @string f, params ꓸꓸꓸany xʗp) {
    var x = xʗp;

    var (line, column) = d.Decoder.Position(pos);
    @string head = fmt.Sprintf("(line %d:%d): "u8, line, column);
    return errors.New(head + f, x.ꓸꓸꓸ);
}

internal static error unexpectedTokenError⁔(/*this*/ decoder d, text.Token tok) {
    return d.syntaxError(tok.Pos(), "unexpected token: %s", tok.RawString());
}

internal static error syntaxError⁔(/*this*/ decoder d, nint pos, @string f, params ꓸꓸꓸany xʗp) {
    var x = xʗp;

    var (line, column) = d.Decoder.Position(pos);
    @string head = fmt.Sprintf("syntax error (line %d:%d): "u8, line, column);
    return errors.New(head + f, x.ꓸꓸꓸ);
}

internal static error errRecursionDepth = errors.New("exceeded maximum recursion depth");

internal static error unmarshalMessage⁔(/*this*/ decoder d, protoreflect.Message m, bool checkDelims) {
    d.opts.RecursionLimit--; if (d.opts.RecursionLimit < 0) {
        return errRecursionDepth;
    }

    var messageDesc = m.Descriptor();
    if (!flags.ProtoLegacy && messageset.IsMessageSet(messageDesc)) {
        return errors.New("no support for proto1 MessageSets");
    }

    if (messageDesc.FullName() == genid.Any_message_fullname) {
        return d.unmarshalAny(m, checkDelims);
    }

    if (checkDelims) {
        var (tok, err) = d.Decoder.Read();
        if (err != nil) {
            return err;
        }

        if (tok.Kind() != text.MessageOpen) {
            return d.unexpectedTokenError(tok);
        }
    }

    ref var seenNums = ref heap(new set.Ints(), out var ᏑseenNums);
    ref var seenOneofs = ref heap(new set.Ints(), out var ᏑseenOneofs);
    var fieldDescs = messageDesc.Fields();

    for (;;) {
        var (tok, err) = d.Decoder.Read();
        if (err != nil) {
            return err;
        }
        var typ = tok.Kind();
        switch (typ) {
        case var ᴛ when ᴛ == text.Name: {
            break;
        }
        case var ᴛ when ᴛ == text.EOF: {
            if (checkDelims) {
                return text.ErrUnexpectedEOF;
            }
            return default;
        }
        default: {
            if (checkDelims && typ == text.MessageClose) {
                return default;
            }
            return d.unexpectedTokenError(tok);
        }}

        protoreflect.Name name = default;
        protoreflect.FieldDescriptor fd = default;
        protoreflect.ExtensionType xt = default;
        error xtErr = default;
        bool isFieldNumberName = default;

        switch (tok.NameKind()) {
        case var ᴛ when ᴛ == text.IdentName: {
            name = (protoreflect.Name)tok.IdentName();
            fd = fieldDescs.ByTextName((@string)name);
            break;
        }
        case var ᴛ when ᴛ == text.TypeName: {
            var evalᴛ1 = tok.TypeName();
            (xt, xtErr) = d.opts.Resolver.FindExtensionByName((protoreflect.FullName)evalᴛ1);
            break;
        }
        case var ᴛ when ᴛ == text.FieldNumber: {
            isFieldNumberName = true;
            var num = (protowire.Number)tok.FieldNumber();
            if (!num.IsValid()) {
                var evalᴛ2 = tok.Pos();
                return d.newError(evalᴛ2, "invalid field number: %d", num);
            }
            fd = fieldDescs.ByNumber(num);
            if (fd == nil) {
                var evalᴛ3 = messageDesc.FullName();
                (xt, xtErr) = d.opts.Resolver.FindExtensionByNumber(evalᴛ3, num);
            }
            break;
        }}

        if (xt != nil) {
            fd = xt.TypeDescriptor();
            if (!messageDesc.ExtensionRanges().Has(fd.Number()) || fd.ContainingMessage().FullName() != messageDesc.FullName()) {
                var evalᴛ4 = tok.Pos();
                var evalᴛ5 = messageDesc.FullName();
                var evalᴛ6 = fd.FullName();
                return d.newError(evalᴛ4, "message %v cannot be extended by %v", evalᴛ5, evalᴛ6);
            }
        } else if (xtErr != nil && !AreEqual(xtErr, protoregistry.NotFound)) {
            var evalᴛ7 = tok.Pos();
            var evalᴛ8 = tok.RawString();
            return d.newError(evalᴛ7, "unable to resolve [%s]: %v", evalᴛ8, xtErr);
        }

        if (fd == nil) {
            if (d.opts.DiscardUnknown || messageDesc.ReservedNames().Has(name)) {
                d.skipValue();
                continue;
            }
            var evalᴛ9 = tok.Pos();
            var evalᴛ10 = tok.RawString();
            return d.newError(evalᴛ9, "unknown field: %v", evalᴛ10);
        }

        if (isFieldNumberName) {
            var evalᴛ11 = tok.Pos();
            var evalᴛ12 = tok.RawString();
            return d.newError(evalᴛ11, "cannot specify field by number: %v", evalᴛ12);
        }

        switch (ᐧ) {
        case {} when fd.IsList(): {
            var kind = fd.Kind();
            if (kind != protoreflect.MessageKind && kind != protoreflect.GroupKind && !tok.HasSeparator()) {
                var evalᴛ13 = tok.Pos();
                return d.syntaxError(evalᴛ13, "missing field separator :");
            }

            var list = m.Mutable(fd).List();
            var errΔ4 = d.unmarshalList(fd, list); if (errΔ4 != nil) {
                return errΔ4;
            }
            break;
        }
        case {} when fd.IsMap(): {
            var mmap = m.Mutable(fd).Map();
            var errΔ5 = d.unmarshalMap(fd, mmap); if (errΔ5 != nil) {
                return errΔ5;
            }
            break;
        }
        default: {
            var kind = fd.Kind();
            if (kind != protoreflect.MessageKind && kind != protoreflect.GroupKind && !tok.HasSeparator()) {
                var evalᴛ14 = tok.Pos();
                return d.syntaxError(evalᴛ14, "missing field separator :");
            }

            var od = fd.ContainingOneof(); if (od != nil) {
                var idx = (uint64)od.Index();
                if (seenOneofs.Has(idx)) {
                    var evalᴛ15 = tok.Pos();
                    var evalᴛ16 = tok.RawString();
                    var evalᴛ17 = od.FullName();
                    return d.newError(evalᴛ15, "error parsing %q, oneof %v is already set", evalᴛ16, evalᴛ17);
                }
                ᏑseenOneofs.Set(idx);
            }

            var num = (uint64)fd.Number();
            if (seenNums.Has(num)) {
                var evalᴛ18 = tok.Pos();
                var evalᴛ19 = tok.RawString();
                return d.newError(evalᴛ18, "non-repeated field %q is repeated", evalᴛ19);
            }

            var errΔ6 = d.unmarshalSingular(fd, m); if (errΔ6 != nil) {
                return errΔ6;
            }
            ᏑseenNums.Set(num);
            break;
        }}

    }

    return default;
}

internal static error unmarshalSingular⁔(/*this*/ decoder d, protoreflect.FieldDescriptor fd, protoreflect.Message m) {
    protoreflect.Value val = new(nil);
    error err = default;
    switch (fd.Kind()) {
    case var ᴛ when ᴛ == protoreflect.MessageKind || ᴛ == protoreflect.GroupKind: {
        val = m.NewField(fd);
        err = d.unmarshalMessage(val.Message(), true);
        break;
    }
    default: {
        (val, err) = d.unmarshalScalar(fd);
        break;
    }}

    if (err == nil) {
        m.Set(fd, val);
    }
    return err;
}

internal static (protoreflect.Value, error) unmarshalScalar⁔(/*this*/ decoder d, protoreflect.FieldDescriptor fd) {
    var (tok, err) = d.Decoder.Read();
    if (err != nil) {
        return (new protoreflect.Value(), err);
    }

    if (tok.Kind() != text.Scalar) {
        return (new protoreflect.Value(), d.unexpectedTokenError(tok));
    }

    var kind = fd.Kind();
    switch (kind) {
    case var ᴛ when ᴛ == protoreflect.BoolKind: {
        {
            var (b, ok) = tok.Bool(); if (ok) {
                return (protoreflect.ValueOfBool(b), default);
            }
        }
        break;
    }
    case var ᴛ when ᴛ == protoreflect.Int32Kind || ᴛ == protoreflect.Sint32Kind || ᴛ == protoreflect.Sfixed32Kind: {
        {
            var (n, ok) = tok.Int32(); if (ok) {
                return (protoreflect.ValueOfInt32(n), default);
            }
        }
        break;
    }
    case var ᴛ when ᴛ == protoreflect.Int64Kind || ᴛ == protoreflect.Sint64Kind || ᴛ == protoreflect.Sfixed64Kind: {
        {
            var (n, ok) = tok.Int64(); if (ok) {
                return (protoreflect.ValueOfInt64(n), default);
            }
        }
        break;
    }
    case var ᴛ when ᴛ == protoreflect.Uint32Kind || ᴛ == protoreflect.Fixed32Kind: {
        {
            var (n, ok) = tok.Uint32(); if (ok) {
                return (protoreflect.ValueOfUint32(n), default);
            }
        }
        break;
    }
    case var ᴛ when ᴛ == protoreflect.Uint64Kind || ᴛ == protoreflect.Fixed64Kind: {
        {
            var (n, ok) = tok.Uint64(); if (ok) {
                return (protoreflect.ValueOfUint64(n), default);
            }
        }
        break;
    }
    case var ᴛ when ᴛ == protoreflect.FloatKind: {
        {
            var (n, ok) = tok.Float32(); if (ok) {
                return (protoreflect.ValueOfFloat32(n), default);
            }
        }
        break;
    }
    case var ᴛ when ᴛ == protoreflect.DoubleKind: {
        {
            var (n, ok) = tok.Float64(); if (ok) {
                return (protoreflect.ValueOfFloat64(n), default);
            }
        }
        break;
    }
    case var ᴛ when ᴛ == protoreflect.StringKind: {
        {
            var (s, ok) = tok.String(); if (ok) {
                if (strs.EnforceUTF8(fd) && !utf8.ValidString(s)) {
                    var evalᴛ1 = tok.Pos();
                    return (new protoreflect.Value(), d.newError(evalᴛ1, "contains invalid UTF-8"));
                }
                return (protoreflect.ValueOfString(s), default);
            }
        }
        break;
    }
    case var ᴛ when ᴛ == protoreflect.BytesKind: {
        {
            var (b, ok) = tok.String(); if (ok) {
                return (protoreflect.ValueOfBytes(slice<byte>(b)), default);
            }
        }
        break;
    }
    case var ᴛ when ᴛ == protoreflect.EnumKind: {
        {
            var (lit, ok) = tok.Enum(); if (ok) {
                var enumVal = fd.Enum().Values().ByName((protoreflect.Name)lit); if (enumVal != nil) {
                    return (protoreflect.ValueOfEnum(enumVal.Number()), default);
                }
            }
        }
        {
            var (num, ok) = tok.Int32(); if (ok) {
                return (protoreflect.ValueOfEnum((protoreflect.EnumNumber)num), default);
            }
        }
        break;
    }
    default: {
        throw panic(fmt.Sprintf("invalid scalar kind %v"u8, kind));
        break;
    }}

    var evalᴛ2 = tok.Pos();
    var evalᴛ3 = tok.RawString();
    return (new protoreflect.Value(), d.newError(evalᴛ2, "invalid value for %v type: %v", kind, evalᴛ3));
}

internal static error unmarshalList⁔(/*this*/ decoder d, protoreflect.FieldDescriptor fd, protoreflect.List list) {
    var (tok, err) = d.Decoder.Peek();
    if (err != nil) {
        return err;
    }

    switch (fd.Kind()) {
    case var ᴛ when ᴛ == protoreflect.MessageKind || ᴛ == protoreflect.GroupKind: {
        switch (tok.Kind()) {
        case var ᴛ2 when ᴛ2 == text.ListOpen: {
            d.Decoder.Read();
            for (;;) {
                var (tokΔ6, errΔ21) = d.Decoder.Peek();
                if (errΔ21 != nil) {
                    return errΔ21;
                }

                switch (tokΔ6.Kind()) {
                case var ᴛ3 when ᴛ3 == text.ListClose: {
                    d.Decoder.Read();
                    return default;
                }
                case var ᴛ3 when ᴛ3 == text.MessageOpen: {
                    var pval = list.NewElement();
                    var evalᴛ1 = pval.Message();
                    var errΔ23 = d.unmarshalMessage(evalᴛ1, true); if (errΔ23 != nil) {
                        return errΔ23;
                    }
                    list.Append(pval);
                    break;
                }
                default: {
                    return d.unexpectedTokenError(tokΔ6);
                }}

            }
            break;
        }
        case var ᴛ2 when ᴛ2 == text.MessageOpen: {
            var pval = list.NewElement();
            var evalᴛ2 = pval.Message();
            var errΔ24 = d.unmarshalMessage(evalᴛ2, true); if (errΔ24 != nil) {
                return errΔ24;
            }
            list.Append(pval);
            return default;
        }}

        break;
    }
    default: {
        switch (tok.Kind()) {
        case var ᴛ2 when ᴛ2 == text.ListOpen: {
            d.Decoder.Read();
            for (;;) {
                var (tokΔ8, errΔ29) = d.Decoder.Peek();
                if (errΔ29 != nil) {
                    return errΔ29;
                }

                switch (tokΔ8.Kind()) {
                case var ᴛ3 when ᴛ3 == text.ListClose: {
                    d.Decoder.Read();
                    return default;
                }
                case var ᴛ3 when ᴛ3 == text.Scalar: {
                    var (pval, errΔ31) = d.unmarshalScalar(fd);
                    if (errΔ31 != nil) {
                        return errΔ31;
                    }
                    list.Append(pval);
                    break;
                }
                default: {
                    return d.unexpectedTokenError(tokΔ8);
                }}

            }
            break;
        }
        case var ᴛ2 when ᴛ2 == text.Scalar: {
            var (pval, errΔ32) = d.unmarshalScalar(fd);
            if (errΔ32 != nil) {
                return errΔ32;
            }
            list.Append(pval);
            return default;
        }}

        break;
    }}

    return d.unexpectedTokenError(tok);
}

internal static error unmarshalMap⁔(/*this*/ decoder d, protoreflect.FieldDescriptor fd, protoreflect.Map mmap) {
    d.opts.RecursionLimit--; if (d.opts.RecursionLimit < 0) {
        return errRecursionDepth;
    }

    Func<(protoreflect.Value, error)> unmarshalMapValue = default;
    switch (fd.MapValue().Kind()) {
    case var ᴛ when ᴛ == protoreflect.MessageKind || ᴛ == protoreflect.GroupKind: {
        var dʗ1 = d;
        unmarshalMapValue = [GoFunc("decoder.unmarshalMap.func1")] () => {
            var pval = mmap.NewValue();
            var evalᴛ1 = pval.Message();
            var errΔ2 = dʗ1.unmarshalMessage(evalᴛ1, true); if (errΔ2 != nil) {
                return (new protoreflect.Value(), errΔ2);
            }
            return (pval, default);
        };
        break;
    }
    default: {
        var dʗ2 = d;
        unmarshalMapValue = [GoFunc("decoder.unmarshalMap.func2")] () => {
            var evalᴛ2 = fd.MapValue();
            return dʗ2.unmarshalScalar(evalᴛ2);
        };
        break;
    }}

    var (tok, err) = d.Decoder.Read();
    if (err != nil) {
        return err;
    }
    switch (tok.Kind()) {
    case var ᴛ when ᴛ == text.MessageOpen: {
        return d.unmarshalMapEntry(fd, mmap, unmarshalMapValue);
    }
    case var ᴛ when ᴛ == text.ListOpen: {
        for (;;) {
            var (tokΔ2, errΔ6) = d.Decoder.Read();
            if (errΔ6 != nil) {
                return errΔ6;
            }
            switch (tokΔ2.Kind()) {
            case var ᴛ2 when ᴛ2 == text.ListClose: {
                return default;
            }
            case var ᴛ2 when ᴛ2 == text.MessageOpen: {
                var errΔ8 = d.unmarshalMapEntry(fd, mmap, unmarshalMapValue); if (errΔ8 != nil) {
                    return errΔ8;
                }
                break;
            }
            default: {
                return d.unexpectedTokenError(tokΔ2);
            }}

        }
        break;
    }
    default: {
        return d.unexpectedTokenError(tok);
    }}

}

internal static error unmarshalMapEntry⁔(/*this*/ decoder d, protoreflect.FieldDescriptor fd, protoreflect.Map mmap, Func<(protoreflect.Value, error)> unmarshalMapValue) {
    protoreflect.MapKey key = new(nil);
    protoreflect.Value pval = new(nil);
Loop:
    for (;;) {
        var (tok, err) = d.Decoder.Read();
        if (err != nil) {
            return err;
        }
        switch (tok.Kind()) {
        case var ᴛ when ᴛ == text.Name: {
            if (tok.NameKind() != text.IdentName) {
                if (!d.opts.DiscardUnknown) {
                    var evalᴛ1 = tok.Pos();
                    var evalᴛ2 = tok.RawString();
                    return d.newError(evalᴛ1, "unknown map entry field %q", evalᴛ2);
                }
                d.skipValue();
                goto continue_Loop;
            }
            break;
        }
        case var ᴛ when ᴛ == text.MessageClose: {
            goto break_Loop;
            break;
        }
        default: {
            return d.unexpectedTokenError(tok);
        }}

        protoreflect.Name name = (protoreflect.Name)tok.IdentName();
        switch (ᐧ) {
        case {} when name == genid.MapEntry_Key_field_name: {
            if (!tok.HasSeparator()) {
                var evalᴛ3 = tok.Pos();
                return d.syntaxError(evalᴛ3, "missing field separator :");
            }
            if (key.IsValid()) {
                var evalᴛ4 = tok.Pos();
                return d.newError(evalᴛ4, "map entry %q cannot be repeated", name);
            }
            var evalᴛ5 = fd.MapKey();
            var (val, errΔ2) = d.unmarshalScalar(evalᴛ5);
            if (errΔ2 != nil) {
                return errΔ2;
            }
            key = val.MapKey();
            break;
        }
        case {} when name == genid.MapEntry_Value_field_name: {
            var kind = fd.MapValue().Kind(); if ((kind != protoreflect.MessageKind) && (kind != protoreflect.GroupKind)) {
                if (!tok.HasSeparator()) {
                    var evalᴛ6 = tok.Pos();
                    return d.syntaxError(evalᴛ6, "missing field separator :");
                }
            }
            if (pval.IsValid()) {
                var evalᴛ7 = tok.Pos();
                return d.newError(evalᴛ7, "map entry %q cannot be repeated", name);
            }
            (pval, err) = unmarshalMapValue();
            if (err != nil) {
                return err;
            }
            break;
        }
        default: {
            if (!d.opts.DiscardUnknown) {
                var evalᴛ8 = tok.Pos();
                return d.newError(evalᴛ8, "unknown map entry field %q", name);
            }
            d.skipValue();
            break;
        }}

continue_Loop:;
    }
break_Loop:;

    if (!key.IsValid()) {
        key = fd.MapKey().Default().MapKey();
    }
    if (!pval.IsValid()) {
        switch (fd.MapValue().Kind()) {
        case var ᴛ when ᴛ == protoreflect.MessageKind || ᴛ == protoreflect.GroupKind: {
            pval = mmap.NewValue();
            break;
        }
        default: {
            pval = fd.MapValue().Default();
            break;
        }}

    }
    mmap.Set(key, pval);
    return default;
}

internal static error unmarshalAny⁔(/*this*/ decoder d, protoreflect.Message m, bool checkDelims) {
    @string typeURL = default;
    slice<byte> bValue = default;
    bool seenTypeUrl = default;
    bool seenValue = default;
    bool isExpanded = default;

    if (checkDelims) {
        var (tok, err) = d.Decoder.Read();
        if (err != nil) {
            return err;
        }

        if (tok.Kind() != text.MessageOpen) {
            return d.unexpectedTokenError(tok);
        }
    }

Loop:
    for (;;) {
        var (tok, err) = d.Decoder.Read();
        if (err != nil) {
            return err;
        }
        var typ = tok.Kind(); if (typ != text.Name) {
            if (checkDelims) {
                if (typ == text.MessageClose) {
                    goto break_Loop;
                }
            } else if (typ == text.EOF) {
                goto break_Loop;
            }
            return d.unexpectedTokenError(tok);
        }

        switch (tok.NameKind()) {
        case var ᴛ when ᴛ == text.IdentName: {
            if (!tok.HasSeparator()) {
                var evalᴛ1 = tok.Pos();
                return d.syntaxError(evalᴛ1, "missing field separator :");
            }

            protoreflect.Name name = (protoreflect.Name)tok.IdentName();
            switch (ᐧ) {
            case {} when name == genid.Any_TypeUrl_field_name: {
                if (seenTypeUrl) {
                    var evalᴛ2 = tok.Pos();
                    return d.newError(evalᴛ2, "duplicate %v field", genid.Any_TypeUrl_field_fullname);
                }
                if (isExpanded) {
                    var evalᴛ3 = tok.Pos();
                    return d.newError(evalᴛ3, "conflict with [%s] field", typeURL);
                }
                var (tokΔ5, errΔ6) = d.Decoder.Read();
                if (errΔ6 != nil) {
                    return errΔ6;
                }
                bool ok = default;
                (typeURL, ok) = tokΔ5.String();
                if (!ok) {
                    var evalᴛ4 = tokΔ5.Pos();
                    var evalᴛ5 = tokΔ5.RawString();
                    return d.newError(evalᴛ4, "invalid %v field value: %v", genid.Any_TypeUrl_field_fullname, evalᴛ5);
                }
                seenTypeUrl = true;
                break;
            }
            case {} when name == genid.Any_Value_field_name: {
                if (seenValue) {
                    var evalᴛ6 = tok.Pos();
                    return d.newError(evalᴛ6, "duplicate %v field", genid.Any_Value_field_fullname);
                }
                if (isExpanded) {
                    var evalᴛ7 = tok.Pos();
                    return d.newError(evalᴛ7, "conflict with [%s] field", typeURL);
                }
                var (tokΔ6, errΔ7) = d.Decoder.Read();
                if (errΔ7 != nil) {
                    return errΔ7;
                }
                var (s, ok) = tokΔ6.String();
                if (!ok) {
                    var evalᴛ8 = tokΔ6.Pos();
                    var evalᴛ9 = tokΔ6.RawString();
                    return d.newError(evalᴛ8, "invalid %v field value: %v", genid.Any_Value_field_fullname, evalᴛ9);
                }
                bValue = slice<byte>(s);
                seenValue = true;
                break;
            }
            default: {
                if (!d.opts.DiscardUnknown) {
                    var evalᴛ10 = tok.Pos();
                    var evalᴛ11 = tok.RawString();
                    return d.newError(evalᴛ10, "invalid field name %q in %v message", evalᴛ11, genid.Any_message_fullname);
                }
                break;
            }}

            break;
        }
        case var ᴛ when ᴛ == text.TypeName: {
            if (isExpanded) {
                var evalᴛ12 = tok.Pos();
                return d.newError(evalᴛ12, "cannot have more than one type");
            }
            if (seenTypeUrl) {
                var evalᴛ13 = tok.Pos();
                return d.newError(evalᴛ13, "conflict with type_url field");
            }
            typeURL = tok.TypeName();
            error errΔ8 = default;
            var evalᴛ14 = tok.Pos();
            (bValue, errΔ8) = d.unmarshalExpandedAny(typeURL, evalᴛ14);
            if (errΔ8 != nil) {
                return errΔ8;
            }
            isExpanded = true;
            break;
        }
        default: {
            if (!d.opts.DiscardUnknown) {
                var evalᴛ15 = tok.Pos();
                var evalᴛ16 = tok.RawString();
                return d.newError(evalᴛ15, "invalid field name %q in %v message", evalᴛ16, genid.Any_message_fullname);
            }
            break;
        }}

continue_Loop:;
    }
break_Loop:;

    var fds = m.Descriptor().Fields();
    if (len(typeURL) > 0) {
        m.Set(fds.ByNumber(genid.Any_TypeUrl_field_number), protoreflect.ValueOfString(typeURL));
    }
    if (len(bValue) > 0) {
        m.Set(fds.ByNumber(genid.Any_Value_field_number), protoreflect.ValueOfBytes(bValue));
    }
    return default;
}

internal static partial (slice<byte>, error) unmarshalExpandedAny⁔(/*this*/ decoder d, @string typeURL, nint pos) {
    var (mt, err) = d.opts.Resolver.FindMessageByURL(typeURL);
    if (err != nil) {
        return (default, d.newError(pos, "unable to resolve message [%v]: %v", typeURL, err));
    }
    var m = mt.New();
    var errΔ1 = d.unmarshalMessage(m, true); if (errΔ1 != nil) {
        return (default, errΔ1);
    }
    (var b, err) = new proto.MarshalOptions(
        AllowPartial: true,
        Deterministic: true
    ).Marshal(m.Interface());
    if (err != nil) {
        return (default, d.newError(pos, "error in marshaling message into Any.value: %v", err));
    }
    return (b, default);
}

internal static error skipValue⁔(/*this*/ decoder d) {
    var (tok, err) = d.Decoder.Read();
    if (err != nil) {
        return err;
    }
    switch (tok.Kind()) {
    case var ᴛ when ᴛ == text.MessageOpen: {
        return d.skipMessageValue();
    }
    case var ᴛ when ᴛ == text.ListOpen: {
        for (;;) {
            var (tokΔ2, errΔ4) = d.Decoder.Read();
            if (errΔ4 != nil) {
                return errΔ4;
            }
            switch (tokΔ2.Kind()) {
            case var ᴛ2 when ᴛ2 == text.ListClose: {
                return default;
            }
            case var ᴛ2 when ᴛ2 == text.MessageOpen: {
                var errΔ6 = d.skipMessageValue(); if (errΔ6 != nil) {
                    return errΔ6;
                }
                break;
            }
            default: {
                break;
            }}

        }
        break;
    }}

    return default;
}

internal static error skipMessageValue⁔(/*this*/ decoder d) {
    for (;;) {
        var (tok, err) = d.Decoder.Read();
        if (err != nil) {
            return err;
        }
        switch (tok.Kind()) {
        case var ᴛ when ᴛ == text.MessageClose: {
            return default;
        }
        case var ᴛ when ᴛ == text.Name: {
            var errΔ2 = d.skipValue(); if (errΔ2 != nil) {
                return errΔ2;
            }
            break;
        }}

    }
}

} // end prototext_package
