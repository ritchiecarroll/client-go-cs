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

namespace go.k8s.io.client_go.kubernetes.typed.scheduling.v1beta1;

using v1beta1 = global::go.k8s.io.api.scheduling.v1beta1_package;
using schedulingv1beta1 = global::go.k8s.io.client_go.applyconfigurations.scheduling.v1beta1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedschedulingv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.scheduling.v1beta1_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeWorkloads {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.scheduling.v1beta1_package.Workload>, ж<k8s.io.api.scheduling.v1beta1_package.WorkloadList>, ж<k8s.io.client_go.applyconfigurations.scheduling.v1beta1_package.WorkloadApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.scheduling.v1beta1_package.Workload>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.scheduling.v1beta1_package.WorkloadList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.scheduling.v1beta1_package.WorkloadApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeSchedulingV1beta1> Fake;
}

internal static typedschedulingv1beta1.WorkloadInterface newFakeWorkloads(ж<FakeSchedulingV1beta1> Ꮡfake, @string @namespace) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1beta1.SchemeGroupVersion.WithResource("workloads");
    var evalᴛ2 = v1beta1.SchemeGroupVersion.WithKind("Workload");
    return new fakeWorkloadsжWorkloadInterface(Ꮡ(new fakeWorkloads(
        gentype.NewFakeClientWithListAndApply<ж<v1beta1.Workload>, ж<v1beta1.WorkloadList>, ж<schedulingv1beta1.WorkloadApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1beta1.Workload>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1beta1.WorkloadList>>, gentype.namedObjectΔshapeDyn<ж<schedulingv1beta1.WorkloadApplyConfiguration>>>(
            fake.Fake,
            @namespace,
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeWorkloads.func1")] () => Ꮡ(new v1beta1.Workload()),
            [GoFunc("newFakeWorkloads.func2")] () => Ꮡ(new v1beta1.WorkloadList()),
            [GoFunc("newFakeWorkloads.func3")] (ж<v1beta1.WorkloadList> dst, ж<v1beta1.WorkloadList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeWorkloads.func4")] (ж<v1beta1.WorkloadList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeWorkloads.func5")] (ж<v1beta1.WorkloadList> list, slice<ж<v1beta1.Workload>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
