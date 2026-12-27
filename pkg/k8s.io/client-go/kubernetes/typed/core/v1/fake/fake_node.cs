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

partial struct fakeNodes {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.core.v1_package.Node>, ж<k8s.io.api.core.v1_package.NodeList>, ж<k8s.io.client_go.applyconfigurations.core.v1_package.NodeApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.core.v1_package.Node>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.core.v1_package.NodeList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.core.v1_package.NodeApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeCoreV1> Fake;
}

internal static typedcorev1.NodeInterface newFakeNodes(ж<FakeCoreV1> Ꮡfake) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1.SchemeGroupVersion.WithResource("nodes");
    var evalᴛ2 = v1.SchemeGroupVersion.WithKind("Node");
    return new fakeNodesжNodeInterface(Ꮡ(new fakeNodes(
        gentype.NewFakeClientWithListAndApply<ж<v1.Node>, ж<v1.NodeList>, ж<corev1.NodeApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1.Node>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1.NodeList>>, gentype.namedObjectΔshapeDyn<ж<corev1.NodeApplyConfiguration>>>(
            fake.Fake,
            "",
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeNodes.func1")] () => Ꮡ(new v1.Node()),
            [GoFunc("newFakeNodes.func2")] () => Ꮡ(new v1.NodeList()),
            [GoFunc("newFakeNodes.func3")] (ж<v1.NodeList> dst, ж<v1.NodeList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeNodes.func4")] (ж<v1.NodeList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeNodes.func5")] (ж<v1.NodeList> list, slice<ж<v1.Node>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
