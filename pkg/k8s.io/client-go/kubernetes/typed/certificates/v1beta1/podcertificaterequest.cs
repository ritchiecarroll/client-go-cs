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
using certificatesv1beta1 = global::go.k8s.io.api.certificates.v1beta1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurationscertificatesv1beta1 = global::go.k8s.io.client_go.applyconfigurations.certificates.v1beta1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1beta1_package {

partial interface PodCertificateRequestsGetter {
    PodCertificateRequestInterface PodCertificateRequests(@string @namespace);
}

partial interface PodCertificateRequestInterface {
    (ж<certificatesv1beta1.PodCertificateRequest>, error) Create(context.Context ctx, ж<certificatesv1beta1.PodCertificateRequest> podCertificateRequest, v1.CreateOptions opts);
    (ж<certificatesv1beta1.PodCertificateRequest>, error) Update(context.Context ctx, ж<certificatesv1beta1.PodCertificateRequest> podCertificateRequest, v1.UpdateOptions opts);
    (ж<certificatesv1beta1.PodCertificateRequest>, error) UpdateStatus(context.Context ctx, ж<certificatesv1beta1.PodCertificateRequest> podCertificateRequest, v1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, v1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, v1.DeleteOptions opts, v1.ListOptions listOpts);
    (ж<certificatesv1beta1.PodCertificateRequest>, error) Get(context.Context ctx, @string name, v1.GetOptions opts);
    (ж<certificatesv1beta1.PodCertificateRequestList>, error) List(context.Context ctx, v1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, v1.ListOptions opts);
    (ж<certificatesv1beta1.PodCertificateRequest> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, v1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<certificatesv1beta1.PodCertificateRequest> result, error err) Apply(context.Context ctx, ж<applyconfigurationscertificatesv1beta1.PodCertificateRequestApplyConfiguration> podCertificateRequest, v1.ApplyOptions opts);
    (ж<certificatesv1beta1.PodCertificateRequest> result, error err) ApplyStatus(context.Context ctx, ж<applyconfigurationscertificatesv1beta1.PodCertificateRequestApplyConfiguration> podCertificateRequest, v1.ApplyOptions opts);
}

partial struct podCertificateRequests {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.certificates.v1beta1_package.PodCertificateRequest>, ж<k8s.io.api.certificates.v1beta1_package.PodCertificateRequestList>, ж<k8s.io.client_go.applyconfigurations.certificates.v1beta1_package.PodCertificateRequestApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.certificates.v1beta1_package.PodCertificateRequest>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.certificates.v1beta1_package.PodCertificateRequestList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.certificates.v1beta1_package.PodCertificateRequestApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<podCertificateRequests> newPodCertificateRequests(ж<CertificatesV1beta1Client> c, @string @namespace) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<certificatesv1beta1.PodCertificateRequest>, gentype.objectWithMetaΔshapeDyn<ж<certificatesv1beta1.PodCertificateRequest>>>();
    return Ꮡ(new podCertificateRequests(
        gentype.NewClientWithListAndApply<ж<certificatesv1beta1.PodCertificateRequest>, ж<certificatesv1beta1.PodCertificateRequestList>, ж<applyconfigurationscertificatesv1beta1.PodCertificateRequestApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<certificatesv1beta1.PodCertificateRequest>>, gentype.runtimeꓸObjectΔshapeDyn<ж<certificatesv1beta1.PodCertificateRequestList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationscertificatesv1beta1.PodCertificateRequestApplyConfiguration>>>(
            "podcertificaterequests",
            evalᴛ1,
            scheme.ParameterCodec,
            @namespace,
            [GoFunc("newPodCertificateRequests.func1")] () => Ꮡ(new certificatesv1beta1.PodCertificateRequest()),
            [GoFunc("newPodCertificateRequests.func2")] () => Ꮡ(new certificatesv1beta1.PodCertificateRequestList()),
            evalᴛ2)
    ));
}

} // end v1beta1_package
