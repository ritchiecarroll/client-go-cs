/*
Copyright 2019 The Kubernetes Authors.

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

using heap = container.heap_package;
using sync = sync_package;
using time = time_package;
using clock = go.k8s.io.utils.clock_package;
using container;
using go.k8s.io.utils;

partial class cache_package {

public static ж<Expiring> NewExpiring() {
    return NewExpiringWithClock(new clock_RealClockᴠClock(new clock.RealClock()));
}

public static ж<Expiring> NewExpiringWithClock(clock.Clock clockΔ1) {
    return Ꮡ(new Expiring(
        clock: clockΔ1,
        cache: new map<any, entry>()
    ));
}

partial struct Expiring {
    public bool AllowExpiredGet;
    internal clock.Clock clock;
    internal sync.RWMutex mu;
    internal map<any, entry> cache;
    internal uint64 generation;
    internal expiringHeap heap;
}

partial struct entry {
    internal any val;
    internal time.Time expiry;
    internal uint64 generation;
}

internal static (any val, bool ok) Get⁔(/*this*/ ж<Expiring> Ꮡc, any key) { any val = default; bool ok = default; GoFrame ᒐ = default; try {
    ref var c = ref Ꮡc.DerefOrNull();

    Ꮡc.Ꮡmu.RLock();
    defer(Ꮡc.Ꮡmu.RUnlock, ref ᒐ);
    (var e, ok) = c.cache[key, ꟷ];
    if (!ok) {
        (val, ok) = (default, false); goto ᒐdone;
    }
    if (!c.AllowExpiredGet && !c.clock.Now().Before(e.expiry)) {
        (val, ok) = (default, false); goto ᒐdone;
    }
    (val, ok) = (e.val, true);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return (val, ok); }

internal static void Set⁔(/*this*/ ж<Expiring> Ꮡc, any key, any val, time.Duration ttl) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    var now = c.clock.Now();
    ref var expiry = ref heap<time.Time>(now.Add(ttl), out var Ꮡexpiry);

    Ꮡc.Ꮡmu.Lock();
    /* defer c.mu.Unlock() */ ᒐd1 = true;

    c.generation++;

    c.cache[key] = new entry(
        val: val,
        expiry: expiry,
        generation: c.generation
    );

    Ꮡc.gc(now);

    heap.Push(new expiringHeapжInterface(Ꮡc.Ꮡheap), Ꮡ(new expiringHeapEntry(
        key: key,
        expiry: expiry,
        generation: c.generation
    )));
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡc.Ꮡmu.Unlock(); ᒐ.Run(); } }

internal static void Delete⁔(/*this*/ ж<Expiring> Ꮡc, any key) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    Ꮡc.Ꮡmu.Lock();
    /* defer c.mu.Unlock() */ ᒐd1 = true;
    c.del(key, 0);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡc.Ꮡmu.Unlock(); ᒐ.Run(); } }

internal static void del⁔(/*this*/ ref Expiring c, any key, uint64 generation) {
    var (e, ok) = c.cache[key, ꟷ];
    if (!ok) {
        return;
    }
    if (generation != 0 && generation != e.generation) {
        return;
    }
    delete(c.cache, key);
}

internal static nint Len⁔(/*this*/ ж<Expiring> Ꮡc) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    Ꮡc.Ꮡmu.RLock();
    /* defer c.mu.RUnlock() */ ᒐd1 = true;
    return len(c.cache);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡc.Ꮡmu.RUnlock(); ᒐ.Run(); } }

internal static void gc⁔(/*this*/ ж<Expiring> Ꮡc, time.Time now) {
    ref var c = ref Ꮡc.DerefOrNull();

    for (;;) {
        if (len(c.heap) == 0 || now.Before(c.heap[0].expiry)) {
            return;
        }
        var cleanup = heap.Pop(new expiringHeapжInterface(Ꮡc.Ꮡheap))._<ж<expiringHeapEntry>>();
        c.del(cleanup.key, cleanup.generation);
    }
}

partial struct expiringHeapEntry {
    internal any key;
    internal time.Time expiry;
    internal uint64 generation;
}

partial struct expiringHeap /*[]ж<expiringHeapEntry>*/;

internal static heap.Interface _ᴛ1ʗ = new expiringHeapжInterface(Ꮡ(new expiringHeap(new ж<expiringHeapEntry>[]{}.slice())));

internal static nint Len⁔(/*this*/ expiringHeap cq) {
    return len(cq);
}

internal static bool Less⁔(/*this*/ expiringHeap cq, nint i, nint j) {
    return cq[i].expiry.Before(cq[j].expiry);
}

internal static void Swap⁔(/*this*/ expiringHeap cq, nint i, nint j) {
    (cq[i], cq[j]) = (cq[j], cq[i]);
}

internal static void Push⁔(/*this*/ ref expiringHeap cq, any c) {
    cq = append(cq, c._<ж<expiringHeapEntry>>());
}

internal static any Pop⁔(/*this*/ ж<expiringHeap> Ꮡcq) {
    ref var cq = ref Ꮡcq.DerefOrNull();

    var evalᴛ1 = Ꮡcq.Len();
    var c = (cq)[evalᴛ1 - 1];
    var evalᴛ2 = Ꮡcq.Len();
    cq = (cq).slice(0, evalᴛ2 - 1);
    return c.OrTypedNil();
}

} // end cache_package
