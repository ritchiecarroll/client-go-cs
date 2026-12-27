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

using fmt = fmt_package;
using strconv = strconv_package;
using sync = sync_package;
using time = time_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using meta = global::go.k8s.io.apimachinery.pkg.api.meta_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using utilcache = global::go.k8s.io.apimachinery.pkg.util.cache_package;
using utilruntime = global::go.k8s.io.apimachinery.pkg.util.runtime_package;
using sets = global::go.k8s.io.apimachinery.pkg.util.sets_package;
using github.com.go_logr;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.klog.v2;
using logr = github.com.go_logr.logr_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using Δcache = global::go.k8s.io.apimachinery.pkg.util.cache_package;

partial class cache_package {

partial interface MutationCache {
    (any, bool, error) GetByKey(@string key);
    (slice<any>, error) ByIndex(@string indexName, @string indexKey);
    void Mutation(any _);
    void OnAddOrUpdate(runtime.Object obj);
    void OnDelete(runtime.Object obj);
    void @internal();
}

partial interface ResourceVersionComparator {
    nint CompareResourceVersion(runtime.Object lhs, runtime.Object rhs);
}

partial struct MutationCacheOptions {
    public Indexer Indexer;
    public time.Duration TTL;
    public bool IncludeAdds;
    public nint MaxCacheSize;
}

public static MutationCache NewIntegerResourceVersionMutationCacheWithOptions(logr.Logger logger, Store backingCache, MutationCacheOptions options) {
    nint maxCacheSize = 100;
    ref var ttl = ref heap(new time.Duration(), out var Ꮡttl);
    ttl = (time.Duration)(300000000000L);

    if (options.MaxCacheSize != 0) {
        maxCacheSize = options.MaxCacheSize;
    }
    if (options.TTL != 0) {
        ttl = options.TTL;
    }

    return new mutationCacheжMutationCache(Ꮡ(new mutationCache(
        backingCache: backingCache,
        indexer: options.Indexer,
        ΔmutationCache: utilcache.NewLRUExpireCache(maxCacheSize),
        comparator: new etcdObjectVersioner(),
        ttl: ttl,
        includeAdds: options.IncludeAdds,
        logger: logger
    )));
}

public static MutationCache NewIntegerResourceVersionMutationCache(logr.Logger logger, Store backingCache, Indexer indexer, time.Duration ttl, bool includeAdds) {
    return NewIntegerResourceVersionMutationCacheWithOptions(logger, backingCache, new MutationCacheOptions(
        TTL: ttl,
        Indexer: indexer,
        IncludeAdds: includeAdds,
        MaxCacheSize: 100
    ));
}

partial struct mutationCache {
    internal logr.Logger logger;
    internal sync.Mutex @lock;
    internal Store backingCache;
    internal Indexer indexer;
    internal ж<utilcache.LRUExpireCache> ΔmutationCache;
    internal bool includeAdds;
    internal time.Duration ttl;
    internal ResourceVersionComparator comparator;
}

internal static (any, bool, error) GetByKey⁔(/*this*/ ж<mutationCache> Ꮡc, @string key) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    c.@lock.Lock();
    /* defer c.lock.Unlock() */ ᒐd1 = true;

