// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf;

using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using global::go.google.golang.org.protobuf.encoding;
using global::go.google.golang.org.protobuf.reflect;

partial class proto_package {

internal static nint sizeSingular⁔(/*this*/ MarshalOptions o, protowire.Number num, protoreflect.Kind kind, protoreflect.Value v) {
    switch (kind) {
    case var ᴛ when ᴛ == protoreflect.BoolKind: {
        return protowire.SizeVarint(protowire.EncodeBool(v.Bool()));
    }
    case var ᴛ when ᴛ == protoreflect.EnumKind: {
        return protowire.SizeVarint((uint64)v.Enum());
    }
    case var ᴛ when ᴛ == protoreflect.Int32Kind: {
        return protowire.SizeVarint((uint64)(int32)v.Int());
    }
    case var ᴛ when ᴛ == protoreflect.Sint32Kind: {
        return protowire.SizeVarint(protowire.EncodeZigZag((int64)(int32)v.Int()));
    }
    case var ᴛ when ᴛ == protoreflect.Uint32Kind: {
        return protowire.SizeVarint((uint64)(uint32)v.Uint());
    }
    case var ᴛ when ᴛ == protoreflect.Int64Kind: {
        return protowire.SizeVarint((uint64)v.Int());
    }
    case var ᴛ when ᴛ == protoreflect.Sint64Kind: {
        return protowire.SizeVarint(protowire.EncodeZigZag(v.Int()));
    }
    case var ᴛ when ᴛ == protoreflect.Uint64Kind: {
        return protowire.SizeVarint(v.Uint());
    }
    case var ᴛ when ᴛ == protoreflect.Sfixed32Kind: {
        return protowire.SizeFixed32();
    }
    case var ᴛ when ᴛ == protoreflect.Fixed32Kind: {
        return protowire.SizeFixed32();
    }
    case var ᴛ when ᴛ == protoreflect.FloatKind: {
        return protowire.SizeFixed32();
    }
    case var ᴛ when ᴛ == protoreflect.Sfixed64Kind: {
        return protowire.SizeFixed64();
    }
    case var ᴛ when ᴛ == protoreflect.Fixed64Kind: {
        return protowire.SizeFixed64();
    }
    case var ᴛ when ᴛ == protoreflect.DoubleKind: {
        return protowire.SizeFixed64();
    }
    case var ᴛ when ᴛ == protoreflect.StringKind: {
        return protowire.SizeBytes(len(v.String()));
    }
    case var ᴛ when ᴛ == protoreflect.BytesKind: {
        return protowire.SizeBytes(len(v.Bytes()));
    }
    case var ᴛ when ᴛ == protoreflect.MessageKind: {
        return protowire.SizeBytes(o.size(v.Message()));
    }
    case var ᴛ when ᴛ == protoreflect.GroupKind: {
        return protowire.SizeGroup(num, o.size(v.Message()));
    }
    default: {
        return 0;
    }}

}

} // end proto_package
