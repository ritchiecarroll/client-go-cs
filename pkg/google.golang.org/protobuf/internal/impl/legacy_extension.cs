// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using reflect = reflect_package;
using descopts = global::go.google.golang.org.protobuf.@internal.descopts_package;
using messageset = global::go.google.golang.org.protobuf.@internal.encoding.messageset_package;
using ptag = global::go.google.golang.org.protobuf.@internal.encoding.tag_package;
using filedesc = global::go.google.golang.org.protobuf.@internal.filedesc_package;
using pragma = global::go.google.golang.org.protobuf.@internal.pragma_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using protoregistry = global::go.google.golang.org.protobuf.reflect.protoregistry_package;
using protoiface = global::go.google.golang.org.protobuf.runtime.protoiface_package;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.@internal.encoding;
using global::go.google.golang.org.protobuf.reflect;
using global::go.google.golang.org.protobuf.runtime;
using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;

partial class impl_package {

internal static void initToLegacy⁔(/*this*/ ref ExtensionInfo xi) {
    var xd = xi.desc;
    protoiface.MessageV1 parent = default;
    protoreflect.FullName messageName = xd.ExtensionDescriptor.ContainingMessage().FullName();
    var (mt, _) = protoregistry.GlobalTypes.FindMessageByName(messageName); if (mt != nil) {
        var mv = mt.New().Interface();
        var t = reflect.TypeOf(mv);
        if (mv._<unwrapper>(out var mvΔ1)) {
            t = reflect.TypeOf(mvΔ1.protoUnwrap());
        }

        var mz = reflect.Zero(t).Interface();
        if (mz._<protoiface.MessageV1>(out var mzΔ1)) {
            parent = mzΔ1;
        }
    }

    var extType = xi.goType;
    switch (extType.Kind()) {
    case var ᴛ when ᴛ == reflect.Bool || ᴛ == reflect.Int32 || ᴛ == reflect.Int64 || ᴛ == reflect.Uint32 || ᴛ == reflect.Uint64 || ᴛ == reflect.Float32 || ᴛ == reflect.Float64 || ᴛ == reflect.String: {
        extType = reflect.PtrTo(extType);
        break;
    }}

    @string enumName = default;
    if (xd.ExtensionDescriptor.Kind() == protoreflect.EnumKind) {
        enumName = legacyEnumName(xd.ExtensionDescriptor.Enum());
    }

    @string filename = default;
    var fd = xd.ExtensionDescriptor.ParentFile(); if (fd != nil) {
        filename = fd.Path();
    }

    protoreflect.FullName name = xd.ExtensionDescriptor.FullName();
    if (messageset.IsMessageSetExtension(xd)) {
        name = name.Parent();
    }

    xi.ExtendedType = parent;
    xi.ExtensionType = reflect.Zero(extType).Interface();
    xi.Field = (int32)xd.ExtensionDescriptor.Number();
    xi.Name = (@string)name;
    xi.Tag = ptag.Marshal(xd, enumName);
    xi.Filename = filename;
}

internal static void initFromLegacy⁔(/*this*/ ж<ExtensionInfo> Ꮡxi) {
    ref var xi = ref Ꮡxi.DerefOrNull();

    if (xi.ExtendedType == nil || xi.ExtensionType == nil) {
        var xdΔ1 = new placeholderExtension(
            name: ((protoreflect.FullName)xi.Name),
            number: ((protowire.Number)xi.Field)
        );
        xi.desc = new extensionTypeDescriptor(xdΔ1, Ꮡxi);
        return;
    }

    protoreflect.EnumDescriptor ed = default;
    protoreflect.MessageDescriptor md = default;
    var t = reflect.TypeOf(xi.ExtensionType);
    var isOptional = t.Kind() == reflect.Ptr && t.Elem().Kind() != reflect.Struct;
    var isRepeated = t.Kind() == reflect.Slice && t.Elem().Kind() != reflect.Uint8;
    if (isOptional || isRepeated) {
        t = t.Elem();
    }
    switch (reflect.Zero(t).Interface().type()) {
    case {} Δv when Δv._<protoreflect.Enum>(out var v): {
        ed = v.Descriptor();
        break;
    }
    case {} Δv when Δv._<enumV1>(out var v): {
        ed = LegacyLoadEnumDesc(t);
        break;
    }
    case {} Δv when Δv._<protoreflect.ProtoMessage>(out var v): {
        md = v.ProtoReflect().Descriptor();
        break;
    }
    case {} Δv when Δv._<messageV1>(out var v): {
        md = LegacyLoadMessageDesc(t);
        break;
    }}

    protoreflect.EnumValueDescriptors evs = default;
    if (ed != nil) {
        evs = ed.Values();
    }
    var fd = ptag.Unmarshal(xi.Tag, t, evs)._<ж<filedesc.Field>>();

    var xd = Ꮡ(new filedesc.Extension(L2: @new<filedesc.ExtensionL2>()));
    xd.L0.ParentFile = filedesc.SurrogateProto2;
    xd.L0.FullName = (protoreflect.FullName)xi.Name;
    xd.L1.Number = (protowire.Number)xi.Field;
    xd.L1.Cardinality = fd.L1.Cardinality;
    xd.L1.Kind = fd.L1.Kind;
    xd.L1.EditionFeatures = fd.L1.EditionFeatures;
    xd.L2.Default = fd.L1.Default;
    xd.L1.Extendee = new Export().MessageDescriptorOf(xi.ExtendedType);
    xd.L2.Enum = ed;
    xd.L2.Message = md;

    if (messageset.IsMessageSet(xd.L1.Extendee) && md.FullName() == xd.L0.FullName) {
        xd.L0.FullName = xd.L0.FullName.Append(messageset.ExtensionName);
    }

    var tt = reflect.TypeOf(xi.ExtensionType);
    if (isOptional) {
        tt = tt.Elem();
    }
    xi.goType = tt;
    xi.desc = new extensionTypeDescriptor(new filedesc.ExtensionжFieldDescriptor(xd), Ꮡxi);
}

partial struct placeholderExtension {
    internal protoreflect.FullName name;
    internal protowire.Number number;
}

internal static protoreflect.FileDescriptor ParentFile⁔(/*this*/ placeholderExtension x) { return default; }
internal static protoreflect.Descriptor Parent⁔(/*this*/ placeholderExtension x) { return default; }
internal static nint Index⁔(/*this*/ placeholderExtension x) { return 0; }
internal static protoreflect.Syntax Syntax⁔(/*this*/ placeholderExtension x) { return 0; }
internal static protoreflect.Name Name⁔(/*this*/ placeholderExtension x) { return x.name.Name(); }
internal static protoreflect.FullName FullName⁔(/*this*/ placeholderExtension x) { return x.name; }
internal static bool IsPlaceholder⁔(/*this*/ placeholderExtension x) { return true; }
internal static protoreflect.ProtoMessage Options⁔(/*this*/ placeholderExtension x) { return descopts.Field; }
internal static protowire.Number Number⁔(/*this*/ placeholderExtension x) { return x.number; }
internal static protoreflect.Cardinality Cardinality⁔(/*this*/ placeholderExtension x) { return 0; }
internal static protoreflect.Kind Kind⁔(/*this*/ placeholderExtension x) { return 0; }
internal static bool HasJSONName⁔(/*this*/ placeholderExtension x) { return false; }
internal static @string JSONName⁔(/*this*/ placeholderExtension x) { return "["u8 + ((@string)x.name) + "]"u8; }
internal static @string TextName⁔(/*this*/ placeholderExtension x) { return "["u8 + ((@string)x.name) + "]"u8; }
internal static bool HasPresence⁔(/*this*/ placeholderExtension x) { return false; }
internal static bool HasOptionalKeyword⁔(/*this*/ placeholderExtension x) { return false; }
internal static bool IsExtension⁔(/*this*/ placeholderExtension x) { return true; }
internal static bool IsWeak⁔(/*this*/ placeholderExtension x) { return false; }
internal static bool IsLazy⁔(/*this*/ placeholderExtension x) { return false; }
internal static bool IsPacked⁔(/*this*/ placeholderExtension x) { return false; }
internal static bool IsList⁔(/*this*/ placeholderExtension x) { return false; }
internal static bool IsMap⁔(/*this*/ placeholderExtension x) { return false; }
internal static protoreflect.FieldDescriptor MapKey⁔(/*this*/ placeholderExtension x) { return default; }
internal static protoreflect.FieldDescriptor MapValue⁔(/*this*/ placeholderExtension x) { return default; }
internal static bool HasDefault⁔(/*this*/ placeholderExtension x) { return false; }
internal static protoreflect.Value Default⁔(/*this*/ placeholderExtension x) { return new protoreflect.Value(); }
internal static protoreflect.EnumValueDescriptor DefaultEnumValue⁔(/*this*/ placeholderExtension x) { return default; }
internal static protoreflect.OneofDescriptor ContainingOneof⁔(/*this*/ placeholderExtension x) { return default; }
internal static protoreflect.MessageDescriptor ContainingMessage⁔(/*this*/ placeholderExtension x) { return default; }
internal static protoreflect.EnumDescriptor Enum⁔(/*this*/ placeholderExtension x) { return default; }
internal static protoreflect.MessageDescriptor Message⁔(/*this*/ placeholderExtension x) { return default; }
internal static void ProtoType⁔(/*this*/ placeholderExtension x, protoreflect.FieldDescriptor _) { return; }
internal static void ProtoInternal⁔(/*this*/ placeholderExtension x, pragma.DoNotImplement _) { return; }

} // end impl_package
