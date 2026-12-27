/*
Copyright 2016 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.util;

using list = container.list_package;
using sync = sync_package;
using time = time_package;
using container;

partial class cache_package {

partial interface Clock {
    time.Time Now();
}

partial struct realClock {
}

internal static time.Time Now⁔(/*this*/ realClock _) { return time.Now(); }

partial struct LRUExpireCache {
    internal Clock clock;
    internal sync.Mutex @lock;
    internal nint maxSize;
    internal list.List evictionList;
    internal map<any, ж<list.Element>> entries;
}

public static ж<LRUExpireCache> NewLRUExpireCache(nint maxSize) {
    return NewLRUExpireCacheWithClock(maxSize, new realClock());
}

public static ж<LRUExpireCache> NewLRUExpireCacheWithClock(nint maxSize, Clock clock) {
    if (maxSize <= 0) {
        throw panic("maxSize must be > 0");
    }

    return Ꮡ(new LRUExpireCache(
        clock: clock,
        maxSize: maxSize,
        entries: new map<any, ж<list.Element>>{}
    ));
}

partial struct cacheEntry {
    internal any key;
    internal any value;
    internal time.Time expireTime;
}

internal static void Add⁔(/*this*/ ж<LRUExpireCache> Ꮡc, any key, any value, time.Duration ttl) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    c.@lock.Lock();
    /* defer c.lock.Unlock() */ ᒐd1 = true;

    var (oldElement, ok) = c.entries[key, ꟷ];
    if (ok) {
        Ꮡc.ᏑevictionList.MoveToFront(oldElement);
        (~oldElement).Value._<ж<cacheEntry>>().value = value;
        var evalᴛ1 = c.clock.Now();
        var evalᴛ2 = evalᴛ1.Add(ttl);
        (~oldElement).Value._<ж<cacheEntry>>().expireTime = evalᴛ2;
        return;
    }

    if (c.evictionList.Len() >= c.maxSize) {
        var toEvict = c.evictionList.Back();
        Ꮡc.ᏑevictionList.Remove(toEvict);
        delete(c.entries, (~toEvict).Value._<ж<cacheEntry>>().key);
    }

    var entry = Ꮡ(new cacheEntry(
        key: key,
        value: value,
        expireTime: c.clock.Now().Add(ttl)
    ));
    var element = Ꮡc.ᏑevictionList.PushFront(entry.OrTypedNil());
    c.entries[key] = element;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡc.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

internal static (any, bool) Get⁔(/*this*/ ж<LRUExpireCache> Ꮡc, any key) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    c.@lock.Lock();
    /* defer c.lock.Unlock() */ ᒐd1 = true;

    var (element, ok) = c.entries[key, ꟷ];
    if (!ok) {
        return (default, false);
    }

    if (c.clock.Now().After((~element).Value._<ж<cacheEntry>>().expireTime)) {
        Ꮡc.ᏑevictionList.Remove(element);
        delete(c.entries, key);
        return (default, false);
    }

    Ꮡc.ᏑevictionList.MoveToFront(element);

    return ((~element).Value._<ж<cacheEntry>>().value, true);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡc.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

internal static void Remove⁔(/*this*/ ж<LRUExpireCache> Ꮡc, any key) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    c.@lock.Lock();
    /* defer c.lock.Unlock() */ ᒐd1 = true;

    var (element, ok) = c.entries[key, ꟷ];
    if (!ok) {
        return;
    }

    Ꮡc.ᏑevictionList.Remove(element);
    delete(c.entries, key);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡc.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

internal static void RemoveAll⁔(/*this*/ ж<LRUExpireCache> Ꮡc, Func<any, bool> predicate) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    c.@lock.Lock();
    /* defer c.lock.Unlock() */ ᒐd1 = true;

    foreach (var (key, element) in c.entries) {
        if (predicate(key)) {
            Ꮡc.ᏑevictionList.Remove(element);
            delete(c.entries, key);
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡc.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

internal static slice<any> Keys⁔(/*this*/ ж<LRUExpireCache> Ꮡc) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    c.@lock.Lock();
    /* defer c.lock.Unlock() */ ᒐd1 = true;

    var now = c.clock.Now();

    var val = new slice<any>(0, c.evictionList.Len());
    for (var element = c.evictionList.Back(); element != nil; element = element.Prev()) {
        if (!now.After((~element).Value._<ж<cacheEntry>>().expireTime)) {
            val = append(val, (~element).Value._<ж<cacheEntry>>().key);
        }
    }

    return val;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡc.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

} // end cache_package
