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

global using StoreOption = System.Action<go.ж<go.k8s.io.client_go.tools.cache_package.cache>>;

namespace go.k8s.io.client_go.tools;

using errors = errors_package;
using fmt = fmt_package;
using strings = strings_package;
using meta = global::go.k8s.io.apimachinery.pkg.api.meta_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using ꓸꓸꓸStoreOption = variadic<StoreOption>;
using ꓸꓸꓸTransaction = variadic<cache_package.Transaction>;

partial class cache_package {

partial interface Store {
    error Add(any obj);
    error Update(any obj);
    error Delete(any obj);
    slice<any> List();
    slice<@string> ListKeys();
    @string LastStoreSyncResourceVersion();
    void Bookmark(@string rv);
    (any item, bool exists, error err) Get(any obj);
    (any item, bool exists, error err) GetByKey(@string key);
    error Replace(slice<any> _Δp0, @string _Δp1);
    error Resync();
}

partial struct TransactionType /*@string*/;

public static readonly TransactionType TransactionTypeAdd = "Add"u8;
public static readonly TransactionType TransactionTypeUpdate = "Update"u8;
public static readonly TransactionType TransactionTypeDelete = "Delete"u8;

partial struct Transaction {
    public any Object;
    public TransactionType Type;
}

partial interface TransactionStore {
    ж<TransactionError> Transaction(params ꓸꓸꓸTransaction txnsʗp);
}

internal static error _ᴛ16ʗ = new TransactionErrorжerror(Ꮡ(new TransactionError()));

partial struct TransactionError {
    public slice<nint> SuccessfulIndices;
    public nint TotalTransactions;
    public slice<error> Errors;
}

internal static @string Error⁔(/*this*/ ref TransactionError t) {
    return fmt.Sprintf("failed to execute (%d/%d) transactions failed due to: %v"u8,
        t.TotalTransactions - len(t.SuccessfulIndices), t.TotalTransactions, t.Errors);
}

public delegate (@string, error) KeyFunc(any obj);

partial struct KeyError {
    public any Obj;
    public error Err;
}

internal static @string Error⁔(/*this*/ KeyError k) {
    return fmt.Sprintf("couldn't create key for object %+v: %v"u8, k.Obj, k.Err);
}

internal static error Unwrap⁔(/*this*/ KeyError k) {
    return k.Err;
}

partial struct ExplicitKey /*@string*/;

public static (@string, error) MetaNamespaceKeyFunc(any obj) {
    var (key, ok) = obj._<ExplicitKey>(ᐧ); if (ok) {
        return ((@string)key, default);
    }
    var (objName, err) = ObjectToName(obj);
    if (err != nil) {
        return ("", err);
    }
    return (objName.String(), default);
}

public static (ObjectName, error) ObjectToName(any obj) {
    var (metaΔ1, err) = meta.Accessor(obj);
    if (err != nil) {
        return (new ObjectName(), fmt.Errorf("object has no meta: %v"u8, err));
    }
    return (MetaObjectToName(metaΔ1), default);
}

public static partial ObjectName MetaObjectToName(metav1.Object obj) {
    if (len(obj.GetNamespace()) > 0) {
        return new ObjectName(Namespace: obj.GetNamespace(), Name: obj.GetName());
    }
    return new ObjectName(Namespace: "", Name: obj.GetName());
}

public static (@string @namespace, @string name, error err) SplitMetaNamespaceKey(@string key) {
    var parts = strings.Split(key, "/");
    switch (len(parts)) {
    case 1: {
        return ("", parts[0], default);
    }
    case 2: {
        return (parts[0], parts[1], default);
    }}

    return ("", "", fmt.Errorf("unexpected key format: %q"u8, key));
}

public partial struct cache {
    internal ThreadSafeStore cacheStorage;
    internal KeyFunc keyFunc;
    internal TransformFunc transformer;
    internal InformerNameAndResource identifier;
    internal InformerMetricsProvider metrics;
}

internal static Store _ᴛ17ʗ = new cacheжStore(Ꮡ(new cache()));

internal static ж<TransactionError> Transaction⁔(/*this*/ ref cache_package.cache c, params ꓸꓸꓸTransaction txnsʗp) {
    var txns = txnsʗp.sslice();

    var (txnStore, ok) = c.cacheStorage._<ThreadSafeStoreWithTransaction>(ᐧ);
    if (!ok) {
        return Ꮡ(new TransactionError(
            TotalTransactions: len(txns),
            Errors: slice<error>([errors.New("transaction not supported")
            ])
        ));
    }
    var keyedTxns = new slice<ThreadSafeStoreTransaction>(0, () => new(nil), len(txns));
    var successfulIndices = new slice<nint>(0, len(txns));
    var errs = new slice<error>(0);
    foreach (var i in range(len(txns))) {
        var txn = txns[i];
        var (key, err) = c.keyFunc(txn.Object);
        if (err != nil) {
            errs = append(errs, (error)(new KeyError(txn.Object, err)));
            continue;
        }
        successfulIndices = append(successfulIndices, i);
        keyedTxns = append(keyedTxns, new ThreadSafeStoreTransaction(txn, key));
    }
    txnStore.Transaction(keyedTxns.ꓸꓸꓸ);
    if (len(errs) > 0) {
        return Ꮡ(new TransactionError(
            SuccessfulIndices: successfulIndices,
            TotalTransactions: len(txns),
            Errors: errs
        ));
    }
    return default;
}

internal static partial error Add⁔(/*this*/ ref cache_package.cache c, any obj) {
    var (key, err) = c.keyFunc(obj);
    if (err != nil) {
        return new KeyError(obj, err);
    }
    if (c.transformer != nil) {
        (obj, err) = c.transformer(obj);
        if (err != nil) {
            return fmt.Errorf("transforming: %w"u8, err);
        }
    }
    c.cacheStorage.Add(key, obj);
    return default;
}

internal static partial error Update⁔(/*this*/ ref cache_package.cache c, any obj) {
    var (key, err) = c.keyFunc(obj);
    if (err != nil) {
        return new KeyError(obj, err);
    }
    if (c.transformer != nil) {
        (obj, err) = c.transformer(obj);
        if (err != nil) {
            return fmt.Errorf("transforming: %w"u8, err);
        }
    }
    c.cacheStorage.Update(key, obj);
    return default;
}

internal static partial error Delete⁔(/*this*/ ref cache_package.cache c, any obj) {
    var (key, err) = c.keyFunc(obj);
    if (err != nil) {
        return new KeyError(obj, err);
    }
    c.cacheStorage.DeleteWithObject(key, obj);
    return default;
}

internal static partial slice<any> List⁔(/*this*/ ref cache_package.cache c) {
    return c.cacheStorage.List();
}

internal static partial slice<@string> ListKeys⁔(/*this*/ ref cache_package.cache c) {
    return c.cacheStorage.ListKeys();
}

internal static partial @string LastStoreSyncResourceVersion⁔(/*this*/ ref cache_package.cache c) {
    return c.cacheStorage.LastStoreSyncResourceVersion();
}

internal static partial void Bookmark⁔(/*this*/ ref cache_package.cache c, @string rv) {
    c.cacheStorage.Bookmark(rv);
}

internal static partial Indexers GetIndexers⁔(/*this*/ ref cache_package.cache c) {
    return c.cacheStorage.GetIndexers();
}

internal static partial (slice<any>, error) Index⁔(/*this*/ ref cache_package.cache c, @string indexName, any obj) {
    return c.cacheStorage.Index(indexName, obj);
}

internal static partial (slice<@string>, error) IndexKeys⁔(/*this*/ ref cache_package.cache c, @string indexName, @string indexedValue) {
    return c.cacheStorage.IndexKeys(indexName, indexedValue);
}

internal static partial slice<@string> ListIndexFuncValues⁔(/*this*/ ref cache_package.cache c, @string indexName) {
    return c.cacheStorage.ListIndexFuncValues(indexName);
}

internal static partial (slice<any>, error) ByIndex⁔(/*this*/ ref cache_package.cache c, @string indexName, @string indexedValue) {
    return c.cacheStorage.ByIndex(indexName, indexedValue);
}

internal static partial error AddIndexers⁔(/*this*/ ref cache_package.cache c, Indexers newIndexers) {
    return c.cacheStorage.AddIndexers(newIndexers);
}

internal static partial (any item, bool exists, error err) Get⁔(/*this*/ ref cache_package.cache c, any obj) {
    error err = default;

    (var key, err) = c.keyFunc(obj);
    if (err != nil) {
        return (default, false, new KeyError(obj, err));
    }
    return c.GetByKey(key);
}

internal static partial (any item, bool exists, error err) GetByKey⁔(/*this*/ ref cache_package.cache c, @string key) {
    any item = default;
    bool exists = default;

    (item, exists) = c.cacheStorage.Get(key);
    return (item, exists, default);
}

internal static error Replace⁔(/*this*/ ref cache_package.cache c, slice<any> list, @string resourceVersion) {
    var items = new map<@string, any>(len(list));
    foreach (var (_, vᴛ1) in range(list)) {
        var item = vᴛ1;

        var (key, err) = c.keyFunc(item);
        if (err != nil) {
            return new KeyError(item, err);
        }

        if (c.transformer != nil) {
            (item, err) = c.transformer(item);
            if (err != nil) {
                return fmt.Errorf("transforming: %w"u8, err);
            }
        }
        items[key] = item;
    }
    c.cacheStorage.Replace(items, resourceVersion);
    return default;
}

internal static error Resync⁔(/*this*/ ref cache_package.cache c) {
    return default;
}

public static StoreOption WithTransformer(TransformFunc transformer) {
    return [GoFunc("WithTransformer.func1")] (ж<cache> c) => {
        c.transformer = transformer;
    };
}

public static StoreOption WithStoreMetrics(InformerNameAndResource identifier, InformerMetricsProvider metrics) {
    var identifierʗ1 = identifier;
    return [GoFunc("WithStoreMetrics.func1")] (ж<cache> c) => {
        c.identifier = identifierʗ1;
        if (metrics == nil) {
            metrics = globalInformerMetricsProvider;
        }
        c.metrics = metrics;
    };
}

public static Store NewStore(KeyFunc keyFunc, params ꓸꓸꓸStoreOption optsʗp) {
    var opts = optsʗp.sslice();

    var c = Ꮡ(new cache(
        keyFunc: keyFunc
    ));
    foreach (var (_, opt) in range(opts)) {
        opt(c);
    }
    var threadSafeOpts = slice<ThreadSafeStoreOption>([]);
    if (c.metrics != nil) {
        threadSafeOpts = append(threadSafeOpts, WithThreadSafeStoreMetrics(c.identifier, c.metrics));
    }
    c.cacheStorage = NewThreadSafeStore(new Indexers(new map<@string, IndexFunc>{}), new Indices(new map<@string, index>{}), threadSafeOpts.ꓸꓸꓸ);
    return new cacheжStore(c);
}

public static Indexer NewIndexer(KeyFunc keyFunc, Indexers indexers, params ꓸꓸꓸStoreOption optsʗp) {
    var opts = optsʗp.sslice();

    var c = Ꮡ(new cache(
        keyFunc: keyFunc
    ));
    foreach (var (_, opt) in range(opts)) {
        opt(c);
    }
    var threadSafeOpts = slice<ThreadSafeStoreOption>([]);
    if (c.metrics != nil) {
        threadSafeOpts = append(threadSafeOpts, WithThreadSafeStoreMetrics(c.identifier, c.metrics));
    }
    c.cacheStorage = NewThreadSafeStore(indexers, new Indices(new map<@string, index>{}), threadSafeOpts.ꓸꓸꓸ);
    return new cacheжIndexer(c);
}

} // end cache_package
