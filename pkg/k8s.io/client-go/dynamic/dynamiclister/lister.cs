/*
Copyright 2018 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.dynamic;

using errors = global::go.k8s.io.apimachinery.pkg.api.errors_package;
using unstructured = global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta.v1;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.client_go.tools;

partial class dynamiclister_package {

internal static Lister _ᴛ1ʗ = new dynamicListerжLister(Ꮡ(new dynamicLister()));
internal static NamespaceLister _ᴛ2ʗ = new dynamicNamespaceListerжNamespaceLister(Ꮡ(new dynamicNamespaceLister()));

partial struct dynamicLister {
    internal cache.Indexer indexer;
    internal schema.GroupVersionResource gvr;
}

public static Lister New(cache.Indexer indexer, schema.GroupVersionResource gvr) {
    return new dynamicListerжLister(Ꮡ(new dynamicLister(indexer: indexer, gvr: gvr)));
}

internal static (slice<ж<unstructured.Unstructured>> ret, error err) List⁔(/*this*/ ref dynamicLister l, labels.Selector selector) {
    slice<ж<unstructured.Unstructured>> ret = default;
    error err = default;

    err = cache.ListAll(l.indexer, selector, [GoFunc("(*dynamicLister).List.func1")] (any m) => {
        ret = append(ret, m._<ж<unstructured.Unstructured>>());
    });
    return (ret, err);
}

internal static partial (ж<unstructured.Unstructured>, error) Get⁔(/*this*/ ref dynamicLister l, @string name) {
    var (obj, exists, err) = l.indexer.GetByKey(name);
    if (err != nil) {
        return (default, err);
    }
    if (!exists) {
        return (default, new errors.StatusErrorжerror(errors.NewNotFound(l.gvr.GroupResource(), name)));
    }
    return (obj._<ж<unstructured.Unstructured>>(), default);
}

internal static NamespaceLister Namespace⁔(/*this*/ ref dynamicLister l, @string @namespace) {
    return new dynamicNamespaceListerжNamespaceLister(Ꮡ(new dynamicNamespaceLister(indexer: l.indexer, @namespace: @namespace, gvr: l.gvr)));
}

partial struct dynamicNamespaceLister {
    internal cache.Indexer indexer;
    internal @string @namespace;
    internal schema.GroupVersionResource gvr;
}

internal static (slice<ж<unstructured.Unstructured>> ret, error err) List⁔(/*this*/ ref dynamicNamespaceLister l, labels.Selector selector) {
    slice<ж<unstructured.Unstructured>> ret = default;
    error err = default;

    err = cache.ListAllByNamespace(l.indexer, l.@namespace, selector, [GoFunc("(*dynamicNamespaceLister).List.func1")] (any m) => {
        ret = append(ret, m._<ж<unstructured.Unstructured>>());
    });
    return (ret, err);
}

internal static partial (ж<unstructured.Unstructured>, error) Get⁔(/*this*/ ref dynamicNamespaceLister l, @string name) {
    var (obj, exists, err) = l.indexer.GetByKey(l.@namespace + "/"u8 + name);
    if (err != nil) {
        return (default, err);
    }
    if (!exists) {
        return (default, new errors.StatusErrorжerror(errors.NewNotFound(l.gvr.GroupResource(), name)));
    }
    return (obj._<ж<unstructured.Unstructured>>(), default);
}

} // end dynamiclister_package
