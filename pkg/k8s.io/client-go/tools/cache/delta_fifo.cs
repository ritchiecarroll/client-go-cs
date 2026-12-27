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
using fmt = fmt_package;
using sync = sync_package;
using time = time_package;
using utilruntime = global::go.k8s.io.apimachinery.pkg.util.runtime_package;
using sets = global::go.k8s.io.apimachinery.pkg.util.sets_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using utiltrace = global::go.k8s.io.utils.trace_package;
using github.com.go_logr;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.klog.v2;
using global::go.k8s.io.utils;
using logr = github.com.go_logr.logr_package;
using trace = global::go.k8s.io.utils.trace_package;

partial class cache_package {

partial struct DeltaFIFOOptions {
    public ж<logr.Logger> Logger;
    public @string Name;
    public KeyFunc KeyFunction;
    public KeyListerGetter KnownObjects;
    public bool EmitDeltaTypeReplaced;
    public TransformFunc Transformer;
}

partial struct DeltaFIFO {
    internal logr.Logger logger;
    internal @string name;
    internal sync.RWMutex @lock;
    internal sync.Cond cond;
    internal map<@string, Deltas> items;
    internal slice<@string> queue;
    internal channel<EmptyStruct> synced;
    internal bool syncedClosed;
    internal bool populated;
    internal nint initialPopulationCount;
    internal KeyFunc keyFunc;
    internal KeyListerGetter knownObjects;
    internal bool closed;
    internal bool emitDeltaTypeReplaced;
    internal TransformFunc transformer;
}

public delegate (any, error) TransformFunc(any _);

partial struct DeltaType /*@string*/;

public static readonly DeltaType Added = "Added"u8;
public static readonly DeltaType Updated = "Updated"u8;
public static readonly DeltaType Deleted = "Deleted"u8;
public static readonly DeltaType Replaced = "Replaced"u8;
public static readonly DeltaType ReplacedAll = "ReplacedAll"u8;
public static readonly DeltaType Sync = "Sync"u8;
public static readonly DeltaType SyncAll = "SyncAll"u8;
public static readonly DeltaType Bookmark = "Bookmark"u8;

partial struct Delta {
    public DeltaType Type;
    public any Object;
}

partial struct Deltas /*[]Delta*/;

public static ж<DeltaFIFO> NewDeltaFIFO(KeyFunc keyFunc, KeyListerGetter knownObjects) {
    return NewDeltaFIFOWithOptions(new DeltaFIFOOptions(
        KeyFunction: keyFunc,
        KnownObjects: knownObjects
    ));
}

public static ж<DeltaFIFO> NewDeltaFIFOWithOptions(DeltaFIFOOptions opts) {
    if (opts.KeyFunction == nil) {
        opts.KeyFunction = MetaNamespaceKeyFunc;
    }

    var f = Ꮡ(new DeltaFIFO(
        logger: klog.Background(),
        name: "DeltaFIFO",
        synced: new channel<EmptyStruct>(0),
        items: new map<@string, Deltas>{},
        queue: [],
        keyFunc: opts.KeyFunction,
        knownObjects: opts.KnownObjects,

        emitDeltaTypeReplaced: opts.EmitDeltaTypeReplaced,
        transformer: opts.Transformer
    ));
    if (opts.Logger != nil) {
        f.logger = opts.Logger.Value;
    }
    @string name = opts.Name; if (name != ""u8) {
        f.name = name;
    }
    f.logger = klog.LoggerWithName(f.logger, f.name);
    f.cond.L = new sync.RWMutexжLocker(f.Ꮡlock);
    return f;
}

internal static Queue _ᴛ3ʗ = ((Queue)new DeltaFIFOжQueue(Ꮡ(new DeltaFIFO())));
internal static TransformingStore _ᴛ4ʗ = ((TransformingStore)new DeltaFIFOжTransformingStore(Ꮡ(new DeltaFIFO())));
internal static DoneChecker _ᴛ5ʗ = ((DoneChecker)new DeltaFIFOжDoneChecker(Ꮡ(new DeltaFIFO())));

public static error ErrZeroLengthDeltasObject = errors.New("0 length Deltas object; can't get key");

internal static void Close⁔(/*this*/ ж<DeltaFIFO> Ꮡf) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.Ꮡlock.Lock();
    /* defer f.lock.Unlock() */ ᒐd1 = true;
    f.closed = true;
    Ꮡf.Ꮡcond.Broadcast();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡf.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static partial (@string, error) KeyOf⁔(/*this*/ ref DeltaFIFO f, any obj) {
    {
        var (d, ok) = obj._<Deltas>(ᐧ); if (ok) {
            if (len(d) == 0) {
                return ("", new KeyError(obj, ErrZeroLengthDeltasObject));
            }
            obj = d.Newest().Object;
        }
    }
    {
        var (d, ok) = obj._<DeletedFinalStateUnknown>(ᐧ); if (ok) {
            return (d.Key, default);
        }
    }
    return f.keyFunc(obj);
}

internal static TransformFunc Transformer⁔(/*this*/ ref DeltaFIFO f) {
    return f.transformer;
}

internal static bool HasSynced⁔(/*this*/ ж<DeltaFIFO> Ꮡf) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.Ꮡlock.Lock();
    /* defer f.lock.Unlock() */ ᒐd1 = true;
    return f.hasSynced_locked();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡf.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static DoneChecker HasSyncedChecker⁔(/*this*/ ж<DeltaFIFO> Ꮡf) {
    return new DeltaFIFOжDoneChecker(Ꮡf);
}

internal static @string Name⁔(/*this*/ ref DeltaFIFO f) {
    return f.name;
}

internal static /*<-*/channel<EmptyStruct> Done⁔(/*this*/ ref DeltaFIFO f) {
    return f.synced.AsRecvOnly();
}

internal static bool hasSynced_locked⁔(/*this*/ ref DeltaFIFO f) {
    return f.syncedClosed;
}

internal static void checkSynced_locked⁔(/*this*/ ref DeltaFIFO f) {
    var synced = f.populated && f.initialPopulationCount == 0;
    if (synced && !f.syncedClosed) {
        f.syncedClosed = true;
        close(f.synced);
    }
}

internal static error Add⁔(/*this*/ ж<DeltaFIFO> Ꮡf, any obj) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.Ꮡlock.Lock();
    /* defer f.lock.Unlock() */ ᒐd1 = true;
    f.populated = true;
    f.checkSynced_locked();
    return Ꮡf.queueActionLocked(Added, obj);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡf.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static error Update⁔(/*this*/ ж<DeltaFIFO> Ꮡf, any obj) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.Ꮡlock.Lock();
    /* defer f.lock.Unlock() */ ᒐd1 = true;
    f.populated = true;
    f.checkSynced_locked();
    return Ꮡf.queueActionLocked(Updated, obj);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡf.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static error Delete⁔(/*this*/ ж<DeltaFIFO> Ꮡf, any obj) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    var (id, err) = f.KeyOf(obj);
    if (err != nil) {
        return new KeyError(obj, err);
    }
    Ꮡf.Ꮡlock.Lock();
    /* defer f.lock.Unlock() */ ᒐd1 = true;
    f.populated = true;
    f.checkSynced_locked();
    if (f.knownObjects == nil) {
        var (_, exists) = f.items[id, ꟷ]; if (!exists) {
            return default;
        }
    } else {
        var (_, exists, errΔ1) = f.knownObjects.GetByKey(id);
        var (_, itemsExist) = f.items[id, ꟷ];
        if (errΔ1 == nil && !exists && !itemsExist) {
            return default;
        }
    }

