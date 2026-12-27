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

namespace go.k8s.io.client_go.kubernetes.typed.node.v1alpha1;

using v1alpha1 = global::go.k8s.io.api.node.v1alpha1_package;
using nodev1alpha1 = global::go.k8s.io.client_go.applyconfigurations.node.v1alpha1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typednodev1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.node.v1alpha1_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeRuntimeClasses {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.node.v1alpha1_package.RuntimeClass>, ж<k8s.io.api.node.v1alpha1_package.RuntimeClassList>, ж<k8s.io.client_go.applyconfigurations.node.v1alpha1_package.RuntimeClassApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.node.v1alpha1_package.RuntimeClass>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.node.v1alpha1_package.RuntimeClassList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.node.v1alpha1_package.RuntimeClassApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeNodeV1alpha1> Fake;
}

internal static typednodev1alpha1.RuntimeClassInterface newFakeRuntimeClasses(ж<FakeNodeV1alpha1> Ꮡfake) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1alpha1.SchemeGroupVersion.WithResource("runtimeclasses");
    var evalᴛ2 = v1alpha1.SchemeGroupVersion.WithKind("RuntimeClass");
    return new fakeRuntimeClassesжRuntimeClassInterface(Ꮡ(new fakeRuntimeClasses(
        gentype.NewFakeClientWithListAndApply<ж<v1alpha1.RuntimeClass>, ж<v1alpha1.RuntimeClassList>, ж<nodev1alpha1.RuntimeClassApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1alpha1.RuntimeClass>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1alpha1.RuntimeClassList>>, gentype.namedObjectΔshapeDyn<ж<nodev1alpha1.RuntimeClassApplyConfiguration>>>(
            fake.Fake,
            "",
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeRuntimeClasses.func1")] () => Ꮡ(new v1alpha1.RuntimeClass()),
            [GoFunc("newFakeRuntimeClasses.func2")] () => Ꮡ(new v1alpha1.RuntimeClassList()),
            [GoFunc("newFakeRuntimeClasses.func3")] (ж<v1alpha1.RuntimeClassList> dst, ж<v1alpha1.RuntimeClassList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeRuntimeClasses.func4")] (ж<v1alpha1.RuntimeClassList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeRuntimeClasses.func5")] (ж<v1alpha1.RuntimeClassList> list, slice<ж<v1alpha1.RuntimeClass>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
