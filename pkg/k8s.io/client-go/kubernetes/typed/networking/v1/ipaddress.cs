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

partial interface IPAddressesGetter {
    IPAddressInterface IPAddresses();
}

partial interface IPAddressInterface {
    (ж<networkingv1.IPAddress>, error) Create(context.Context ctx, ж<networkingv1.IPAddress> iPAddress, metav1.CreateOptions opts);
    (ж<networkingv1.IPAddress>, error) Update(context.Context ctx, ж<networkingv1.IPAddress> iPAddress, metav1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, metav1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, metav1.DeleteOptions opts, metav1.ListOptions listOpts);
    (ж<networkingv1.IPAddress>, error) Get(context.Context ctx, @string name, metav1.GetOptions opts);
    (ж<networkingv1.IPAddressList>, error) List(context.Context ctx, metav1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, metav1.ListOptions opts);
    (ж<networkingv1.IPAddress> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, metav1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<networkingv1.IPAddress> result, error err) Apply(context.Context ctx, ж<applyconfigurationsnetworkingv1.IPAddressApplyConfiguration> iPAddress, metav1.ApplyOptions opts);
}

partial struct iPAddresses {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.networking.v1_package.IPAddress>, ж<k8s.io.api.networking.v1_package.IPAddressList>, ж<k8s.io.client_go.applyconfigurations.networking.v1_package.IPAddressApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.networking.v1_package.IPAddress>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.networking.v1_package.IPAddressList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.networking.v1_package.IPAddressApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<iPAddresses> newIPAddresses(ж<NetworkingV1Client> c) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<networkingv1.IPAddress>, gentype.objectWithMetaΔshapeDyn<ж<networkingv1.IPAddress>>>();
    return Ꮡ(new iPAddresses(
        gentype.NewClientWithListAndApply<ж<networkingv1.IPAddress>, ж<networkingv1.IPAddressList>, ж<applyconfigurationsnetworkingv1.IPAddressApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<networkingv1.IPAddress>>, gentype.runtimeꓸObjectΔshapeDyn<ж<networkingv1.IPAddressList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationsnetworkingv1.IPAddressApplyConfiguration>>>(
            "ipaddresses",
            evalᴛ1,
            scheme.ParameterCodec,
            "",
            [GoFunc("newIPAddresses.func1")] () => Ꮡ(new networkingv1.IPAddress()),
            [GoFunc("newIPAddresses.func2")] () => Ꮡ(new networkingv1.IPAddressList()),
            evalᴛ2)
    ));
}

} // end v1_package
