// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.swag;

partial class conv_package {

public static ж<T> Pointer<T>(T vʗp) {
    ref var v = ref heap(vʗp.ΔCopy(), out var Ꮡv);

    return Ꮡv;
}

public static T Value<T>(ж<T> Ꮡv) {
    ref var v = ref Ꮡv.DerefOrNull();

    if (Ꮡv != nil) {
        return v.ΔCopy();
    }

    T zero = builtin.GoZero<T>();
    return zero;
}

public static slice<ж<T>> PointerSlice<T>(slice<T> src) {
    var dst = new slice<ж<T>>(len(src));
    for (nint i = 0; i < len(src); i++) {
        dst[i] = Ꮡ(src, i);
    }
    return dst;
}

public static slice<T> ValueSlice<T>(slice<ж<T>> src) {
    var dst = new slice<T>(len(src));
    for (nint i = 0; i < len(src); i++) {
        if (src[i] != nil) {
            assign(ref dst[i], (src[i]).ValueSlot);
        }
    }
    return dst;
}

public static map<K, ж<T>> PointerMap<K, T>(map<K, T> src) {
    var dst = new map<K, ж<T>>();
    foreach (var (kᴛ1, val) in src) {
        var k = kᴛ1.ΔCopy();

        ref var v = ref heap<T>(val.ΔCopy(), out var Ꮡv);
        dst[k] = Ꮡv;
    }
    return dst;
}

public static map<K, T> ValueMap<K, T>(map<K, ж<T>> src) {
    var dst = new map<K, T>();
    foreach (var (kᴛ1, val) in src) {
        var k = kᴛ1.ΔCopy();

        if (val != nil) {
            dst[k] = val.ValueSlot.ΔCopy();
        }
    }
    return dst;
}

} // end conv_package
