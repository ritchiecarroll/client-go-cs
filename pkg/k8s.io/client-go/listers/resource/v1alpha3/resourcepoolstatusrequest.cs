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

using resourcev1alpha3 = global::go.k8s.io.api.resource.v1alpha3_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using listers = global::go.k8s.io.client_go.listers_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using v1alpha3 = global::go.k8s.io.api.resource.v1alpha3_package;

partial class v1alpha3_package {

partial interface ResourcePoolStatusRequestLister {
    (slice<ж<resourcev1alpha3.ResourcePoolStatusRequest>> ret, error err) List(labels.Selector selector);
    (ж<resourcev1alpha3.ResourcePoolStatusRequest>, error) Get(@string name);
}

partial struct resourcePoolStatusRequestLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.resource.v1alpha3_package.ResourcePoolStatusRequest>> ResourceIndexer;
}

public static ResourcePoolStatusRequestLister NewResourcePoolStatusRequestLister(cache.Indexer indexer) {
    return new resourcePoolStatusRequestListerжResourcePoolStatusRequestLister(Ꮡ(new resourcePoolStatusRequestLister(listers.New<ж<resourcev1alpha3.ResourcePoolStatusRequest>, listers.runtimeꓸObjectΔshapeDyn<ж<resourcev1alpha3.ResourcePoolStatusRequest>>>(indexer, resourcev1alpha3.Resource("resourcepoolstatusrequest")))));
}

} // end v1alpha3_package
