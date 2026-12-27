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

namespace go.k8s.io.client_go.listers.autoscaling;

using autoscalingv1 = global::go.k8s.io.api.autoscaling.v1_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using listers = global::go.k8s.io.client_go.listers_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using v1 = global::go.k8s.io.api.autoscaling.v1_package;

partial class v1_package {

partial interface HorizontalPodAutoscalerLister {
    (slice<ж<autoscalingv1.HorizontalPodAutoscaler>> ret, error err) List(labels.Selector selector);
    HorizontalPodAutoscalerNamespaceLister HorizontalPodAutoscalers(@string @namespace);
}

partial struct horizontalPodAutoscalerLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.autoscaling.v1_package.HorizontalPodAutoscaler>> ResourceIndexer;
}

public static HorizontalPodAutoscalerLister NewHorizontalPodAutoscalerLister(cache.Indexer indexer) {
    return new horizontalPodAutoscalerListerжHorizontalPodAutoscalerLister(Ꮡ(new horizontalPodAutoscalerLister(listers.New<ж<autoscalingv1.HorizontalPodAutoscaler>, listers.runtimeꓸObjectΔshapeDyn<ж<autoscalingv1.HorizontalPodAutoscaler>>>(indexer, autoscalingv1.Resource("horizontalpodautoscaler")))));
}

internal static HorizontalPodAutoscalerNamespaceLister HorizontalPodAutoscalers⁔(/*this*/ ref horizontalPodAutoscalerLister s, @string @namespace) {
    return new horizontalPodAutoscalerNamespaceLister(listers.NewNamespaced<ж<autoscalingv1.HorizontalPodAutoscaler>, listers.runtimeꓸObjectΔshapeDyn<ж<autoscalingv1.HorizontalPodAutoscaler>>>(s.ResourceIndexer, @namespace));
}

partial interface HorizontalPodAutoscalerNamespaceLister {
    (slice<ж<autoscalingv1.HorizontalPodAutoscaler>> ret, error err) List(labels.Selector selector);
    (ж<autoscalingv1.HorizontalPodAutoscaler>, error) Get(@string name);
}

partial struct horizontalPodAutoscalerNamespaceLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.autoscaling.v1_package.HorizontalPodAutoscaler>> ResourceIndexer;
}

} // end v1_package
