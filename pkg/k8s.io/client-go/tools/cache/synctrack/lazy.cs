/*
Copyright 2023 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.tools.cache;

using sync = sync_package;
using atomic = go.sync.atomic_package;
using go.sync;

partial class synctrack_package {

partial struct Lazy<T> {
    public Func<(T, error)> Evaluate;
    internal atomic.Pointer<cacheEntry<T>> cache;
}

partial struct cacheEntry<T> {
    internal Func<(T, error)> eval;
    internal sync.RWMutex @lock;
    internal ж<T> result;
}

internal static (T, error) get⁔<T>(/*this*/ ж<cacheEntry<T>> Ꮡe) { GoFrame ᒐ = default; try {
    ref var e = ref Ꮡe.DerefOrNull();

    {
        var cur = func([GoFunc("(*cacheEntry[...]).get.func1")] ж<T> () => { GoFrame ᒐ = default; try {
            Ꮡe.Ꮡlock.RLock();
            defer(Ꮡe.Ꮡlock.RUnlock, ref ᒐ);
            return Ꮡe.Value.result;
        } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } })(); if (cur != nil) {
            return (cur.ValueSlot.ΔCopy(), default);
        }
    }

    Ꮡe.Ꮡlock.Lock();
    defer(Ꮡe.Ꮡlock.Unlock, ref ᒐ);
    if (e.result != nil) {
        return (e.result.ValueSlot.ΔCopy(), default);
    }
    ref var r = ref heap<T>(out var Ꮡr);
    (r, var err) = e.eval();
    if (err == nil) {
        e.result = Ꮡr;
    }
    return (r.ΔCopy(), err);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static ж<cacheEntry<T>> newCacheEntry⁔<T>(/*this*/ ref Lazy<T> z) {
    return Ꮡ(new cacheEntry<T>(eval: z.Evaluate));
}

internal static void Notify⁔<T>(/*this*/ ж<Lazy<T>> Ꮡz) {
    ref var z = ref Ꮡz.DerefOrNull();

    var evalᴛ1 = z.newCacheEntry();
    Ꮡz.Ꮡcache.Swap(evalᴛ1);
}

internal static (T, error) Get⁔<T>(/*this*/ ж<Lazy<T>> Ꮡz) {
    ref var z = ref Ꮡz.DerefOrNull();

    var e = Ꮡz.Ꮡcache.Load();
    if (e == nil) {
        Ꮡz.Ꮡcache.CompareAndSwap(nil, z.newCacheEntry());
        e = Ꮡz.Ꮡcache.Load();
    }
    return e.get();
}

} // end synctrack_package
