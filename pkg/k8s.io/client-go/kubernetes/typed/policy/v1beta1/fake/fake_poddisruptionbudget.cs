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

namespace go.k8s.io.client_go.kubernetes.typed.policy.v1beta1;

using v1beta1 = global::go.k8s.io.api.policy.v1beta1_package;
using policyv1beta1 = global::go.k8s.io.client_go.applyconfigurations.policy.v1beta1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedpolicyv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.policy.v1beta1_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakePodDisruptionBudgets {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.policy.v1beta1_package.PodDisruptionBudget>, ж<k8s.io.api.policy.v1beta1_package.PodDisruptionBudgetList>, ж<k8s.io.client_go.applyconfigurations.policy.v1beta1_package.PodDisruptionBudgetApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.policy.v1beta1_package.PodDisruptionBudget>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.policy.v1beta1_package.PodDisruptionBudgetList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.policy.v1beta1_package.PodDisruptionBudgetApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakePolicyV1beta1> Fake;
}

internal static typedpolicyv1beta1.PodDisruptionBudgetInterface newFakePodDisruptionBudgets(ж<FakePolicyV1beta1> Ꮡfake, @string @namespace) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1beta1.SchemeGroupVersion.WithResource("poddisruptionbudgets");
    var evalᴛ2 = v1beta1.SchemeGroupVersion.WithKind("PodDisruptionBudget");
    return new fakePodDisruptionBudgetsжPodDisruptionBudgetInterface(Ꮡ(new fakePodDisruptionBudgets(
        gentype.NewFakeClientWithListAndApply<ж<v1beta1.PodDisruptionBudget>, ж<v1beta1.PodDisruptionBudgetList>, ж<policyv1beta1.PodDisruptionBudgetApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1beta1.PodDisruptionBudget>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1beta1.PodDisruptionBudgetList>>, gentype.namedObjectΔshapeDyn<ж<policyv1beta1.PodDisruptionBudgetApplyConfiguration>>>(
            fake.Fake,
            @namespace,
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakePodDisruptionBudgets.func1")] () => Ꮡ(new v1beta1.PodDisruptionBudget()),
            [GoFunc("newFakePodDisruptionBudgets.func2")] () => Ꮡ(new v1beta1.PodDisruptionBudgetList()),
            [GoFunc("newFakePodDisruptionBudgets.func3")] (ж<v1beta1.PodDisruptionBudgetList> dst, ж<v1beta1.PodDisruptionBudgetList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakePodDisruptionBudgets.func4")] (ж<v1beta1.PodDisruptionBudgetList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakePodDisruptionBudgets.func5")] (ж<v1beta1.PodDisruptionBudgetList> list, slice<ж<v1beta1.PodDisruptionBudget>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
