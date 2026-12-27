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

namespace go.k8s.io.client_go.listers.coordination;

using coordinationv1alpha2 = global::go.k8s.io.api.coordination.v1alpha2_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using listers = global::go.k8s.io.client_go.listers_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using v1alpha2 = global::go.k8s.io.api.coordination.v1alpha2_package;

partial class v1alpha2_package {

partial interface LeaseCandidateLister {
    (slice<ж<coordinationv1alpha2.LeaseCandidate>> ret, error err) List(labels.Selector selector);
    LeaseCandidateNamespaceLister LeaseCandidates(@string @namespace);
}

partial struct leaseCandidateLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.coordination.v1alpha2_package.LeaseCandidate>> ResourceIndexer;
}

public static LeaseCandidateLister NewLeaseCandidateLister(cache.Indexer indexer) {
    return new leaseCandidateListerжLeaseCandidateLister(Ꮡ(new leaseCandidateLister(listers.New<ж<coordinationv1alpha2.LeaseCandidate>, listers.runtimeꓸObjectΔshapeDyn<ж<coordinationv1alpha2.LeaseCandidate>>>(indexer, coordinationv1alpha2.Resource("leasecandidate")))));
}

internal static LeaseCandidateNamespaceLister LeaseCandidates⁔(/*this*/ ref leaseCandidateLister s, @string @namespace) {
    return new leaseCandidateNamespaceLister(listers.NewNamespaced<ж<coordinationv1alpha2.LeaseCandidate>, listers.runtimeꓸObjectΔshapeDyn<ж<coordinationv1alpha2.LeaseCandidate>>>(s.ResourceIndexer, @namespace));
}

partial interface LeaseCandidateNamespaceLister {
    (slice<ж<coordinationv1alpha2.LeaseCandidate>> ret, error err) List(labels.Selector selector);
    (ж<coordinationv1alpha2.LeaseCandidate>, error) Get(@string name);
}

partial struct leaseCandidateNamespaceLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.coordination.v1alpha2_package.LeaseCandidate>> ResourceIndexer;
}

} // end v1alpha2_package
