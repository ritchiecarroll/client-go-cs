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

global using ThreadSafeStoreOption = System.Action<go.ж<go.k8s.io.client_go.tools.cache_package.threadSafeMap>>;

namespace go.k8s.io.client_go.tools;

using fmt = fmt_package;
using strconv = strconv_package;
using sync = sync_package;
using time = time_package;
using meta = global::go.k8s.io.apimachinery.pkg.api.meta_package;
using sets = global::go.k8s.io.apimachinery.pkg.util.sets_package;
using clientgofeaturegate = global::go.k8s.io.client_go.features_package;
using utiltrace = global::go.k8s.io.utils.trace_package;
using features = global::go.k8s.io.client_go.features_package;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.client_go;
using global::go.k8s.io.utils;
using trace = global::go.k8s.io.utils.trace_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using ꓸꓸꓸThreadSafeStoreOption = variadic<ThreadSafeStoreOption>;
using ꓸꓸꓸThreadSafeStoreTransaction = variadic<cache_package.ThreadSafeStoreTransaction>;

partial class cache_package {

partial interface ThreadSafeStore {
    void Add(@string key, any obj);
    void Update(@string key, any obj);
    void Delete(@string key);
    void DeleteWithObject(@string key, any obj);
    (any item, bool exists) Get(@string key);
    slice<any> List();
    slice<@string> ListKeys();
    void Replace(map<@string, any> _Δp0, @string _Δp1);
    (slice<any>, error) Index(@string indexName, any obj);
    (slice<@string>, error) IndexKeys(@string indexName, @string indexedValue);
    void Bookmark(@string rv);
    @string LastStoreSyncResourceVersion();
    slice<@string> ListIndexFuncValues(@string name);
    (slice<any>, error) ByIndex(@string indexName, @string indexedValue);
    Indexers GetIndexers();
    error AddIndexers(Indexers newIndexers);
    error Resync();
}

partial interface ThreadSafeStoreWithTransaction :
    ThreadSafeStore
{
    void Transaction(params ꓸꓸꓸThreadSafeStoreTransaction fnsʗp);
}

partial struct ThreadSafeStoreTransaction {
    /*embed*/ public Transaction Transaction;
    public @string Key;
}

public static ThreadSafeStoreOption WithThreadSafeStoreMetrics(InformerNameAndResource identifier, InformerMetricsProvider metricsProvider) {
    var identifierʗ1 = identifier;
    return [GoFunc("WithThreadSafeStoreMetrics.func1")] (ж<threadSafeMap> c) => {
        c.metrics = newStoreMetrics(identifierʗ1, metricsProvider);
    };
}

partial struct storeIndex {
    internal Indexers indexers;
    internal Indices indices;
}

internal static void reset⁔(/*this*/ ref storeIndex i) {
    i.indices = new Indices(new map<@string, index>{});
}

internal static (sets.Set<@string>, error) getKeysFromIndex⁔(/*this*/ ref storeIndex i, @string indexName, any obj) {
    var indexFunc = i.indexers[indexName];
    if (indexFunc == nil) {
        return (default, fmt.Errorf("Index with name %s does not exist"u8, indexName));
    }

    var (indexedValues, err) = indexFunc(obj);
    if (err != nil) {
        return (default, err);
    }
    var index = i.indices[indexName];

    sets.Set<@string> storeKeySet = default;
    if (len(indexedValues) == 1) {
        storeKeySet = index[indexedValues[0]];
    } else {
        storeKeySet = new sets.Set<@string>(new map<@string, sets.Empty>{});
        foreach (var (_, indexedValue) in range(indexedValues)) {
            foreach (var (key, _) in index[indexedValue]) {
                storeKeySet.Insert(key);
            }
        }
    }

    return (storeKeySet, default);
}

internal static (sets.Set<@string>, error) getKeysByIndex⁔(/*this*/ ref storeIndex i, @string indexName, @string indexedValue) {
    var indexFunc = i.indexers[indexName];
    if (indexFunc == nil) {
        return (default, fmt.Errorf("Index with name %s does not exist"u8, indexName));
    }

    var index = i.indices[indexName];
    return (index[indexedValue], default);
}

internal static slice<@string> getIndexValues⁔(/*this*/ ref storeIndex i, @string indexName) {
    var index = i.indices[indexName];
    var names = new slice<@string>(0, len(index));
    foreach (var (key, _) in index) {
        names = append(names, key);
    }
    return names;
}

internal static error addIndexers⁔(/*this*/ ref storeIndex i, Indexers newIndexers) {
    var oldKeys = sets.KeySet<@string, IndexFunc>(i.indexers);
    var newKeys = sets.KeySet<@string, IndexFunc>(newIndexers);

    if (oldKeys.HasAny(sets.List(newKeys).ꓸꓸꓸ)) {
        return fmt.Errorf("indexer conflict: %v"u8, oldKeys.Intersection(newKeys));
    }

    foreach (var (k, v) in newIndexers) {
        i.indexers[k] = v;
    }
    return default;
}

internal static void updateSingleIndex⁔(/*this*/ ref storeIndex i, @string name, any oldObj, any newObj, @string key) {
    slice<@string> oldIndexValues = default, indexValues = default;
    var (indexFunc, ok) = i.indexers[name, ꟷ];
    if (!ok) {
        throw panic(fmt.Errorf("indexer %q does not exist"u8, name));
    }
    if (oldObj != nil) {
        error err = default;
        (oldIndexValues, err) = indexFunc(oldObj);
        if (err != nil) {
            throw panic(fmt.Errorf("unable to calculate an index entry for key %q on index %q: %v"u8, key, name, err));
        }
    } else {
        oldIndexValues = oldIndexValues[..0];
    }

    if (newObj != nil) {
        error err = default;
        (indexValues, err) = indexFunc(newObj);
        if (err != nil) {
            throw panic(fmt.Errorf("unable to calculate an index entry for key %q on index %q: %v"u8, key, name, err));
        }
    } else {
        indexValues = indexValues[..0];
    }

    var idx = i.indices[name];
    if (idx == nil) {
        idx = new index(new map<@string, sets.Set<@string>>{});
        i.indices[name] = idx;
    }

    if (len(indexValues) == 1 && len(oldIndexValues) == 1 && indexValues[0] == oldIndexValues[0]) {
        return;
    }

    foreach (var (_, value) in range(oldIndexValues)) {
        i.deleteKeyFromIndex(key, value, idx);
    }
    foreach (var (_, value) in range(indexValues)) {
        i.addKeyToIndex(key, value, idx);
    }
}

internal static void updateIndices⁔(/*this*/ ref storeIndex i, any oldObj, any newObj, @string key) {
    foreach (var (name, _) in i.indexers) {
        i.updateSingleIndex(name, oldObj, newObj, key);
    }
}

internal static void addKeyToIndex⁔(/*this*/ ref storeIndex i, @string key, @string indexValue, index index) {
    var set = index[indexValue];
    if (set == nil) {
        set = new sets.Set<@string>(new map<@string, sets.Empty>{});
        index[indexValue] = set;
    }
    set.Insert(key);
}

internal static void deleteKeyFromIndex⁔(/*this*/ ref storeIndex i, @string key, @string indexValue, index index) {
    var set = index[indexValue];
    if (set == nil) {
        return;
    }
    set.Delete(key);
    if (len(set) == 0) {
        delete(index, indexValue);
    }
}

public partial struct threadSafeMap {
    internal sync.RWMutex @lock;
    internal map<@string, any> items;
    internal ж<storeIndex> index;
    internal @string rv;
    internal ж<storeMetrics> metrics;
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object slowBatchProcessDueToTooˢ = (@string)"Slow batch process due to too many items"u8;

internal static void Transaction⁔(/*this*/ ж<threadSafeMap> Ꮡc, params ꓸꓸꓸThreadSafeStoreTransaction txnsʗp) { GoFrame ᒐ = default; try {
    var txns = txnsʗp.sslice();
    ref var c = ref Ꮡc.DerefOrNull();

    if (len(txns) == 0) {
        return;
    }
    var finalObj = txns[len(txns) - 1].Object;
    var (rv, rvErr) = rvFromObject(finalObj);
    var (rvInt, parseErr) = parseRVForMetricsWithTruncation(rv);
    Ꮡc.Ꮡlock.Lock();
    defer(Ꮡc.Ꮡlock.Unlock, ref ᒐ);
    var trace = utiltrace.New("ThreadSafeMap Transaction Process",
        new utiltrace.Field(Key: "Size", Value: len(txns)),
        new utiltrace.Field(Key: "Reason", Value: slowBatchProcessDueToTooˢ));
    var traceʗ1 = trace;
    defer(traceʗ1.LogIfLong, min(500 * time.Millisecond * ((time.Duration)(int64)len(txns)), (time.Duration)(5000000000L)), ref ᒐ);

    foreach (var (_, txn) in range(txns)) {
        var exprᴛ1 = txn.Type;
        switch (ᐧ) {
        case {} when exprᴛ1 == TransactionTypeAdd: {
            c.addLocked(txn.Key, txn.Object);
            break;
        }
        case {} when exprᴛ1 == TransactionTypeUpdate: {
            c.updateLocked(txn.Key, txn.Object);
            break;
        }
        case {} when exprᴛ1 == TransactionTypeDelete: {
            c.deleteLocked(txn.Key);
            break;
        }}

    }
    if (rvErr == nil) {
        c.rv = rv;
        if (parseErr == nil) {
            c.metrics.storeResourceVersion.Set((float64)rvInt);
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static void Add⁔(/*this*/ ж<threadSafeMap> Ꮡc, @string key, any obj) {
    Ꮡc.Update(key, obj);
}

internal static void addLocked⁔(/*this*/ ref threadSafeMap c, @string key, any obj) {
    c.updateLocked(key, obj);
}

internal static void Update⁔(/*this*/ ж<threadSafeMap> Ꮡc, @string key, any obj) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    var (rv, rvErr) = rvFromObject(obj);
    var (rvInt, parseErr) = parseRVForMetricsWithTruncation(rv);
    Ꮡc.Ꮡlock.Lock();
    /* defer c.lock.Unlock() */ ᒐd1 = true;
    c.updateLocked(key, obj);
    if (rvErr == nil) {
        c.rv = rv;
        if (parseErr == nil) {
            c.metrics.storeResourceVersion.Set((float64)rvInt);
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡc.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static void updateLocked⁔(/*this*/ ref threadSafeMap c, @string key, any obj) {
    var oldObject = c.items[key];
    c.items[key] = obj;
    c.index.updateIndices(oldObject, obj, key);
}

internal static void Delete⁔(/*this*/ ж<threadSafeMap> Ꮡc, @string key) {
    Ꮡc.DeleteWithObject(key, default);
}

internal static void DeleteWithObject⁔(/*this*/ ж<threadSafeMap> Ꮡc, @string key, any obj) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    @string rv = default;
    int64 rvInt = default;
    error rvErr = default, parseErr = default;
    if (obj != nil) {
        (rv, rvErr) = rvFromObject(obj);
        (rvInt, parseErr) = parseRVForMetricsWithTruncation(rv);
    }
    Ꮡc.Ꮡlock.Lock();
    /* defer c.lock.Unlock() */ ᒐd1 = true;
    c.deleteLocked(key);
    if (obj != nil && rvErr == nil) {
        c.rv = rv;
        if (parseErr == nil) {
            c.metrics.storeResourceVersion.Set((float64)rvInt);
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡc.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static void deleteLocked⁔(/*this*/ ref threadSafeMap c, @string key) {
    var (obj, exists) = c.items[key, ꟷ]; if (exists) {
        c.index.updateIndices(obj, default, key);
        delete(c.items, key);
    }
}

internal static (any item, bool exists) Get⁔(/*this*/ ж<threadSafeMap> Ꮡc, @string key) { any item = default; bool exists = default; GoFrame ᒐ = default; try {
    ref var c = ref Ꮡc.DerefOrNull();

    Ꮡc.Ꮡlock.RLock();
    defer(Ꮡc.Ꮡlock.RUnlock, ref ᒐ);
    (item, exists) = c.items[key, ꟷ];
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } return (item, exists); }

internal static slice<any> List⁔(/*this*/ ж<threadSafeMap> Ꮡc) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    Ꮡc.Ꮡlock.RLock();
    /* defer c.lock.RUnlock() */ ᒐd1 = true;
    var list = new slice<any>(0, len(c.items));
    foreach (var (_, item) in c.items) {
        list = append(list, item);
    }
    return list;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡc.Ꮡlock.RUnlock(); ᒐ.Run(); } }

internal static slice<@string> ListKeys⁔(/*this*/ ж<threadSafeMap> Ꮡc) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    Ꮡc.Ꮡlock.RLock();
    /* defer c.lock.RUnlock() */ ᒐd1 = true;
    var list = new slice<@string>(0, len(c.items));
    foreach (var (key, _) in c.items) {
        list = append(list, key);
    }
    return list;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡc.Ꮡlock.RUnlock(); ᒐ.Run(); } }

internal static void Replace⁔(/*this*/ ж<threadSafeMap> Ꮡc, map<@string, any> items, @string resourceVersion) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    int64 rvInt = default;
    error parseErr = default;
    if (resourceVersion != ""u8) {
        (rvInt, parseErr) = parseRVForMetricsWithTruncation(resourceVersion);
    }
    Ꮡc.Ꮡlock.Lock();
    /* defer c.lock.Unlock() */ ᒐd1 = true;
    c.items = items;
    c.rv = resourceVersion;
    if (parseErr == nil) {
        c.metrics.storeResourceVersion.Set((float64)rvInt);
    }
    c.index.reset();
    foreach (var (key, item) in c.items) {
        c.index.updateIndices(default, item, key);
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡc.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static partial (@string rv, error err) rvFromObject(any obj) {
    @string rv = default;
    error err = default;

    (var metaΔ1, err) = meta.Accessor(obj);
    if (err != nil) {
        return ("", err);
    }
    rv = metaΔ1.GetResourceVersion();
    return (rv, default);
}

internal static (slice<any>, error) Index⁔(/*this*/ ж<threadSafeMap> Ꮡc, @string indexName, any obj) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    Ꮡc.Ꮡlock.RLock();
    /* defer c.lock.RUnlock() */ ᒐd1 = true;

    var (storeKeySet, err) = c.index.getKeysFromIndex(indexName, obj);
    if (err != nil) {
        return (default, err);
    }

    var list = new slice<any>(0, storeKeySet.Len());
    foreach (var (storeKey, _) in storeKeySet) {
        list = append(list, c.items[storeKey]);
    }
    return (list, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡc.Ꮡlock.RUnlock(); ᒐ.Run(); } }

internal static @string LastStoreSyncResourceVersion⁔(/*this*/ ж<threadSafeMap> Ꮡc) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    if (!clientgofeaturegate.FeatureGates().Enabled(clientgofeaturegate.AtomicFIFO)) {
        return "";
    }
    Ꮡc.Ꮡlock.RLock();
    /* defer c.lock.RUnlock() */ ᒐd1 = true;
    return c.rv;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡc.Ꮡlock.RUnlock(); ᒐ.Run(); } }

internal static void Bookmark⁔(/*this*/ ж<threadSafeMap> Ꮡc, @string rv) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    int64 rvInt = default;
    error parseErr = default;
    if (rv != ""u8) {
        (rvInt, parseErr) = parseRVForMetricsWithTruncation(rv);
    }
    Ꮡc.Ꮡlock.Lock();
    /* defer c.lock.Unlock() */ ᒐd1 = true;
    c.rv = rv;
    if (parseErr == nil) {
        c.metrics.storeResourceVersion.Set((float64)rvInt);
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡc.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static (slice<any>, error) ByIndex⁔(/*this*/ ж<threadSafeMap> Ꮡc, @string indexName, @string indexedValue) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    Ꮡc.Ꮡlock.RLock();
    /* defer c.lock.RUnlock() */ ᒐd1 = true;

    var (set, err) = c.index.getKeysByIndex(indexName, indexedValue);
    if (err != nil) {
        return (default, err);
    }
    var list = new slice<any>(0, set.Len());
    foreach (var (key, _) in set) {
        list = append(list, c.items[key]);
    }

    return (list, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡc.Ꮡlock.RUnlock(); ᒐ.Run(); } }

internal static (slice<@string>, error) IndexKeys⁔(/*this*/ ж<threadSafeMap> Ꮡc, @string indexName, @string indexedValue) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    Ꮡc.Ꮡlock.RLock();
    /* defer c.lock.RUnlock() */ ᒐd1 = true;

    var (set, err) = c.index.getKeysByIndex(indexName, indexedValue);
    if (err != nil) {
        return (default, err);
    }
    return (sets.List(set), default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡc.Ꮡlock.RUnlock(); ᒐ.Run(); } }

internal static slice<@string> ListIndexFuncValues⁔(/*this*/ ж<threadSafeMap> Ꮡc, @string indexName) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    Ꮡc.Ꮡlock.RLock();
    /* defer c.lock.RUnlock() */ ᒐd1 = true;

    return c.index.getIndexValues(indexName);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡc.Ꮡlock.RUnlock(); ᒐ.Run(); } }

internal static Indexers GetIndexers⁔(/*this*/ ref threadSafeMap c) {
    return c.index.indexers;
}

internal static error AddIndexers⁔(/*this*/ ж<threadSafeMap> Ꮡc, Indexers newIndexers) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    Ꮡc.Ꮡlock.Lock();
    /* defer c.lock.Unlock() */ ᒐd1 = true;

