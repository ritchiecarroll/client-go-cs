/*
Copyright 2017 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.tools;

using heap = container.heap_package;
using fmt = fmt_package;
using sync = sync_package;
using container;

partial class cache_package {

internal static readonly @string closedMsg = "heap is closed"u8;

public delegate bool LessFunc(any _Δp0, any _Δp1);

partial struct heapItem {
    internal any obj;
    internal nint index;
}

partial struct itemKeyValue {
    internal @string key;
    internal any obj;
}

partial struct heapData {
    internal map<@string, ж<heapItem>> items;
    internal slice<@string> queue;
    internal KeyFunc keyFunc;
    internal LessFunc lessFunc;
}

internal static heap.Interface _ᴛ9ʗ = ((heap.Interface)new heapDataжInterface(Ꮡ(new heapData())));

internal static partial bool Less⁔(/*this*/ ref heapData h, nint i, nint j) {
    if (i > len(h.queue) || j > len(h.queue)) {
        return false;
    }
    var (itemi, ok) = h.items[h.queue[i], ꟷ];
    if (!ok) {
        return false;
    }
    (var itemj, ok) = h.items[h.queue[j], ꟷ];
    if (!ok) {
        return false;
    }
    return h.lessFunc(itemi.obj, itemj.obj);
}

internal static nint Len⁔(/*this*/ ref heapData h) { return len(h.queue); }

internal static void Swap⁔(/*this*/ ref heapData h, nint i, nint j) {
    (h.queue[i], h.queue[j]) = (h.queue[j], h.queue[i]);
    var item = h.items[h.queue[i]];
    item.index = i;
    item = h.items[h.queue[j]];
    item.index = j;
}

internal static void Push⁔(/*this*/ ref heapData h, any kv) {
    var keyValue = kv._<ж<itemKeyValue>>();
    ref var n = ref heap<nint>(len(h.queue), out var Ꮡn);
    h.items[keyValue.key] = Ꮡ(new heapItem(keyValue.obj, n));
    h.queue = append(h.queue, keyValue.key);
}

internal static any Pop⁔(/*this*/ ref heapData h) {
    @string key = h.queue[len(h.queue) - 1];
    h.queue = h.queue.slice(0, len(h.queue) - 1);
    var (item, ok) = h.items[key, ꟷ];
    if (!ok) {
        return default;
    }
    delete(h.items, key);
    return item.obj;
}

partial struct Heap {
    internal sync.RWMutex @lock;
    internal sync.Cond cond;
    internal ж<heapData> data;
    internal bool closed;
}

internal static void Close⁔(/*this*/ ж<Heap> Ꮡh) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var h = ref Ꮡh.DerefOrNull();

    Ꮡh.Ꮡlock.Lock();
    /* defer h.lock.Unlock() */ ᒐd1 = true;
    h.closed = true;
    Ꮡh.Ꮡcond.Broadcast();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡh.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static error Add⁔(/*this*/ ж<Heap> Ꮡh, any obj) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var h = ref Ꮡh.DerefOrNull();

    var (key, err) = h.data.keyFunc(obj);
    if (err != nil) {
        return new KeyError(obj, err);
    }
    Ꮡh.Ꮡlock.Lock();
    /* defer h.lock.Unlock() */ ᒐd1 = true;
    if (h.closed) {
        return fmt.Errorf(closedMsg);
    }
    var (_, exists) = h.data.items[key, ꟷ]; if (exists) {
        h.data.items[key].obj = obj;
        heap.Fix(new heapDataжInterface(h.data), h.data.items[key].index);
    } else {
        h.addIfNotPresentLocked(key, obj);
    }
    Ꮡh.Ꮡcond.Broadcast();
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡh.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static error BulkAdd⁔(/*this*/ ж<Heap> Ꮡh, slice<any> list) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var h = ref Ꮡh.DerefOrNull();

    Ꮡh.Ꮡlock.Lock();
    /* defer h.lock.Unlock() */ ᒐd1 = true;
    if (h.closed) {
        return fmt.Errorf(closedMsg);
    }
    foreach (var (_, obj) in range(list)) {
        var (key, err) = h.data.keyFunc(obj);
        if (err != nil) {
            return new KeyError(obj, err);
        }
        var (_, exists) = h.data.items[key, ꟷ]; if (exists) {
            h.data.items[key].obj = obj;
            heap.Fix(new heapDataжInterface(h.data), h.data.items[key].index);
        } else {
            h.addIfNotPresentLocked(key, obj);
        }
    }
    Ꮡh.Ꮡcond.Broadcast();
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡh.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static error AddIfNotPresent⁔(/*this*/ ж<Heap> Ꮡh, any obj) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var h = ref Ꮡh.DerefOrNull();

    var (id, err) = h.data.keyFunc(obj);
    if (err != nil) {
        return new KeyError(obj, err);
    }
    Ꮡh.Ꮡlock.Lock();
    /* defer h.lock.Unlock() */ ᒐd1 = true;
    if (h.closed) {
        return fmt.Errorf(closedMsg);
    }
    h.addIfNotPresentLocked(id, obj);
    Ꮡh.Ꮡcond.Broadcast();
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡh.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static void addIfNotPresentLocked⁔(/*this*/ ref Heap h, @string key, any obj) {
    var (_, exists) = h.data.items[key, ꟷ]; if (exists) {
        return;
    }
    heap.Push(new heapDataжInterface(h.data), Ꮡ(new itemKeyValue(key, obj)));
}

