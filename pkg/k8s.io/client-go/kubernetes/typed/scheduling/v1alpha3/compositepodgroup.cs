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

namespace go.k8s.io.client_go.kubernetes.typed.scheduling;

using context = context_package;
using schedulingv1alpha3 = global::go.k8s.io.api.scheduling.v1alpha3_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurationsschedulingv1alpha3 = global::go.k8s.io.client_go.applyconfigurations.scheduling.v1alpha3_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1alpha3_package {

partial interface CompositePodGroupsGetter {
    CompositePodGroupInterface CompositePodGroups(@string @namespace);
}

partial interface CompositePodGroupInterface {
    (ж<schedulingv1alpha3.CompositePodGroup>, error) Create(context.Context ctx, ж<schedulingv1alpha3.CompositePodGroup> compositePodGroup, v1.CreateOptions opts);
    (ж<schedulingv1alpha3.CompositePodGroup>, error) Update(context.Context ctx, ж<schedulingv1alpha3.CompositePodGroup> compositePodGroup, v1.UpdateOptions opts);
    (ж<schedulingv1alpha3.CompositePodGroup>, error) UpdateStatus(context.Context ctx, ж<schedulingv1alpha3.CompositePodGroup> compositePodGroup, v1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, v1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, v1.DeleteOptions opts, v1.ListOptions listOpts);
    (ж<schedulingv1alpha3.CompositePodGroup>, error) Get(context.Context ctx, @string name, v1.GetOptions opts);
    (ж<schedulingv1alpha3.CompositePodGroupList>, error) List(context.Context ctx, v1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, v1.ListOptions opts);
    (ж<schedulingv1alpha3.CompositePodGroup> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, v1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<schedulingv1alpha3.CompositePodGroup> result, error err) Apply(context.Context ctx, ж<applyconfigurationsschedulingv1alpha3.CompositePodGroupApplyConfiguration> compositePodGroup, v1.ApplyOptions opts);
    (ж<schedulingv1alpha3.CompositePodGroup> result, error err) ApplyStatus(context.Context ctx, ж<applyconfigurationsschedulingv1alpha3.CompositePodGroupApplyConfiguration> compositePodGroup, v1.ApplyOptions opts);
}

partial struct compositePodGroups {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.scheduling.v1alpha3_package.CompositePodGroup>, ж<k8s.io.api.scheduling.v1alpha3_package.CompositePodGroupList>, ж<k8s.io.client_go.applyconfigurations.scheduling.v1alpha3_package.CompositePodGroupApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.scheduling.v1alpha3_package.CompositePodGroup>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.scheduling.v1alpha3_package.CompositePodGroupList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.scheduling.v1alpha3_package.CompositePodGroupApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<compositePodGroups> newCompositePodGroups(ж<SchedulingV1alpha3Client> c, @string @namespace) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<schedulingv1alpha3.CompositePodGroup>, gentype.objectWithMetaΔshapeDyn<ж<schedulingv1alpha3.CompositePodGroup>>>();
    return Ꮡ(new compositePodGroups(
        gentype.NewClientWithListAndApply<ж<schedulingv1alpha3.CompositePodGroup>, ж<schedulingv1alpha3.CompositePodGroupList>, ж<applyconfigurationsschedulingv1alpha3.CompositePodGroupApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<schedulingv1alpha3.CompositePodGroup>>, gentype.runtimeꓸObjectΔshapeDyn<ж<schedulingv1alpha3.CompositePodGroupList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationsschedulingv1alpha3.CompositePodGroupApplyConfiguration>>>(
            "compositepodgroups",
            evalᴛ1,
            scheme.ParameterCodec,
            @namespace,
            [GoFunc("newCompositePodGroups.func1")] () => Ꮡ(new schedulingv1alpha3.CompositePodGroup()),
            [GoFunc("newCompositePodGroups.func2")] () => Ꮡ(new schedulingv1alpha3.CompositePodGroupList()),
            evalᴛ2)
    ));
}

} // end v1alpha3_package