    var err = c.index.addIndexers(newIndexers); if (err != nil) {
        return err;
    }

    foreach (var (key, item) in c.items) {
        foreach (var (name, _) in newIndexers) {
            c.index.updateSingleIndex(name, default, item, key);
        }
    }

    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡc.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static error Resync⁔(/*this*/ ref threadSafeMap c) {
    return default;
}

public static ThreadSafeStore NewThreadSafeStore(Indexers indexers, Indices indices, params ꓸꓸꓸThreadSafeStoreOption optsʗp) {
    var opts = optsʗp.sslice();

    var store = Ꮡ(new threadSafeMap(
        items: new map<@string, any>{},
        index: Ꮡ(new storeIndex(
            indexers: indexers,
            indices: indices
        ))
    ));
    foreach (var (_, opt) in range(opts)) {
        opt(store);
    }
    if (store.metrics == nil) {
        store.metrics = newStoreMetrics(new InformerNameAndResource(), new noopInformerMetricsProvider());
    }
    return new threadSafeMapжThreadSafeStore(store);
}

internal static (int64, error) parseRVForMetricsWithTruncation(@string rv) {
    if (rv == ""u8) {
        return (0, default);
    }
    if (len(rv) > 15) {
        rv = rv.slice(len(rv) - 15);
    }
    return strconv.ParseInt(rv, 10, 64);
}

} // end cache_package
