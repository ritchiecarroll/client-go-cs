/*
Copyright 2025 The Kubernetes Authors.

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

using fmt = fmt_package;
using sync = sync_package;
using time = time_package;
using utilruntime = global::go.k8s.io.apimachinery.pkg.util.runtime_package;
using sets = global::go.k8s.io.apimachinery.pkg.util.sets_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using utiltrace = global::go.k8s.io.utils.trace_package;
using System.Runtime.CompilerServices;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.klog.v2;
using global::go.k8s.io.utils;
using logr = github.com.go_logr.logr_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using trace = global::go.k8s.io.utils.trace_package;

partial class cache_package {

partial struct RealFIFOOptions {
    public ж<logr.Logger> Logger;
    public @string Name;
    public KeyFunc KeyFunction;
    public KeyListerGetter KnownObjects;
    public TransformFunc Transformer;
    public bool AtomicEvents;
    public bool UnlockWhileProcessing;
    public InformerNameAndResource Identifier;
    public InformerMetricsProvider MetricsProvider;
    public bool EmitDeltaTypeBookmark;
}

internal static UntypedInt defaultBatchSize => 1000;

internal static QueueWithBatch _ᴛ18ʗ = new RealFIFOжQueueWithBatch(Ꮡ(new RealFIFO()));

partial struct RealFIFO {
    internal logr.Logger logger;
    internal @string name;
    internal sync.RWMutex @lock;
    internal sync.Cond cond;
    internal slice<Delta> items;
    internal channel<EmptyStruct> synced;
    internal bool syncedClosed;
    internal bool populated;
    internal nint initialPopulationCount;
    internal KeyFunc keyFunc;
    internal KeyListerGetter knownObjects;
    internal bool closed;
    internal TransformFunc transformer;
    internal nint batchSize;
    internal bool emitAtomicEvents;
    internal bool unlockWhileProcessing;
    internal InformerNameAndResource identifier;
    internal ж<fifoMetrics> metrics;
    internal bool emitDeltaTypeBookmark;
}

partial struct ReplacedAllInfo {
    public @string ResourceVersion;
    public slice<any> Objects;
}

partial struct BookmarkInfo {
    public @string ResourceVersion;
}

partial struct SyncAllInfo {
}

internal static Queue _ᴛ19ʗ = ((Queue)new RealFIFOжQueue(Ꮡ(new RealFIFO())));
internal static TransformingStore _ᴛ20ʗ = ((TransformingStore)new RealFIFOжTransformingStore(Ꮡ(new RealFIFO())));
internal static DoneChecker _ᴛ21ʗ = ((DoneChecker)new RealFIFOжDoneChecker(Ꮡ(new RealFIFO())));

internal static void Close⁔(/*this*/ ж<RealFIFO> Ꮡf) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.Ꮡlock.Lock();
    /* defer f.lock.Unlock() */ ᒐd1 = true;
    f.closed = true;
    Ꮡf.Ꮡcond.Broadcast();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡf.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static partial (@string, error) keyOf⁔(/*this*/ ref RealFIFO f, any obj) {
    {
        var (d, ok) = obj._<Deltas>(ᐧ); if (ok) {
            if (len(d) == 0) {
                return ("", new KeyError(obj, ErrZeroLengthDeltasObject));
            }
            obj = d.Newest().Object;
        }
    }
    {
        var (d, ok) = obj._<Delta>(ᐧ); if (ok) {
            obj = d.Object;
        }
    }
    {
        var (d, ok) = obj._<DeletedFinalStateUnknown>(ᐧ); if (ok) {
            return (d.Key, default);
        }
    }
    return f.keyFunc(obj);
}

internal static bool HasSynced⁔(/*this*/ ж<RealFIFO> Ꮡf) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.Ꮡlock.Lock();
    /* defer f.lock.Unlock() */ ᒐd1 = true;
    return f.hasSynced_locked();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡf.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static DoneChecker HasSyncedChecker⁔(/*this*/ ж<RealFIFO> Ꮡf) {
    return new RealFIFOжDoneChecker(Ꮡf);
}

