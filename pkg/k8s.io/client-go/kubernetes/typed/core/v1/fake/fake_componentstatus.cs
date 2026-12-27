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

namespace go.k8s.io.client_go.kubernetes.typed.core.v1;

using v1 = global::go.k8s.io.api.core.v1_package;
using corev1 = global::go.k8s.io.client_go.applyconfigurations.core.v1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedcorev1 = global::go.k8s.io.client_go.kubernetes.typed.core.v1_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeComponentStatuses {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.core.v1_package.ComponentStatus>, ж<k8s.io.api.core.v1_package.ComponentStatusList>, ж<k8s.io.client_go.applyconfigurations.core.v1_package.ComponentStatusApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.core.v1_package.ComponentStatus>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.core.v1_package.ComponentStatusList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.core.v1_package.ComponentStatusApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeCoreV1> Fake;
}

internal static typedcorev1.ComponentStatusInterface newFakeComponentStatuses(ж<FakeCoreV1> Ꮡfake) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1.SchemeGroupVersion.WithResource("componentstatuses");
    var evalᴛ2 = v1.SchemeGroupVersion.WithKind("ComponentStatus");
    return new fakeComponentStatusesжComponentStatusInterface(Ꮡ(new fakeComponentStatuses(
        gentype.NewFakeClientWithListAndApply<ж<v1.ComponentStatus>, ж<v1.ComponentStatusList>, ж<corev1.ComponentStatusApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1.ComponentStatus>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1.ComponentStatusList>>, gentype.namedObjectΔshapeDyn<ж<corev1.ComponentStatusApplyConfiguration>>>(
            fake.Fake,
            "",
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeComponentStatuses.func1")] () => Ꮡ(new v1.ComponentStatus()),
            [GoFunc("newFakeComponentStatuses.func2")] () => Ꮡ(new v1.ComponentStatusList()),
            [GoFunc("newFakeComponentStatuses.func3")] (ж<v1.ComponentStatusList> dst, ж<v1.ComponentStatusList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeComponentStatuses.func4")] (ж<v1.ComponentStatusList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeComponentStatuses.func5")] (ж<v1.ComponentStatusList> list, slice<ж<v1.ComponentStatus>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
