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

namespace go.k8s.io.client_go.listers.discovery;

using discoveryv1beta1 = global::go.k8s.io.api.discovery.v1beta1_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using listers = global::go.k8s.io.client_go.listers_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using v1beta1 = global::go.k8s.io.api.discovery.v1beta1_package;

partial class v1beta1_package {

partial interface EndpointSliceLister {
    (slice<ж<discoveryv1beta1.EndpointSlice>> ret, error err) List(labels.Selector selector);
    EndpointSliceNamespaceLister EndpointSlices(@string @namespace);
}

partial struct endpointSliceLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.discovery.v1beta1_package.EndpointSlice>> ResourceIndexer;
}

public static EndpointSliceLister NewEndpointSliceLister(cache.Indexer indexer) {
    return new endpointSliceListerжEndpointSliceLister(Ꮡ(new endpointSliceLister(listers.New<ж<discoveryv1beta1.EndpointSlice>, listers.runtimeꓸObjectΔshapeDyn<ж<discoveryv1beta1.EndpointSlice>>>(indexer, discoveryv1beta1.Resource("endpointslice")))));
}

internal static EndpointSliceNamespaceLister EndpointSlices⁔(/*this*/ ref endpointSliceLister s, @string @namespace) {
    return new endpointSliceNamespaceLister(listers.NewNamespaced<ж<discoveryv1beta1.EndpointSlice>, listers.runtimeꓸObjectΔshapeDyn<ж<discoveryv1beta1.EndpointSlice>>>(s.ResourceIndexer, @namespace));
}

partial interface EndpointSliceNamespaceLister {
    (slice<ж<discoveryv1beta1.EndpointSlice>> ret, error err) List(labels.Selector selector);
    (ж<discoveryv1beta1.EndpointSlice>, error) Get(@string name);
}

partial struct endpointSliceNamespaceLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.discovery.v1beta1_package.EndpointSlice>> ResourceIndexer;
}

} // end v1beta1_package
