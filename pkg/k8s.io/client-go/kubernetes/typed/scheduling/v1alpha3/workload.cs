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

partial interface WorkloadsGetter {
    WorkloadInterface Workloads(@string @namespace);
}

partial interface WorkloadInterface {
    (ж<schedulingv1alpha3.Workload>, error) Create(context.Context ctx, ж<schedulingv1alpha3.Workload> workload, v1.CreateOptions opts);
    (ж<schedulingv1alpha3.Workload>, error) Update(context.Context ctx, ж<schedulingv1alpha3.Workload> workload, v1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, v1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, v1.DeleteOptions opts, v1.ListOptions listOpts);
    (ж<schedulingv1alpha3.Workload>, error) Get(context.Context ctx, @string name, v1.GetOptions opts);
    (ж<schedulingv1alpha3.WorkloadList>, error) List(context.Context ctx, v1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, v1.ListOptions opts);
    (ж<schedulingv1alpha3.Workload> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, v1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<schedulingv1alpha3.Workload> result, error err) Apply(context.Context ctx, ж<applyconfigurationsschedulingv1alpha3.WorkloadApplyConfiguration> workload, v1.ApplyOptions opts);
}

partial struct workloads {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.scheduling.v1alpha3_package.Workload>, ж<k8s.io.api.scheduling.v1alpha3_package.WorkloadList>, ж<k8s.io.client_go.applyconfigurations.scheduling.v1alpha3_package.WorkloadApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.scheduling.v1alpha3_package.Workload>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.scheduling.v1alpha3_package.WorkloadList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.scheduling.v1alpha3_package.WorkloadApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<workloads> newWorkloads(ж<SchedulingV1alpha3Client> c, @string @namespace) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<schedulingv1alpha3.Workload>, gentype.objectWithMetaΔshapeDyn<ж<schedulingv1alpha3.Workload>>>();
    return Ꮡ(new workloads(
        gentype.NewClientWithListAndApply<ж<schedulingv1alpha3.Workload>, ж<schedulingv1alpha3.WorkloadList>, ж<applyconfigurationsschedulingv1alpha3.WorkloadApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<schedulingv1alpha3.Workload>>, gentype.runtimeꓸObjectΔshapeDyn<ж<schedulingv1alpha3.WorkloadList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationsschedulingv1alpha3.WorkloadApplyConfiguration>>>(
            "workloads",
            evalᴛ1,
            scheme.ParameterCodec,
            @namespace,
            [GoFunc("newWorkloads.func1")] () => Ꮡ(new schedulingv1alpha3.Workload()),
            [GoFunc("newWorkloads.func2")] () => Ꮡ(new schedulingv1alpha3.WorkloadList()),
            evalᴛ2)
    ));
}

} // end v1alpha3_package
