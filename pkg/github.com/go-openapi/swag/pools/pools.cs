// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.swag;

using iter = iter_package;
using slices = slices_package;
using sync = sync_package;
using atomic = go.sync.atomic_package;
using go.sync;
using ꓸꓸꓸPoolSliceOption = variadic<pools_package.PoolSliceOption>;

partial class pools_package {

partial interface Resettable {
    void Reset();
}

internal static partial void resetIfResettable<T>(ж<T> v) {
    var (r, ok) = ((any)v.OrTypedNil())._<Resettable>(ᐧ); if (ok) {
        r.Reset();
    }
}

internal const uint32 stateIdle = /* iota */ 0;
internal const uint32 stateBorrowed = 1;

partial struct redeemable<T> {
    internal ж<T> inner;
    internal Action redeemer;
    internal atomic.Uint32 state;
}

internal static readonly @string redeemPanic = "pools: double redeem detected (object already returned to the pool); a borrowed object must be redeemed exactly once";

partial struct Pool<T> {
    internal sync.Pool pool;
    internal tracker<T> tracker;
}

partial struct PoolRedeemable<T> {
    internal sync.Pool pool;
    internal tracker<redeemable<T>> tracker;
}

public static ж<Pool<T>> New<T>() {
    var p = Ꮡ(new Pool<T>());
    p.pool = new sync.Pool(
        New: [GoFunc("New[...].func1")] () => @new<T>()
    );
    p.tracker.register();

    return p;
}

public static ж<PoolRedeemable<T>> NewRedeemable<T>() {
    var p = Ꮡ(new PoolRedeemable<T>());
        var pʗ1 = p;
    p.pool = new sync.Pool(
        New: [GoFunc("NewRedeemable[...].func1")] () => {
            var r = Ꮡ(new redeemable<T>(inner: @new<T>()));
            var pʗ2 = pʗ1;
            var rʗ1 = r;
            r.redeemer = [GoFunc("NewRedeemable[...].func1.1")] () => {
                if (!rʗ1.Ꮡstate.CompareAndSwap(stateBorrowed, stateIdle)) {
                    throw panic(redeemPanic);
                }
                resetIfResettable(rʗ1.inner);
                pʗ2.Ꮡpool.Put(rʗ1.OrTypedNil());
            };

            return r.OrTypedNil();
        }
    );
    p.tracker.register();

    return p;
}

internal static ж<T> Borrow⁔<T>(/*this*/ ж<Pool<T>> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    var target = Ꮡp.Ꮡpool.Get()._<ж<T>>();
    resetIfResettable(target);
    p.tracker.onBorrow(target);

    return target;
}

internal static void Redeem⁔<T>(/*this*/ ж<Pool<T>> Ꮡp, ж<T> ptr) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (ptr == nil) {
        return;
    }
    p.tracker.onRedeem(ptr);
    resetIfResettable(ptr);
    Ꮡp.Ꮡpool.Put(ptr.OrTypedNil());
}

internal static (ж<T>, Action) BorrowWithRedeem⁔<T>(/*this*/ ж<PoolRedeemable<T>> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    var container = Ꮡp.Ꮡpool.Get()._<ж<redeemable<T>>>();
    container.Ꮡstate.Store(stateBorrowed);
    resetIfResettable(container.inner);

    var evalᴛ1 = p.tracker.borrowRedeemer(container, container.redeemer);
    return (container.inner, evalᴛ1);
}

partial struct Slice<T> {
    internal nint length;
    internal slice<T> inner;
}

internal static slice<T> Slice⁔<T>(/*this*/ ref Slice<T> s) {
    return s.inner;
}

internal static slice<T> Grow⁔<T>(/*this*/ ref Slice<T> s, nint size) {
    s.inner = slices.Grow<slice<T>, T>(s.inner, size);

    return s.inner;
}

internal static nint Len⁔<T>(/*this*/ ref Slice<T> s) {
    return len(s.inner);
}

internal static nint Cap⁔<T>(/*this*/ ref Slice<T> s) {
    return cap(s.inner);
}

internal static slice<T> Append⁔<T>(/*this*/ ref Slice<T> s, params variadic<T> elemsʗp) {
    var elems = elemsʗp.sslice();

    s.inner = appendꓸꓸꓸ(s.inner, elems);

    return s.inner;
}

