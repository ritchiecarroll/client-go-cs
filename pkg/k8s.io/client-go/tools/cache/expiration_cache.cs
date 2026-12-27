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

using sync = sync_package;
using time = time_package;
using clock = global::go.k8s.io.utils.clock_package;
using global::go.k8s.io.utils;

partial class cache_package {

partial struct ExpirationCache {
    internal ThreadSafeStore cacheStorage;
    internal KeyFunc keyFunc;
    internal clock.Clock clock;
    internal ExpirationPolicy expirationPolicy;
    internal sync.Mutex expirationLock;
}

partial interface ExpirationPolicy {
    bool IsExpired(ж<TimestampedEntry> obj);
}

partial struct TTLPolicy {
    public time.Duration TTL;
    public clock.Clock Clock;
}

internal static partial bool IsExpired⁔(/*this*/ ref TTLPolicy p, ж<TimestampedEntry> Ꮡobj) {
    ref var obj = ref Ꮡobj.DerefOrNull();

    return p.TTL > 0 && p.Clock.Since(obj.Timestamp) > p.TTL;
}

partial struct TimestampedEntry {
    public any Obj;
    public time.Time Timestamp;
    internal @string key;
}

internal static partial (ж<TimestampedEntry>, bool) getTimestampedEntry⁔(/*this*/ ref ExpirationCache c, @string key) {
    var (item, _) = c.cacheStorage.Get(key);
    var (tsEntry, ok) = item._<ж<TimestampedEntry>>(ᐧ); if (ok) {
        return (tsEntry, true);
    }
    return (default, false);
}

internal static (any, bool) getOrExpire⁔(/*this*/ ж<ExpirationCache> Ꮡc, @string key) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    c.expirationLock.Lock();
    /* defer c.expirationLock.Unlock() */ ᒐd1 = true;
    var (timestampedItem, exists) = c.getTimestampedEntry(key);
    if (!exists) {
        return (default, false);
    }
    if (c.expirationPolicy.IsExpired(timestampedItem)) {
        c.cacheStorage.Delete(key);
        return (default, false);
    }
    return (timestampedItem.Obj, true);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡc.DerefOrNull().expirationLock.Unlock(); ᒐ.Run(); } }

internal static (any, bool, error) GetByKey⁔(/*this*/ ж<ExpirationCache> Ꮡc, @string key) {
    var (obj, exists) = Ꮡc.getOrExpire(key);
    return (obj, exists, default);
}

internal static partial (any, bool, error) Get⁔(/*this*/ ж<ExpirationCache> Ꮡc, any obj) {
    ref var c = ref Ꮡc.DerefOrNull();

    var (key, err) = c.keyFunc(obj);
    if (err != nil) {
        return (default, false, new KeyError(obj, err));
    }
    (obj, var exists) = Ꮡc.getOrExpire(key);
    return (obj, exists, default);
}

internal static slice<any> List⁔(/*this*/ ж<ExpirationCache> Ꮡc) {
    ref var c = ref Ꮡc.DerefOrNull();

    var items = c.cacheStorage.List();

    var list = new slice<any>(0, len(items));
    foreach (var (_, item) in range(items)) {
        @string key = item._<ж<TimestampedEntry>>().key;
        var (obj, exists) = Ꮡc.getOrExpire(key); if (exists) {
            list = append(list, obj);
        }
    }
    return list;
}

internal static partial @string LastStoreSyncResourceVersion⁔(/*this*/ ref ExpirationCache c) {
    return c.cacheStorage.LastStoreSyncResourceVersion();
}

internal static partial void Bookmark⁔(/*this*/ ref ExpirationCache c, @string rv) {
    c.cacheStorage.Bookmark(rv);
}

internal static partial slice<@string> ListKeys⁔(/*this*/ ref ExpirationCache c) {
    return c.cacheStorage.ListKeys();
}

internal static error Add⁔(/*this*/ ж<ExpirationCache> Ꮡc, any obj) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    ref var key = ref heap<@string>(out var Ꮡkey);
    (key, var err) = c.keyFunc(obj);
    if (err != nil) {
        return new KeyError(obj, err);
    }
    c.expirationLock.Lock();
    /* defer c.expirationLock.Unlock() */ ᒐd1 = true;

    var evalᴛ1 = c.clock.Now();
    c.cacheStorage.Add(key, Ꮡ(new TimestampedEntry(obj, evalᴛ1, key)));
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡc.DerefOrNull().expirationLock.Unlock(); ᒐ.Run(); } }

internal static error Update⁔(/*this*/ ж<ExpirationCache> Ꮡc, any obj) {
    return Ꮡc.Add(obj);
}

internal static error Delete⁔(/*this*/ ж<ExpirationCache> Ꮡc, any obj) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    var (key, err) = c.keyFunc(obj);
    if (err != nil) {
        return new KeyError(obj, err);
    }
    c.expirationLock.Lock();
    /* defer c.expirationLock.Unlock() */ ᒐd1 = true;
    c.cacheStorage.DeleteWithObject(key, obj);
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡc.DerefOrNull().expirationLock.Unlock(); ᒐ.Run(); } }

internal static error Replace⁔(/*this*/ ж<ExpirationCache> Ꮡc, slice<any> list, @string resourceVersion) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    var items = new map<@string, any>(len(list));
    ref var ts = ref heap<time.Time>(c.clock.Now(), out var Ꮡts);
    foreach (var (_, item) in range(list)) {
        ref var key = ref heap<@string>(out var Ꮡkey);
        (key, var err) = c.keyFunc(item);
        if (err != nil) {
            return new KeyError(item, err);
        }
        items[key] = Ꮡ(new TimestampedEntry(item, ts, key));
    }
    c.expirationLock.Lock();
    /* defer c.expirationLock.Unlock() */ ᒐd1 = true;
    c.cacheStorage.Replace(items, resourceVersion);
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡc.DerefOrNull().expirationLock.Unlock(); ᒐ.Run(); } }

internal static error Resync⁔(/*this*/ ref ExpirationCache c) {
    return default;
}

public static Store NewTTLStore(KeyFunc keyFunc, time.Duration ttl) {
    return NewExpirationStore(keyFunc, new TTLPolicyжExpirationPolicy(Ꮡ(new TTLPolicy(ttl, new clock_RealClockᴠClock(new clock.RealClock())))));
}

public static Store NewExpirationStore(KeyFunc keyFunc, ExpirationPolicy expirationPolicy) {
    return new ExpirationCacheжStore(Ꮡ(new ExpirationCache(
        cacheStorage: NewThreadSafeStore(new Indexers(new map<@string, IndexFunc>{}), new Indices(new map<@string, index>{})),
        keyFunc: keyFunc,
        clock: new clock_RealClockᴠClock(new clock.RealClock()),
        expirationPolicy: expirationPolicy
    )));
}

} // end cache_package
