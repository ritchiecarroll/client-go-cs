/*
Copyright 2021 The Kubernetes Authors.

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

global using Key = object;
global using EvictionFunc = System.Action<object, object>;

namespace go.k8s.io.utils;

using fmt = fmt_package;
using sync = sync_package;
using groupcache = go.k8s.io.utils.@internal.third_party.forked.golang.golang_lru.golang_lru_package;
using go.k8s.io.utils.@internal.third_party.forked.golang.golang_lru;
using golang_lru = go.k8s.io.utils.@internal.third_party.forked.golang.golang_lru.golang_lru_package;

partial class lru_package {

partial struct Cache {
    internal ж<groupcache.Cache> cache;
    internal sync.RWMutex @lock;
}

public static ж<Cache> New(nint size) {
    return Ꮡ(new Cache(
        cache: groupcache.New(size)
    ));
}

public static ж<Cache> NewWithEvictionFunc(nint size, EvictionFunc f) {
    var c = New(size);
    c.cache.OnEvicted = f;
    return c;
}

internal static error SetEvictionFunc⁔(/*this*/ ж<Cache> Ꮡc, EvictionFunc f) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    Ꮡc.Ꮡlock.Lock();
    /* defer c.lock.Unlock() */ ᒐd1 = true;
    if (c.cache.OnEvicted != nil) {
        return fmt.Errorf("lru cache eviction function is already set"u8);
    }
    c.cache.OnEvicted = f;
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡc.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static void Add⁔(/*this*/ ж<Cache> Ꮡc, golang_lruꓸKey key, any value) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    Ꮡc.Ꮡlock.Lock();
    /* defer c.lock.Unlock() */ ᒐd1 = true;
    c.cache.Add(key, value);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡc.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static (any value, bool ok) Get⁔(/*this*/ ж<Cache> Ꮡc, golang_lruꓸKey key) { any value = default; bool ok = default; GoFrame ᒐ = default; try {
    ref var c = ref Ꮡc.DerefOrNull();

    Ꮡc.Ꮡlock.Lock();
    defer(Ꮡc.Ꮡlock.Unlock, ref ᒐ);
    (value, ok) = c.cache.Get(key);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } return (value, ok); }

internal static void Remove⁔(/*this*/ ж<Cache> Ꮡc, golang_lruꓸKey key) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    Ꮡc.Ꮡlock.Lock();
    /* defer c.lock.Unlock() */ ᒐd1 = true;
    c.cache.Remove(key);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡc.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static void RemoveOldest⁔(/*this*/ ж<Cache> Ꮡc) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    Ꮡc.Ꮡlock.Lock();
    /* defer c.lock.Unlock() */ ᒐd1 = true;
    c.cache.RemoveOldest();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡc.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static nint Len⁔(/*this*/ ж<Cache> Ꮡc) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    Ꮡc.Ꮡlock.RLock();
    /* defer c.lock.RUnlock() */ ᒐd1 = true;
    return c.cache.Len();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡc.Ꮡlock.RUnlock(); ᒐ.Run(); } }

internal static void Clear⁔(/*this*/ ж<Cache> Ꮡc) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    Ꮡc.Ꮡlock.Lock();
    /* defer c.lock.Unlock() */ ᒐd1 = true;
    c.cache.Clear();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡc.Ꮡlock.Unlock(); ᒐ.Run(); } }

} // end lru_package
