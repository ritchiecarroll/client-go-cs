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

namespace go.k8s.io.client_go.listers.apps;

using appsv1beta2 = global::go.k8s.io.api.apps.v1beta2_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using listers = global::go.k8s.io.client_go.listers_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using v1beta2 = global::go.k8s.io.api.apps.v1beta2_package;

partial class v1beta2_package {

partial interface DaemonSetLister :
    DaemonSetListerExpansion
{
    (slice<ж<appsv1beta2.DaemonSet>> ret, error err) List(labels.Selector selector);
    DaemonSetNamespaceLister DaemonSets(@string @namespace);
}

partial struct daemonSetLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.apps.v1beta2_package.DaemonSet>> ResourceIndexer;
}

public static DaemonSetLister NewDaemonSetLister(cache.Indexer indexer) {
    return new daemonSetListerжDaemonSetLister(Ꮡ(new daemonSetLister(listers.New<ж<appsv1beta2.DaemonSet>, listers.runtimeꓸObjectΔshapeDyn<ж<appsv1beta2.DaemonSet>>>(indexer, appsv1beta2.Resource("daemonset")))));
}

internal static DaemonSetNamespaceLister DaemonSets⁔(/*this*/ ref daemonSetLister s, @string @namespace) {
    return new daemonSetNamespaceLister(listers.NewNamespaced<ж<appsv1beta2.DaemonSet>, listers.runtimeꓸObjectΔshapeDyn<ж<appsv1beta2.DaemonSet>>>(s.ResourceIndexer, @namespace));
}

partial interface DaemonSetNamespaceLister {
    (slice<ж<appsv1beta2.DaemonSet>> ret, error err) List(labels.Selector selector);
    (ж<appsv1beta2.DaemonSet>, error) Get(@string name);
}

partial struct daemonSetNamespaceLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.apps.v1beta2_package.DaemonSet>> ResourceIndexer;
}

} // end v1beta2_package
