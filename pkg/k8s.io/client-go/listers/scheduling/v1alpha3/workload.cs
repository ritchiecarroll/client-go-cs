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

partial interface WorkloadLister {
    (slice<ж<schedulingv1alpha3.Workload>> ret, error err) List(labels.Selector selector);
    WorkloadNamespaceLister Workloads(@string @namespace);
}

partial struct workloadLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.scheduling.v1alpha3_package.Workload>> ResourceIndexer;
}

public static WorkloadLister NewWorkloadLister(cache.Indexer indexer) {
    return new workloadListerжWorkloadLister(Ꮡ(new workloadLister(listers.New<ж<schedulingv1alpha3.Workload>, listers.runtimeꓸObjectΔshapeDyn<ж<schedulingv1alpha3.Workload>>>(indexer, schedulingv1alpha3.Resource("workload")))));
}

internal static WorkloadNamespaceLister Workloads⁔(/*this*/ ref workloadLister s, @string @namespace) {
    return new workloadNamespaceLister(listers.NewNamespaced<ж<schedulingv1alpha3.Workload>, listers.runtimeꓸObjectΔshapeDyn<ж<schedulingv1alpha3.Workload>>>(s.ResourceIndexer, @namespace));
}

partial interface WorkloadNamespaceLister {
    (slice<ж<schedulingv1alpha3.Workload>> ret, error err) List(labels.Selector selector);
    (ж<schedulingv1alpha3.Workload>, error) Get(@string name);
}

partial struct workloadNamespaceLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.scheduling.v1alpha3_package.Workload>> ResourceIndexer;
}

} // end v1alpha3_package
