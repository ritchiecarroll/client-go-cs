// Copyright 2024 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using atomic = global::go.sync.atomic_package;
using @unsafe = unsafe_package;
using global::go.sync;

partial class impl_package {

partial struct presenceSize /*num:uint32*/;

partial struct presence {
    public @unsafe.Pointer P;
}

internal static ж<uint32> /*ret*/ toElem⁔(/*this*/ presence p, uint32 num) {
    ж<uint32> ret = default;

    UntypedInt bitsPerByte = 8;
    uintptr siz = /* unsafe.Sizeof(*ret) */ 4;
    var offset = (uintptr)num / (uintptr)(siz * (uintptr)bitsPerByte) * siz;
    return @unsafe.Pointer.To<uint32>(@unsafe.Add(p.P, offset));
}

internal static bool Present⁔(/*this*/ presence p, uint32 num) {
    return new Export().Present(p.toElem(num), num);
}

internal static void SetPresent⁔(/*this*/ presence p, uint32 num, presenceSize size) {
    new Export().SetPresent(p.toElem(num), num, (uint32)size);
}

internal static void SetPresentUnatomic⁔(/*this*/ presence p, uint32 num, presenceSize size) {
    new Export().SetPresentNonAtomic(p.toElem(num), num, (uint32)size);
}

internal static void ClearPresent⁔(/*this*/ presence p, uint32 num) {
    new Export().ClearPresent(p.toElem(num), num);
}

internal static uint32 /*current*/ LoadPresenceCache⁔(/*this*/ presence p) {
    if (p.P == nil) {
        return 0;
    }
    return atomic.LoadUint32(@unsafe.Pointer.To<uint32>(p.P));
}

internal static bool PresentInCache⁔(/*this*/ presence p, uint32 num, ж<uint32> ᏑcachedElement, ж<uint32> Ꮡcurrent) {
    ref var cachedElement = ref ᏑcachedElement.DerefOrNull();
    ref var current = ref Ꮡcurrent.DerefOrNull();

    if (num / 32 != cachedElement) {
        var o = (uintptr)(num / 32) * /* unsafe.Sizeof(uint32(0)) */ (uintptr)4;
        var q = @unsafe.Pointer.To<uint32>(@unsafe.Add(p.P, o));
        current = atomic.LoadUint32(q);
        cachedElement = num / 32;
    }
    return (current & ((uint32)1 << (int)(num % 32))) > 0;
}

internal static bool AnyPresent⁔(/*this*/ presence p, presenceSize size) {
    var n = (uintptr)((size + 31) / 32);
    for (var j = (uintptr)0; j < n; j++) {
        var o = j * /* unsafe.Sizeof(uint32(0)) */ (uintptr)4;
        var q = @unsafe.Pointer.To<uint32>(@unsafe.Add(p.P, o));
        var b = atomic.LoadUint32(q);
        if (b > 0) {
            return true;
        }
    }
    return false;
}

internal partial struct toRaceDetectData_template /*dyn*/ {
    internal RaceDetectHookData d;
    internal array<uint32> a = new(1);
}

internal static ж<RaceDetectHookData> toRaceDetectData⁔(/*this*/ presence p) {
    ref var template = ref heap(new toRaceDetectData_template(), out var Ꮡtemplate);
    var o = ((uintptr)Ꮡtemplate.of(toRaceDetectData_template.Ꮡa) - (uintptr)Ꮡtemplate.of(toRaceDetectData_template.Ꮡd));
    return @unsafe.Pointer.To<RaceDetectHookData>(@unsafe.Add(p.P, (uintptr)0 - o));
}

internal static ж<slice<byte>> atomicLoadShadowPresence(ж<ж<slice<byte>>> p) {
    return @unsafe.Pointer.To<slice<byte>>(atomic.LoadPointer(Ꮡ(@unsafe.Pointer.FromPinnedBox(~p))));
}
internal static void atomicStoreShadowPresence(ж<ж<slice<byte>>> p, ж<slice<byte>> v) {
    atomic.CompareAndSwapPointer(p, nil, v);
}

internal partial struct findPointerToRaceDetectData_template /*dyn*/ {
    internal RaceDetectHookData d;
    internal array<uint32> a = new(1);
}

internal static ж<RaceDetectHookData> findPointerToRaceDetectData(ж<uint32> ptr, uint32 num) {
    ref var template = ref heap(new findPointerToRaceDetectData_template(), out var Ꮡtemplate);
    var o = ((uintptr)Ꮡtemplate.of(findPointerToRaceDetectData_template.Ꮡa) - (uintptr)Ꮡtemplate.of(findPointerToRaceDetectData_template.Ꮡd)) + (uintptr)(num / 32) * /* unsafe.Sizeof(uint32(0)) */ (uintptr)4;
    return @unsafe.Pointer.To<RaceDetectHookData>(@unsafe.Add(@unsafe.Pointer.FromPinnedBox(ptr), (uintptr)0 - o));
}

} // end impl_package
