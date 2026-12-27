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
using schedulingv1beta1 = global::go.k8s.io.api.scheduling.v1beta1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurationsschedulingv1beta1 = global::go.k8s.io.client_go.applyconfigurations.scheduling.v1beta1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1beta1_package {

partial interface PriorityClassesGetter {
    PriorityClassInterface PriorityClasses();
}

partial interface PriorityClassInterface {
    (ж<schedulingv1beta1.PriorityClass>, error) Create(context.Context ctx, ж<schedulingv1beta1.PriorityClass> priorityClass, v1.CreateOptions opts);
    (ж<schedulingv1beta1.PriorityClass>, error) Update(context.Context ctx, ж<schedulingv1beta1.PriorityClass> priorityClass, v1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, v1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, v1.DeleteOptions opts, v1.ListOptions listOpts);
    (ж<schedulingv1beta1.PriorityClass>, error) Get(context.Context ctx, @string name, v1.GetOptions opts);
    (ж<schedulingv1beta1.PriorityClassList>, error) List(context.Context ctx, v1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, v1.ListOptions opts);
    (ж<schedulingv1beta1.PriorityClass> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, v1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<schedulingv1beta1.PriorityClass> result, error err) Apply(context.Context ctx, ж<applyconfigurationsschedulingv1beta1.PriorityClassApplyConfiguration> priorityClass, v1.ApplyOptions opts);
}

partial struct priorityClasses {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.scheduling.v1beta1_package.PriorityClass>, ж<k8s.io.api.scheduling.v1beta1_package.PriorityClassList>, ж<k8s.io.client_go.applyconfigurations.scheduling.v1beta1_package.PriorityClassApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.scheduling.v1beta1_package.PriorityClass>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.scheduling.v1beta1_package.PriorityClassList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.scheduling.v1beta1_package.PriorityClassApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<priorityClasses> newPriorityClasses(ж<SchedulingV1beta1Client> c) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<schedulingv1beta1.PriorityClass>, gentype.objectWithMetaΔshapeDyn<ж<schedulingv1beta1.PriorityClass>>>();
    return Ꮡ(new priorityClasses(
        gentype.NewClientWithListAndApply<ж<schedulingv1beta1.PriorityClass>, ж<schedulingv1beta1.PriorityClassList>, ж<applyconfigurationsschedulingv1beta1.PriorityClassApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<schedulingv1beta1.PriorityClass>>, gentype.runtimeꓸObjectΔshapeDyn<ж<schedulingv1beta1.PriorityClassList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationsschedulingv1beta1.PriorityClassApplyConfiguration>>>(
            "priorityclasses",
            evalᴛ1,
            scheme.ParameterCodec,
            "",
            [GoFunc("newPriorityClasses.func1")] () => Ꮡ(new schedulingv1beta1.PriorityClass()),
            [GoFunc("newPriorityClasses.func2")] () => Ꮡ(new schedulingv1beta1.PriorityClassList()),
            evalᴛ2)
    ));
}

} // end v1beta1_package
