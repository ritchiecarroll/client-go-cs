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

namespace go.k8s.io.client_go.kubernetes.typed.scheduling.v1alpha3;

using v1alpha3 = global::go.k8s.io.api.scheduling.v1alpha3_package;
using schedulingv1alpha3 = global::go.k8s.io.client_go.applyconfigurations.scheduling.v1alpha3_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedschedulingv1alpha3 = global::go.k8s.io.client_go.kubernetes.typed.scheduling.v1alpha3_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeWorkloads {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.scheduling.v1alpha3_package.Workload>, ж<k8s.io.api.scheduling.v1alpha3_package.WorkloadList>, ж<k8s.io.client_go.applyconfigurations.scheduling.v1alpha3_package.WorkloadApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.scheduling.v1alpha3_package.Workload>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.scheduling.v1alpha3_package.WorkloadList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.scheduling.v1alpha3_package.WorkloadApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeSchedulingV1alpha3> Fake;
}

internal static typedschedulingv1alpha3.WorkloadInterface newFakeWorkloads(ж<FakeSchedulingV1alpha3> Ꮡfake, @string @namespace) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1alpha3.SchemeGroupVersion.WithResource("workloads");
    var evalᴛ2 = v1alpha3.SchemeGroupVersion.WithKind("Workload");
    return new fakeWorkloadsжWorkloadInterface(Ꮡ(new fakeWorkloads(
        gentype.NewFakeClientWithListAndApply<ж<v1alpha3.Workload>, ж<v1alpha3.WorkloadList>, ж<schedulingv1alpha3.WorkloadApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1alpha3.Workload>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1alpha3.WorkloadList>>, gentype.namedObjectΔshapeDyn<ж<schedulingv1alpha3.WorkloadApplyConfiguration>>>(
            fake.Fake,
            @namespace,
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeWorkloads.func1")] () => Ꮡ(new v1alpha3.Workload()),
            [GoFunc("newFakeWorkloads.func2")] () => Ꮡ(new v1alpha3.WorkloadList()),
            [GoFunc("newFakeWorkloads.func3")] (ж<v1alpha3.WorkloadList> dst, ж<v1alpha3.WorkloadList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeWorkloads.func4")] (ж<v1alpha3.WorkloadList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeWorkloads.func5")] (ж<v1alpha3.WorkloadList> list, slice<ж<v1alpha3.Workload>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
