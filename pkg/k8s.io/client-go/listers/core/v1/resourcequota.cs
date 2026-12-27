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

partial interface ResourceQuotaLister {
    (slice<ж<corev1.ResourceQuota>> ret, error err) List(labels.Selector selector);
    ResourceQuotaNamespaceLister ResourceQuotas(@string @namespace);
}

partial struct resourceQuotaLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.core.v1_package.ResourceQuota>> ResourceIndexer;
}

public static ResourceQuotaLister NewResourceQuotaLister(cache.Indexer indexer) {
    return new resourceQuotaListerжResourceQuotaLister(Ꮡ(new resourceQuotaLister(listers.New<ж<corev1.ResourceQuota>, listers.runtimeꓸObjectΔshapeDyn<ж<corev1.ResourceQuota>>>(indexer, corev1.Resource("resourcequota")))));
}

internal static ResourceQuotaNamespaceLister ResourceQuotas⁔(/*this*/ ref resourceQuotaLister s, @string @namespace) {
    return new resourceQuotaNamespaceLister(listers.NewNamespaced<ж<corev1.ResourceQuota>, listers.runtimeꓸObjectΔshapeDyn<ж<corev1.ResourceQuota>>>(s.ResourceIndexer, @namespace));
}

partial interface ResourceQuotaNamespaceLister {
    (slice<ж<corev1.ResourceQuota>> ret, error err) List(labels.Selector selector);
    (ж<corev1.ResourceQuota>, error) Get(@string name);
}

partial struct resourceQuotaNamespaceLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.core.v1_package.ResourceQuota>> ResourceIndexer;
}

} // end v1_package