internal static slice<T> Concat⁔<T>(/*this*/ ref Slice<T> s, slice<T> Δslice) {
    s.inner = appendꓸꓸꓸ(s.inner, Δslice);

    return s.inner;
}

internal static iter.Seq2<nint, T> IndexedElems⁔<T>(/*this*/ ж<Slice<T>> Ꮡs) {
    return [GoFunc("(*Slice[...]).IndexedElems.func1")] (Func<nint, T, bool> yield) => {
        foreach (var (i, elem) in range(Ꮡs.Value.inner)) {
            if (!yield(i, elem)) {
                return;
            }
        }
    };
}

internal static void Reset⁔<T>(/*this*/ ref Slice<T> s) {
    clear(s.inner);
    if (s.length > cap(s.inner)) {
        s.inner = slices.Grow<slice<T>, T>(s.inner[..0], s.length);
    }
    s.inner = s.inner.slice(0, s.length);
}

internal static void Clip⁔<T>(/*this*/ ref Slice<T> s) {
    s.inner = slices.Clip<slice<T>, T>(s.inner);
}

internal static void resetWithCapacity⁔<T>(/*this*/ ref Slice<T> s, nint capacity) {
    s.inner = new slice<T>(s.length, max(s.length, capacity));
}

partial struct PoolSlice<T> {
    internal ж<PoolRedeemable<Slice<T>>> redeemable;
}

public delegate void PoolSliceOption(ж<poolSliceOptions> _);

public partial struct poolSliceOptions {
    internal nint minCapacity;
    internal nint length;
    internal nint maxCapacity;
}

public static PoolSliceOption WithMinimumCapacity(nint size) {
    return [GoFunc("WithMinimumCapacity.func1")] (ж<poolSliceOptions> o) => {
        o.minCapacity = size;
    };
}

public static PoolSliceOption WithMaxCapacity(nint size) {
    return [GoFunc("WithMaxCapacity.func1")] (ж<poolSliceOptions> o) => {
        o.maxCapacity = size;
    };
}

public static PoolSliceOption WithLength(nint size) {
    return [GoFunc("WithLength.func1")] (ж<poolSliceOptions> o) => {
        o.length = size;
    };
}

public static ж<PoolSlice<T>> NewPoolSlice<T>(params ꓸꓸꓸPoolSliceOption optsʗp) {
    var opts = optsʗp.sslice();

    ref var o = ref heap(new poolSliceOptions(), out var Ꮡo);
    foreach (var (_, apply) in range(opts)) {
        apply(Ꮡo);
    }

    var rp = Ꮡ(new PoolRedeemable<Slice<T>>());
        var rpʗ1 = rp;
    rp.pool = new sync.Pool(
        New: [GoFunc("NewPoolSlice[...].func1")] () => {
            var s = Ꮡ(new redeemable<Slice<T>>(
                inner: Ꮡ(new Slice<T>(
                    length: Ꮡo.Value.length,
                    inner: new slice<T>(Ꮡo.Value.length, max(Ꮡo.Value.length, Ꮡo.Value.minCapacity))
                ))
            ));

            var rpʗ2 = rpʗ1;
            var sʗ1 = s;
            s.redeemer = [GoFunc("NewPoolSlice[...].func1.1")] () => {
                if (!sʗ1.Ꮡstate.CompareAndSwap(stateBorrowed, stateIdle)) {
                    throw panic(redeemPanic);
                }
                if (Ꮡo.Value.maxCapacity > 0 && sʗ1.inner.Cap() > Ꮡo.Value.maxCapacity) {
                    sʗ1.inner.resetWithCapacity(Ꮡo.Value.minCapacity);
                } else {
                    sʗ1.inner.Reset();
                }
                rpʗ2.Ꮡpool.Put(sʗ1.OrTypedNil());
            };

            return s.OrTypedNil();
        }
    );
    rp.tracker.register();

    return Ꮡ(new PoolSlice<T>(redeemable: rp));
}

internal static (ж<Slice<T>>, Action) BorrowWithRedeem⁔<T>(/*this*/ ref PoolSlice<T> p) {
    return p.redeemable.BorrowWithRedeem();
}

internal static (ж<Slice<T>>, Action) BorrowWithSizeAndRedeem⁔<T>(/*this*/ ref PoolSlice<T> p, nint size) {
    var (s, redeem) = p.BorrowWithRedeem();
    s.Grow(size);

    return (s, redeem);
}

} // end pools_package
