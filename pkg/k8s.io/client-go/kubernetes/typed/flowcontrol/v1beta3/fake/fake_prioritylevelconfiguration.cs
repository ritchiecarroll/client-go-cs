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

namespace go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta3;

using v1beta3 = global::go.k8s.io.api.flowcontrol.v1beta3_package;
using flowcontrolv1beta3 = global::go.k8s.io.client_go.applyconfigurations.flowcontrol.v1beta3_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedflowcontrolv1beta3 = global::go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta3_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakePriorityLevelConfigurations {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.flowcontrol.v1beta3_package.PriorityLevelConfiguration>, ж<k8s.io.api.flowcontrol.v1beta3_package.PriorityLevelConfigurationList>, ж<k8s.io.client_go.applyconfigurations.flowcontrol.v1beta3_package.PriorityLevelConfigurationApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.flowcontrol.v1beta3_package.PriorityLevelConfiguration>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.flowcontrol.v1beta3_package.PriorityLevelConfigurationList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.flowcontrol.v1beta3_package.PriorityLevelConfigurationApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeFlowcontrolV1beta3> Fake;
}

internal static typedflowcontrolv1beta3.PriorityLevelConfigurationInterface newFakePriorityLevelConfigurations(ж<FakeFlowcontrolV1beta3> Ꮡfake) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1beta3.SchemeGroupVersion.WithResource("prioritylevelconfigurations");
    var evalᴛ2 = v1beta3.SchemeGroupVersion.WithKind("PriorityLevelConfiguration");
    return new fakePriorityLevelConfigurationsжPriorityLevelConfigurationInterface(Ꮡ(new fakePriorityLevelConfigurations(
        gentype.NewFakeClientWithListAndApply<ж<v1beta3.PriorityLevelConfiguration>, ж<v1beta3.PriorityLevelConfigurationList>, ж<flowcontrolv1beta3.PriorityLevelConfigurationApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1beta3.PriorityLevelConfiguration>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1beta3.PriorityLevelConfigurationList>>, gentype.namedObjectΔshapeDyn<ж<flowcontrolv1beta3.PriorityLevelConfigurationApplyConfiguration>>>(
            fake.Fake,
            "",
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakePriorityLevelConfigurations.func1")] () => Ꮡ(new v1beta3.PriorityLevelConfiguration()),
            [GoFunc("newFakePriorityLevelConfigurations.func2")] () => Ꮡ(new v1beta3.PriorityLevelConfigurationList()),
            [GoFunc("newFakePriorityLevelConfigurations.func3")] (ж<v1beta3.PriorityLevelConfigurationList> dst, ж<v1beta3.PriorityLevelConfigurationList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakePriorityLevelConfigurations.func4")] (ж<v1beta3.PriorityLevelConfigurationList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakePriorityLevelConfigurations.func5")] (ж<v1beta3.PriorityLevelConfigurationList> list, slice<ж<v1beta3.PriorityLevelConfiguration>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