internal static @string Name⁔(/*this*/ ref RealFIFO f) {
    return f.name;
}

internal static /*<-*/channel<EmptyStruct> Done⁔(/*this*/ ref RealFIFO f) {
    return f.synced.AsRecvOnly();
}

internal static bool hasSynced_locked⁔(/*this*/ ref RealFIFO f) {
    return f.syncedClosed;
}

internal static void checkSynced_locked⁔(/*this*/ ref RealFIFO f) {
    var synced = f.populated && f.initialPopulationCount == 0;
    if (synced && !f.syncedClosed) {
        f.syncedClosed = true;
        close(f.synced);
    }
}

internal static partial error addToItems_locked⁔(/*this*/ ж<RealFIFO> Ꮡf, DeltaType deltaActionType, bool skipTransform, any obj) {
    ref var f = ref Ꮡf.DerefOrNull();

    var (_, err) = f.keyOf(obj);
    if (err != nil) {
        return new KeyError(obj, err);
    }

    if (f.transformer != nil) {
        var (_, isTombstone) = obj._<DeletedFinalStateUnknown>(ᐧ);
        if (!isTombstone && !skipTransform) {
            error errΔ1 = default;
            (obj, errΔ1) = f.transformer(obj);
            if (errΔ1 != nil) {
                return errΔ1;
            }
        }
    }

    f.items = append(f.items, new Delta(
        Type: deltaActionType,
        Object: obj
    ));
    Ꮡf.Ꮡcond.Broadcast();
    f.metrics.numberOfQueuedItem.Set((float64)len(f.items));

    return default;
}

internal static error addReplaceToItemsLocked⁔(/*this*/ ж<RealFIFO> Ꮡf, slice<any> objs, @string resourceVersion) {
    ref var f = ref Ꮡf.DerefOrNull();

    if (f.transformer != nil) {
        var transformedObjs = new slice<any>(len(objs));
        foreach (var (i, obj) in range(objs)) {
            var (transformedObj, err) = f.transformer(obj);
            if (err != nil) {
                return err;
            }
            transformedObjs[i] = transformedObj;
        }
        objs = transformedObjs;
    }

    var info = new ReplacedAllInfo(
        ResourceVersion: resourceVersion,
        Objects: objs
    );
    f.items = append(f.items, new Delta(
        Type: ReplacedAll,
        Object: info
    ));
    Ꮡf.Ꮡcond.Broadcast();
    f.metrics.numberOfQueuedItem.Set((float64)len(f.items));

    return default;
}

internal static partial error addResyncToItemsLocked⁔(/*this*/ ж<RealFIFO> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    f.items = append(f.items, new Delta(
        Type: SyncAll,
        Object: new SyncAllInfo()
    ));
    Ꮡf.Ꮡcond.Broadcast();
    f.metrics.numberOfQueuedItem.Set((float64)len(f.items));

    return default;
}

