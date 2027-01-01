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

using fmt = fmt_package;
using meta = global::go.k8s.io.apimachinery.pkg.api.meta_package;
using sets = global::go.k8s.io.apimachinery.pkg.util.sets_package;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.apimachinery.pkg.util;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class cache_package {

partial interface Indexer :
    Store
{
    (slice<any>, error) Index(@string indexName, any obj);
    (slice<@string>, error) IndexKeys(@string indexName, @string indexedValue);
    slice<@string> ListIndexFuncValues(@string indexName);
    (slice<any>, error) ByIndex(@string indexName, @string indexedValue);
    Indexers GetIndexers();
    error AddIndexers(Indexers newIndexers);
}

public delegate (slice<@string>, error) IndexFunc(any obj);

public static KeyFunc IndexFuncToKeyFuncAdapter(IndexFunc indexFunc) {
    return [GoFunc("IndexFuncToKeyFuncAdapter.func1")] (any obj) => {
        var (indexKeys, err) = indexFunc(obj);
        if (err != nil) {
            return ("", err);
        }
        if (len(indexKeys) > 1) {
            return ("", fmt.Errorf("too many keys: %v"u8, indexKeys));
        }
        if (len(indexKeys) == 0) {
            return ("", fmt.Errorf("unexpected empty indexKeys"u8));
        }
        return (indexKeys[0], default);
    };
}

public static readonly @string NamespaceIndex = "namespace"u8;

public static partial (slice<@string>, error) MetaNamespaceIndexFunc(any obj) {
    var (metaΔ1, err) = meta.Accessor(obj);
    if (err != nil) {
        return (slice<@string>([""]), fmt.Errorf("object has no meta: %v"u8, err));
    }
    return (slice<@string>([metaΔ1.GetNamespace()]), default);
}

public partial struct index /*map[@string, sets.Set<@string>]*/;

partial struct Indexers /*map[@string, IndexFunc]*/;

partial struct Indices /*map[@string, index]*/;

partial struct TypedIndexers<T> /*map[@string, TypedIndexFunc<T>]*/;
public delegate (slice<@string>, error) TypedIndexFunc<T>(T obj);
partial interface TypedIndexer<T> :
    Indexer
{
    (slice<T>, error) TypedIndex(@string indexName, T obj);
    (slice<T>, error) ByTypedIndex(@string indexName, @string indexedValue);
    error AddTypedIndexers(TypedIndexers<T> newIndexers);
}

public static Indexers TypedIndexersToIndexers<T>(TypedIndexers<T> indexers) {
    var untyped = new Indexers(len(indexers));
    foreach (var (i, indexer) in indexers) {
        untyped[i] = TypedIndexerFuncToIndexerFunc(indexer);
    }
    return untyped;
}

public static IndexFunc TypedIndexerFuncToIndexerFunc<T>(TypedIndexFunc<T> indexer) {
    return [GoFunc("TypedIndexerFuncToIndexerFunc[...].func1")] (any obj) => indexer(obj._<T>([]));
}

} // end cache_package
