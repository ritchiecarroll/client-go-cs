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

using coordinationv1beta1 = global::go.k8s.io.api.coordination.v1beta1_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using listers = global::go.k8s.io.client_go.listers_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using v1beta1 = global::go.k8s.io.api.coordination.v1beta1_package;

partial class v1beta1_package {

partial interface LeaseLister {
    (slice<ж<coordinationv1beta1.Lease>> ret, error err) List(labels.Selector selector);
    LeaseNamespaceLister Leases(@string @namespace);
}

partial struct leaseLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.coordination.v1beta1_package.Lease>> ResourceIndexer;
}

public static LeaseLister NewLeaseLister(cache.Indexer indexer) {
    return new leaseListerжLeaseLister(Ꮡ(new leaseLister(listers.New<ж<coordinationv1beta1.Lease>, listers.runtimeꓸObjectΔshapeDyn<ж<coordinationv1beta1.Lease>>>(indexer, coordinationv1beta1.Resource("lease")))));
}

internal static LeaseNamespaceLister Leases⁔(/*this*/ ref leaseLister s, @string @namespace) {
    return new leaseNamespaceLister(listers.NewNamespaced<ж<coordinationv1beta1.Lease>, listers.runtimeꓸObjectΔshapeDyn<ж<coordinationv1beta1.Lease>>>(s.ResourceIndexer, @namespace));
}

partial interface LeaseNamespaceLister {
    (slice<ж<coordinationv1beta1.Lease>> ret, error err) List(labels.Selector selector);
    (ж<coordinationv1beta1.Lease>, error) Get(@string name);
}

partial struct leaseNamespaceLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.coordination.v1beta1_package.Lease>> ResourceIndexer;
}

} // end v1beta1_package
