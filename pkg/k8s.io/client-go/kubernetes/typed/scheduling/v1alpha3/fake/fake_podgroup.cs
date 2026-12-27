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

partial struct fakePodGroups {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.scheduling.v1alpha3_package.PodGroup>, ж<k8s.io.api.scheduling.v1alpha3_package.PodGroupList>, ж<k8s.io.client_go.applyconfigurations.scheduling.v1alpha3_package.PodGroupApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.scheduling.v1alpha3_package.PodGroup>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.scheduling.v1alpha3_package.PodGroupList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.scheduling.v1alpha3_package.PodGroupApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeSchedulingV1alpha3> Fake;
}

internal static typedschedulingv1alpha3.PodGroupInterface newFakePodGroups(ж<FakeSchedulingV1alpha3> Ꮡfake, @string @namespace) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1alpha3.SchemeGroupVersion.WithResource("podgroups");
    var evalᴛ2 = v1alpha3.SchemeGroupVersion.WithKind("PodGroup");
    return new fakePodGroupsжPodGroupInterface(Ꮡ(new fakePodGroups(
        gentype.NewFakeClientWithListAndApply<ж<v1alpha3.PodGroup>, ж<v1alpha3.PodGroupList>, ж<schedulingv1alpha3.PodGroupApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1alpha3.PodGroup>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1alpha3.PodGroupList>>, gentype.namedObjectΔshapeDyn<ж<schedulingv1alpha3.PodGroupApplyConfiguration>>>(
            fake.Fake,
            @namespace,
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakePodGroups.func1")] () => Ꮡ(new v1alpha3.PodGroup()),
            [GoFunc("newFakePodGroups.func2")] () => Ꮡ(new v1alpha3.PodGroupList()),
            [GoFunc("newFakePodGroups.func3")] (ж<v1alpha3.PodGroupList> dst, ж<v1alpha3.PodGroupList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakePodGroups.func4")] (ж<v1alpha3.PodGroupList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakePodGroups.func5")] (ж<v1alpha3.PodGroupList> list, slice<ж<v1alpha3.PodGroup>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