    return Ꮡf.queueActionLocked(Deleted, obj);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡf.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static Deltas dedupDeltas(Deltas deltas) {
    nint n = len(deltas);
    if (n < 2) {
        return deltas;
    }
    var a = Ꮡ(deltas, n - 1);
    var b = Ꮡ(deltas, n - 2);
    var @out = isDup(a, b); if (@out != nil) {
        deltas[n - 2] = @out.Value;
        return deltas.slice(0, n - 1);
    }
    return deltas;
}

internal static ж<Delta> isDup(ж<Delta> a, ж<Delta> b) {
    var @out = isDeletionDup(a, b); if (@out != nil) {
        return @out;
    }
    return default;
}

internal static ж<Delta> isDeletionDup(ж<Delta> Ꮡa, ж<Delta> Ꮡb) {
    ref var a = ref Ꮡa.DerefOrNull();
    ref var b = ref Ꮡb.DerefOrNull();

    if (b.Type != Deleted || a.Type != Deleted) {
        return default;
    }
    var (_, ok) = b.Object._<DeletedFinalStateUnknown>(ᐧ); if (ok) {
        return Ꮡa;
    }
    return Ꮡb;
}

internal static partial error queueActionLocked⁔(/*this*/ ж<DeltaFIFO> Ꮡf, DeltaType actionType, any obj) {
    return Ꮡf.queueActionInternalLocked(actionType, actionType, obj);
}

internal static partial error queueActionInternalLocked⁔(/*this*/ ж<DeltaFIFO> Ꮡf, DeltaType actionType, DeltaType internalActionType, any obj) {
    ref var f = ref Ꮡf.DerefOrNull();

    var (id, err) = f.KeyOf(obj);
    if (err != nil) {
        return new KeyError(obj, err);
    }

    if (f.transformer != nil) {
        var (_, isTombstone) = obj._<DeletedFinalStateUnknown>(ᐧ);
        if (!isTombstone && internalActionType != Sync) {
            error errΔ1 = default;
            (obj, errΔ1) = f.transformer(obj);
            if (errΔ1 != nil) {
                return errΔ1;
            }
        }
    }

    var oldDeltas = f.items[id];
    var newDeltas = append(oldDeltas, new Delta(actionType, obj));
    newDeltas = dedupDeltas(newDeltas);

    if (len(newDeltas) > 0) {
        var (_, exists) = f.items[id, ꟷ]; if (!exists) {
            f.queue = append(f.queue, id);
        }
        f.items[id] = newDeltas;
        Ꮡf.Ꮡcond.Broadcast();
    } else {
        if (oldDeltas == nil) {
            utilruntime.HandleErrorWithLogger(f.logger, default, "Impossible dedupDeltas, ignoring", "id", id, "oldDeltas", oldDeltas, "obj", obj);
            return default;
        }
        utilruntime.HandleErrorWithLogger(f.logger, default, "Impossible dedupDeltas, breaking invariant by storing empty Deltas", "id", id, "oldDeltas", oldDeltas, "obj", obj);
        f.items[id] = newDeltas;
        return fmt.Errorf("Impossible dedupDeltas for id=%q: oldDeltas=%#+v, obj=%#+v; broke DeltaFIFO invariant by storing empty Deltas"u8, id, oldDeltas, obj);
    }
    return default;
}

internal static bool IsClosed⁔(/*this*/ ж<DeltaFIFO> Ꮡf) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.Ꮡlock.Lock();
    /* defer f.lock.Unlock() */ ᒐd1 = true;
    return f.closed;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡf.Ꮡlock.Unlock(); ᒐ.Run(); } }

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object slowEventHandlersˢ = (@string)"slow event handlers blocking the queue"u8;

