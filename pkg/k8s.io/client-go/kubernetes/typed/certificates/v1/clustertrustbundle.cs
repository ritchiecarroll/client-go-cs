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
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1_package {

partial interface ClusterTrustBundlesGetter {
    ClusterTrustBundleInterface ClusterTrustBundles();
}

partial interface ClusterTrustBundleInterface {
    (ж<certificatesv1.ClusterTrustBundle>, error) Create(context.Context ctx, ж<certificatesv1.ClusterTrustBundle> clusterTrustBundle, metav1.CreateOptions opts);
    (ж<certificatesv1.ClusterTrustBundle>, error) Update(context.Context ctx, ж<certificatesv1.ClusterTrustBundle> clusterTrustBundle, metav1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, metav1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, metav1.DeleteOptions opts, metav1.ListOptions listOpts);
    (ж<certificatesv1.ClusterTrustBundle>, error) Get(context.Context ctx, @string name, metav1.GetOptions opts);
    (ж<certificatesv1.ClusterTrustBundleList>, error) List(context.Context ctx, metav1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, metav1.ListOptions opts);
    (ж<certificatesv1.ClusterTrustBundle> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, metav1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<certificatesv1.ClusterTrustBundle> result, error err) Apply(context.Context ctx, ж<applyconfigurationscertificatesv1.ClusterTrustBundleApplyConfiguration> clusterTrustBundle, metav1.ApplyOptions opts);
}

partial struct clusterTrustBundles {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.certificates.v1_package.ClusterTrustBundle>, ж<k8s.io.api.certificates.v1_package.ClusterTrustBundleList>, ж<k8s.io.client_go.applyconfigurations.certificates.v1_package.ClusterTrustBundleApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.certificates.v1_package.ClusterTrustBundle>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.certificates.v1_package.ClusterTrustBundleList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.certificates.v1_package.ClusterTrustBundleApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<clusterTrustBundles> newClusterTrustBundles(ж<CertificatesV1Client> c) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<certificatesv1.ClusterTrustBundle>, gentype.objectWithMetaΔshapeDyn<ж<certificatesv1.ClusterTrustBundle>>>();
    return Ꮡ(new clusterTrustBundles(
        gentype.NewClientWithListAndApply<ж<certificatesv1.ClusterTrustBundle>, ж<certificatesv1.ClusterTrustBundleList>, ж<applyconfigurationscertificatesv1.ClusterTrustBundleApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<certificatesv1.ClusterTrustBundle>>, gentype.runtimeꓸObjectΔshapeDyn<ж<certificatesv1.ClusterTrustBundleList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationscertificatesv1.ClusterTrustBundleApplyConfiguration>>>(
            "clustertrustbundles",
            evalᴛ1,
            scheme.ParameterCodec,
            "",
            [GoFunc("newClusterTrustBundles.func1")] () => Ꮡ(new certificatesv1.ClusterTrustBundle()),
            [GoFunc("newClusterTrustBundles.func2")] () => Ꮡ(new certificatesv1.ClusterTrustBundleList()),
            evalᴛ2)
    ));
}

} // end v1_package