    var (obj, exists, err) = c.backingCache.GetByKey(key);
    if (err != nil) {
        return (default, false, err);
    }
    if (!exists) {
        if (!c.includeAdds) {
            return (default, false, default);
        }
        (obj, exists) = c.ΔmutationCache.Get(key);
        if (!exists) {
            return (default, false, default);
        }
        var (_, okΔ1) = obj._<ж<tombstone>>(ᐧ); if (okΔ1) {
            return (default, false, default);
        }
    }
    var (objRuntime, ok) = obj._<runtime.Object>(ᐧ);
    if (!ok) {
        return (obj, true, default);
    }
    return (c.newerObject(key, objRuntime), true, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡc.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

internal static (slice<any>, error) ByIndex⁔(/*this*/ ж<mutationCache> Ꮡc, @string name, @string indexKey) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    c.@lock.Lock();
    /* defer c.lock.Unlock() */ ᒐd1 = true;
    if (c.indexer == nil) {
        return (default, fmt.Errorf("no indexer has been provided to the mutation cache"u8));
    }
    var (keys, err) = c.indexer.IndexKeys(name, indexKey);
    if (err != nil) {
        return (default, err);
    }
    slice<any> items = default;
    var keySet = sets.NewString();
    foreach (var (_, key) in range(keys)) {
        keySet.Insert(key);
        var (obj, exists, errΔ1) = c.indexer.GetByKey(key);
        if (errΔ1 != nil) {
            return (default, errΔ1);
        }
        if (!exists) {
            continue;
        }
        var (objRuntime, ok) = obj._<runtime.Object>(ᐧ); if (ok) {
            items = append(items, (any)(c.newerObject(key, objRuntime)));
        } else {
            items = append(items, obj);
        }
    }

    if (c.includeAdds) {
        var fn = c.indexer.GetIndexers()[name];
        foreach (var (_, key) in range(c.ΔmutationCache.Keys())) {
            var (updated, ok) = c.ΔmutationCache.Get(key);
            if (!ok) {
                continue;
            }
            if (keySet.Has(key._<@string>())) {
                continue;
            }
            var (_, okΔ1) = updated._<ж<tombstone>>(ᐧ); if (okΔ1) {
                continue;
            }
            var (elements, errΔ2) = fn(updated);
            if (errΔ2 != nil) {
                c.logger.V(4).Info("Unable to calculate an index entry for mutation cache entry", keyˢ, key, errˢ, errΔ2);
                continue;
            }
            foreach (var (_, inIndex) in range(elements)) {
                if (inIndex != indexKey) {
                    continue;
                }
                items = append(items, updated);
                break;
            }
        }
    }

    return (items, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡc.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

internal static partial runtime.Object newerObject⁔(/*this*/ ref mutationCache c, @string key, runtime.Object backing) {
    var (mutatedObj, exists) = c.ΔmutationCache.Get(key);
    if (!exists) {
        return backing;
    }
    var (mutatedObjRuntime, ok) = mutatedObj._<runtime.Object>(ᐧ);
    if (!ok) {
        return backing;
    }
    if (c.comparator.CompareResourceVersion(backing, mutatedObjRuntime) >= 0) {
        c.ΔmutationCache.Remove(key);
        return backing;
    }
    return mutatedObjRuntime;
}

internal static void Mutation⁔(/*this*/ ж<mutationCache> Ꮡc, any obj) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    c.@lock.Lock();
    /* defer c.lock.Unlock() */ ᒐd1 = true;

    var (key, err) = DeletionHandlingMetaNamespaceKeyFunc(obj);
    if (err != nil) {
        utilruntime.HandleErrorWithLogger(c.logger, err, "DeletionHandlingMetaNamespaceKeyFunc");
        return;
    }

    var (objRuntime, ok) = obj._<runtime.Object>(ᐧ); if (ok) {
        var (mutatedObj, exists) = c.ΔmutationCache.Get(key); if (exists) {
            var (mutatedObjRuntime, okΔ1) = mutatedObj._<runtime.Object>(ᐧ); if (okΔ1) {
                nint cmp = c.comparator.CompareResourceVersion(objRuntime, mutatedObjRuntime);
                if (cmp < 0) {
                    return;
                }
                var (t, okΔ2) = mutatedObj._<ж<tombstone>>(ᐧ); if (okΔ2) {
                    if (cmp == 0) {
                        return;
                    }
                    var (objMeta, errΔ1) = meta.Accessor(obj);
                    if (errΔ1 == nil && t.GetUID() == objMeta.GetUID()) {
                        return;
                    }
                }
            }
        }
    }
    c.ΔmutationCache.Add(key, obj, c.ttl);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡc.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

internal static void OnAddOrUpdate⁔(/*this*/ ж<mutationCache> Ꮡc, runtime.Object obj) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    var (key, err) = DeletionHandlingMetaNamespaceKeyFunc(obj);
    if (err != nil) {
        utilruntime.HandleErrorWithLogger(c.logger, err, "DeletionHandlingMetaNamespaceKeyFunc");
        return;
    }

    c.@lock.Lock();
    /* defer c.lock.Unlock() */ ᒐd1 = true;

    var (mutatedObj, exists) = c.ΔmutationCache.Get(key); if (exists) {
        var (mutatedObjΔ1, ok) = mutatedObj._<runtime.Object>(ᐧ); if (ok) {
            if (c.comparator.CompareResourceVersion(obj, mutatedObjΔ1) >= 0) {
                c.ΔmutationCache.Remove(key);
            }
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡc.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

internal static void OnDelete⁔(/*this*/ ж<mutationCache> Ꮡc, runtime.Object obj) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    var (objMeta, err) = meta.Accessor(obj);
    if (err != nil) {
        return;
    }

    (var key, err) = DeletionHandlingMetaNamespaceKeyFunc(obj);
    if (err != nil) {
        utilruntime.HandleErrorWithLogger(c.logger, err, "DeletionHandlingMetaNamespaceKeyFunc");
        return;
    }

    c.@lock.Lock();
    /* defer c.lock.Unlock() */ ᒐd1 = true;

    var (mutatedObj, exists) = c.ΔmutationCache.Get(key); if (exists) {
        var (mutatedObjΔ1, ok) = mutatedObj._<runtime.Object>(ᐧ); if (ok) {
            var (mutatedObjMeta, errΔ1) = meta.Accessor(mutatedObjΔ1);
            if (errΔ1 != nil) {
                return;
            }
            if (c.comparator.CompareResourceVersion(obj, mutatedObjΔ1) >= 0 || mutatedObjMeta.GetUID() == objMeta.GetUID()) {
                c.ΔmutationCache.Remove(key);
            } else {
                return;
            }
        }
    }

    var t = Ꮡ(new tombstone(
        @namespace: objMeta.GetNamespace(),
        name: objMeta.GetName(),
        uid: objMeta.GetUID(),
        rv: objMeta.GetResourceVersion()
    ));
    c.ΔmutationCache.Add(key, t.OrTypedNil(), c.ttl);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡc.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

internal static void internal⁔(/*this*/ ref mutationCache c) { }

partial struct etcdObjectVersioner {
}

internal static partial (uint64, error) ObjectResourceVersion⁔(/*this*/ etcdObjectVersioner a, runtime.Object obj) {
    var (accessor, err) = meta.Accessor(obj);
    if (err != nil) {
        return (0, err);
    }
    @string version = accessor.GetResourceVersion();
    if (len(version) == 0) {
        return (0, default);
    }
    return strconv.ParseUint(version, 10, 64);
}

internal static nint CompareResourceVersion⁔(/*this*/ etcdObjectVersioner a, runtime.Object lhs, runtime.Object rhs) {
    var (lhsVersion, err) = a.ObjectResourceVersion(lhs);
    if (err != nil) {
        throw panic(err);
    }
    (var rhsVersion, err) = a.ObjectResourceVersion(rhs);
    if (err != nil) {
        throw panic(err);
    }

    if (lhsVersion == rhsVersion) {
        return 0;
    }
    if (lhsVersion < rhsVersion) {
        return -1;
    }

    return 1;
}

partial struct tombstone {
    internal @string @namespace, name, rv;
    internal types.UID uid;
}

internal static metav1.Object _ᴛ12ʗ = new tombstoneжv1_Object(Ꮡ(new tombstone()));
internal static runtime.Object _ᴛ13ʗ = new tombstoneжruntime_Object(Ꮡ(new tombstone()));

internal static runtime.Object DeepCopyObject⁔(/*this*/ ref tombstone t) {
    ref var clone = ref heap<tombstone>(t, out var Ꮡclone);
    return new tombstoneжruntime_Object(Ꮡclone);
}

internal static schema.ObjectKind GetObjectKind⁔(/*this*/ ref tombstone t) { throw panic("not implemented"); }

internal static @string GetNamespace⁔(/*this*/ ref tombstone t) { return t.@namespace; }
internal static void SetNamespace⁔(/*this*/ ref tombstone t, @string @namespace) { throw panic("not implemented"); }
internal static @string GetName⁔(/*this*/ ref tombstone t) { return t.name; }
internal static void SetName⁔(/*this*/ ref tombstone t, @string name) { throw panic("not implemented"); }
internal static @string GetGenerateName⁔(/*this*/ ref tombstone t) { throw panic("not implemented"); }
internal static void SetGenerateName⁔(/*this*/ ref tombstone t, @string name) { throw panic("not implemented"); }
internal static types.UID GetUID⁔(/*this*/ ref tombstone t) { return t.uid; }
internal static void SetUID⁔(/*this*/ ref tombstone t, types.UID uid) { throw panic("not implemented"); }
internal static @string GetResourceVersion⁔(/*this*/ ref tombstone t) { return t.rv; }
internal static void SetResourceVersion⁔(/*this*/ ref tombstone t, @string version) { throw panic("not implemented"); }
internal static int64 GetGeneration⁔(/*this*/ ref tombstone t) { throw panic("not implemented"); }
internal static void SetGeneration⁔(/*this*/ ref tombstone t, int64 generation) { throw panic("not implemented"); }
internal static @string GetSelfLink⁔(/*this*/ ref tombstone t) { throw panic("not implemented"); }
internal static void SetSelfLink⁔(/*this*/ ref tombstone t, @string selfLink) { throw panic("not implemented"); }
internal static metav1.Time GetCreationTimestamp⁔(/*this*/ ref tombstone t) { throw panic("not implemented"); }
internal static void SetCreationTimestamp⁔(/*this*/ ref tombstone t, metav1.Time timestamp) { throw panic("not implemented"); }
internal static ж<metav1.Time> GetDeletionTimestamp⁔(/*this*/ ref tombstone t) { throw panic("not implemented"); }
internal static void SetDeletionTimestamp⁔(/*this*/ ref tombstone t, ж<metav1.Time> timestamp) { throw panic("not implemented"); }
internal static ж<int64> GetDeletionGracePeriodSeconds⁔(/*this*/ ref tombstone t) { throw panic("not implemented"); }
internal static void SetDeletionGracePeriodSeconds⁔(/*this*/ ref tombstone t, ж<int64> _) { throw panic("not implemented"); }
internal static map<@string, @string> GetLabels⁔(/*this*/ ref tombstone t) { throw panic("not implemented"); }
internal static void SetLabels⁔(/*this*/ ref tombstone t, map<@string, @string> labels) { throw panic("not implemented"); }
internal static map<@string, @string> GetAnnotations⁔(/*this*/ ref tombstone t) { throw panic("not implemented"); }
internal static void SetAnnotations⁔(/*this*/ ref tombstone t, map<@string, @string> annotations) { throw panic("not implemented"); }
internal static slice<@string> GetFinalizers⁔(/*this*/ ref tombstone t) { throw panic("not implemented"); }
internal static void SetFinalizers⁔(/*this*/ ref tombstone t, slice<@string> finalizers) { throw panic("not implemented"); }
internal static slice<metav1.OwnerReference> GetOwnerReferences⁔(/*this*/ ref tombstone t) { throw panic("not implemented"); }
internal static void SetOwnerReferences⁔(/*this*/ ref tombstone t, slice<metav1.OwnerReference> _) { throw panic("not implemented"); }
internal static slice<metav1.ManagedFieldsEntry> GetManagedFields⁔(/*this*/ ref tombstone t) { throw panic("not implemented"); }
internal static void SetManagedFields⁔(/*this*/ ref tombstone t, slice<metav1.ManagedFieldsEntry> managedFields) {
    throw panic("not implemented");
}

} // end cache_package
