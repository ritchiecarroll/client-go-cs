// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using reflect = reflect_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using global::go.google.golang.org.protobuf.reflect;

partial class impl_package {

partial struct EnumInfo {
    public reflect.Type GoReflectType;
    public protoreflect.EnumDescriptor Desc;
}

internal static protoreflect.Enum New⁔(/*this*/ ref EnumInfo t, protoreflect.EnumNumber n) {
    return reflect.ValueOf(n).Convert(t.GoReflectType).Interface()._<protoreflect.Enum>();
}
internal static protoreflect.EnumDescriptor Descriptor⁔(/*this*/ ref EnumInfo t) { return t.Desc; }

} // end impl_package
