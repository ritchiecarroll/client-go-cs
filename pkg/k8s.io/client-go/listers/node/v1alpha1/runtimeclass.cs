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

namespace go.k8s.io.client_go.listers.node;

using nodev1alpha1 = global::go.k8s.io.api.node.v1alpha1_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using listers = global::go.k8s.io.client_go.listers_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using v1alpha1 = global::go.k8s.io.api.node.v1alpha1_package;

partial class v1alpha1_package {

partial interface RuntimeClassLister {
    (slice<ж<nodev1alpha1.RuntimeClass>> ret, error err) List(labels.Selector selector);
    (ж<nodev1alpha1.RuntimeClass>, error) Get(@string name);
}

partial struct runtimeClassLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.node.v1alpha1_package.RuntimeClass>> ResourceIndexer;
}

public static RuntimeClassLister NewRuntimeClassLister(cache.Indexer indexer) {
    return new runtimeClassListerжRuntimeClassLister(Ꮡ(new runtimeClassLister(listers.New<ж<nodev1alpha1.RuntimeClass>, listers.runtimeꓸObjectΔshapeDyn<ж<nodev1alpha1.RuntimeClass>>>(indexer, nodev1alpha1.Resource("runtimeclass")))));
}

} // end v1alpha1_package