internal static error Add⁔(/*this*/ ж<RealFIFO> Ꮡf, any obj) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.Ꮡlock.Lock();
    /* defer f.lock.Unlock() */ ᒐd1 = true;

    f.populated = true;
    f.checkSynced_locked();
    var retErr = Ꮡf.addToItems_locked(Added, false, obj);

    return retErr;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡf.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static error Update⁔(/*this*/ ж<RealFIFO> Ꮡf, any obj) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.Ꮡlock.Lock();
    /* defer f.lock.Unlock() */ ᒐd1 = true;

    f.populated = true;
    f.checkSynced_locked();
    var retErr = Ꮡf.addToItems_locked(Updated, false, obj);

    return retErr;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡf.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static error Delete⁔(/*this*/ ж<RealFIFO> Ꮡf, any obj) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.Ꮡlock.Lock();
    /* defer f.lock.Unlock() */ ᒐd1 = true;

    f.populated = true;
    f.checkSynced_locked();
    var retErr = Ꮡf.addToItems_locked(Deleted, false, obj);

    return retErr;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡf.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static bool IsClosed⁔(/*this*/ ж<RealFIFO> Ꮡf) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.Ꮡlock.Lock();
    /* defer f.lock.Unlock() */ ᒐd1 = true;
    return f.closed;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡf.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static (any, error) Pop⁔(/*this*/ ж<RealFIFO> Ꮡf, PopProcessFunc process) { GoFrame ᒐ = default; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.Ꮡlock.Lock();
    defer(Ꮡf.Ꮡlock.Unlock, ref ᒐ);

    while (len(f.items) == 0) {
        if (f.closed) {
            return (default, ErrFIFOClosed);
        }

        Ꮡf.Ꮡcond.Wait();
    }

    var isInInitialList = !f.hasSynced_locked();
    ref var item = ref heap<Delta>(f.items[0], out var Ꮡitem);
    f.items[0] = new Delta();
    f.items = f.items[1..];
    defer([GoFunc("(*RealFIFO).Pop.func1")] () => {
        if (Ꮡf.Value.initialPopulationCount > 0) {
            Ꮡf.Value.initialPopulationCount--;
            Ꮡf.Value.checkSynced_locked();
        }
    }, ref ᒐ);

    if (len(f.items) > 10) {
        var (id, _) = f.keyOf(item);
        var fields = slice<utiltrace.Field>([
            new(Key: "ID", Value: id),
            new(Key: "Depth", Value: len(f.items)),
            new(Key: "Reason", Value: slowEventHandlersˢ)
        ]);
        @string name = f.identifier.Name(); if (len(name) > 0) {
            fields = append(fields, new utiltrace.Field(Key: "Name", Value: name));
        }
        var gvr = f.identifier.GroupVersionResource(); if (!gvr.Empty()) {
            fields = append(fields, new utiltrace.Field(Key: "Resource", Value: gvr));
        }
        var trace = utiltrace.New("RealFIFO Pop Process"u8, fields.ꓸꓸꓸ);
        var traceʗ1 = trace;
        defer(traceʗ1.LogIfLong, 100 * time.Millisecond, ref ᒐ);
    }
    f.metrics.numberOfQueuedItem.Set((float64)len(f.items));

    var itemʗ1 = item;
    var err = Ꮡf.whileProcessing_locked([GoFunc("(*RealFIFO).Pop.func2")] () => process(new Deltas(new Delta[]{itemʗ1}.slice()), isInInitialList));
    return (new Deltas(new Delta[]{item}.slice()), err);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static error whileProcessing_locked⁔(/*this*/ ж<RealFIFO> Ꮡf, Func<error> process) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    if (f.unlockWhileProcessing && len(f.items) < f.batchSize * 2) {
        Ꮡf.Ꮡlock.Unlock();
        /* defer f.lock.Lock() */ ᒐd1 = true;
    }
    var startTime = time.Now();
    var err = process();
    var evalᴛ1 = time.Since(startTime);
    var evalᴛ2 = evalᴛ1.Seconds();
    f.metrics.processingLatency.Observe(evalᴛ2);
    return err;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡf.Ꮡlock.Lock(); ᒐ.Run(); } }

internal static map<DeltaType, bool> batchable;
internal static void initᴛbatchable() { batchable = new map<DeltaType, bool>{
    [Sync] = true,
    [Replaced] = true,
    [Added] = true,
    [Updated] = true,
    [Deleted] = true
}; }

