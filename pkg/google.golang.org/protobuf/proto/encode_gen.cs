// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf;

using math = math_package;
using utf8 = unicode.utf8_package;
using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;
using errors = global::go.google.golang.org.protobuf.@internal.errors_package;
using strs = global::go.google.golang.org.protobuf.@internal.strs_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.encoding;
using global::go.google.golang.org.protobuf.reflect;
using unicode;

partial class proto_package {

[GoLazy] partial class lazyᴛwireTypes { internal static map<protoreflect.Kind, protowire.Type> wireTypes = new map<protoreflect.Kind, protowire.Type>{
    [protoreflect.BoolKind] = protowire.VarintType,
    [protoreflect.EnumKind] = protowire.VarintType,
    [protoreflect.Int32Kind] = protowire.VarintType,
    [protoreflect.Sint32Kind] = protowire.VarintType,
    [protoreflect.Uint32Kind] = protowire.VarintType,
    [protoreflect.Int64Kind] = protowire.VarintType,
    [protoreflect.Sint64Kind] = protowire.VarintType,
    [protoreflect.Uint64Kind] = protowire.VarintType,
    [protoreflect.Sfixed32Kind] = protowire.Fixed32Type,
    [protoreflect.Fixed32Kind] = protowire.Fixed32Type,
    [protoreflect.FloatKind] = protowire.Fixed32Type,
    [protoreflect.Sfixed64Kind] = protowire.Fixed64Type,
    [protoreflect.Fixed64Kind] = protowire.Fixed64Type,
    [protoreflect.DoubleKind] = protowire.Fixed64Type,
    [protoreflect.StringKind] = protowire.BytesType,
    [protoreflect.BytesKind] = protowire.BytesType,
    [protoreflect.MessageKind] = protowire.BytesType,
    [protoreflect.GroupKind] = protowire.StartGroupType
}; }

internal static (slice<byte>, error) marshalSingular⁔(/*this*/ MarshalOptions o, slice<byte> b, protoreflect.FieldDescriptor fd, protoreflect.Value v) {
    switch (fd.Kind()) {
    case var ᴛ when ᴛ == protoreflect.BoolKind: {
        b = protowire.AppendVarint(b, protowire.EncodeBool(v.Bool()));
        break;
    }
    case var ᴛ when ᴛ == protoreflect.EnumKind: {
        b = protowire.AppendVarint(b, (uint64)v.Enum());
        break;
    }
    case var ᴛ when ᴛ == protoreflect.Int32Kind: {
        b = protowire.AppendVarint(b, (uint64)(int32)v.Int());
        break;
    }
    case var ᴛ when ᴛ == protoreflect.Sint32Kind: {
        b = protowire.AppendVarint(b, protowire.EncodeZigZag((int64)(int32)v.Int()));
        break;
    }
    case var ᴛ when ᴛ == protoreflect.Uint32Kind: {
        b = protowire.AppendVarint(b, (uint64)(uint32)v.Uint());
        break;
    }
    case var ᴛ when ᴛ == protoreflect.Int64Kind: {
        b = protowire.AppendVarint(b, (uint64)v.Int());
        break;
    }
    case var ᴛ when ᴛ == protoreflect.Sint64Kind: {
        b = protowire.AppendVarint(b, protowire.EncodeZigZag(v.Int()));
        break;
    }
    case var ᴛ when ᴛ == protoreflect.Uint64Kind: {
        b = protowire.AppendVarint(b, v.Uint());
        break;
    }
    case var ᴛ when ᴛ == protoreflect.Sfixed32Kind: {
        b = protowire.AppendFixed32(b, (uint32)v.Int());
        break;
    }
    case var ᴛ when ᴛ == protoreflect.Fixed32Kind: {
        b = protowire.AppendFixed32(b, (uint32)v.Uint());
        break;
    }
    case var ᴛ when ᴛ == protoreflect.FloatKind: {
        b = protowire.AppendFixed32(b, math.Float32bits((float32)v.Float()));
        break;
    }
    case var ᴛ when ᴛ == protoreflect.Sfixed64Kind: {
        b = protowire.AppendFixed64(b, (uint64)v.Int());
        break;
    }
    case var ᴛ when ᴛ == protoreflect.Fixed64Kind: {
        b = protowire.AppendFixed64(b, v.Uint());
        break;
    }
    case var ᴛ when ᴛ == protoreflect.DoubleKind: {
        b = protowire.AppendFixed64(b, math.Float64bits(v.Float()));
        break;
    }
    case var ᴛ when ᴛ == protoreflect.StringKind: {
        if (strs.EnforceUTF8(fd) && !utf8.ValidString(v.String())) {
            return (b, errors.InvalidUTF8((@string)fd.FullName()));
        }
        b = protowire.AppendString(b, v.String());
        break;
    }
    case var ᴛ when ᴛ == protoreflect.BytesKind: {
        b = protowire.AppendBytes(b, v.Bytes());
        break;
    }
    case var ᴛ when ᴛ == protoreflect.MessageKind: {
        nint pos = default;
        error err = default;
        (b, pos) = appendSpeculativeLength(b);
        (b, err) = o.marshalMessage(b, v.Message());
        if (err != nil) {
            return (b, err);
        }
        b = finishSpeculativeLength(b, pos);
        break;
    }
    case var ᴛ when ᴛ == protoreflect.GroupKind: {
        error err = default;
        (b, err) = o.marshalMessage(b, v.Message());
        if (err != nil) {
            return (b, err);
        }
        b = protowire.AppendVarint(b, protowire.EncodeTag(fd.Number(), protowire.EndGroupType));
        break;
    }
    default: {
        return (b, errors.New("invalid kind %v", fd.Kind()));
    }}

    return (b, default);
}

} // end proto_package
