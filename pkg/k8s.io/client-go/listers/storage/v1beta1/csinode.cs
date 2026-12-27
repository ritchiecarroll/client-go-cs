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

namespace go.k8s.io.client_go.listers.storage;

using storagev1beta1 = global::go.k8s.io.api.storage.v1beta1_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using listers = global::go.k8s.io.client_go.listers_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using v1beta1 = global::go.k8s.io.api.storage.v1beta1_package;

partial class v1beta1_package {

partial interface CSINodeLister {
    (slice<ж<storagev1beta1.CSINode>> ret, error err) List(labels.Selector selector);
    (ж<storagev1beta1.CSINode>, error) Get(@string name);
}

partial struct cSINodeLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.storage.v1beta1_package.CSINode>> ResourceIndexer;
}

public static CSINodeLister NewCSINodeLister(cache.Indexer indexer) {
    return new cSINodeListerжCSINodeLister(Ꮡ(new cSINodeLister(listers.New<ж<storagev1beta1.CSINode>, listers.runtimeꓸObjectΔshapeDyn<ж<storagev1beta1.CSINode>>>(indexer, storagev1beta1.Resource("csinode")))));
}

} // end v1beta1_package
