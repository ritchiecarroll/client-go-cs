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

using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.client_go.tools;
using unstructured = global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package;

partial class dynamiclister_package {

internal static cache.GenericLister _ᴛ3ʗ = new dynamicListerShimжGenericLister(Ꮡ(new dynamicListerShim()));
internal static cache.GenericNamespaceLister _ᴛ4ʗ = new dynamicNamespaceListerShimжGenericNamespaceLister(Ꮡ(new dynamicNamespaceListerShim()));

partial struct dynamicListerShim {
    internal Lister lister;
}

public static cache.GenericLister NewRuntimeObjectShim(Lister lister) {
    return new dynamicListerShimжGenericLister(Ꮡ(new dynamicListerShim(lister: lister)));
}

internal static (slice<runtime.Object> ret, error err) List⁔(/*this*/ ref dynamicListerShim s, labels.Selector selector) {
    slice<runtime.Object> ret = default;
    error err = default;

    (var objs, err) = s.lister.List(selector);
    if (err != nil) {
        return (default, err);
    }

    ret = new slice<runtime.Object>(len(objs));
    foreach (var (index, obj) in range(objs)) {
        ret[index] = new unstructured.Unstructuredжruntime_Object(obj);
    }
    return (ret, err);
}

internal static partial (runtime.Object, error) Get⁔(/*this*/ ref dynamicListerShim s, @string name) {
    var (ᴛ1, ᴛ2) = s.lister.Get(name);
    return (new unstructured.Unstructuredжruntime_Object(ᴛ1), ᴛ2);
}

internal static partial cache.GenericNamespaceLister ByNamespace⁔(/*this*/ ref dynamicListerShim s, @string @namespace) {
    return new dynamicNamespaceListerShimжGenericNamespaceLister(Ꮡ(new dynamicNamespaceListerShim(
        namespaceLister: s.lister.Namespace(@namespace)
    )));
}

partial struct dynamicNamespaceListerShim {
    internal NamespaceLister namespaceLister;
}

internal static (slice<runtime.Object> ret, error err) List⁔(/*this*/ ref dynamicNamespaceListerShim ns, labels.Selector selector) {
    slice<runtime.Object> ret = default;
    error err = default;

    (var objs, err) = ns.namespaceLister.List(selector);
    if (err != nil) {
        return (default, err);
    }

    ret = new slice<runtime.Object>(len(objs));
    foreach (var (index, obj) in range(objs)) {
        ret[index] = new unstructured.Unstructuredжruntime_Object(obj);
    }
    return (ret, err);
}

internal static partial (runtime.Object, error) Get⁔(/*this*/ ref dynamicNamespaceListerShim ns, @string name) {
    var (ᴛ3, ᴛ4) = ns.namespaceLister.Get(name);
    return (new unstructured.Unstructuredжruntime_Object(ᴛ3), ᴛ4);
}

} // end dynamiclister_package