internal static error Update⁔(/*this*/ ж<Heap> Ꮡh, any obj) {
    return Ꮡh.Add(obj);
}

internal static error Delete⁔(/*this*/ ж<Heap> Ꮡh, any obj) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var h = ref Ꮡh.DerefOrNull();

    var (key, err) = h.data.keyFunc(obj);
    if (err != nil) {
        return new KeyError(obj, err);
    }
    Ꮡh.Ꮡlock.Lock();
    /* defer h.lock.Unlock() */ ᒐd1 = true;
    var (item, ok) = h.data.items[key, ꟷ]; if (ok) {
        heap.Remove(new heapDataжInterface(h.data), item.index);
        return default;
    }
    return fmt.Errorf("object not found"u8);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡh.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static (any, error) Pop⁔(/*this*/ ж<Heap> Ꮡh) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var h = ref Ꮡh.DerefOrNull();

    Ꮡh.Ꮡlock.Lock();
    /* defer h.lock.Unlock() */ ᒐd1 = true;
    while (len(h.data.queue) == 0) {
        if (h.closed) {
            return (default, fmt.Errorf("heap is closed"u8));
        }
        Ꮡh.Ꮡcond.Wait();
    }
    var obj = heap.Pop(new heapDataжInterface(h.data));
    if (obj == nil) {
        return (default, fmt.Errorf("object was removed from heap data"u8));
    }

    return (obj, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡh.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static slice<any> List⁔(/*this*/ ж<Heap> Ꮡh) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var h = ref Ꮡh.DerefOrNull();

    Ꮡh.Ꮡlock.RLock();
    /* defer h.lock.RUnlock() */ ᒐd1 = true;
    var list = new slice<any>(0, len(h.data.items));
    foreach (var (_, item) in h.data.items) {
        list = append(list, item.obj);
    }
    return list;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡh.Ꮡlock.RUnlock(); ᒐ.Run(); } }

internal static slice<@string> ListKeys⁔(/*this*/ ж<Heap> Ꮡh) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var h = ref Ꮡh.DerefOrNull();

    Ꮡh.Ꮡlock.RLock();
    /* defer h.lock.RUnlock() */ ᒐd1 = true;
    var list = new slice<@string>(0, len(h.data.items));
    foreach (var (key, _) in h.data.items) {
        list = append(list, key);
    }
    return list;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡh.Ꮡlock.RUnlock(); ᒐ.Run(); } }

internal static partial (any, bool, error) Get⁔(/*this*/ ж<Heap> Ꮡh, any obj) {
    ref var h = ref Ꮡh.DerefOrNull();

    var (key, err) = h.data.keyFunc(obj);
    if (err != nil) {
        return (default, false, new KeyError(obj, err));
    }
    return Ꮡh.GetByKey(key);
}

internal static (any, bool, error) GetByKey⁔(/*this*/ ж<Heap> Ꮡh, @string key) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var h = ref Ꮡh.DerefOrNull();

    Ꮡh.Ꮡlock.RLock();
    /* defer h.lock.RUnlock() */ ᒐd1 = true;
    var (item, exists) = h.data.items[key, ꟷ];
    if (!exists) {
        return (default, false, default);
    }
    return (item.obj, true, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡh.Ꮡlock.RUnlock(); ᒐ.Run(); } }

internal static bool IsClosed⁔(/*this*/ ж<Heap> Ꮡh) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var h = ref Ꮡh.DerefOrNull();

    Ꮡh.Ꮡlock.RLock();
    /* defer h.lock.RUnlock() */ ᒐd1 = true;
    return h.closed;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡh.Ꮡlock.RUnlock(); ᒐ.Run(); } }

public static ж<Heap> NewHeap(KeyFunc keyFn, LessFunc lessFn) {
    var h = Ꮡ(new Heap(
        data: Ꮡ(new heapData(
            items: new map<@string, ж<heapItem>>{},
            queue: [],
            keyFunc: keyFn,
            lessFunc: lessFn
        ))
    ));
    h.cond.L = new sync.RWMutexжLocker(h.Ꮡlock);
    return h;
}

} // end cache_package
