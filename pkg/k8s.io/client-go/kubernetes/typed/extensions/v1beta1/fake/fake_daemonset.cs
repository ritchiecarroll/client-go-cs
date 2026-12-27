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

namespace go.k8s.io.client_go.kubernetes.typed.extensions.v1beta1;

using v1beta1 = global::go.k8s.io.api.extensions.v1beta1_package;
using extensionsv1beta1 = global::go.k8s.io.client_go.applyconfigurations.extensions.v1beta1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedextensionsv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.extensions.v1beta1_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeDaemonSets {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.extensions.v1beta1_package.DaemonSet>, ж<k8s.io.api.extensions.v1beta1_package.DaemonSetList>, ж<k8s.io.client_go.applyconfigurations.extensions.v1beta1_package.DaemonSetApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.extensions.v1beta1_package.DaemonSet>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.extensions.v1beta1_package.DaemonSetList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.extensions.v1beta1_package.DaemonSetApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeExtensionsV1beta1> Fake;
}

internal static typedextensionsv1beta1.DaemonSetInterface newFakeDaemonSets(ж<FakeExtensionsV1beta1> Ꮡfake, @string @namespace) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1beta1.SchemeGroupVersion.WithResource("daemonsets");
    var evalᴛ2 = v1beta1.SchemeGroupVersion.WithKind("DaemonSet");
    return new fakeDaemonSetsжDaemonSetInterface(Ꮡ(new fakeDaemonSets(
        gentype.NewFakeClientWithListAndApply<ж<v1beta1.DaemonSet>, ж<v1beta1.DaemonSetList>, ж<extensionsv1beta1.DaemonSetApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1beta1.DaemonSet>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1beta1.DaemonSetList>>, gentype.namedObjectΔshapeDyn<ж<extensionsv1beta1.DaemonSetApplyConfiguration>>>(
            fake.Fake,
            @namespace,
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeDaemonSets.func1")] () => Ꮡ(new v1beta1.DaemonSet()),
            [GoFunc("newFakeDaemonSets.func2")] () => Ꮡ(new v1beta1.DaemonSetList()),
            [GoFunc("newFakeDaemonSets.func3")] (ж<v1beta1.DaemonSetList> dst, ж<v1beta1.DaemonSetList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeDaemonSets.func4")] (ж<v1beta1.DaemonSetList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeDaemonSets.func5")] (ж<v1beta1.DaemonSetList> list, slice<ж<v1beta1.DaemonSet>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
