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

partial interface StatefulSetLister :
    StatefulSetListerExpansion
{
    (slice<ж<appsv1beta2.StatefulSet>> ret, error err) List(labels.Selector selector);
    StatefulSetNamespaceLister StatefulSets(@string @namespace);
}

partial struct statefulSetLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.apps.v1beta2_package.StatefulSet>> ResourceIndexer;
}

public static StatefulSetLister NewStatefulSetLister(cache.Indexer indexer) {
    return new statefulSetListerжStatefulSetLister(Ꮡ(new statefulSetLister(listers.New<ж<appsv1beta2.StatefulSet>, listers.runtimeꓸObjectΔshapeDyn<ж<appsv1beta2.StatefulSet>>>(indexer, appsv1beta2.Resource("statefulset")))));
}

internal static StatefulSetNamespaceLister StatefulSets⁔(/*this*/ ref statefulSetLister s, @string @namespace) {
    return new statefulSetNamespaceLister(listers.NewNamespaced<ж<appsv1beta2.StatefulSet>, listers.runtimeꓸObjectΔshapeDyn<ж<appsv1beta2.StatefulSet>>>(s.ResourceIndexer, @namespace));
}

partial interface StatefulSetNamespaceLister {
    (slice<ж<appsv1beta2.StatefulSet>> ret, error err) List(labels.Selector selector);
    (ж<appsv1beta2.StatefulSet>, error) Get(@string name);
}

partial struct statefulSetNamespaceLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.apps.v1beta2_package.StatefulSet>> ResourceIndexer;
}

} // end v1beta2_package
