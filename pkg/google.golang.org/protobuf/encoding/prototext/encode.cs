// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.encoding;

using fmt = fmt_package;
using strconv = strconv_package;
using utf8 = unicode.utf8_package;
using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;
using messageset = global::go.google.golang.org.protobuf.@internal.encoding.messageset_package;
using text = global::go.google.golang.org.protobuf.@internal.encoding.text_package;
using errors = global::go.google.golang.org.protobuf.@internal.errors_package;
using flags = global::go.google.golang.org.protobuf.@internal.flags_package;
using genid = global::go.google.golang.org.protobuf.@internal.genid_package;
using order = global::go.google.golang.org.protobuf.@internal.order_package;
using pragma = global::go.google.golang.org.protobuf.@internal.pragma_package;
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

partial class prototext_package {

internal static readonly @string defaultIndent = "  "u8;

public static partial @string Format(protoreflect.ProtoMessage m) {
    return new MarshalOptions(Multiline: true).Format(m);
}

public static partial (slice<byte>, error) Marshal(protoreflect.ProtoMessage m) {
    return new MarshalOptions().Marshal(m);
}

partial interface MarshalOptions_Resolver /*dyn*/ :
    protoregistry.ExtensionTypeResolver,
    protoregistry.MessageTypeResolver
{
}

partial struct MarshalOptions {
    /*embed*/ public global::go.google.golang.org.protobuf.@internal.pragma_package.NoUnkeyedLiterals NoUnkeyedLiterals;
    public bool Multiline;
    public @string Indent;
    public bool EmitASCII;
    internal bool allowInvalidUTF8;
    public bool AllowPartial;
    public bool EmitUnknown;
    public MarshalOptions_Resolver Resolver;
}

internal static partial @string Format⁔(/*this*/ MarshalOptions o, protoreflect.ProtoMessage m) {
    if (m == nil || !m.ProtoReflect().IsValid()) {
        return "<nil>";
    }
    o.allowInvalidUTF8 = true;
    o.AllowPartial = true;
    o.EmitUnknown = true;
    var (b, _) = o.Marshal(m);
    return (@string)b;
}

internal static partial (slice<byte>, error) Marshal⁔(/*this*/ MarshalOptions o, protoreflect.ProtoMessage m) {
    return o.marshal(default, m);
}

internal static partial (slice<byte>, error) MarshalAppend⁔(/*this*/ MarshalOptions o, slice<byte> b, protoreflect.ProtoMessage m) {
    return o.marshal(b, m);
}

internal static partial (slice<byte>, error) marshal⁔(/*this*/ MarshalOptions o, slice<byte> b, protoreflect.ProtoMessage m) {
    array<byte> delims = array<byte>([(byte)'{', (byte)'}']);

    if (o.Multiline && o.Indent == ""u8) {
        o.Indent = defaultIndent;
    }
    if (o.Resolver == nil) {
        o.Resolver = new protoregistry_TypesжMarshalOptions_Resolver(protoregistry.GlobalTypes);
    }

    var (internalEnc, err) = text.NewEncoder(b, o.Indent, delims, o.EmitASCII);
    if (err != nil) {
        return (default, err);
    }

    if (m == nil) {
        return (b, default);
    }

    var enc = new encoder(internalEnc, o);
    var evalᴛ1 = m.ProtoReflect();
    err = enc.marshalMessage(evalᴛ1, false);
    if (err != nil) {
        return (default, err);
    }
    var @out = enc.Encoder.Bytes();
    if (len(o.Indent) > 0 && len(@out) > 0) {
        @out = append(@out, (byte)'\n');
    }
    if (o.AllowPartial) {
        return (@out, default);
    }
    return (@out, proto.CheckInitialized(m));
}

partial struct encoder {
    /*embed*/ public ж<global::go.google.golang.org.protobuf.@internal.encoding.text_package.Encoder> Encoder;
    internal MarshalOptions opts;
}

internal static error marshalMessage⁔(/*this*/ encoder e, protoreflect.Message m, bool inclDelims) { GoFrame ᒐ = default; try {
    var messageDesc = m.Descriptor();
    if (!flags.ProtoLegacy && messageset.IsMessageSet(messageDesc)) {
        return errors.New("no support for proto1 MessageSets");
    }

    if (inclDelims) {
        e.Encoder.StartMessage();
        var eʗ1 = e;
        defer(eʗ1.Encoder.EndMessage, ref ᒐ);
    }

    if (messageDesc.FullName() == genid.Any_message_fullname) {
        if (e.marshalAny(m)) {
            return default;
        }
    }

    ref var err = ref heap<error>(out var Ꮡerr);
    var eʗ2 = e;
    order.RangeFields(protoreflect_MessageᴠFieldRanger.ᐧFrom(m), order.IndexNameFieldOrder, [GoFunc("encoder.marshalMessage.func1")] (protoreflect.FieldDescriptor fd, protoreflect.Value v) => {
        var evalᴛ1 = fd.TextName();
        Ꮡerr.ValueSlot = eʗ2.marshalField(evalᴛ1, v, fd); if (Ꮡerr.ValueSlot != nil) {
            return false;
        }
        return true;
    });
    if (err != nil) {
        return err;
    }

    if (e.opts.EmitUnknown) {
        var evalᴛ2 = m.GetUnknown();
        e.marshalUnknown(evalᴛ2);
    }

    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static error marshalField⁔(/*this*/ encoder e, @string name, protoreflect.Value val, protoreflect.FieldDescriptor fd) {
    switch (ᐧ) {
    case {} when fd.IsList(): {
        var evalᴛ1 = val.List();
        return e.marshalList(name, evalᴛ1, fd);
    }
    case {} when fd.IsMap(): {
        var evalᴛ2 = val.Map();
        return e.marshalMap(name, evalᴛ2, fd);
    }
    default: {
        e.Encoder.WriteName(name);
        return e.marshalSingular(val, fd);
    }}

}

internal static error marshalSingular⁔(/*this*/ encoder e, protoreflect.Value val, protoreflect.FieldDescriptor fd) {
    var kind = fd.Kind();
    switch (kind) {
    case var ᴛ when ᴛ == protoreflect.BoolKind: {
        var evalᴛ1 = val.Bool();
        e.Encoder.WriteBool(evalᴛ1);
        break;
    }
    case var ᴛ when ᴛ == protoreflect.StringKind: {
        @string s = val.String();
        if (!e.opts.allowInvalidUTF8 && strs.EnforceUTF8(fd) && !utf8.ValidString(s)) {
            return errors.InvalidUTF8((@string)fd.FullName());
        }
        e.Encoder.WriteString(s);
        break;
    }
    case var ᴛ when ᴛ == protoreflect.Int32Kind || ᴛ == protoreflect.Int64Kind || ᴛ == protoreflect.Sint32Kind || ᴛ == protoreflect.Sint64Kind || ᴛ == protoreflect.Sfixed32Kind || ᴛ == protoreflect.Sfixed64Kind: {
        var evalᴛ2 = val.Int();
        e.Encoder.WriteInt(evalᴛ2);
        break;
    }
    case var ᴛ when ᴛ == protoreflect.Uint32Kind || ᴛ == protoreflect.Uint64Kind || ᴛ == protoreflect.Fixed32Kind || ᴛ == protoreflect.Fixed64Kind: {
        var evalᴛ3 = val.Uint();
        e.Encoder.WriteUint(evalᴛ3);
        break;
    }
    case var ᴛ when ᴛ == protoreflect.FloatKind: {
        var evalᴛ4 = val.Float();
        e.Encoder.WriteFloat(evalᴛ4, 32);
        break;
    }
    case var ᴛ when ᴛ == protoreflect.DoubleKind: {
        var evalᴛ5 = val.Float();
        e.Encoder.WriteFloat(evalᴛ5, 64);
        break;
    }
    case var ᴛ when ᴛ == protoreflect.BytesKind: {
        var evalᴛ6 = val.Bytes();
        e.Encoder.WriteString((@string)evalᴛ6);
        break;
    }
    case var ᴛ when ᴛ == protoreflect.EnumKind: {
        var num = val.Enum();
        var desc = fd.Enum().Values().ByNumber(num); if (desc != nil) {
            var evalᴛ7 = desc.Name();
            e.Encoder.WriteLiteral((@string)evalᴛ7);
        } else {
            e.Encoder.WriteInt((int64)num);
        }
        break;
    }
    case var ᴛ when ᴛ == protoreflect.MessageKind || ᴛ == protoreflect.GroupKind: {
        var evalᴛ8 = val.Message();
        return e.marshalMessage(evalᴛ8, true);
    }
    default: {
        throw panic(fmt.Sprintf("%v has unknown kind: %v"u8, fd.FullName(), kind));
        break;
    }}

    return default;
}

internal static error marshalList⁔(/*this*/ encoder e, @string name, protoreflect.List list, protoreflect.FieldDescriptor fd) {
    nint size = list.Len();
    for (nint i = 0; i < size; i++) {
        e.Encoder.WriteName(name);
        var evalᴛ1 = list.Get(i);
        var err = e.marshalSingular(evalᴛ1, fd); if (err != nil) {
            return err;
        }
    }
    return default;
}

internal static error marshalMap⁔(/*this*/ encoder e, @string name, protoreflect.Map mmap, protoreflect.FieldDescriptor fd) {
    ref var err = ref heap<error>(out var Ꮡerr);
    var eʗ1 = e;
    order.RangeEntries(protoreflect_MapᴠEntryRanger.ᐧFrom(mmap), order.GenericKeyOrder, [GoFunc("encoder.marshalMap.func1")] (protoreflect.MapKey key, protoreflect.Value val) => { GoFrame ᒐ = default; try {
        eʗ1.Encoder.WriteName(name);
        eʗ1.Encoder.StartMessage();
        var eʗ2 = eʗ1;
        defer(eʗ2.Encoder.EndMessage, ref ᒐ);

        eʗ1.Encoder.WriteName((@string)genid.MapEntry_Key_field_name);
        var evalᴛ1 = key.Value();
        var evalᴛ2 = fd.MapKey();
        Ꮡerr.ValueSlot = eʗ1.marshalSingular(evalᴛ1, evalᴛ2);
        if (Ꮡerr.ValueSlot != nil) {
            return false;
        }

        eʗ1.Encoder.WriteName((@string)genid.MapEntry_Value_field_name);
        var evalᴛ3 = fd.MapValue();
        Ꮡerr.ValueSlot = eʗ1.marshalSingular(val, evalᴛ3);
        if (Ꮡerr.ValueSlot != nil) {
            return false;
        }
        return true;
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } });
    return err;
}

internal static void marshalUnknown⁔(/*this*/ encoder e, slice<byte> b) {
    const nint dec = 10;
    const nint hex = 16;
    while (len(b) > 0) {
        var (num, wtype, n) = protowire.ConsumeTag(b);
        b = b.slice(n);
        var evalᴛ1 = strconv.FormatInt((int64)num, dec);
        e.Encoder.WriteName(evalᴛ1);

        switch (wtype) {
        case var ᴛ when ᴛ == protowire.VarintType: {
            uint64 v = default;
            (v, n) = protowire.ConsumeVarint(b);
            e.Encoder.WriteUint(v);
            break;
        }
        case var ᴛ when ᴛ == protowire.Fixed32Type: {
            uint32 v = default;
            (v, n) = protowire.ConsumeFixed32(b);
            var evalᴛ2 = strconv.FormatUint((uint64)v, hex);
            e.Encoder.WriteLiteral("0x"u8 + evalᴛ2);
            break;
        }
        case var ᴛ when ᴛ == protowire.Fixed64Type: {
            uint64 v = default;
            (v, n) = protowire.ConsumeFixed64(b);
            var evalᴛ3 = strconv.FormatUint(v, hex);
            e.Encoder.WriteLiteral("0x"u8 + evalᴛ3);
            break;
        }
        case var ᴛ when ᴛ == protowire.BytesType: {
            slice<byte> v = default;
            (v, n) = protowire.ConsumeBytes(b);
            e.Encoder.WriteString((@string)v);
            break;
        }
        case var ᴛ when ᴛ == protowire.StartGroupType: {
            e.Encoder.StartMessage();
            slice<byte> v = default;
            (v, n) = protowire.ConsumeGroup(num, b);
            e.marshalUnknown(v);
            e.Encoder.EndMessage();
            break;
        }
        default: {
            throw panic(fmt.Sprintf("prototext: error parsing unknown field wire type: %v"u8, wtype));
            break;
        }}

        b = b.slice(n);
    }
}

internal static partial bool marshalAny⁔(/*this*/ encoder e, protoreflect.Message any) {
    var fds = any.Descriptor().Fields();
    var fdType = fds.ByNumber(genid.Any_TypeUrl_field_number);
    @string typeURL = any.Get(fdType).String();
    var (mt, err) = e.opts.Resolver.FindMessageByURL(typeURL);
    if (err != nil) {
        return false;
    }
    var m = mt.New().Interface();

    var fdValue = fds.ByNumber(genid.Any_Value_field_number);
    var value = any.Get(fdValue);
    var evalᴛ1 = value.Bytes();
    err = new proto.UnmarshalOptions(
        AllowPartial: true,
        Resolver: MarshalOptions_ResolverᴠunmarshalInputᴛ1_Resolver.ᐧFrom(e.opts.Resolver)
    ).Unmarshal(evalᴛ1, m);
    if (err != nil) {
        return false;
    }

    var pos = e.Encoder.Snapshot();

    e.Encoder.WriteName("["u8 + typeURL + "]"u8);
    var evalᴛ2 = m.ProtoReflect();
    err = e.marshalMessage(evalᴛ2, true);
    if (err != nil) {
        e.Encoder.Reset(pos);
        return false;
    }
    return true;
}

} // end prototext_package
