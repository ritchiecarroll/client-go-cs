// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf;

using Δreflect = reflect_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using protoiface = global::go.google.golang.org.protobuf.runtime.protoiface_package;
using global::go.google.golang.org.protobuf.reflect;
using global::go.google.golang.org.protobuf.runtime;

partial class proto_package {

public static partial bool Equal(Message x, Message y) {
    if (x == nil || y == nil) {
        return x == nil && y == nil;
    }
    if (Δreflect.TypeOf(x).Kind() == Δreflect.Ptr && AreEqual(x, y)) {
        return true;
    }
    var mx = x.ProtoReflect();
    var my = y.ProtoReflect();
    if (mx.IsValid() != my.IsValid()) {
        return false;
    }

    var pmx = protoMethods(mx);
    var pmy = protoMethods(my);
    if (pmx != nil && pmy != nil && (~pmx).Equal != nil && (~pmy).Equal != nil) {
        return (~pmx).Equal(new protoifaceꓸEqualInput(MessageA: mx, MessageB: my)).Equal;
    }

    var vx = protoreflect.ValueOfMessage(mx);
    var vy = protoreflect.ValueOfMessage(my);
    return vx.Equal(vy);
}

} // end proto_package
