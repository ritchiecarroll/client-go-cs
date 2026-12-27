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

partial interface ReplicationControllerLister :
    ReplicationControllerListerExpansion
{
    (slice<ж<corev1.ReplicationController>> ret, error err) List(labels.Selector selector);
    ReplicationControllerNamespaceLister ReplicationControllers(@string @namespace);
}

partial struct replicationControllerLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.core.v1_package.ReplicationController>> ResourceIndexer;
}

public static ReplicationControllerLister NewReplicationControllerLister(cache.Indexer indexer) {
    return new replicationControllerListerжReplicationControllerLister(Ꮡ(new replicationControllerLister(listers.New<ж<corev1.ReplicationController>, listers.runtimeꓸObjectΔshapeDyn<ж<corev1.ReplicationController>>>(indexer, corev1.Resource("replicationcontroller")))));
}

internal static ReplicationControllerNamespaceLister ReplicationControllers⁔(/*this*/ ref replicationControllerLister s, @string @namespace) {
    return new replicationControllerNamespaceLister(listers.NewNamespaced<ж<corev1.ReplicationController>, listers.runtimeꓸObjectΔshapeDyn<ж<corev1.ReplicationController>>>(s.ResourceIndexer, @namespace));
}

partial interface ReplicationControllerNamespaceLister {
    (slice<ж<corev1.ReplicationController>> ret, error err) List(labels.Selector selector);
    (ж<corev1.ReplicationController>, error) Get(@string name);
}

partial struct replicationControllerNamespaceLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.core.v1_package.ReplicationController>> ResourceIndexer;
}

} // end v1_package
