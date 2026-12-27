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

partial interface CompositePodGroupLister {
    (slice<ж<schedulingv1alpha3.CompositePodGroup>> ret, error err) List(labels.Selector selector);
    CompositePodGroupNamespaceLister CompositePodGroups(@string @namespace);
}

partial struct compositePodGroupLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.scheduling.v1alpha3_package.CompositePodGroup>> ResourceIndexer;
}

public static CompositePodGroupLister NewCompositePodGroupLister(cache.Indexer indexer) {
    return new compositePodGroupListerжCompositePodGroupLister(Ꮡ(new compositePodGroupLister(listers.New<ж<schedulingv1alpha3.CompositePodGroup>, listers.runtimeꓸObjectΔshapeDyn<ж<schedulingv1alpha3.CompositePodGroup>>>(indexer, schedulingv1alpha3.Resource("compositepodgroup")))));
}

internal static CompositePodGroupNamespaceLister CompositePodGroups⁔(/*this*/ ref compositePodGroupLister s, @string @namespace) {
    return new compositePodGroupNamespaceLister(listers.NewNamespaced<ж<schedulingv1alpha3.CompositePodGroup>, listers.runtimeꓸObjectΔshapeDyn<ж<schedulingv1alpha3.CompositePodGroup>>>(s.ResourceIndexer, @namespace));
}

partial interface CompositePodGroupNamespaceLister {
    (slice<ж<schedulingv1alpha3.CompositePodGroup>> ret, error err) List(labels.Selector selector);
    (ж<schedulingv1alpha3.CompositePodGroup>, error) Get(@string name);
}

partial struct compositePodGroupNamespaceLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.scheduling.v1alpha3_package.CompositePodGroup>> ResourceIndexer;
}

} // end v1alpha3_package
