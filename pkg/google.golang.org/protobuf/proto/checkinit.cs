// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf;

using errors = global::go.google.golang.org.protobuf.@internal.errors_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using protoiface = global::go.google.golang.org.protobuf.runtime.protoiface_package;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.reflect;
using global::go.google.golang.org.protobuf.runtime;
using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;

partial class proto_package {

public static partial error CheckInitialized(Message m) {
    if (m == nil) {
        return default;
    }

    return checkInitialized(m.ProtoReflect());
}

internal static partial error checkInitialized(protoreflect.Message m) {
    var methods = protoMethods(m); if (methods != nil && (~methods).CheckInitialized != nil) {
        var (_, err) = (~methods).CheckInitialized(new protoifaceꓸCheckInitializedInput(
            Message: m
        ));
        return err;
    }
    return checkInitializedSlow(m);
}

internal static error checkInitializedSlow(protoreflect.Message m) {
    var md = m.Descriptor();
    var fds = md.Fields();
    for ((nint i, var nums) = (0, md.RequiredNumbers()); i < nums.Len(); i++) {
        var fd = fds.ByNumber(nums.Get(i));
        if (!m.Has(fd)) {
            return errors.RequiredNotSet((@string)fd.FullName());
        }
    }
    ref var err = ref heap<error>(out var Ꮡerr);
    m.Range([GoFunc("checkInitializedSlow.func1")] (protoreflect.FieldDescriptor fd, protoreflect.Value v) => {
        switch (ᐧ) {
        case {} when fd.IsList(): {
            if (fd.Message() == nil) {
                return true;
            }
            for ((nint i, var list) = (0, v.List()); i < list.Len() && Ꮡerr.ValueSlot == nil; i++) {
                Ꮡerr.ValueSlot = checkInitialized(list.Get(i).Message());
            }
            break;
        }
        case {} when fd.IsMap(): {
            if (fd.MapValue().Message() == nil) {
                return true;
            }
            v.Map().Range([GoFunc("checkInitializedSlow.func1.1")] (protoreflect.MapKey key, protoreflect.Value vΔ2) => {
                Ꮡerr.ValueSlot = checkInitialized(vΔ2.Message());
                return Ꮡerr.ValueSlot == nil;
            });
            break;
        }
        default: {
            if (fd.Message() == nil) {
                return true;
            }
            Ꮡerr.ValueSlot = checkInitialized(v.Message());
            break;
        }}

        return Ꮡerr.ValueSlot == nil;
    });
    return err;
}

} // end proto_package
