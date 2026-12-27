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

namespace go.k8s.io.client_go.listers.scheduling;

using schedulingv1alpha3 = global::go.k8s.io.api.scheduling.v1alpha3_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using listers = global::go.k8s.io.client_go.listers_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using v1alpha3 = global::go.k8s.io.api.scheduling.v1alpha3_package;

partial class v1alpha3_package {

partial interface PodGroupLister {
    (slice<ж<schedulingv1alpha3.PodGroup>> ret, error err) List(labels.Selector selector);
    PodGroupNamespaceLister PodGroups(@string @namespace);
}

partial struct podGroupLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.scheduling.v1alpha3_package.PodGroup>> ResourceIndexer;
}

public static PodGroupLister NewPodGroupLister(cache.Indexer indexer) {
    return new podGroupListerжPodGroupLister(Ꮡ(new podGroupLister(listers.New<ж<schedulingv1alpha3.PodGroup>, listers.runtimeꓸObjectΔshapeDyn<ж<schedulingv1alpha3.PodGroup>>>(indexer, schedulingv1alpha3.Resource("podgroup")))));
}

internal static PodGroupNamespaceLister PodGroups⁔(/*this*/ ref podGroupLister s, @string @namespace) {
    return new podGroupNamespaceLister(listers.NewNamespaced<ж<schedulingv1alpha3.PodGroup>, listers.runtimeꓸObjectΔshapeDyn<ж<schedulingv1alpha3.PodGroup>>>(s.ResourceIndexer, @namespace));
}

partial interface PodGroupNamespaceLister {
    (slice<ж<schedulingv1alpha3.PodGroup>> ret, error err) List(labels.Selector selector);
    (ж<schedulingv1alpha3.PodGroup>, error) Get(@string name);
}

partial struct podGroupNamespaceLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.scheduling.v1alpha3_package.PodGroup>> ResourceIndexer;
}

} // end v1alpha3_package
