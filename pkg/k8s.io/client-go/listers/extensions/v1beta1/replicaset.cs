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

namespace go.k8s.io.client_go.listers.extensions;

using extensionsv1beta1 = global::go.k8s.io.api.extensions.v1beta1_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using listers = global::go.k8s.io.client_go.listers_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using v1beta1 = global::go.k8s.io.api.extensions.v1beta1_package;

partial class v1beta1_package {

partial interface ReplicaSetLister :
    ReplicaSetListerExpansion
{
    (slice<ж<extensionsv1beta1.ReplicaSet>> ret, error err) List(labels.Selector selector);
    ReplicaSetNamespaceLister ReplicaSets(@string @namespace);
}

partial struct replicaSetLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.extensions.v1beta1_package.ReplicaSet>> ResourceIndexer;
}

public static ReplicaSetLister NewReplicaSetLister(cache.Indexer indexer) {
    return new replicaSetListerжReplicaSetLister(Ꮡ(new replicaSetLister(listers.New<ж<extensionsv1beta1.ReplicaSet>, listers.runtimeꓸObjectΔshapeDyn<ж<extensionsv1beta1.ReplicaSet>>>(indexer, extensionsv1beta1.Resource("replicaset")))));
}

internal static ReplicaSetNamespaceLister ReplicaSets⁔(/*this*/ ref replicaSetLister s, @string @namespace) {
    return new replicaSetNamespaceLister(listers.NewNamespaced<ж<extensionsv1beta1.ReplicaSet>, listers.runtimeꓸObjectΔshapeDyn<ж<extensionsv1beta1.ReplicaSet>>>(s.ResourceIndexer, @namespace));
}

partial interface ReplicaSetNamespaceLister {
    (slice<ж<extensionsv1beta1.ReplicaSet>> ret, error err) List(labels.Selector selector);
    (ж<extensionsv1beta1.ReplicaSet>, error) Get(@string name);
}

partial struct replicaSetNamespaceLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.extensions.v1beta1_package.ReplicaSet>> ResourceIndexer;
}

} // end v1beta1_package
