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

namespace go.k8s.io.client_go.listers.lifecycle;

using lifecyclev1alpha1 = global::go.k8s.io.api.lifecycle.v1alpha1_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using listers = global::go.k8s.io.client_go.listers_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using v1alpha1 = global::go.k8s.io.api.lifecycle.v1alpha1_package;

partial class v1alpha1_package {

partial interface EvictionLister {
    (slice<ж<lifecyclev1alpha1.Eviction>> ret, error err) List(labels.Selector selector);
    EvictionNamespaceLister Evictions(@string @namespace);
}

partial struct evictionLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.lifecycle.v1alpha1_package.Eviction>> ResourceIndexer;
}

public static EvictionLister NewEvictionLister(cache.Indexer indexer) {
    return new evictionListerжEvictionLister(Ꮡ(new evictionLister(listers.New<ж<lifecyclev1alpha1.Eviction>, listers.runtimeꓸObjectΔshapeDyn<ж<lifecyclev1alpha1.Eviction>>>(indexer, lifecyclev1alpha1.Resource("eviction")))));
}

internal static EvictionNamespaceLister Evictions⁔(/*this*/ ref evictionLister s, @string @namespace) {
    return new evictionNamespaceLister(listers.NewNamespaced<ж<lifecyclev1alpha1.Eviction>, listers.runtimeꓸObjectΔshapeDyn<ж<lifecyclev1alpha1.Eviction>>>(s.ResourceIndexer, @namespace));
}

partial interface EvictionNamespaceLister {
    (slice<ж<lifecyclev1alpha1.Eviction>> ret, error err) List(labels.Selector selector);
    (ж<lifecyclev1alpha1.Eviction>, error) Get(@string name);
}

partial struct evictionNamespaceLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.lifecycle.v1alpha1_package.Eviction>> ResourceIndexer;
}

} // end v1alpha1_package