internal static (any, error) Pop⁔(/*this*/ ж<DeltaFIFO> Ꮡf, PopProcessFunc process) { GoFrame ᒐ = default; try {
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
        nint depth = len(f.queue);
        if (f.initialPopulationCount > 0) {
            f.initialPopulationCount--;
            f.checkSynced_locked();
        }
        var (item, ok) = f.items[id, ꟷ];
        if (!ok) {
            utilruntime.HandleErrorWithLogger(f.logger, default, "Inconceivable! Item was in f.queue but not f.items; ignoring", "id", id);
            continue;
        }
        delete(f.items, id);
        if (depth > 10) {
            var trace = utiltrace.New("DeltaFIFO Pop Process",
                new utiltrace.Field(Key: "ID", Value: id),
                new utiltrace.Field(Key: "Depth", Value: depth),
                new utiltrace.Field(Key: "Reason", Value: slowEventHandlersˢ));
            var traceʗ1 = trace;
            defer(traceʗ1.LogIfLong, 100 * time.Millisecond, ref ᒐ);
        }
        var err = process(item, isInInitialList);
        return (item, err);
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object keyˢ = (@string)"key"u8;

internal static error Replace⁔(/*this*/ ж<DeltaFIFO> Ꮡf, slice<any> list, @string _) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.Ꮡlock.Lock();
    /* defer f.lock.Unlock() */ ᒐd1 = true;
    var keys = new sets.Set<@string>(len(list));

    DeltaType action = Sync;
    if (f.emitDeltaTypeReplaced) {
        action = Replaced;
    }

    foreach (var (_, item) in range(list)) {
        var (key, err) = f.KeyOf(item);
        if (err != nil) {
            return new KeyError(item, err);
        }
        keys.Insert(key);
        var errΔ1 = Ꮡf.queueActionInternalLocked(action, Replaced, item); if (errΔ1 != nil) {
            return fmt.Errorf("couldn't enqueue object: %v"u8, errΔ1);
        }
    }

    nint queuedDeletions = 0;
    foreach (var (k, oldItem) in f.items) {
        if (keys.Has(k)) {
            continue;
        }
        any deletedObj = default;
        var n = oldItem.Newest(); if (n != nil) {
            deletedObj = n.Object;

            var (d, ok) = deletedObj._<DeletedFinalStateUnknown>(ᐧ); if (ok) {
                deletedObj = d.Obj;
            }
        }
        queuedDeletions++;
        var err = Ꮡf.queueActionLocked(Deleted, new DeletedFinalStateUnknown(k, deletedObj)); if (err != nil) {
            return err;
        }
    }

    if (f.knownObjects != nil) {
        var knownKeys = f.knownObjects.ListKeys();
        foreach (var (_, k) in range(knownKeys)) {
            if (keys.Has(k)) {
                continue;
            }
            if (len(f.items[k]) > 0) {
                continue;
            }

            var (deletedObj, exists, err) = f.knownObjects.GetByKey(k);
            if (err != nil) {
                deletedObj = default;
                utilruntime.HandleErrorWithLogger(f.logger, err, "Unexpected error during lookup, placing DeleteFinalStateUnknown marker without object", "key", k);
            } else if (!exists) {
                deletedObj = default;
                f.logger.Info("Key does not exist in known objects store, placing DeleteFinalStateUnknown marker without object", keyˢ, k);
            }
            queuedDeletions++;
            var errΔ1 = Ꮡf.queueActionLocked(Deleted, new DeletedFinalStateUnknown(k, deletedObj)); if (errΔ1 != nil) {
                return errΔ1;
            }
        }
    }

    if (!f.populated) {
        f.populated = true;
        f.initialPopulationCount = keys.Len() + queuedDeletions;
        f.checkSynced_locked();
    }

    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡf.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static error Resync⁔(/*this*/ ж<DeltaFIFO> Ꮡf) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.Ꮡlock.Lock();
    /* defer f.lock.Unlock() */ ᒐd1 = true;

    if (f.knownObjects == nil) {
        return default;
    }

    var keys = f.knownObjects.ListKeys();
    foreach (var (_, k) in range(keys)) {
        var err = Ꮡf.syncKeyLocked(k); if (err != nil) {
            return err;
        }
    }
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡf.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static partial error syncKeyLocked⁔(/*this*/ ж<DeltaFIFO> Ꮡf, @string key) {
    ref var f = ref Ꮡf.DerefOrNull();

    var (obj, exists, err) = f.knownObjects.GetByKey(key);
    if (err != nil) {
        utilruntime.HandleErrorWithLogger(f.logger, err, "Unexpected error during lookup, unable to queue object for sync", "key", key);
        return default;
    } else if (!exists) {
        f.logger.Info("Key does not exist in known objects store, unable to queue object for sync", keyˢ, key);
        return default;
    }

    (var id, err) = f.KeyOf(obj);
    if (err != nil) {
        return new KeyError(obj, err);
    }
    if (len(f.items[id]) > 0) {
        return default;
    }

    var errΔ1 = Ꮡf.queueActionLocked(Sync, obj); if (errΔ1 != nil) {
        return fmt.Errorf("couldn't queue object: %v"u8, errΔ1);
    }
    return default;
}

partial interface KeyListerGetter :
    KeyLister,
    KeyGetter
{
}

partial interface KeyLister {
    slice<@string> ListKeys();
}

partial interface KeyGetter {
    (any value, bool exists, error err) GetByKey(@string key);
}

internal static ж<Delta> Oldest⁔(/*this*/ Deltas d) {
    if (len(d) > 0) {
        return Ꮡ(d, 0);
    }
    return default;
}

internal static ж<Delta> Newest⁔(/*this*/ Deltas d) {
    nint n = len(d); if (n > 0) {
        return Ꮡ(d, n - 1);
    }
    return default;
}

internal static Deltas copyDeltas(Deltas d) {
    var d2 = new Deltas(len(d));
    copy(d2, d);
    return d2;
}

partial struct DeletedFinalStateUnknown {
    public @string Key;
    public any Obj;
}

} // end cache_package
