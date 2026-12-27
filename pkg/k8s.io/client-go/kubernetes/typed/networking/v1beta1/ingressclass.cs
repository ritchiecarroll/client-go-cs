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

partial interface IngressClassesGetter {
    IngressClassInterface IngressClasses();
}

partial interface IngressClassInterface {
    (ж<networkingv1beta1.IngressClass>, error) Create(context.Context ctx, ж<networkingv1beta1.IngressClass> ingressClass, v1.CreateOptions opts);
    (ж<networkingv1beta1.IngressClass>, error) Update(context.Context ctx, ж<networkingv1beta1.IngressClass> ingressClass, v1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, v1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, v1.DeleteOptions opts, v1.ListOptions listOpts);
    (ж<networkingv1beta1.IngressClass>, error) Get(context.Context ctx, @string name, v1.GetOptions opts);
    (ж<networkingv1beta1.IngressClassList>, error) List(context.Context ctx, v1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, v1.ListOptions opts);
    (ж<networkingv1beta1.IngressClass> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, v1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<networkingv1beta1.IngressClass> result, error err) Apply(context.Context ctx, ж<applyconfigurationsnetworkingv1beta1.IngressClassApplyConfiguration> ingressClass, v1.ApplyOptions opts);
}

partial struct ingressClasses {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.networking.v1beta1_package.IngressClass>, ж<k8s.io.api.networking.v1beta1_package.IngressClassList>, ж<k8s.io.client_go.applyconfigurations.networking.v1beta1_package.IngressClassApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.networking.v1beta1_package.IngressClass>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.networking.v1beta1_package.IngressClassList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.networking.v1beta1_package.IngressClassApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<ingressClasses> newIngressClasses(ж<NetworkingV1beta1Client> c) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<networkingv1beta1.IngressClass>, gentype.objectWithMetaΔshapeDyn<ж<networkingv1beta1.IngressClass>>>();
    return Ꮡ(new ingressClasses(
        gentype.NewClientWithListAndApply<ж<networkingv1beta1.IngressClass>, ж<networkingv1beta1.IngressClassList>, ж<applyconfigurationsnetworkingv1beta1.IngressClassApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<networkingv1beta1.IngressClass>>, gentype.runtimeꓸObjectΔshapeDyn<ж<networkingv1beta1.IngressClassList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationsnetworkingv1beta1.IngressClassApplyConfiguration>>>(
            "ingressclasses",
            evalᴛ1,
            scheme.ParameterCodec,
            "",
            [GoFunc("newIngressClasses.func1")] () => Ꮡ(new networkingv1beta1.IngressClass()),
            [GoFunc("newIngressClasses.func2")] () => Ꮡ(new networkingv1beta1.IngressClassList()),
            evalᴛ2)
    ));
}

} // end v1beta1_package
