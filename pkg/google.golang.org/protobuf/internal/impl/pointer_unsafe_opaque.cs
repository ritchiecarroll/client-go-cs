// Copyright 2024 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using atomic = global::go.sync.atomic_package;
using @unsafe = unsafe_package;
using global::go.sync;

partial class impl_package {

internal static pointer AtomicGetPointer⁔(/*this*/ pointer p) {
    return new pointer(p: atomic.LoadPointer(@unsafe.Pointer.To<@unsafe.Pointer>(p.p)));
}

internal static void AtomicSetPointer⁔(/*this*/ pointer p, pointer v) {
    atomic.StorePointer(@unsafe.Pointer.To<@unsafe.Pointer>(p.p), v.p);
}

internal static void AtomicSetNilPointer⁔(/*this*/ pointer p) {
    atomic.StorePointer(@unsafe.Pointer.To<@unsafe.Pointer>(p.p), (@unsafe.Pointer)default);
}

internal static pointer AtomicSetPointerIfNil⁔(/*this*/ pointer p, pointer v) {
    if (atomic.CompareAndSwapPointer(@unsafe.Pointer.To<@unsafe.Pointer>(p.p), (@unsafe.Pointer)default, v.p)) {
        return v;
    }
    return new pointer(p: atomic.LoadPointer(@unsafe.Pointer.To<@unsafe.Pointer>(p.p)));
}

partial struct atomicV1MessageInfo {
    internal Pointer p;
}

internal static Pointer Get⁔(/*this*/ ж<atomicV1MessageInfo> Ꮡmi) {
    return (Pointer)atomic.LoadPointer(Ꮡmi.Ꮡp.Reinterpret<Pointer, @unsafe.Pointer>());
}

internal static Pointer SetIfNil⁔(/*this*/ ж<atomicV1MessageInfo> Ꮡmi, Pointer p) {
    if (atomic.CompareAndSwapPointer(Ꮡmi.Ꮡp.Reinterpret<Pointer, @unsafe.Pointer>(), nil, (@unsafe.Pointer)p)) {
        return p;
    }
    return Ꮡmi.Get();
}

} // end impl_package
