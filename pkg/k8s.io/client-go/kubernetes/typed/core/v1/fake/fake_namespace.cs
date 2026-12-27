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

partial struct fakeNamespaces {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.core.v1_package.Namespace>, ж<k8s.io.api.core.v1_package.NamespaceList>, ж<k8s.io.client_go.applyconfigurations.core.v1_package.NamespaceApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.core.v1_package.Namespace>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.core.v1_package.NamespaceList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.core.v1_package.NamespaceApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeCoreV1> Fake;
}

internal static typedcorev1.NamespaceInterface newFakeNamespaces(ж<FakeCoreV1> Ꮡfake) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1.SchemeGroupVersion.WithResource("namespaces");
    var evalᴛ2 = v1.SchemeGroupVersion.WithKind("Namespace");
    return new fakeNamespacesжNamespaceInterface(Ꮡ(new fakeNamespaces(
        gentype.NewFakeClientWithListAndApply<ж<v1.Namespace>, ж<v1.NamespaceList>, ж<corev1.NamespaceApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1.Namespace>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1.NamespaceList>>, gentype.namedObjectΔshapeDyn<ж<corev1.NamespaceApplyConfiguration>>>(
            fake.Fake,
            "",
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeNamespaces.func1")] () => Ꮡ(new v1.Namespace()),
            [GoFunc("newFakeNamespaces.func2")] () => Ꮡ(new v1.NamespaceList()),
            [GoFunc("newFakeNamespaces.func3")] (ж<v1.NamespaceList> dst, ж<v1.NamespaceList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeNamespaces.func4")] (ж<v1.NamespaceList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeNamespaces.func5")] (ж<v1.NamespaceList> list, slice<ж<v1.Namespace>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
