// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

global using @enum = object;
global using message = object;

namespace go.google.golang.org.protobuf.@internal;

using fmt = fmt_package;
using reflect = reflect_package;
using strconv = strconv_package;
using prototext = global::go.google.golang.org.protobuf.encoding.prototext_package;
using errors = global::go.google.golang.org.protobuf.@internal.errors_package;
using proto = global::go.google.golang.org.protobuf.proto_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using protoiface = global::go.google.golang.org.protobuf.runtime.protoiface_package;
using global::go.google.golang.org.protobuf;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.encoding;
using global::go.google.golang.org.protobuf.reflect;
using global::go.google.golang.org.protobuf.runtime;
using ꓸꓸꓸany = variadic<any>;

partial class impl_package {

partial struct Export {
}

internal static error NewError⁔(/*this*/ Export _, @string f, params ꓸꓸꓸany xʗp) {
    var x = xʗp;

    return errors.New(f, x.ꓸꓸꓸ);
}

internal static protoreflect.Enum EnumOf⁔(/*this*/ Export _, @enum e) {
    switch (e.type()) {
    case null: {
        return default;
    }
    case {} ΔeΔ1 when ΔeΔ1._<protoreflect.Enum>(out var eΔ1): {
        return eΔ1;
    }
    default: {
        var eΔ1 = e;
        return legacyWrapEnum(reflect.ValueOf(eΔ1));
    }}
}

internal static protoreflect.EnumDescriptor EnumDescriptorOf⁔(/*this*/ Export _, @enum e) {
    switch (e.type()) {
    case null: {
        return default;
    }
    case {} ΔeΔ1 when ΔeΔ1._<protoreflect.Enum>(out var eΔ1): {
        return eΔ1.Descriptor();
    }
    default: {
        var eΔ1 = e;
        return LegacyLoadEnumDesc(reflect.TypeOf(eΔ1));
    }}
}

internal static protoreflect.EnumType EnumTypeOf⁔(/*this*/ Export _, @enum e) {
    switch (e.type()) {
    case null: {
        return default;
    }
    case {} ΔeΔ1 when ΔeΔ1._<protoreflect.Enum>(out var eΔ1): {
        return eΔ1.Type();
    }
    default: {
        var eΔ1 = e;
        return legacyLoadEnumType(reflect.TypeOf(eΔ1));
    }}
}

internal static partial @string EnumStringOf⁔(/*this*/ Export _, protoreflect.EnumDescriptor ed, protoreflect.EnumNumber n) {
    var ev = ed.Values().ByNumber(n);
    if (ev != nil) {
        return (@string)ev.Name();
    }
    return strconv.Itoa((nint)n);
}

partial struct legacyMessageWrapper {
    internal protoreflect.ProtoMessage m;
}

internal static partial void Reset⁔(/*this*/ legacyMessageWrapper m) { proto.Reset(m.m); }
internal static partial @string String⁔(/*this*/ legacyMessageWrapper m) { return new Export().MessageStringOf(m.m); }
internal static void ProtoMessage⁔(/*this*/ legacyMessageWrapper m) { }

internal static protoiface.MessageV1 ProtoMessageV1Of⁔(/*this*/ Export _, message m) {
    switch (m.type()) {
    case null: {
        return default;
    }
    case {} Δmv when Δmv._<protoiface.MessageV1>(out var mv): {
        return mv;
    }
    case {} Δmv when Δmv._<unwrapper>(out var mv): {
        return new Export().ProtoMessageV1Of(mv.protoUnwrap());
    }
    case {} Δmv when Δmv._<protoreflect.ProtoMessage>(out var mv): {
        return new legacyMessageWrapper(mv);
    }
    default: {
        var mv = m;
        throw panic(fmt.Sprintf("message %T is neither a v1 or v2 Message"u8, m));
        break;
    }}
}

internal static protoreflect.ProtoMessage protoMessageV2Of⁔(/*this*/ Export _, message m) {
    switch (m.type()) {
    case null: {
        return default;
    }
    case {} Δmv when Δmv._<protoreflect.ProtoMessage>(out var mv): {
        return mv;
    }
    case legacyMessageWrapper mv: {
        return mv.m;
    }
    case {} Δmv when Δmv._<protoiface.MessageV1>(out var mv): {
        return default;
    }
    default: {
        var mv = m;
        throw panic(fmt.Sprintf("message %T is neither a v1 or v2 Message"u8, m));
        break;
    }}
}

internal static partial protoreflect.ProtoMessage ProtoMessageV2Of⁔(/*this*/ Export _, message m) {
    if (m == nil) {
        return default;
    }
    var mv = (new Export()).protoMessageV2Of(m); if (mv != nil) {
        return mv;
    }
    return legacyWrapMessage(reflect.ValueOf(m)).Interface();
}

internal static partial protoreflect.Message MessageOf⁔(/*this*/ Export _, message m) {
    if (m == nil) {
        return default;
    }
    var mv = (new Export()).protoMessageV2Of(m); if (mv != nil) {
        return mv.ProtoReflect();
    }
    return legacyWrapMessage(reflect.ValueOf(m));
}

internal static partial protoreflect.MessageDescriptor MessageDescriptorOf⁔(/*this*/ Export _, message m) {
    if (m == nil) {
        return default;
    }
    var mv = (new Export()).protoMessageV2Of(m); if (mv != nil) {
        return mv.ProtoReflect().Descriptor();
    }
    return LegacyLoadMessageDesc(reflect.TypeOf(m));
}

internal static partial protoreflect.MessageType MessageTypeOf⁔(/*this*/ Export _, message m) {
    if (m == nil) {
        return default;
    }
    var mv = (new Export()).protoMessageV2Of(m); if (mv != nil) {
        return mv.ProtoReflect().Type();
    }
    return legacyLoadMessageType(reflect.TypeOf(m), ""u8);
}

internal static partial @string MessageStringOf⁔(/*this*/ Export _, protoreflect.ProtoMessage m) {
    return new prototext.MarshalOptions(Multiline: false).Format(m);
}

} // end impl_package
