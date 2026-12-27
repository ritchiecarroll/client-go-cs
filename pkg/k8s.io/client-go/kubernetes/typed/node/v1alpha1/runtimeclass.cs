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

namespace go.k8s.io.client_go.kubernetes.typed.node;

using context = context_package;
using nodev1alpha1 = global::go.k8s.io.api.node.v1alpha1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurationsnodev1alpha1 = global::go.k8s.io.client_go.applyconfigurations.node.v1alpha1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1alpha1_package {

partial interface RuntimeClassesGetter {
    RuntimeClassInterface RuntimeClasses();
}

partial interface RuntimeClassInterface {
    (ж<nodev1alpha1.RuntimeClass>, error) Create(context.Context ctx, ж<nodev1alpha1.RuntimeClass> runtimeClass, v1.CreateOptions opts);
    (ж<nodev1alpha1.RuntimeClass>, error) Update(context.Context ctx, ж<nodev1alpha1.RuntimeClass> runtimeClass, v1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, v1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, v1.DeleteOptions opts, v1.ListOptions listOpts);
    (ж<nodev1alpha1.RuntimeClass>, error) Get(context.Context ctx, @string name, v1.GetOptions opts);
    (ж<nodev1alpha1.RuntimeClassList>, error) List(context.Context ctx, v1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, v1.ListOptions opts);
    (ж<nodev1alpha1.RuntimeClass> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, v1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<nodev1alpha1.RuntimeClass> result, error err) Apply(context.Context ctx, ж<applyconfigurationsnodev1alpha1.RuntimeClassApplyConfiguration> runtimeClass, v1.ApplyOptions opts);
}

partial struct runtimeClasses {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.node.v1alpha1_package.RuntimeClass>, ж<k8s.io.api.node.v1alpha1_package.RuntimeClassList>, ж<k8s.io.client_go.applyconfigurations.node.v1alpha1_package.RuntimeClassApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.node.v1alpha1_package.RuntimeClass>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.node.v1alpha1_package.RuntimeClassList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.node.v1alpha1_package.RuntimeClassApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<runtimeClasses> newRuntimeClasses(ж<NodeV1alpha1Client> c) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<nodev1alpha1.RuntimeClass>, gentype.objectWithMetaΔshapeDyn<ж<nodev1alpha1.RuntimeClass>>>();
    return Ꮡ(new runtimeClasses(
        gentype.NewClientWithListAndApply<ж<nodev1alpha1.RuntimeClass>, ж<nodev1alpha1.RuntimeClassList>, ж<applyconfigurationsnodev1alpha1.RuntimeClassApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<nodev1alpha1.RuntimeClass>>, gentype.runtimeꓸObjectΔshapeDyn<ж<nodev1alpha1.RuntimeClassList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationsnodev1alpha1.RuntimeClassApplyConfiguration>>>(
            "runtimeclasses",
            evalᴛ1,
            scheme.ParameterCodec,
            "",
            [GoFunc("newRuntimeClasses.func1")] () => Ꮡ(new nodev1alpha1.RuntimeClass()),
            [GoFunc("newRuntimeClasses.func2")] () => Ꮡ(new nodev1alpha1.RuntimeClassList()),
            evalᴛ2)
    ));
}

} // end v1alpha1_package
