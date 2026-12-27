// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

global using Message = go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage;

namespace go.google.golang.org.protobuf;

using errors = global::go.google.golang.org.protobuf.@internal.errors_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.reflect;

partial class proto_package {

public static error Error;

internal static void init() {
    Error = errors.Error;
}

public static partial protoreflect.FullName MessageName(Message m) {
    if (m == nil) {
        return (@string)""u8;
    }
    return m.ProtoReflect().Descriptor().FullName();
}

} // end proto_package
