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

namespace go.k8s.io.client_go.listers.resource;

using resourcev1beta1 = global::go.k8s.io.api.resource.v1beta1_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using listers = global::go.k8s.io.client_go.listers_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using v1beta1 = global::go.k8s.io.api.resource.v1beta1_package;

partial class v1beta1_package {

partial interface ResourceClaimLister {
    (slice<ж<resourcev1beta1.ResourceClaim>> ret, error err) List(labels.Selector selector);
    ResourceClaimNamespaceLister ResourceClaims(@string @namespace);
}

partial struct resourceClaimLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.resource.v1beta1_package.ResourceClaim>> ResourceIndexer;
}

public static ResourceClaimLister NewResourceClaimLister(cache.Indexer indexer) {
    return new resourceClaimListerжResourceClaimLister(Ꮡ(new resourceClaimLister(listers.New<ж<resourcev1beta1.ResourceClaim>, listers.runtimeꓸObjectΔshapeDyn<ж<resourcev1beta1.ResourceClaim>>>(indexer, resourcev1beta1.Resource("resourceclaim")))));
}

internal static ResourceClaimNamespaceLister ResourceClaims⁔(/*this*/ ref resourceClaimLister s, @string @namespace) {
    return new resourceClaimNamespaceLister(listers.NewNamespaced<ж<resourcev1beta1.ResourceClaim>, listers.runtimeꓸObjectΔshapeDyn<ж<resourcev1beta1.ResourceClaim>>>(s.ResourceIndexer, @namespace));
}

partial interface ResourceClaimNamespaceLister {
    (slice<ж<resourcev1beta1.ResourceClaim>> ret, error err) List(labels.Selector selector);
    (ж<resourcev1beta1.ResourceClaim>, error) Get(@string name);
}

partial struct resourceClaimNamespaceLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.resource.v1beta1_package.ResourceClaim>> ResourceIndexer;
}

} // end v1beta1_package
