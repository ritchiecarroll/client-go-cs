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

namespace go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta2;

using v1beta2 = global::go.k8s.io.api.flowcontrol.v1beta2_package;
using flowcontrolv1beta2 = global::go.k8s.io.client_go.applyconfigurations.flowcontrol.v1beta2_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedflowcontrolv1beta2 = global::go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta2_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakePriorityLevelConfigurations {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.flowcontrol.v1beta2_package.PriorityLevelConfiguration>, ж<k8s.io.api.flowcontrol.v1beta2_package.PriorityLevelConfigurationList>, ж<k8s.io.client_go.applyconfigurations.flowcontrol.v1beta2_package.PriorityLevelConfigurationApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.flowcontrol.v1beta2_package.PriorityLevelConfiguration>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.flowcontrol.v1beta2_package.PriorityLevelConfigurationList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.flowcontrol.v1beta2_package.PriorityLevelConfigurationApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeFlowcontrolV1beta2> Fake;
}

internal static typedflowcontrolv1beta2.PriorityLevelConfigurationInterface newFakePriorityLevelConfigurations(ж<FakeFlowcontrolV1beta2> Ꮡfake) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1beta2.SchemeGroupVersion.WithResource("prioritylevelconfigurations");
    var evalᴛ2 = v1beta2.SchemeGroupVersion.WithKind("PriorityLevelConfiguration");
    return new fakePriorityLevelConfigurationsжPriorityLevelConfigurationInterface(Ꮡ(new fakePriorityLevelConfigurations(
        gentype.NewFakeClientWithListAndApply<ж<v1beta2.PriorityLevelConfiguration>, ж<v1beta2.PriorityLevelConfigurationList>, ж<flowcontrolv1beta2.PriorityLevelConfigurationApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1beta2.PriorityLevelConfiguration>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1beta2.PriorityLevelConfigurationList>>, gentype.namedObjectΔshapeDyn<ж<flowcontrolv1beta2.PriorityLevelConfigurationApplyConfiguration>>>(
            fake.Fake,
            "",
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakePriorityLevelConfigurations.func1")] () => Ꮡ(new v1beta2.PriorityLevelConfiguration()),
            [GoFunc("newFakePriorityLevelConfigurations.func2")] () => Ꮡ(new v1beta2.PriorityLevelConfigurationList()),
            [GoFunc("newFakePriorityLevelConfigurations.func3")] (ж<v1beta2.PriorityLevelConfigurationList> dst, ж<v1beta2.PriorityLevelConfigurationList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakePriorityLevelConfigurations.func4")] (ж<v1beta2.PriorityLevelConfigurationList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakePriorityLevelConfigurations.func5")] (ж<v1beta2.PriorityLevelConfigurationList> list, slice<ж<v1beta2.PriorityLevelConfiguration>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
