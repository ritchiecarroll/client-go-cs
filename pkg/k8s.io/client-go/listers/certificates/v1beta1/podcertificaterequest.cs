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

namespace go.k8s.io.client_go.listers.certificates;

using certificatesv1beta1 = global::go.k8s.io.api.certificates.v1beta1_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using listers = global::go.k8s.io.client_go.listers_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using v1beta1 = global::go.k8s.io.api.certificates.v1beta1_package;

partial class v1beta1_package {

partial interface PodCertificateRequestLister {
    (slice<ж<certificatesv1beta1.PodCertificateRequest>> ret, error err) List(labels.Selector selector);
    PodCertificateRequestNamespaceLister PodCertificateRequests(@string @namespace);
}

partial struct podCertificateRequestLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.certificates.v1beta1_package.PodCertificateRequest>> ResourceIndexer;
}

public static PodCertificateRequestLister NewPodCertificateRequestLister(cache.Indexer indexer) {
    return new podCertificateRequestListerжPodCertificateRequestLister(Ꮡ(new podCertificateRequestLister(listers.New<ж<certificatesv1beta1.PodCertificateRequest>, listers.runtimeꓸObjectΔshapeDyn<ж<certificatesv1beta1.PodCertificateRequest>>>(indexer, certificatesv1beta1.Resource("podcertificaterequest")))));
}

internal static PodCertificateRequestNamespaceLister PodCertificateRequests⁔(/*this*/ ref podCertificateRequestLister s, @string @namespace) {
    return new podCertificateRequestNamespaceLister(listers.NewNamespaced<ж<certificatesv1beta1.PodCertificateRequest>, listers.runtimeꓸObjectΔshapeDyn<ж<certificatesv1beta1.PodCertificateRequest>>>(s.ResourceIndexer, @namespace));
}

partial interface PodCertificateRequestNamespaceLister {
    (slice<ж<certificatesv1beta1.PodCertificateRequest>> ret, error err) List(labels.Selector selector);
    (ж<certificatesv1beta1.PodCertificateRequest>, error) Get(@string name);
}

partial struct podCertificateRequestNamespaceLister {
    /*embed*/ public global::go.k8s.io.client_go.listers_package.ResourceIndexer<ж<k8s.io.api.certificates.v1beta1_package.PodCertificateRequest>> ResourceIndexer;
}

} // end v1beta1_package
