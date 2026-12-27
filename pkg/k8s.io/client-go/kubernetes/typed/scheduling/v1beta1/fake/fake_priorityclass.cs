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

namespace go.k8s.io.client_go.kubernetes.typed.scheduling.v1beta1;

using v1beta1 = global::go.k8s.io.api.scheduling.v1beta1_package;
using schedulingv1beta1 = global::go.k8s.io.client_go.applyconfigurations.scheduling.v1beta1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedschedulingv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.scheduling.v1beta1_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakePriorityClasses {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.scheduling.v1beta1_package.PriorityClass>, ж<k8s.io.api.scheduling.v1beta1_package.PriorityClassList>, ж<k8s.io.client_go.applyconfigurations.scheduling.v1beta1_package.PriorityClassApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.scheduling.v1beta1_package.PriorityClass>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.scheduling.v1beta1_package.PriorityClassList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.scheduling.v1beta1_package.PriorityClassApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeSchedulingV1beta1> Fake;
}

internal static typedschedulingv1beta1.PriorityClassInterface newFakePriorityClasses(ж<FakeSchedulingV1beta1> Ꮡfake) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1beta1.SchemeGroupVersion.WithResource("priorityclasses");
    var evalᴛ2 = v1beta1.SchemeGroupVersion.WithKind("PriorityClass");
    return new fakePriorityClassesжPriorityClassInterface(Ꮡ(new fakePriorityClasses(
        gentype.NewFakeClientWithListAndApply<ж<v1beta1.PriorityClass>, ж<v1beta1.PriorityClassList>, ж<schedulingv1beta1.PriorityClassApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1beta1.PriorityClass>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1beta1.PriorityClassList>>, gentype.namedObjectΔshapeDyn<ж<schedulingv1beta1.PriorityClassApplyConfiguration>>>(
            fake.Fake,
            "",
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakePriorityClasses.func1")] () => Ꮡ(new v1beta1.PriorityClass()),
            [GoFunc("newFakePriorityClasses.func2")] () => Ꮡ(new v1beta1.PriorityClassList()),
            [GoFunc("newFakePriorityClasses.func3")] (ж<v1beta1.PriorityClassList> dst, ж<v1beta1.PriorityClassList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakePriorityClasses.func4")] (ж<v1beta1.PriorityClassList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakePriorityClasses.func5")] (ж<v1beta1.PriorityClassList> list, slice<ж<v1beta1.PriorityClass>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
