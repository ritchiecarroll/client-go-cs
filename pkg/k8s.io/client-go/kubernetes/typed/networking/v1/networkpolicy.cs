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

namespace go.k8s.io.client_go.kubernetes.typed.networking;

using context = context_package;
using networkingv1 = global::go.k8s.io.api.networking.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurationsnetworkingv1 = global::go.k8s.io.client_go.applyconfigurations.networking.v1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1_package {

partial interface NetworkPoliciesGetter {
    NetworkPolicyInterface NetworkPolicies(@string @namespace);
}

partial interface NetworkPolicyInterface {
    (ж<networkingv1.NetworkPolicy>, error) Create(context.Context ctx, ж<networkingv1.NetworkPolicy> networkPolicy, metav1.CreateOptions opts);
    (ж<networkingv1.NetworkPolicy>, error) Update(context.Context ctx, ж<networkingv1.NetworkPolicy> networkPolicy, metav1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, metav1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, metav1.DeleteOptions opts, metav1.ListOptions listOpts);
    (ж<networkingv1.NetworkPolicy>, error) Get(context.Context ctx, @string name, metav1.GetOptions opts);
    (ж<networkingv1.NetworkPolicyList>, error) List(context.Context ctx, metav1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, metav1.ListOptions opts);
    (ж<networkingv1.NetworkPolicy> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, metav1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<networkingv1.NetworkPolicy> result, error err) Apply(context.Context ctx, ж<applyconfigurationsnetworkingv1.NetworkPolicyApplyConfiguration> networkPolicy, metav1.ApplyOptions opts);
}

partial struct networkPolicies {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.networking.v1_package.NetworkPolicy>, ж<k8s.io.api.networking.v1_package.NetworkPolicyList>, ж<k8s.io.client_go.applyconfigurations.networking.v1_package.NetworkPolicyApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.networking.v1_package.NetworkPolicy>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.networking.v1_package.NetworkPolicyList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.networking.v1_package.NetworkPolicyApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<networkPolicies> newNetworkPolicies(ж<NetworkingV1Client> c, @string @namespace) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<networkingv1.NetworkPolicy>, gentype.objectWithMetaΔshapeDyn<ж<networkingv1.NetworkPolicy>>>();
    return Ꮡ(new networkPolicies(
        gentype.NewClientWithListAndApply<ж<networkingv1.NetworkPolicy>, ж<networkingv1.NetworkPolicyList>, ж<applyconfigurationsnetworkingv1.NetworkPolicyApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<networkingv1.NetworkPolicy>>, gentype.runtimeꓸObjectΔshapeDyn<ж<networkingv1.NetworkPolicyList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationsnetworkingv1.NetworkPolicyApplyConfiguration>>>(
            "networkpolicies",
            evalᴛ1,
            scheme.ParameterCodec,
            @namespace,
            [GoFunc("newNetworkPolicies.func1")] () => Ꮡ(new networkingv1.NetworkPolicy()),
            [GoFunc("newNetworkPolicies.func2")] () => Ꮡ(new networkingv1.NetworkPolicyList()),
            evalᴛ2)
    ));
}

} // end v1_package
