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
using networkingv1beta1 = global::go.k8s.io.api.networking.v1beta1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurationsnetworkingv1beta1 = global::go.k8s.io.client_go.applyconfigurations.networking.v1beta1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1beta1_package {

partial interface IngressesGetter {
    IngressInterface Ingresses(@string @namespace);
}

partial interface IngressInterface {
    (ж<networkingv1beta1.Ingress>, error) Create(context.Context ctx, ж<networkingv1beta1.Ingress> ingress, v1.CreateOptions opts);
    (ж<networkingv1beta1.Ingress>, error) Update(context.Context ctx, ж<networkingv1beta1.Ingress> ingress, v1.UpdateOptions opts);
    (ж<networkingv1beta1.Ingress>, error) UpdateStatus(context.Context ctx, ж<networkingv1beta1.Ingress> ingress, v1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, v1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, v1.DeleteOptions opts, v1.ListOptions listOpts);
    (ж<networkingv1beta1.Ingress>, error) Get(context.Context ctx, @string name, v1.GetOptions opts);
    (ж<networkingv1beta1.IngressList>, error) List(context.Context ctx, v1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, v1.ListOptions opts);
    (ж<networkingv1beta1.Ingress> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, v1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<networkingv1beta1.Ingress> result, error err) Apply(context.Context ctx, ж<applyconfigurationsnetworkingv1beta1.IngressApplyConfiguration> ingress, v1.ApplyOptions opts);
    (ж<networkingv1beta1.Ingress> result, error err) ApplyStatus(context.Context ctx, ж<applyconfigurationsnetworkingv1beta1.IngressApplyConfiguration> ingress, v1.ApplyOptions opts);
}

partial struct ingresses {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.networking.v1beta1_package.Ingress>, ж<k8s.io.api.networking.v1beta1_package.IngressList>, ж<k8s.io.client_go.applyconfigurations.networking.v1beta1_package.IngressApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.networking.v1beta1_package.Ingress>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.networking.v1beta1_package.IngressList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.networking.v1beta1_package.IngressApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<ingresses> newIngresses(ж<NetworkingV1beta1Client> c, @string @namespace) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<networkingv1beta1.Ingress>, gentype.objectWithMetaΔshapeDyn<ж<networkingv1beta1.Ingress>>>();
    return Ꮡ(new ingresses(
        gentype.NewClientWithListAndApply<ж<networkingv1beta1.Ingress>, ж<networkingv1beta1.IngressList>, ж<applyconfigurationsnetworkingv1beta1.IngressApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<networkingv1beta1.Ingress>>, gentype.runtimeꓸObjectΔshapeDyn<ж<networkingv1beta1.IngressList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationsnetworkingv1beta1.IngressApplyConfiguration>>>(
            "ingresses",
            evalᴛ1,
            scheme.ParameterCodec,
            @namespace,
            [GoFunc("newIngresses.func1")] () => Ꮡ(new networkingv1beta1.Ingress()),
            [GoFunc("newIngresses.func2")] () => Ꮡ(new networkingv1beta1.IngressList()),
            evalᴛ2)
    ));
}

} // end v1beta1_package
