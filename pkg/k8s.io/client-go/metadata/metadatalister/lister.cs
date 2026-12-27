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

namespace go.k8s.io.client_go.metadata;

using errors = global::go.k8s.io.apimachinery.pkg.api.errors_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.client_go.tools;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class metadatalister_package {

internal static Lister _ᴛ1ʗ = new metadataListerжLister(Ꮡ(new metadataLister()));
internal static NamespaceLister _ᴛ2ʗ = new metadataNamespaceListerжNamespaceLister(Ꮡ(new metadataNamespaceLister()));

partial struct metadataLister {
    internal cache.Indexer indexer;
    internal schema.GroupVersionResource gvr;
}

public static Lister New(cache.Indexer indexer, schema.GroupVersionResource gvr) {
    return new metadataListerжLister(Ꮡ(new metadataLister(indexer: indexer, gvr: gvr)));
}

internal static (slice<ж<metav1.PartialObjectMetadata>> ret, error err) List⁔(/*this*/ ref metadataLister l, labels.Selector selector) {
    slice<ж<metav1.PartialObjectMetadata>> ret = default;
    error err = default;

    err = cache.ListAll(l.indexer, selector, [GoFunc("(*metadataLister).List.func1")] (any m) => {
        ret = append(ret, m._<ж<metav1.PartialObjectMetadata>>());
    });
    return (ret, err);
}

internal static partial (ж<metav1.PartialObjectMetadata>, error) Get⁔(/*this*/ ref metadataLister l, @string name) {
    var (obj, exists, err) = l.indexer.GetByKey(name);
    if (err != nil) {
        return (default, err);
    }
    if (!exists) {
        return (default, new errors.StatusErrorжerror(errors.NewNotFound(l.gvr.GroupResource(), name)));
    }
    return (obj._<ж<metav1.PartialObjectMetadata>>(), default);
}

internal static NamespaceLister Namespace⁔(/*this*/ ref metadataLister l, @string @namespace) {
    return new metadataNamespaceListerжNamespaceLister(Ꮡ(new metadataNamespaceLister(indexer: l.indexer, @namespace: @namespace, gvr: l.gvr)));
}

partial struct metadataNamespaceLister {
    internal cache.Indexer indexer;
    internal @string @namespace;
    internal schema.GroupVersionResource gvr;
}

internal static (slice<ж<metav1.PartialObjectMetadata>> ret, error err) List⁔(/*this*/ ref metadataNamespaceLister l, labels.Selector selector) {
    slice<ж<metav1.PartialObjectMetadata>> ret = default;
    error err = default;

    err = cache.ListAllByNamespace(l.indexer, l.@namespace, selector, [GoFunc("(*metadataNamespaceLister).List.func1")] (any m) => {
        ret = append(ret, m._<ж<metav1.PartialObjectMetadata>>());
    });
    return (ret, err);
}

internal static partial (ж<metav1.PartialObjectMetadata>, error) Get⁔(/*this*/ ref metadataNamespaceLister l, @string name) {
    var (obj, exists, err) = l.indexer.GetByKey(l.@namespace + "/"u8 + name);
    if (err != nil) {
        return (default, err);
    }
    if (!exists) {
        return (default, new errors.StatusErrorжerror(errors.NewNotFound(l.gvr.GroupResource(), name)));
    }
    return (obj._<ж<metav1.PartialObjectMetadata>>(), default);
}

} // end metadatalister_package
