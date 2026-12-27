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

partial interface CSIDriverLister {
    (slice<ж<storagev1beta1.CSIDriver>> ret, error err) List(labels.Selector selector);
    (ж<storagev1beta1.CSIDriver>, error) Get(@string name);
}

partial struct cSIDriverLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.storage.v1beta1_package.CSIDriver>> ResourceIndexer;
}

public static CSIDriverLister NewCSIDriverLister(cache.Indexer indexer) {
    return new cSIDriverListerжCSIDriverLister(Ꮡ(new cSIDriverLister(listers.New<ж<storagev1beta1.CSIDriver>, listers.runtimeꓸObjectΔshapeDyn<ж<storagev1beta1.CSIDriver>>>(indexer, storagev1beta1.Resource("csidriver")))));
}

} // end v1beta1_package
