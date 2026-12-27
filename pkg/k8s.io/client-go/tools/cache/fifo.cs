/*
Copyright 2014 The Kubernetes Authors.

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

using errors = errors_package;
using sync = sync_package;
using sets = global::go.k8s.io.apimachinery.pkg.util.sets_package;
using global::go.k8s.io.apimachinery.pkg.util;

partial class cache_package {

public delegate error PopProcessFunc(any obj, bool isInInitialList);

public static error ErrFIFOClosed = errors.New("DeltaFIFO: manipulating with closed queue");

partial interface Queue :
    ReflectorStore
{
    (any, error) Pop(PopProcessFunc _);
    bool HasSynced();
    DoneChecker HasSyncedChecker();
    void Close();
}

partial interface QueueWithBatch :
    Queue
{
    error PopBatch(ProcessBatchFunc processBatch, PopProcessFunc processSingle);
}

partial struct FIFO {
    internal sync.RWMutex @lock;
    internal sync.Cond cond;
    internal map<@string, any> items;
    internal slice<@string> queue;
    internal channel<EmptyStruct> synced;
    internal bool syncedClosed;
    internal bool populated;
    internal nint initialPopulationCount;
    internal KeyFunc keyFunc;
    internal bool closed;
}

internal static Queue _ᴛ7ʗ = ((Queue)new FIFOжQueue(Ꮡ(new FIFO())));
internal static DoneChecker _ᴛ8ʗ = ((DoneChecker)new FIFOжDoneChecker(Ꮡ(new FIFO())));

internal static void Close⁔(/*this*/ ж<FIFO> Ꮡf) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.Ꮡlock.Lock();
    /* defer f.lock.Unlock() */ ᒐd1 = true;
    f.closed = true;
    Ꮡf.Ꮡcond.Broadcast();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡf.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static bool HasSynced⁔(/*this*/ ж<FIFO> Ꮡf) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.Ꮡlock.Lock();
    /* defer f.lock.Unlock() */ ᒐd1 = true;
    return f.hasSynced_locked();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡf.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static DoneChecker HasSyncedChecker⁔(/*this*/ ж<FIFO> Ꮡf) {
    return new FIFOжDoneChecker(Ꮡf);
}

internal static @string Name⁔(/*this*/ ref FIFO f) {
    return "FIFO";
}

internal static /*<-*/channel<EmptyStruct> Done⁔(/*this*/ ref FIFO f) {
    return f.synced.AsRecvOnly();
}

internal static bool hasSynced_locked⁔(/*this*/ ref FIFO f) {
    return f.syncedClosed;
}

internal static void checkSynced⁔(/*this*/ ref FIFO f) {
    var synced = f.populated && f.initialPopulationCount == 0;
    if (synced && !f.syncedClosed) {
        f.syncedClosed = true;
        close(f.synced);
    }
}

internal static error Add⁔(/*this*/ ж<FIFO> Ꮡf, any obj) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    var (id, err) = f.keyFunc(obj);
    if (err != nil) {
        return new KeyError(obj, err);
    }
    Ꮡf.Ꮡlock.Lock();
    /* defer f.lock.Unlock() */ ᒐd1 = true;
    f.populated = true;
    f.checkSynced();
    var (_, exists) = f.items[id, ꟷ]; if (!exists) {
        f.queue = append(f.queue, id);
    }
    f.items[id] = obj;
    Ꮡf.Ꮡcond.Broadcast();
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡf.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static error Update⁔(/*this*/ ж<FIFO> Ꮡf, any obj) {
    return Ꮡf.Add(obj);
}

internal static error Delete⁔(/*this*/ ж<FIFO> Ꮡf, any obj) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    var (id, err) = f.keyFunc(obj);
    if (err != nil) {
        return new KeyError(obj, err);
    }
    Ꮡf.Ꮡlock.Lock();
    /* defer f.lock.Unlock() */ ᒐd1 = true;
    f.populated = true;
    f.checkSynced();
    delete(f.items, id);
    return err;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡf.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static bool IsClosed⁔(/*this*/ ж<FIFO> Ꮡf) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.Ꮡlock.Lock();
    /* defer f.lock.Unlock() */ ᒐd1 = true;
    return f.closed;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡf.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static (any, error) Pop⁔(/*this*/ ж<FIFO> Ꮡf, PopProcessFunc process) { GoFrame ᒐ = default; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.Ꮡlock.Lock();
    defer(Ꮡf.Ꮡlock.Unlock, ref ᒐ);
    for (;;) {
        while (len(f.queue) == 0) {
            if (f.closed) {
                return (default, ErrFIFOClosed);
            }

            Ꮡf.Ꮡcond.Wait();
        }
        var isInInitialList = !f.hasSynced_locked();
        @string id = f.queue[0];
        f.queue = f.queue[1..];
        if (f.initialPopulationCount > 0) {
            f.initialPopulationCount--;
            defer(Ꮡf.checkSynced, ref ᒐ);
        }
        var (item, ok) = f.items[id, ꟷ];
        if (!ok) {
            continue;
        }
        delete(f.items, id);
        var err = process(item, isInInitialList);
        return (item, err);
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static error Replace⁔(/*this*/ ж<FIFO> Ꮡf, slice<any> list, @string resourceVersion) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    var items = new map<@string, any>(len(list));
    foreach (var (_, item) in range(list)) {
        var (key, err) = f.keyFunc(item);
        if (err != nil) {
            return new KeyError(item, err);
        }
        items[key] = item;
    }

    Ꮡf.Ꮡlock.Lock();
    /* defer f.lock.Unlock() */ ᒐd1 = true;

    if (!f.populated) {
        f.populated = true;
        f.initialPopulationCount = len(items);
        f.checkSynced();
    }

    f.items = items;
    f.queue = f.queue[..0];
    foreach (var (id, _) in items) {
        f.queue = append(f.queue, id);
    }
    if (len(f.queue) > 0) {
        Ꮡf.Ꮡcond.Broadcast();
    }
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡf.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static error Resync⁔(/*this*/ ж<FIFO> Ꮡf) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.Ꮡlock.Lock();
    /* defer f.lock.Unlock() */ ᒐd1 = true;

    var inQueue = sets.NewString();
    foreach (var (_, id) in range(f.queue)) {
        inQueue.Insert(id);
    }
    foreach (var (id, _) in f.items) {
        if (!inQueue.Has(id)) {
            f.queue = append(f.queue, id);
        }
    }
    if (len(f.queue) > 0) {
        Ꮡf.Ꮡcond.Broadcast();
    }
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡf.Ꮡlock.Unlock(); ᒐ.Run(); } }

public static ж<FIFO> NewFIFO(KeyFunc keyFunc) {
    var f = Ꮡ(new FIFO(
        synced: new channel<EmptyStruct>(0),
        items: new map<@string, any>{},
        queue: [],
        keyFunc: keyFunc
    ));
    f.cond.L = new sync.RWMutexжLocker(f.Ꮡlock);
    return f;
}

} // end cache_package
