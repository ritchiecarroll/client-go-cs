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

namespace go.k8s.io.client_go.kubernetes.typed.apps.v1beta2;

using v1beta2 = global::go.k8s.io.api.apps.v1beta2_package;
using appsv1beta2 = global::go.k8s.io.client_go.applyconfigurations.apps.v1beta2_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedappsv1beta2 = global::go.k8s.io.client_go.kubernetes.typed.apps.v1beta2_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeDaemonSets {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.apps.v1beta2_package.DaemonSet>, ж<k8s.io.api.apps.v1beta2_package.DaemonSetList>, ж<k8s.io.client_go.applyconfigurations.apps.v1beta2_package.DaemonSetApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.apps.v1beta2_package.DaemonSet>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.apps.v1beta2_package.DaemonSetList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.apps.v1beta2_package.DaemonSetApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeAppsV1beta2> Fake;
}

internal static typedappsv1beta2.DaemonSetInterface newFakeDaemonSets(ж<FakeAppsV1beta2> Ꮡfake, @string @namespace) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1beta2.SchemeGroupVersion.WithResource("daemonsets");
    var evalᴛ2 = v1beta2.SchemeGroupVersion.WithKind("DaemonSet");
    return new fakeDaemonSetsжDaemonSetInterface(Ꮡ(new fakeDaemonSets(
        gentype.NewFakeClientWithListAndApply<ж<v1beta2.DaemonSet>, ж<v1beta2.DaemonSetList>, ж<appsv1beta2.DaemonSetApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1beta2.DaemonSet>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1beta2.DaemonSetList>>, gentype.namedObjectΔshapeDyn<ж<appsv1beta2.DaemonSetApplyConfiguration>>>(
            fake.Fake,
            @namespace,
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeDaemonSets.func1")] () => Ꮡ(new v1beta2.DaemonSet()),
            [GoFunc("newFakeDaemonSets.func2")] () => Ꮡ(new v1beta2.DaemonSetList()),
            [GoFunc("newFakeDaemonSets.func3")] (ж<v1beta2.DaemonSetList> dst, ж<v1beta2.DaemonSetList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeDaemonSets.func4")] (ж<v1beta2.DaemonSetList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeDaemonSets.func5")] (ж<v1beta2.DaemonSetList> list, slice<ж<v1beta2.DaemonSet>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
