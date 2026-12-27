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

namespace go.k8s.io.client_go.kubernetes.typed.apps.v1beta1;

using v1beta1 = global::go.k8s.io.api.apps.v1beta1_package;
using appsv1beta1 = global::go.k8s.io.client_go.applyconfigurations.apps.v1beta1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedappsv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.apps.v1beta1_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeStatefulSets {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.apps.v1beta1_package.StatefulSet>, ж<k8s.io.api.apps.v1beta1_package.StatefulSetList>, ж<k8s.io.client_go.applyconfigurations.apps.v1beta1_package.StatefulSetApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.apps.v1beta1_package.StatefulSet>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.apps.v1beta1_package.StatefulSetList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.apps.v1beta1_package.StatefulSetApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeAppsV1beta1> Fake;
}

internal static typedappsv1beta1.StatefulSetInterface newFakeStatefulSets(ж<FakeAppsV1beta1> Ꮡfake, @string @namespace) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1beta1.SchemeGroupVersion.WithResource("statefulsets");
    var evalᴛ2 = v1beta1.SchemeGroupVersion.WithKind("StatefulSet");
    return new fakeStatefulSetsжStatefulSetInterface(Ꮡ(new fakeStatefulSets(
        gentype.NewFakeClientWithListAndApply<ж<v1beta1.StatefulSet>, ж<v1beta1.StatefulSetList>, ж<appsv1beta1.StatefulSetApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1beta1.StatefulSet>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1beta1.StatefulSetList>>, gentype.namedObjectΔshapeDyn<ж<appsv1beta1.StatefulSetApplyConfiguration>>>(
            fake.Fake,
            @namespace,
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeStatefulSets.func1")] () => Ꮡ(new v1beta1.StatefulSet()),
            [GoFunc("newFakeStatefulSets.func2")] () => Ꮡ(new v1beta1.StatefulSetList()),
            [GoFunc("newFakeStatefulSets.func3")] (ж<v1beta1.StatefulSetList> dst, ж<v1beta1.StatefulSetList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeStatefulSets.func4")] (ж<v1beta1.StatefulSetList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeStatefulSets.func5")] (ж<v1beta1.StatefulSetList> list, slice<ж<v1beta1.StatefulSet>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