internal static error PopBatch⁔(/*this*/ ж<RealFIFO> Ꮡf, ProcessBatchFunc processBatch, PopProcessFunc processSingle) { GoFrame ᒐ = default; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.Ꮡlock.Lock();
    defer(Ꮡf.Ꮡlock.Unlock, ref ᒐ);

    while (len(f.items) == 0) {
        if (f.closed) {
            return ErrFIFOClosed;
        }

        Ꮡf.Ꮡcond.Wait();
    }

    var isInInitialList = !f.hasSynced_locked();
    var unique = sets.NewString();
    ref var deltas = ref heap<slice<Delta>>(new slice<Delta>(0, min(len(f.items), f.batchSize)), out var Ꮡdeltas);
    [GoFunc("(*RealFIFO).PopBatch.func1")] void moveDeltaToProcessList(nint i) {
        Ꮡdeltas.ValueSlot = append(Ꮡdeltas.ValueSlot, Ꮡf.Value.items[i]);
        Ꮡf.Value.items[i] = new Delta();
    }
    for (nint i = 0; i < f.batchSize && i < len(f.items); i++) {
        if (f.initialPopulationCount > 0 && i >= f.initialPopulationCount) {
            break;
        }
        var item = f.items[i];
        if (!batchable[item.Type]) {
            if (len(deltas) == 0) {
                moveDeltaToProcessList(i);
            }
            break;
        }
        var (id, err) = f.keyOf(item);
        if (err != nil) {
            moveDeltaToProcessList(i);
            break;
        }
        if (unique.Has(id)) {
            break;
        }
        unique.Insert(id);
        moveDeltaToProcessList(i);
    }
    f.items = f.items.slice(len(deltas));
    defer([GoFunc("(*RealFIFO).PopBatch.func2")] () => {
        if (Ꮡf.Value.initialPopulationCount > 0) {
            Ꮡf.Value.initialPopulationCount -= len(Ꮡdeltas.ValueSlot);
            Ꮡf.Value.checkSynced_locked();
        }
    }, ref ᒐ);

    if (len(f.items) > 10) {
        var (id, _) = f.keyOf(deltas[0]);
        var fields = slice<utiltrace.Field>([
            new(Key: "ID", Value: id),
            new(Key: "Depth", Value: len(f.items)),
            new(Key: "Reason", Value: slowEventHandlersˢ),
            new(Key: "BatchSize", Value: len(deltas))
        ]);
        @string name = f.identifier.Name(); if (len(name) > 0) {
            fields = append(fields, new utiltrace.Field(Key: "Name", Value: name));
        }
        var gvr = f.identifier.GroupVersionResource(); if (!gvr.Empty()) {
            fields = append(fields, new utiltrace.Field(Key: "Resource", Value: gvr));
        }
        var trace = utiltrace.New("RealFIFO PopBatch Process"u8, fields.ꓸꓸꓸ);
        var traceʗ1 = trace;
        defer(traceʗ1.LogIfLong, min(100 * time.Millisecond * ((time.Duration)(int64)len(Ꮡdeltas.ValueSlot)), time.Second), ref ᒐ);
    }
    f.metrics.numberOfQueuedItem.Set((float64)len(f.items));

    if (len(deltas) == 1) {
        return Ꮡf.whileProcessing_locked([GoFunc("(*RealFIFO).PopBatch.func3")] () => processSingle(new Deltas(new Delta[]{Ꮡdeltas.ValueSlot[0]}.slice()), isInInitialList));
    }
    return Ꮡf.whileProcessing_locked([GoFunc("(*RealFIFO).PopBatch.func4")] () => processBatch(Ꮡdeltas.ValueSlot, isInInitialList));
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static error Bookmark⁔(/*this*/ ж<RealFIFO> Ꮡf, @string resourceVersion) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    if (!f.emitDeltaTypeBookmark) {
        return default;
    }
    Ꮡf.Ꮡlock.Lock();
    /* defer f.lock.Unlock() */ ᒐd1 = true;

    f.items = append(f.items, new Delta(
        Type: Bookmark,
        Object: new BookmarkInfo(ResourceVersion: resourceVersion)
    ));
    Ꮡf.Ꮡcond.Broadcast();
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡf.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static error Replace⁔(/*this*/ ж<RealFIFO> Ꮡf, slice<any> newItems, @string resourceVersion) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.Ꮡlock.Lock();
    /* defer f.lock.Unlock() */ ᒐd1 = true;

    error err = default;
    if (f.emitAtomicEvents) {
        err = Ꮡf.addReplaceToItemsLocked(newItems, resourceVersion);
    } else {
        err = reconcileReplacement(f.logger, f.items, f.knownObjects, newItems, Ꮡf.keyOf,
            [MethodImpl(MethodImplOptions.NoInlining), GoFunc("(*RealFIFO).Replace.func1")] (DeletedFinalStateUnknown obj) => Ꮡf.addToItems_locked(Deleted, true, obj),
            [MethodImpl(MethodImplOptions.NoInlining), GoFunc("(*RealFIFO).Replace.func2")] (any obj) => Ꮡf.addToItems_locked(Replaced, false, obj));
    }
    if (err != nil) {
        return err;
    }

    if (!f.populated) {
        f.populated = true;
        f.initialPopulationCount = len(f.items);
        f.checkSynced_locked();
    }

    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡf.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static error reconcileReplacement(logr.Logger logger, slice<Delta> queuedItems, KeyListerGetter knownObjects, slice<any> newItems, Func<any, (@string, error)> keyOf, Func<DeletedFinalStateUnknown, error> onDelete, Func<any, error> onReplace) {
    var newKeys = new sets.Set<@string>(new map<@string, sets.Empty>{});
    foreach (var (_, obj) in range(newItems)) {
        var (key, err) = keyOf(obj);
        if (err != nil) {
            return new KeyError(obj, err);
        }
        newKeys.Insert(key);
    }

    var queuedKeys = slice<@string>([]);
    var lastQueuedItemForKey = new map<@string, Delta>{};
    foreach (var (_, queuedItem) in range(queuedItems)) {
        var (queuedKey, err) = keyOf(queuedItem.Object);
        if (err != nil) {
            return new KeyError(queuedItem.Object, err);
        }

        var (_, seen) = lastQueuedItemForKey[queuedKey, ꟷ]; if (!seen) {
            queuedKeys = append(queuedKeys, queuedKey);
        }
        lastQueuedItemForKey[queuedKey] = queuedItem;
    }

    foreach (var (_, queuedKey) in range(queuedKeys)) {
        if (newKeys.Has(queuedKey)) {
            continue;
        }

        var lastQueuedItem = lastQueuedItemForKey[queuedKey];
        if (lastQueuedItem.Type == Deleted) {
            continue;
        }

        var deletedObj = lastQueuedItem.Object;

        var retErr = onDelete(new DeletedFinalStateUnknown(
            Key: queuedKey,
            Obj: deletedObj
        ));
        if (retErr != nil) {
            return fmt.Errorf("couldn't enqueue object: %w"u8, retErr);
        }
    }

    var knownKeys = knownObjects.ListKeys();
    foreach (var (_, knownKey) in range(knownKeys)) {
        if (newKeys.Has(knownKey)) {
            continue;
        }
        var (_, inQueuedItems) = lastQueuedItemForKey[knownKey, ꟷ]; if (inQueuedItems) {
            continue;
        }

        var (deletedObj, exists, err) = knownObjects.GetByKey(knownKey);
        if (err != nil) {
            deletedObj = default;
            utilruntime.HandleErrorWithLogger(logger, err, "Error during lookup, placing DeleteFinalStateUnknown marker without object", "key", knownKey);
        } else if (!exists) {
            deletedObj = default;
            utilruntime.HandleErrorWithLogger(logger, default, "Key does not exist in known objects store, placing DeleteFinalStateUnknown marker without object", "key", knownKey);
        }
        var retErr = onDelete(new DeletedFinalStateUnknown(
            Key: knownKey,
            Obj: deletedObj
        ));
        if (retErr != nil) {
            return fmt.Errorf("couldn't enqueue object: %w"u8, retErr);
        }
    }

    foreach (var (_, obj) in range(newItems)) {
        var err = onReplace(obj); if (err != nil) {
            return fmt.Errorf("couldn't enqueue object: %w"u8, err);
        }
    }

    return default;
}

internal static error Resync⁔(/*this*/ ж<RealFIFO> Ꮡf) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.Ꮡlock.Lock();
    /* defer f.lock.Unlock() */ ᒐd1 = true;

    if (f.emitAtomicEvents) {
        return Ꮡf.addResyncToItemsLocked();
    }

    if (f.knownObjects == nil) {
        return default;
    }

    var keysInQueue = new sets.Set<@string>(new map<@string, sets.Empty>{});
    foreach (var (_, item) in range(f.items)) {
        var (key, err) = f.keyOf(item.Object);
        if (err != nil) {
            return new KeyError(item, err);
        }
        keysInQueue.Insert(key);
    }

    var knownKeys = f.knownObjects.ListKeys();
    foreach (var (_, knownKey) in range(knownKeys)) {
        if (keysInQueue.Has(knownKey)) {
            continue;
        }

        var (knownObj, exists, err) = f.knownObjects.GetByKey(knownKey);
        if (err != nil) {
            utilruntime.HandleErrorWithLogger(f.logger, err, "Unable to queue object for sync", "key", knownKey);
            continue;
        } else if (!exists) {
            utilruntime.HandleErrorWithLogger(f.logger, default, "Key does not exist in known objects store, unable to queue object for sync", "key", knownKey);
            continue;
        }

        var retErr = Ꮡf.addToItems_locked(Sync, true, knownObj);
        if (retErr != nil) {
            return fmt.Errorf("couldn't queue object: %w"u8, err);
        }
    }

    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡf.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static TransformFunc Transformer⁔(/*this*/ ref RealFIFO f) {
    return f.transformer;
}

public static ж<RealFIFO> NewRealFIFO(KeyFunc keyFunc, KeyListerGetter knownObjects, TransformFunc transformer) {
    return NewRealFIFOWithOptions(new RealFIFOOptions(
        KeyFunction: keyFunc,
        KnownObjects: knownObjects,
        Transformer: transformer
    ));
}

public static ж<RealFIFO> NewRealFIFOWithOptions(RealFIFOOptions opts) {
    if (opts.KeyFunction == nil) {
        opts.KeyFunction = MetaNamespaceKeyFunc;
    }

    if (opts.AtomicEvents) {
        if (opts.KnownObjects != nil) {
            throw panic("coding error: knownObjects must not be provided when AtomicEvents is true");
        }
    } else {
        if (opts.UnlockWhileProcessing) {
            throw panic("coding error: UnlockWhileProcessing must be false when AtomicEvents is false");
        }
        if (opts.KnownObjects == nil) {
            throw panic("coding error: knownObjects must be provided when AtomicEvents is false");
        }
        if (opts.EmitDeltaTypeBookmark) {
            throw panic("coding error: EmitDeltaTypeBookmark must be false when AtomicEvents is false");
        }
    }

    var f = Ꮡ(new RealFIFO(
        logger: klog.Background(),
        name: "RealFIFO",
        items: new slice<Delta>(0, 10),
        synced: new channel<EmptyStruct>(0),
        keyFunc: opts.KeyFunction,
        knownObjects: opts.KnownObjects,
        transformer: opts.Transformer,
        batchSize: defaultBatchSize,
        emitAtomicEvents: opts.AtomicEvents,
        emitDeltaTypeBookmark: opts.EmitDeltaTypeBookmark,
        unlockWhileProcessing: opts.UnlockWhileProcessing,
        identifier: opts.Identifier,
        metrics: newFIFOMetrics(opts.Identifier, opts.MetricsProvider)
    ));
    if (opts.Logger != nil) {
        f.logger = opts.Logger.Value;
    }
    {
        @string name = opts.Name; if (name != ""u8) {
            f.name = name;
        }
    }
    {
        @string name = opts.Identifier.Name(); if (name != ""u8) {
            f.name = name;
        }
    }
    f.logger = klog.LoggerWithName(f.logger, f.name);
    f.cond.L = new sync.RWMutexжLocker(f.Ꮡlock);
    return f;
}

} // end cache_package
