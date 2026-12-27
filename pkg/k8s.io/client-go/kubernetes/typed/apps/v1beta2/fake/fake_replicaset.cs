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

partial struct fakeReplicaSets {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.apps.v1beta2_package.ReplicaSet>, ж<k8s.io.api.apps.v1beta2_package.ReplicaSetList>, ж<k8s.io.client_go.applyconfigurations.apps.v1beta2_package.ReplicaSetApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.apps.v1beta2_package.ReplicaSet>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.apps.v1beta2_package.ReplicaSetList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.apps.v1beta2_package.ReplicaSetApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeAppsV1beta2> Fake;
}

internal static typedappsv1beta2.ReplicaSetInterface newFakeReplicaSets(ж<FakeAppsV1beta2> Ꮡfake, @string @namespace) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1beta2.SchemeGroupVersion.WithResource("replicasets");
    var evalᴛ2 = v1beta2.SchemeGroupVersion.WithKind("ReplicaSet");
    return new fakeReplicaSetsжReplicaSetInterface(Ꮡ(new fakeReplicaSets(
        gentype.NewFakeClientWithListAndApply<ж<v1beta2.ReplicaSet>, ж<v1beta2.ReplicaSetList>, ж<appsv1beta2.ReplicaSetApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1beta2.ReplicaSet>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1beta2.ReplicaSetList>>, gentype.namedObjectΔshapeDyn<ж<appsv1beta2.ReplicaSetApplyConfiguration>>>(
            fake.Fake,
            @namespace,
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeReplicaSets.func1")] () => Ꮡ(new v1beta2.ReplicaSet()),
            [GoFunc("newFakeReplicaSets.func2")] () => Ꮡ(new v1beta2.ReplicaSetList()),
            [GoFunc("newFakeReplicaSets.func3")] (ж<v1beta2.ReplicaSetList> dst, ж<v1beta2.ReplicaSetList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeReplicaSets.func4")] (ж<v1beta2.ReplicaSetList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeReplicaSets.func5")] (ж<v1beta2.ReplicaSetList> list, slice<ж<v1beta2.ReplicaSet>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
