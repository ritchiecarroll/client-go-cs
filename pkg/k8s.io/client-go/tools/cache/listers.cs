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

using klog = global::go.k8s.io.klog.v2.klog_package;
using errors = global::go.k8s.io.apimachinery.pkg.api.errors_package;
using meta = global::go.k8s.io.apimachinery.pkg.api.meta_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using github.com.go_logr;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.klog.v2;
using logr = github.com.go_logr.logr_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class cache_package {

public delegate void AppendFunc(any _);

public static error ListAll(Store store, labels.Selector selector, AppendFunc appendFn) {
    if (labels.MatchesNothing(selector)) {
        return default;
    }

    var selectAll = selector.Empty();
    foreach (var (_, m) in range(store.List())) {
        if (selectAll) {
            appendFn(m);
            continue;
        }
        var (metadata, err) = meta.Accessor(m);
        if (err != nil) {
            return err;
        }
        if (selector.Matches((labels.Set)metadata.GetLabels())) {
            appendFn(m);
        }
    }
    return default;
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object errˢ = (@string)"err"u8;

public static error ListAllByNamespace(Indexer indexer, @string @namespace, labels.Selector selector, AppendFunc appendFn) {
    if (labels.MatchesNothing(selector)) {
        return default;
    }

    if (@namespace == metav1.NamespaceAll) {
        return ListAll(indexer, selector, appendFn);
    }

    var (items, err) = indexer.Index(NamespaceIndex, Ꮡ(new metav1.ObjectMeta(Namespace: @namespace)));
    if (err != nil) {
        klog.TODO().Info("Warning: can not retrieve list of objects using index", errˢ, err);
        foreach (var (_, m) in range(indexer.List())) {
            var (metadata, errΔ1) = meta.Accessor(m);
            if (errΔ1 != nil) {
                return errΔ1;
            }
            if (metadata.GetNamespace() == @namespace && selector.Matches((labels.Set)metadata.GetLabels())) {
                appendFn(m);
            }
        }
        return default;
    }

    var selectAll = selector.Empty();
    foreach (var (_, m) in range(items)) {
        if (selectAll) {
            appendFn(m);
            continue;
        }
        var (metadata, errΔ2) = meta.Accessor(m);
        if (errΔ2 != nil) {
            return errΔ2;
        }
        if (selector.Matches((labels.Set)metadata.GetLabels())) {
            appendFn(m);
        }
    }

    return default;
}

partial interface GenericLister {
    (slice<runtime.Object> ret, error err) List(labels.Selector selector);
    (runtime.Object, error) Get(@string name);
    GenericNamespaceLister ByNamespace(@string @namespace);
}

partial interface GenericNamespaceLister {
    (slice<runtime.Object> ret, error err) List(labels.Selector selector);
    (runtime.Object, error) Get(@string name);
}

public static GenericLister NewGenericLister(Indexer indexer, schema.GroupResource resource) {
    return new genericListerжGenericLister(Ꮡ(new genericLister(indexer: indexer, resource: resource)));
}

partial struct genericLister {
    internal Indexer indexer;
    internal schema.GroupResource resource;
}

internal static (slice<runtime.Object> ret, error err) List⁔(/*this*/ ref genericLister s, labels.Selector selector) {
    slice<runtime.Object> ret = default;
    error err = default;

    err = ListAll(s.indexer, selector, [GoFunc("(*genericLister).List.func1")] (any m) => {
        ret = append(ret, m._<runtime.Object>());
    });
    return (ret, err);
}

internal static GenericNamespaceLister ByNamespace⁔(/*this*/ ref genericLister s, @string @namespace) {
    return new genericNamespaceListerжGenericNamespaceLister(Ꮡ(new genericNamespaceLister(indexer: s.indexer, @namespace: @namespace, resource: s.resource)));
}

internal static partial (runtime.Object, error) Get⁔(/*this*/ ref genericLister s, @string name) {
    var (obj, exists, err) = s.indexer.GetByKey(name);
    if (err != nil) {
        return (default, err);
    }
    if (!exists) {
        return (default, new errors.StatusErrorжerror(errors.NewNotFound(s.resource, name)));
    }
    return (obj._<runtime.Object>(), default);
}

partial struct genericNamespaceLister {
    internal Indexer indexer;
    internal @string @namespace;
    internal schema.GroupResource resource;
}

internal static (slice<runtime.Object> ret, error err) List⁔(/*this*/ ref genericNamespaceLister s, labels.Selector selector) {
    slice<runtime.Object> ret = default;
    error err = default;

    err = ListAllByNamespace(s.indexer, s.@namespace, selector, [GoFunc("(*genericNamespaceLister).List.func1")] (any m) => {
        ret = append(ret, m._<runtime.Object>());
    });
    return (ret, err);
}

internal static partial (runtime.Object, error) Get⁔(/*this*/ ref genericNamespaceLister s, @string name) {
    var (obj, exists, err) = s.indexer.GetByKey(s.@namespace + "/"u8 + name);
    if (err != nil) {
        return (default, err);
    }
    if (!exists) {
        return (default, new errors.StatusErrorжerror(errors.NewNotFound(s.resource, name)));
    }
    return (obj._<runtime.Object>(), default);
}

} // end cache_package
