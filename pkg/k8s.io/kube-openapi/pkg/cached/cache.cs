/*
Copyright 2022 The Kubernetes Authors.

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
*/

namespace go.k8s.io.kube_openapi.pkg;

using fmt = fmt_package;
using sync = sync_package;
using atomic = go.sync.atomic_package;
using go.sync;

partial class cached_package {

partial interface Value<T> {
    (T value, @string etag, error err) Get();
}

partial struct Result<T> {
    public T Value;
    public @string Etag;
    public error Err;
}

internal static (T, @string, error) Get⁔<T>(/*this*/ Result<T> r) {
    return (r.Value.ΔCopy(), r.Etag, r.Err);
}

public static Value<T> Func<T>(Func<(T, @string, error)> fn) {
    return new valueFuncᴠValue<T>((fn is {} fnᴛ1 ? new valueFunc<T>(fnᴛ1) : null));
}

internal delegate (T, @string, error) valueFunc<T>();

internal static partial (T, @string, error) Get⁔<T>(/*this*/ valueFunc<T> c) {
    return c();
}

public static Value<T> Static<T>(T value, @string etag) {
    return new Result<T>(Value: value.ΔCopy(), Etag: etag);
}

public static Value<V> Merge<K, T, V>(Func<map<K, Result<T>>, (V, @string, error)> mergeFn, map<K, Value<T>> caches) {
    var list = new slice<Value<T>>(0, len(caches));

    var indexes = new map<nint, K>(len(caches));
    nint i = 0;
    foreach (var (kᴛ1, _) in caches) {
        var k = kᴛ1.ΔCopy();

        list = append(list, caches[k]);
        indexes[i] = k.ΔCopy();
        i++;
    }

    var indexesʗ1 = indexes;
    return MergeList<T, V>([GoFunc("Merge[...].func1")] (V, @string, error) (slice<Result<T>> results) => {
        if (len(results) != len(indexesʗ1)) {
            throw panic(fmt.Errorf("invalid result length %d, expected %d"u8, len(results), len(indexesʗ1)));
        }
        var m = new map<K, Result<T>>(len(results));
        foreach (var iΔ1 in range(len(results))) {
            m[indexesʗ1[iΔ1, builtin.GoZero<K>]] = results[iΔ1].ΔClone();
        }
        return mergeFn(m);
    }, list);
}

public static Value<V> MergeList<T, V>(Func<slice<Result<T>>, (V, @string, error)> mergeFn, slice<Value<T>> delegates) {
    return new listMergerжValue<T, V>(Ꮡ(new listMerger<T, V>(
        mergeFn: mergeFn,
        delegates: delegates, result: golib.GoTypeArgZero.Of<Result<V>>()
    )));
}

partial struct listMerger<T, V> {
    internal sync.Mutex @lock;
    internal Func<slice<Result<T>>, (V, @string, error)> mergeFn;
    internal slice<Value<T>> delegates;
    internal slice<Result<T>> cache;
    internal Result<V> result;
}

internal partial struct prepareResultsLocked_type<T> /*dyn*/ {
    /*embed*/ internal nint @int;
    /*embed*/ public Result<T> Result;
}

internal static partial slice<Result<T>> prepareResultsLocked⁔<T, V>(/*this*/ ж<listMerger<T, V>> Ꮡc) {
    ref var c = ref Ꮡc.DerefOrNull();

    var cacheResults = new slice<Result<T>>(len(c.delegates));
    var ch = new channel<prepareResultsLocked_type<T>>(len(c.delegates));
    foreach (var i in range(len(c.delegates))) {
        var chʗ1 = ch;
        goǃ([GoFunc("(*listMerger[...]).prepareResultsLocked.func1")] (nint index) => {
            var (value, etag, err) = Ꮡc.Value.delegates[index].Get();
            chʗ1.ᐸꟷ(new prepareResultsLocked_type<T>(index, new Result<T>(Value: value.ΔCopy(), Etag: etag, Err: err)));
        }, i);
    }
    for (nint i = 0; i < len(c.delegates); i++) {
        var res = ᐸꟷ(ch);
        cacheResults[res.@int].AssignFrom(res.Result);
    }
    return cacheResults;
}

internal static bool needsRunningLocked⁔<T, V>(/*this*/ ref listMerger<T, V> c, slice<Result<T>> results) {
    if (c.cache == nil) {
        return true;
    }
    if (c.result.Err != nil) {
        return true;
    }
    if (len(results) != len(c.cache)) {
        throw panic(fmt.Errorf("invalid number of results: %v (expected %v)"u8, len(results), len(c.cache)));
    }
    foreach (var (i, oldResult) in range(c.cache)) {
        var newResult = results[i];
        if (newResult.Etag != oldResult.Etag || newResult.Err != nil || oldResult.Err != nil) {
            return true;
        }
    }
    return false;
}

internal static (V, @string, error) Get⁔<T, V>(/*this*/ ж<listMerger<T, V>> Ꮡc) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    c.@lock.Lock();
    /* defer c.lock.Unlock() */ ᒐd1 = true;
    var cacheResults = Ꮡc.prepareResultsLocked();
    if (c.needsRunningLocked(cacheResults)) {
        c.cache = cacheResults;
        ref var cᴛ1 = ref c.result.Value;
        (var cᴛ2, c.result.Etag, c.result.Err) = c.mergeFn(c.cache);
        assign(ref cᴛ1, cᴛ2);
    }
    return (c.result.Value.ΔCopy(), c.result.Etag, c.result.Err);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡc.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

public static Value<V> Transform<T, V>(Func<T, @string, error, (V, @string, error)> transformerFn, Value<T> source) {
    return MergeList<T, V>([GoFunc("Transform[...].func1")] (V, @string, error) (slice<Result<T>> delegates) => {
        if (len(delegates) != 1) {
            throw panic(fmt.Errorf("invalid cache for transformer cache: %v"u8, delegates));
        }
        return transformerFn(delegates[0].Value, delegates[0].Etag, delegates[0].Err);
    }, slice<Value<T>>([source]));
}

public static Value<T> Once<T>(Value<T> d) {
    return new onceжValue<T>(Ꮡ(new once<T>(
        data: d, result: golib.GoTypeArgZero.Of<Result<T>>()
    )));
}

partial struct once<T> {
    internal sync.Once Δonce;
    internal Value<T> data;
    internal Result<T> result;
}

internal static (T, @string, error) Get⁔<T>(/*this*/ ж<once<T>> Ꮡc) {
    ref var c = ref Ꮡc.DerefOrNull();

    Ꮡc.ᏑΔonce.Do([GoFunc("(*once[...]).Get.func1")] () => {
        ref var cᴛ1 = ref Ꮡc.Value.result.Value;
        (var cᴛ2, Ꮡc.Value.result.Etag, Ꮡc.Value.result.Err) = Ꮡc.Value.data.Get();
        assign(ref cᴛ1, cᴛ2);
    });
    return (c.result.Value.ΔCopy(), c.result.Etag, c.result.Err);
}

partial interface Replaceable<T> :
    Value<T>
{
    void Store(Value<T> _);
}

partial struct Atomic<T> {
    internal atomic.Pointer<Value<T>> value;
}

internal static Replaceable<slice<byte>> _ᴛ1ʗ = new AtomicжReplaceable<slice<byte>>(Ꮡ(new Atomic<slice<byte>>()));

internal static void Store⁔<T>(/*this*/ ж<Atomic<T>> Ꮡx, Value<T> valʗp) {
    ref var val = ref heap(valʗp, out var Ꮡval);

    Ꮡx.Ꮡvalue.Store(Ꮡval);
}

internal static partial (T, @string, error) Get⁔<T>(/*this*/ ж<Atomic<T>> Ꮡx) { return (Ꮡx.Ꮡvalue.Load().ValueSlot).Get(); }

partial struct LastSuccess<T> {
    /*embed*/ public Atomic<T> Atomic;
    internal atomic.Pointer<Result<T>> success;
}

internal static Replaceable<slice<byte>> _ᴛ2ʗ = new LastSuccessжReplaceable<slice<byte>>(Ꮡ(new LastSuccess<slice<byte>>()));

internal static (T, @string, error) Get⁔<T>(/*this*/ ж<LastSuccess<T>> Ꮡc) {
    var success = Ꮡc.Ꮡsuccess.Load();
    ref var etag = ref heap<@string>(out var Ꮡetag);
    (var value, etag, var err) = Ꮡc.ᏑAtomic.Get();
    if (err == nil) {
        if (success == nil) {
            Ꮡc.Ꮡsuccess.CompareAndSwap(nil, Ꮡ(new Result<T>(Value: value.ΔCopy(), Etag: etag, Err: err)));
        }
        return (value, etag, err);
    }

    if (success != nil) {
        return ((~success).Value.ΔCopy(), success.Etag, success.Err);
    }

    return (value, etag, err);
}

} // end cached_package
