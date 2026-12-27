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

namespace go.k8s.io.client_go.kubernetes.typed.certificates.v1beta1;

using v1beta1 = global::go.k8s.io.client_go.kubernetes.typed.certificates.v1beta1_package;
using rest = global::go.k8s.io.client_go.rest_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct FakeCertificatesV1beta1 {
    /*embed*/ public ж<global::go.k8s.io.client_go.testing_package.Fake> Fake;
}

internal static v1beta1.CertificateSigningRequestInterface CertificateSigningRequests⁔(/*this*/ ж<FakeCertificatesV1beta1> Ꮡc) {
    return newFakeCertificateSigningRequests(Ꮡc);
}

internal static v1beta1.ClusterTrustBundleInterface ClusterTrustBundles⁔(/*this*/ ж<FakeCertificatesV1beta1> Ꮡc) {
    return newFakeClusterTrustBundles(Ꮡc);
}

internal static v1beta1.PodCertificateRequestInterface PodCertificateRequests⁔(/*this*/ ж<FakeCertificatesV1beta1> Ꮡc, @string @namespace) {
    return newFakePodCertificateRequests(Ꮡc, @namespace);
}

internal static rest.Interface RESTClient⁔(/*this*/ ref FakeCertificatesV1beta1 c) {
    ж<rest.RESTClient> ret = default;
    return new rest.RESTClientжInterface(ret);
}

} // end fake_package
