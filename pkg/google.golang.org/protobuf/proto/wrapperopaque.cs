// Copyright 2024 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf;

partial class proto_package {

public static partial ж<T> ValueOrNil<T>(bool has, Func<T> getter) {
    if (!has) {
        return default;
    }
    ref var v = ref heap<T>(getter(), out var Ꮡv);
    return Ꮡv;
}

public partial interface ValueOrDefault_T<P> /*dyn*/ :
    Message
{
    //  Type constraints: *P
    // Derived operators: none
}

public static ж<P> ValueOrDefault<P>(ж<P> val)
    /* where T : *P (erased: T renders as ж<P>) */
{
    if (val == nil) {
        return @new<P>();
    }
    return val;
}

public static slice<byte> ValueOrDefaultBytes(slice<byte> val) {
    if (val == nil) {
        return [];
    }
    return val;
}

} // end proto_package
