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

using context = context_package;
using certificatesv1 = global::go.k8s.io.api.certificates.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurationscertificatesv1 = global::go.k8s.io.client_go.applyconfigurations.certificates.v1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using global::go.k8s.io.client_go;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1_package {

partial interface CertificateSigningRequestsGetter {
    CertificateSigningRequestInterface CertificateSigningRequests();
}

partial interface CertificateSigningRequestInterface {
    (ж<certificatesv1.CertificateSigningRequest>, error) Create(context.Context ctx, ж<certificatesv1.CertificateSigningRequest> certificateSigningRequest, metav1.CreateOptions opts);
    (ж<certificatesv1.CertificateSigningRequest>, error) Update(context.Context ctx, ж<certificatesv1.CertificateSigningRequest> certificateSigningRequest, metav1.UpdateOptions opts);
    (ж<certificatesv1.CertificateSigningRequest>, error) UpdateStatus(context.Context ctx, ж<certificatesv1.CertificateSigningRequest> certificateSigningRequest, metav1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, metav1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, metav1.DeleteOptions opts, metav1.ListOptions listOpts);
    (ж<certificatesv1.CertificateSigningRequest>, error) Get(context.Context ctx, @string name, metav1.GetOptions opts);
    (ж<certificatesv1.CertificateSigningRequestList>, error) List(context.Context ctx, metav1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, metav1.ListOptions opts);
    (ж<certificatesv1.CertificateSigningRequest> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, metav1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<certificatesv1.CertificateSigningRequest> result, error err) Apply(context.Context ctx, ж<applyconfigurationscertificatesv1.CertificateSigningRequestApplyConfiguration> certificateSigningRequest, metav1.ApplyOptions opts);
    (ж<certificatesv1.CertificateSigningRequest> result, error err) ApplyStatus(context.Context ctx, ж<applyconfigurationscertificatesv1.CertificateSigningRequestApplyConfiguration> certificateSigningRequest, metav1.ApplyOptions opts);
    (ж<certificatesv1.CertificateSigningRequest>, error) UpdateApproval(context.Context ctx, @string certificateSigningRequestName, ж<certificatesv1.CertificateSigningRequest> certificateSigningRequest, metav1.UpdateOptions opts);
}

partial struct certificateSigningRequests {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.certificates.v1_package.CertificateSigningRequest>, ж<k8s.io.api.certificates.v1_package.CertificateSigningRequestList>, ж<k8s.io.client_go.applyconfigurations.certificates.v1_package.CertificateSigningRequestApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.certificates.v1_package.CertificateSigningRequest>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.certificates.v1_package.CertificateSigningRequestList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.certificates.v1_package.CertificateSigningRequestApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<certificateSigningRequests> newCertificateSigningRequests(ж<CertificatesV1Client> c) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<certificatesv1.CertificateSigningRequest>, gentype.objectWithMetaΔshapeDyn<ж<certificatesv1.CertificateSigningRequest>>>();
    return Ꮡ(new certificateSigningRequests(
        gentype.NewClientWithListAndApply<ж<certificatesv1.CertificateSigningRequest>, ж<certificatesv1.CertificateSigningRequestList>, ж<applyconfigurationscertificatesv1.CertificateSigningRequestApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<certificatesv1.CertificateSigningRequest>>, gentype.runtimeꓸObjectΔshapeDyn<ж<certificatesv1.CertificateSigningRequestList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationscertificatesv1.CertificateSigningRequestApplyConfiguration>>>(
            "certificatesigningrequests",
            evalᴛ1,
            scheme.ParameterCodec,
            "",
            [GoFunc("newCertificateSigningRequests.func1")] () => Ꮡ(new certificatesv1.CertificateSigningRequest()),
            [GoFunc("newCertificateSigningRequests.func2")] () => Ꮡ(new certificatesv1.CertificateSigningRequestList()),
            evalᴛ2)
    ));
}

internal static partial (ж<certificatesv1.CertificateSigningRequest> result, error err) UpdateApproval⁔(/*this*/ ref certificateSigningRequests c, context.Context ctx, @string certificateSigningRequestName, ж<certificatesv1.CertificateSigningRequest> certificateSigningRequest, metav1.UpdateOptions optsʗp) {
    ж<certificatesv1.CertificateSigningRequest> result = default;
    error err = default;
    ref var opts = ref heap(optsʗp, out var Ꮡopts);

    result = Ꮡ(new certificatesv1.CertificateSigningRequest());
    err = c.GetClient().Put().UseProtobufAsDefault().Resource("certificatesigningrequests").Name(certificateSigningRequestName).SubResource("approval").VersionedParams(new metav1.UpdateOptionsжObject(Ꮡopts), scheme.ParameterCodec).Body(certificateSigningRequest.OrTypedNil()).Do(ctx).Into(new certificatesv1.CertificateSigningRequestжObject(result));
    return (result, err);
}

} // end v1_package
