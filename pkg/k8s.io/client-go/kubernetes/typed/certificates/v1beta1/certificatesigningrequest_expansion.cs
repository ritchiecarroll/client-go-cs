/*
Copyright 2017 The Kubernetes Authors.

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

using context = context_package;
using certificates = global::go.k8s.io.api.certificates.v1beta1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using global::go.k8s.io.client_go;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using v1beta1 = global::go.k8s.io.api.certificates.v1beta1_package;

partial class v1beta1_package {

partial interface CertificateSigningRequestExpansion {
    (ж<certificates.CertificateSigningRequest> result, error err) UpdateApproval(context.Context ctx, ж<certificates.CertificateSigningRequest> certificateSigningRequest, metav1.UpdateOptions opts);
}

internal static partial (ж<certificates.CertificateSigningRequest> result, error err) UpdateApproval⁔(/*this*/ ref certificateSigningRequests c, context.Context ctx, ж<certificates.CertificateSigningRequest> ᏑcertificateSigningRequest, metav1.UpdateOptions optsʗp) {
    ж<certificates.CertificateSigningRequest> result = default;
    error err = default;
    ref var certificateSigningRequest = ref ᏑcertificateSigningRequest.DerefOrNull();
    ref var opts = ref heap(optsʗp, out var Ꮡopts);

    result = Ꮡ(new certificates.CertificateSigningRequest());
    err = c.GetClient().Put().Resource("certificatesigningrequests").Name(certificateSigningRequest.Name).VersionedParams(new metav1.UpdateOptionsжObject(Ꮡopts), scheme.ParameterCodec).Body(ᏑcertificateSigningRequest.OrTypedNil()).SubResource("approval").Do(ctx).Into(new certificates.CertificateSigningRequestжObject(result));
    return (result, err);
}

} // end v1beta1_package
