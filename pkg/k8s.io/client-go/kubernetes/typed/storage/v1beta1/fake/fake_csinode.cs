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

namespace go.k8s.io.client_go.kubernetes.typed.storage.v1beta1;

using v1beta1 = global::go.k8s.io.api.storage.v1beta1_package;
using storagev1beta1 = global::go.k8s.io.client_go.applyconfigurations.storage.v1beta1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedstoragev1beta1 = global::go.k8s.io.client_go.kubernetes.typed.storage.v1beta1_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeCSINodes {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.storage.v1beta1_package.CSINode>, ж<k8s.io.api.storage.v1beta1_package.CSINodeList>, ж<k8s.io.client_go.applyconfigurations.storage.v1beta1_package.CSINodeApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.storage.v1beta1_package.CSINode>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.storage.v1beta1_package.CSINodeList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.storage.v1beta1_package.CSINodeApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeStorageV1beta1> Fake;
}

internal static typedstoragev1beta1.CSINodeInterface newFakeCSINodes(ж<FakeStorageV1beta1> Ꮡfake) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1beta1.SchemeGroupVersion.WithResource("csinodes");
    var evalᴛ2 = v1beta1.SchemeGroupVersion.WithKind("CSINode");
    return new fakeCSINodesжCSINodeInterface(Ꮡ(new fakeCSINodes(
        gentype.NewFakeClientWithListAndApply<ж<v1beta1.CSINode>, ж<v1beta1.CSINodeList>, ж<storagev1beta1.CSINodeApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1beta1.CSINode>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1beta1.CSINodeList>>, gentype.namedObjectΔshapeDyn<ж<storagev1beta1.CSINodeApplyConfiguration>>>(
            fake.Fake,
            "",
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeCSINodes.func1")] () => Ꮡ(new v1beta1.CSINode()),
            [GoFunc("newFakeCSINodes.func2")] () => Ꮡ(new v1beta1.CSINodeList()),
            [GoFunc("newFakeCSINodes.func3")] (ж<v1beta1.CSINodeList> dst, ж<v1beta1.CSINodeList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeCSINodes.func4")] (ж<v1beta1.CSINodeList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeCSINodes.func5")] (ж<v1beta1.CSINodeList> list, slice<ж<v1beta1.CSINode>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
