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

namespace go.k8s.io.client_go.kubernetes.typed.certificates;

using http = net.http_package;
using certificatesv1beta1 = global::go.k8s.io.api.certificates.v1beta1_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using serializer = global::go.k8s.io.apimachinery.pkg.runtime.serializer_package;

partial class v1beta1_package {

partial interface CertificatesV1beta1Interface :
    CertificateSigningRequestsGetter,
    ClusterTrustBundlesGetter,
    PodCertificateRequestsGetter
{
    rest.Interface RESTClient();
}

partial struct CertificatesV1beta1Client {
    internal rest.Interface restClient;
}

internal static CertificateSigningRequestInterface CertificateSigningRequests⁔(/*this*/ ж<CertificatesV1beta1Client> Ꮡc) {
    return new certificateSigningRequestsжCertificateSigningRequestInterface(newCertificateSigningRequests(Ꮡc));
}

internal static ClusterTrustBundleInterface ClusterTrustBundles⁔(/*this*/ ж<CertificatesV1beta1Client> Ꮡc) {
    return new clusterTrustBundlesжClusterTrustBundleInterface(newClusterTrustBundles(Ꮡc));
}

internal static PodCertificateRequestInterface PodCertificateRequests⁔(/*this*/ ж<CertificatesV1beta1Client> Ꮡc, @string @namespace) {
    return new podCertificateRequestsжPodCertificateRequestInterface(newPodCertificateRequests(Ꮡc, @namespace));
}

public static (ж<CertificatesV1beta1Client>, error) NewForConfig(ж<rest.Config> Ꮡc) {
    ref var c = ref Ꮡc.DerefOrNull();

    ref var config = ref heap<rest.Config>(c, out var Ꮡconfig);
    setConfigDefaults(ref config);
    var (httpClient, err) = rest.HTTPClientFor(Ꮡconfig);
    if (err != nil) {
        return (default, err);
    }
    return NewForConfigAndClient(Ꮡconfig, httpClient);
}

public static (ж<CertificatesV1beta1Client>, error) NewForConfigAndClient(ж<rest.Config> Ꮡc, ж<http.Client> h) {
    ref var c = ref Ꮡc.DerefOrNull();

    ref var config = ref heap<rest.Config>(c, out var Ꮡconfig);
    setConfigDefaults(ref config);
    var (client, err) = rest.RESTClientForConfigAndClient(Ꮡconfig, h);
    if (err != nil) {
        return (default, err);
    }
    return (Ꮡ(new CertificatesV1beta1Client(new rest.RESTClientжInterface(client))), default);
}

public static ж<CertificatesV1beta1Client> NewForConfigOrDie(ж<rest.Config> c) {
    var (client, err) = NewForConfig(c);
    if (err != nil) {
        throw panic(err);
    }
    return client;
}

public static ж<CertificatesV1beta1Client> New(rest.Interface c) {
    return Ꮡ(new CertificatesV1beta1Client(c));
}

internal static void setConfigDefaults(ref rest.Config config) {
    ref var gv = ref heap<k8s.io.apimachinery.pkg.runtime.schema_package.GroupVersion>(certificatesv1beta1.SchemeGroupVersion, out var Ꮡgv);
    config.GroupVersion = Ꮡgv;
    config.APIPath = "/apis";
    config.NegotiatedSerializer = rest.CodecFactoryForGeneratedClient(scheme.Scheme, scheme.Codecs).WithoutConversion();

    if (config.UserAgent == ""u8) {
        config.UserAgent = rest.DefaultKubernetesUserAgent();
    }
}

internal static rest.Interface RESTClient⁔(/*this*/ ж<CertificatesV1beta1Client> Ꮡc) {
    ref var c = ref Ꮡc.DerefOrNull();

    if (Ꮡc == nil) {
        return default;
    }
    return c.restClient;
}

} // end v1beta1_package
