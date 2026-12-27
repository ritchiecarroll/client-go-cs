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

using sets = global::go.k8s.io.apimachinery.pkg.util.sets_package;
using clock = global::go.k8s.io.utils.clock_package;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.utils;

partial class cache_package {

partial struct fakeThreadSafeMap {
    /*embed*/ public ThreadSafeStore ThreadSafeStore;
    internal channel/*<-*/<@string> deletedKeys = channel/*<-*/<@string>.SendOnly;
}

// Go method set entry for the promoted 'ThreadSafeStore.Add()' - provided ONLY by the embedded
// interface field in *fakeThreadSafeMap's method set; see the pointer-only satisfaction record.
internal static void Add⁔(/*this*/ fakeThreadSafeMap recvᴛ, @string key, any obj) => recvᴛ.ThreadSafeStore.Add(key, obj);

// Go method set entry for the promoted 'ThreadSafeStore.AddIndexers()' - provided ONLY by the embedded
// interface field in *fakeThreadSafeMap's method set; see the pointer-only satisfaction record.
internal static error AddIndexers⁔(/*this*/ fakeThreadSafeMap recvᴛ, Indexers newIndexers) => recvᴛ.ThreadSafeStore.AddIndexers(newIndexers);

// Go method set entry for the promoted 'ThreadSafeStore.Bookmark()' - provided ONLY by the embedded
// interface field in *fakeThreadSafeMap's method set; see the pointer-only satisfaction record.
internal static void Bookmark⁔(/*this*/ fakeThreadSafeMap recvᴛ, @string rv) => recvᴛ.ThreadSafeStore.Bookmark(rv);

// Go method set entry for the promoted 'ThreadSafeStore.ByIndex()' - provided ONLY by the embedded
// interface field in *fakeThreadSafeMap's method set; see the pointer-only satisfaction record.
internal static (slice<any>, error) ByIndex⁔(/*this*/ fakeThreadSafeMap recvᴛ, @string indexName, @string indexedValue) => recvᴛ.ThreadSafeStore.ByIndex(indexName, indexedValue);

// Go method set entry for the promoted 'ThreadSafeStore.DeleteWithObject()' - provided ONLY by the embedded
// interface field in *fakeThreadSafeMap's method set; see the pointer-only satisfaction record.
internal static void DeleteWithObject⁔(/*this*/ fakeThreadSafeMap recvᴛ, @string key, any obj) => recvᴛ.ThreadSafeStore.DeleteWithObject(key, obj);

// Go method set entry for the promoted 'ThreadSafeStore.Get()' - provided ONLY by the embedded
// interface field in *fakeThreadSafeMap's method set; see the pointer-only satisfaction record.
internal static (any, bool) Get⁔(/*this*/ fakeThreadSafeMap recvᴛ, @string key) => recvᴛ.ThreadSafeStore.Get(key);

// Go method set entry for the promoted 'ThreadSafeStore.GetIndexers()' - provided ONLY by the embedded
// interface field in *fakeThreadSafeMap's method set; see the pointer-only satisfaction record.
internal static Indexers GetIndexers⁔(/*this*/ fakeThreadSafeMap recvᴛ) => recvᴛ.ThreadSafeStore.GetIndexers();

// Go method set entry for the promoted 'ThreadSafeStore.Index()' - provided ONLY by the embedded
// interface field in *fakeThreadSafeMap's method set; see the pointer-only satisfaction record.
internal static (slice<any>, error) Index⁔(/*this*/ fakeThreadSafeMap recvᴛ, @string indexName, any obj) => recvᴛ.ThreadSafeStore.Index(indexName, obj);

// Go method set entry for the promoted 'ThreadSafeStore.IndexKeys()' - provided ONLY by the embedded
// interface field in *fakeThreadSafeMap's method set; see the pointer-only satisfaction record.
internal static (slice<@string>, error) IndexKeys⁔(/*this*/ fakeThreadSafeMap recvᴛ, @string indexName, @string indexedValue) => recvᴛ.ThreadSafeStore.IndexKeys(indexName, indexedValue);

// Go method set entry for the promoted 'ThreadSafeStore.LastStoreSyncResourceVersion()' - provided ONLY by the embedded
// interface field in *fakeThreadSafeMap's method set; see the pointer-only satisfaction record.
internal static @string LastStoreSyncResourceVersion⁔(/*this*/ fakeThreadSafeMap recvᴛ) => recvᴛ.ThreadSafeStore.LastStoreSyncResourceVersion();

// Go method set entry for the promoted 'ThreadSafeStore.List()' - provided ONLY by the embedded
// interface field in *fakeThreadSafeMap's method set; see the pointer-only satisfaction record.
internal static slice<any> List⁔(/*this*/ fakeThreadSafeMap recvᴛ) => recvᴛ.ThreadSafeStore.List();

// Go method set entry for the promoted 'ThreadSafeStore.ListIndexFuncValues()' - provided ONLY by the embedded
// interface field in *fakeThreadSafeMap's method set; see the pointer-only satisfaction record.
internal static slice<@string> ListIndexFuncValues⁔(/*this*/ fakeThreadSafeMap recvᴛ, @string name) => recvᴛ.ThreadSafeStore.ListIndexFuncValues(name);

// Go method set entry for the promoted 'ThreadSafeStore.ListKeys()' - provided ONLY by the embedded
// interface field in *fakeThreadSafeMap's method set; see the pointer-only satisfaction record.
internal static slice<@string> ListKeys⁔(/*this*/ fakeThreadSafeMap recvᴛ) => recvᴛ.ThreadSafeStore.ListKeys();

// Go method set entry for the promoted 'ThreadSafeStore.Replace()' - provided ONLY by the embedded
// interface field in *fakeThreadSafeMap's method set; see the pointer-only satisfaction record.
internal static void Replace⁔(/*this*/ fakeThreadSafeMap recvᴛ, map<@string, any> arg1ᴛ, @string arg2ᴛ) => recvᴛ.ThreadSafeStore.Replace(arg1ᴛ, arg2ᴛ);

// Go method set entry for the promoted 'ThreadSafeStore.Resync()' - provided ONLY by the embedded
// interface field in *fakeThreadSafeMap's method set; see the pointer-only satisfaction record.
internal static error Resync⁔(/*this*/ fakeThreadSafeMap recvᴛ) => recvᴛ.ThreadSafeStore.Resync();

// Go method set entry for the promoted 'ThreadSafeStore.Update()' - provided ONLY by the embedded
// interface field in *fakeThreadSafeMap's method set; see the pointer-only satisfaction record.
internal static void Update⁔(/*this*/ fakeThreadSafeMap recvᴛ, @string key, any obj) => recvᴛ.ThreadSafeStore.Update(key, obj);

internal static partial void Delete⁔(/*this*/ ref fakeThreadSafeMap c, @string key) {
    if (c.deletedKeys != nil) {
        c.ThreadSafeStore.Delete(key);
        c.deletedKeys.ᐸꟷ(key);
    }
}

partial struct FakeExpirationPolicy {
    public sets.Set<@string> NeverExpire;
    public KeyFunc RetrieveKeyFunc;
}

internal static partial bool IsExpired⁔(/*this*/ ref FakeExpirationPolicy p, ж<TimestampedEntry> obj) {
    var (key, _) = p.RetrieveKeyFunc(obj.OrTypedNil());
    return !p.NeverExpire.Has(key);
}

public static Store NewFakeExpirationStore(KeyFunc keyFunc, channel/*<-*/<@string> deletedKeys, ExpirationPolicy expirationPolicy, clock.Clock cacheClock) {
    var cacheStorage = NewThreadSafeStore(new Indexers(new map<@string, IndexFunc>{}), new Indices(new map<@string, index>{}));
    return new ExpirationCacheжStore(Ꮡ(new ExpirationCache(
        cacheStorage: new fakeThreadSafeMapжThreadSafeStore(Ꮡ(new fakeThreadSafeMap(cacheStorage, deletedKeys))),
        keyFunc: keyFunc,
        clock: cacheClock,
        expirationPolicy: expirationPolicy
    )));
}

} // end cache_package
