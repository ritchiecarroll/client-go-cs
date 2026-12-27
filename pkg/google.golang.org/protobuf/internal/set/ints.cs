// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using bits = math.bits_package;
using math;

partial class set_package {

partial struct int64s /*num:uint64*/;

internal static nint Len⁔(/*this*/ ref int64s bs) {
    return bits.OnesCount64((uint64)(bs));
}
internal static bool Has⁔(/*this*/ ref int64s bs, uint64 n) {
    return ((uint64)(bs) & (((uint64)1).Lsh(n))) > 0;
}
internal static void Set⁔(/*this*/ ж<int64s> Ꮡbs, uint64 n) {
    (Ꮡbs.Reinterpret<int64s, uint64>()).Value |= ((uint64)1).Lsh(n);
}
internal static void Clear⁔(/*this*/ ж<int64s> Ꮡbs, uint64 n) {
    (Ꮡbs.Reinterpret<int64s, uint64>()).Value &= unchecked((uint64)~((uint64)1).Lsh(n));
}

partial struct Ints {
    internal int64s lo;
    internal map<uint64, EmptyStruct> hi;
}

internal static nint Len⁔(/*this*/ ref Ints bs) {
    return bs.lo.Len() + len(bs.hi);
}
internal static bool Has⁔(/*this*/ ref Ints bs, uint64 n) {
    if (n < 64) {
        return bs.lo.Has(n);
    }
    var (_, ok) = bs.hi[n, ꟷ];
    return ok;
}
internal static void Set⁔(/*this*/ ж<Ints> Ꮡbs, uint64 n) {
    ref var bs = ref Ꮡbs.DerefOrNull();

    if (n < 64) {
        Ꮡbs.Ꮡlo.Set(n);
        return;
    }
    if (bs.hi == nil) {
        bs.hi = new map<uint64, EmptyStruct>();
    }
    bs.hi[n] = new EmptyStruct();
}
internal static void Clear⁔(/*this*/ ж<Ints> Ꮡbs, uint64 n) {
    ref var bs = ref Ꮡbs.DerefOrNull();

    if (n < 64) {
        Ꮡbs.Ꮡlo.Clear(n);
        return;
    }
    delete(bs.hi, n);
}

} // end set_package
