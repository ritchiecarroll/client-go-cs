// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf;

using fmt = fmt_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using global::go.google.golang.org.protobuf.reflect;

partial class proto_package {

internal partial interface Reset_type /*dyn*/ {
    void Reset();
}

public static partial void Reset(Message m) {
    var (mr, ok) = m._<Reset_type>(ᐧ); if (ok && hasProtoMethods) {
        mr.Reset();
        return;
    }
    resetMessage(m.ProtoReflect());
}

internal static void resetMessage(protoreflect.Message m) {
    if (!m.IsValid()) {
        throw panic(fmt.Sprintf("cannot reset invalid %v message"u8, m.Descriptor().FullName()));
    }

    var fds = m.Descriptor().Fields();
    for (nint i = 0; i < fds.Len(); i++) {
        m.Clear(fds.Get(i));
    }

    m.Range([GoFunc("resetMessage.func1")] (protoreflect.FieldDescriptor fd, protoreflect.Value _) => {
        m.Clear(fd);
        return true;
    });

    m.SetUnknown(default);
}

} // end proto_package
