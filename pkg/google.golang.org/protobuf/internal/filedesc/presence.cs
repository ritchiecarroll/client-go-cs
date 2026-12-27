// Copyright 2025 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using global::go.google.golang.org.protobuf.reflect;

partial class filedesc_package {

internal partial interface UsePresenceForField_type /*dyn*/ {
    bool IsLazy();
}

public static (bool usePresence, bool canBeLazy) UsePresenceForField(protoreflect.FieldDescriptor fd) {
    switch (ᐧ) {
    case {} when fd.ContainingOneof() != nil && !fd.ContainingOneof().IsSynthetic(): {
        return (false, false);
    }
    case {} when fd.IsMap(): {
        return (false, false);
    }
    case {} when fd.Kind() == protoreflect.MessageKind || fd.Kind() == protoreflect.GroupKind: {
        var isLazy = fd._<UsePresenceForField_type>().IsLazy();
        return (isLazy, isLazy);
    }
    default: {
        return (fd.HasPresence(), false);
    }}

}

} // end filedesc_package
