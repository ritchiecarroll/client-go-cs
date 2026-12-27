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

using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.client_go.tools;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class metadatalister_package {

internal static cache.GenericLister _ᴛ3ʗ = new metadataListerShimжGenericLister(Ꮡ(new metadataListerShim()));
internal static cache.GenericNamespaceLister _ᴛ4ʗ = new metadataNamespaceListerShimжGenericNamespaceLister(Ꮡ(new metadataNamespaceListerShim()));

partial struct metadataListerShim {
    internal Lister lister;
}

public static cache.GenericLister NewRuntimeObjectShim(Lister lister) {
    return new metadataListerShimжGenericLister(Ꮡ(new metadataListerShim(lister: lister)));
}

internal static (slice<runtime.Object> ret, error err) List⁔(/*this*/ ref metadataListerShim s, labels.Selector selector) {
    slice<runtime.Object> ret = default;
    error err = default;

    (var objs, err) = s.lister.List(selector);
    if (err != nil) {
        return (default, err);
    }

    ret = new slice<runtime.Object>(len(objs));
    foreach (var (index, obj) in range(objs)) {
        ret[index] = new v1.PartialObjectMetadataжObject(obj);
    }
    return (ret, err);
}

internal static partial (runtime.Object, error) Get⁔(/*this*/ ref metadataListerShim s, @string name) {
    var (ᴛ1, ᴛ2) = s.lister.Get(name);
    return (new v1.PartialObjectMetadataжObject(ᴛ1), ᴛ2);
}

internal static partial cache.GenericNamespaceLister ByNamespace⁔(/*this*/ ref metadataListerShim s, @string @namespace) {
    return new metadataNamespaceListerShimжGenericNamespaceLister(Ꮡ(new metadataNamespaceListerShim(
        namespaceLister: s.lister.Namespace(@namespace)
    )));
}

partial struct metadataNamespaceListerShim {
    internal NamespaceLister namespaceLister;
}

internal static (slice<runtime.Object> ret, error err) List⁔(/*this*/ ref metadataNamespaceListerShim ns, labels.Selector selector) {
    slice<runtime.Object> ret = default;
    error err = default;

    (var objs, err) = ns.namespaceLister.List(selector);
    if (err != nil) {
        return (default, err);
    }

    ret = new slice<runtime.Object>(len(objs));
    foreach (var (index, obj) in range(objs)) {
        ret[index] = new v1.PartialObjectMetadataжObject(obj);
    }
    return (ret, err);
}

internal static partial (runtime.Object, error) Get⁔(/*this*/ ref metadataNamespaceListerShim ns, @string name) {
    var (ᴛ3, ᴛ4) = ns.namespaceLister.Get(name);
    return (new v1.PartialObjectMetadataжObject(ᴛ3), ᴛ4);
}

} // end metadatalister_package
