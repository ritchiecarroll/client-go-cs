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

partial struct fakeCompositePodGroups {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.scheduling.v1alpha3_package.CompositePodGroup>, ж<k8s.io.api.scheduling.v1alpha3_package.CompositePodGroupList>, ж<k8s.io.client_go.applyconfigurations.scheduling.v1alpha3_package.CompositePodGroupApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.scheduling.v1alpha3_package.CompositePodGroup>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.scheduling.v1alpha3_package.CompositePodGroupList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.scheduling.v1alpha3_package.CompositePodGroupApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeSchedulingV1alpha3> Fake;
}

internal static typedschedulingv1alpha3.CompositePodGroupInterface newFakeCompositePodGroups(ж<FakeSchedulingV1alpha3> Ꮡfake, @string @namespace) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1alpha3.SchemeGroupVersion.WithResource("compositepodgroups");
    var evalᴛ2 = v1alpha3.SchemeGroupVersion.WithKind("CompositePodGroup");
    return new fakeCompositePodGroupsжCompositePodGroupInterface(Ꮡ(new fakeCompositePodGroups(
        gentype.NewFakeClientWithListAndApply<ж<v1alpha3.CompositePodGroup>, ж<v1alpha3.CompositePodGroupList>, ж<schedulingv1alpha3.CompositePodGroupApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1alpha3.CompositePodGroup>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1alpha3.CompositePodGroupList>>, gentype.namedObjectΔshapeDyn<ж<schedulingv1alpha3.CompositePodGroupApplyConfiguration>>>(
            fake.Fake,
            @namespace,
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeCompositePodGroups.func1")] () => Ꮡ(new v1alpha3.CompositePodGroup()),
            [GoFunc("newFakeCompositePodGroups.func2")] () => Ꮡ(new v1alpha3.CompositePodGroupList()),
            [GoFunc("newFakeCompositePodGroups.func3")] (ж<v1alpha3.CompositePodGroupList> dst, ж<v1alpha3.CompositePodGroupList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeCompositePodGroups.func4")] (ж<v1alpha3.CompositePodGroupList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeCompositePodGroups.func5")] (ж<v1alpha3.CompositePodGroupList> list, slice<ж<v1alpha3.CompositePodGroup>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
