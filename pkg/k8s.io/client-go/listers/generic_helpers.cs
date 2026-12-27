/*
Copyright 2023 The Kubernetes Authors.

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

namespace go.k8s.io.client_go;

using errors = global::go.k8s.io.apimachinery.pkg.api.errors_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.client_go.tools;

partial class listers_package {

partial struct ResourceIndexer<T> {
    internal cache.Indexer indexer;
    internal schema.GroupResource resource;
    internal @string @namespace;
}

public static ResourceIndexer<T> New<T, TΔObject>(cache.Indexer indexer, schema.GroupResource resource)
    where TΔObject : struct, runtimeꓸObjectΔshape<T>
{
    return new ResourceIndexer<T>(indexer: indexer, resource: resource);
}

public static ResourceIndexer<T> NewNamespaced<T, TΔObject>(ResourceIndexer<T> parent, @string @namespace)
    where TΔObject : struct, runtimeꓸObjectΔshape<T>
{
    return new ResourceIndexer<T>(indexer: parent.indexer, resource: parent.resource, @namespace: @namespace);
}

internal static (slice<T> ret, error err) List⁔<T>(/*this*/ ResourceIndexer<T> l, labels.Selector selector) {
    slice<T> ret = default;
    error err = default;

    err = cache.ListAllByNamespace(l.indexer, l.@namespace, selector, [GoFunc("ResourceIndexer[...].List.func1")] (any m) => {
        ret = append(ret, m._<T>());
    });
    return (ret, err);
}

internal static partial (T, error) Get⁔<T>(/*this*/ ResourceIndexer<T> l, @string name) {
    @string key = default;
    if (l.@namespace == ""u8) {
        key = name;
    } else {
        key = l.@namespace + "/"u8 + name;
    }
    var (obj, exists, err) = l.indexer.GetByKey(key);
    if (err != nil) {
        return (@new<T>().ValueSlot, err);
    }
    if (!exists) {
        var evalᴛ1 = errors.NewNotFound(l.resource, name);
        return (@new<T>().ValueSlot, new errors.StatusErrorжerror(evalᴛ1));
    }
    return (obj._<T>(), default);
}

} // end listers_package
