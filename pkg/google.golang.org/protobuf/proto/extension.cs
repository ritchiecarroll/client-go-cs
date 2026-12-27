// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf;

using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using global::go.google.golang.org.protobuf.reflect;

partial class proto_package {

public static partial bool HasExtension(Message m, protoreflect.ExtensionType xt) {
    if (m == nil || xt == nil) {
        return false;
    }

    var mr = m.ProtoReflect();
    var xd = xt.TypeDescriptor();
    if (!AreEqual(mr.Descriptor(), xd.ContainingMessage())) {
        return false;
    }

    return mr.Has(xd);
}

public static partial void ClearExtension(Message m, protoreflect.ExtensionType xt) {
    m.ProtoReflect().Clear(xt.TypeDescriptor());
}

public static partial any GetExtension(Message m, protoreflect.ExtensionType xt) {
    if (m == nil) {
        return xt.InterfaceOf(xt.Zero());
    }

    return xt.InterfaceOf(m.ProtoReflect().Get(xt.TypeDescriptor()));
}

public static void SetExtension(Message m, protoreflect.ExtensionType xt, any v) {
    var xd = xt.TypeDescriptor();
    var pv = xt.ValueOf(v);

    var isValid = true;
    switch (ᐧ) {
    case {} when xd.IsList(): {
        isValid = pv.List().IsValid();
        break;
    }
    case {} when xd.IsMap(): {
        isValid = pv.Map().IsValid();
        break;
    }
    case {} when xd.Message() != nil: {
        isValid = pv.Message().IsValid();
        break;
    }}

    if (!isValid) {
        m.ProtoReflect().Clear(xd);
        return;
    }

    m.ProtoReflect().Set(xd, pv);
}

public static void RangeExtensions(Message m, Func<protoreflect.ExtensionType, any, bool> f) {
    if (m == nil) {
        return;
    }

    m.ProtoReflect().Range([GoFunc("RangeExtensions.func1")] (protoreflect.FieldDescriptor fd, protoreflect.Value v) => {
        if (fd.IsExtension()) {
            var xt = fd._<protoreflect.ExtensionTypeDescriptor>().Type();
            var vi = xt.InterfaceOf(v);
            return f(xt, vi);
        }
        return true;
    });
}

} // end proto_package
