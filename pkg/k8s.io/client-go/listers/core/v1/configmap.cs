/*
Copyright The Kubernetes Authors.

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

namespace go.k8s.io.client_go.listers.core;

using corev1 = global::go.k8s.io.api.core.v1_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using listers = global::go.k8s.io.client_go.listers_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using v1 = global::go.k8s.io.api.core.v1_package;

partial class v1_package {

partial interface ConfigMapLister {
    (slice<ж<corev1.ConfigMap>> ret, error err) List(labels.Selector selector);
    ConfigMapNamespaceLister ConfigMaps(@string @namespace);
}

partial struct configMapLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.core.v1_package.ConfigMap>> ResourceIndexer;
}

public static ConfigMapLister NewConfigMapLister(cache.Indexer indexer) {
    return new configMapListerжConfigMapLister(Ꮡ(new configMapLister(listers.New<ж<corev1.ConfigMap>, listers.runtimeꓸObjectΔshapeDyn<ж<corev1.ConfigMap>>>(indexer, corev1.Resource("configmap")))));
}

internal static ConfigMapNamespaceLister ConfigMaps⁔(/*this*/ ref configMapLister s, @string @namespace) {
    return new configMapNamespaceLister(listers.NewNamespaced<ж<corev1.ConfigMap>, listers.runtimeꓸObjectΔshapeDyn<ж<corev1.ConfigMap>>>(s.ResourceIndexer, @namespace));
}

partial interface ConfigMapNamespaceLister {
    (slice<ж<corev1.ConfigMap>> ret, error err) List(labels.Selector selector);
    (ж<corev1.ConfigMap>, error) Get(@string name);
}

partial struct configMapNamespaceLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.core.v1_package.ConfigMap>> ResourceIndexer;
}

} // end v1_package
