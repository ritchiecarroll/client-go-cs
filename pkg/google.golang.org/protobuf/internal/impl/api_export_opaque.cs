// Copyright 2024 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using strconv = strconv_package;
using atomic = global::go.sync.atomic_package;
using @unsafe = unsafe_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using global::go.google.golang.org.protobuf.reflect;
using global::go.sync;
using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;

partial class impl_package {

internal static partial void UnmarshalField⁔(/*this*/ Export _, any msg, int32 fieldNum) {
    UnmarshalField(msg._<protoreflect.ProtoMessage>().ProtoReflect(), (protowire.Number)fieldNum);
}

internal static bool Present⁔(/*this*/ Export _, ж<uint32> part, uint32 num) {
    raceDetectHookPresent(ref (part).DerefOrNull(), num);
    return (atomic.LoadUint32(part) & ((uint32)1 << (int)(num % 32))) > 0;
}

internal static void SetPresent⁔(/*this*/ Export _, ж<uint32> part, uint32 num, uint32 size) {
    raceDetectHookSetPresent(ref (part).DerefOrNull(), num, (presenceSize)size);
    for (;;) {
        var old = atomic.LoadUint32(part);
        if (atomic.CompareAndSwapUint32(part, old, old | ((uint32)1 << (int)(num % 32)))) {
            return;
        }
    }
}

internal static void SetPresentNonAtomic⁔(/*this*/ Export _, ж<uint32> Ꮡpart, uint32 num, uint32 size) {
    ref var part = ref Ꮡpart.DerefOrNull();

    raceDetectHookSetPresent(ref (Ꮡpart).DerefOrNull(), num, (presenceSize)size);
    part |= (uint32)(((uint32)1 << (int)(num % 32)));
}

internal static void ClearPresent⁔(/*this*/ Export _, ж<uint32> part, uint32 num) {
    raceDetectHookClearPresent(ref (part).DerefOrNull(), num);
    for (;;) {
        var old = atomic.LoadUint32(part);
        if (atomic.CompareAndSwapUint32(part, old, old & ~((uint32)1 << (int)(num % 32)))) {
            return;
        }
    }
}

internal static pointer interfaceToPointer(ж<any> i) {
    return new pointer(p: (@unsafe.Pointer.ToArrayOf<@unsafe.Pointer>(@unsafe.Pointer.FromPinnedBox(i), 2)).Value[1]);
}

internal static pointer atomicGetPointer⁔(/*this*/ pointer p) {
    return new pointer(p: atomic.LoadPointer(@unsafe.Pointer.To<@unsafe.Pointer>(p.p)));
}

internal static void atomicSetPointer⁔(/*this*/ pointer p, pointer q) {
    atomic.StorePointer(@unsafe.Pointer.To<@unsafe.Pointer>(p.p), q.p);
}

internal static bool AtomicCheckPointerIsNil⁔(/*this*/ Export _, any ptrʗp) {
    ref var ptr = ref heap(ptrʗp, out var Ꮡptr);

    return interfaceToPointer(Ꮡptr).atomicGetPointer().IsNil();
}

internal static void AtomicSetPointer⁔(/*this*/ Export _, any dstPtrʗp, any valPtrʗp) {
    ref var dstPtr = ref heap(dstPtrʗp, out var ᏑdstPtr);
    ref var valPtr = ref heap(valPtrʗp, out var ᏑvalPtr);

    interfaceToPointer(ᏑdstPtr).atomicSetPointer(interfaceToPointer(ᏑvalPtr));
}

internal static void AtomicLoadPointer⁔(/*this*/ Export _, Pointer ptr, Pointer dst) {
    @unsafe.Pointer.StoreWord(@unsafe.Pointer.To<@unsafe.Pointer>((@unsafe.Pointer)dst), atomic.LoadPointer(@unsafe.Pointer.To<@unsafe.Pointer>((@unsafe.Pointer)ptr)));
}

internal static void AtomicInitializePointer⁔(/*this*/ Export _, Pointer ptr, Pointer dst) {
    if (!atomic.CompareAndSwapPointer(@unsafe.Pointer.To<@unsafe.Pointer>(ptr), (@unsafe.Pointer)default, @unsafe.Pointer.LoadWord(@unsafe.Pointer.To<@unsafe.Pointer>(dst)))) {
        @unsafe.Pointer.StoreWord(@unsafe.Pointer.To<@unsafe.Pointer>((@unsafe.Pointer)dst), atomic.LoadPointer(@unsafe.Pointer.To<@unsafe.Pointer>((@unsafe.Pointer)ptr)));
    }
}

internal static partial @string MessageFieldStringOf⁔(/*this*/ Export _, protoreflect.MessageDescriptor md, protowire.Number n) {
    var fd = md.Fields().ByNumber(n);
    if (fd != nil) {
        return (@string)fd.Name();
    }
    return strconv.Itoa((nint)n);
}

} // end impl_package
