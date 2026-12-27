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

partial struct fakePersistentVolumes {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.core.v1_package.PersistentVolume>, ж<k8s.io.api.core.v1_package.PersistentVolumeList>, ж<k8s.io.client_go.applyconfigurations.core.v1_package.PersistentVolumeApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.core.v1_package.PersistentVolume>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.core.v1_package.PersistentVolumeList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.core.v1_package.PersistentVolumeApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeCoreV1> Fake;
}

internal static typedcorev1.PersistentVolumeInterface newFakePersistentVolumes(ж<FakeCoreV1> Ꮡfake) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1.SchemeGroupVersion.WithResource("persistentvolumes");
    var evalᴛ2 = v1.SchemeGroupVersion.WithKind("PersistentVolume");
    return new fakePersistentVolumesжPersistentVolumeInterface(Ꮡ(new fakePersistentVolumes(
        gentype.NewFakeClientWithListAndApply<ж<v1.PersistentVolume>, ж<v1.PersistentVolumeList>, ж<corev1.PersistentVolumeApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1.PersistentVolume>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1.PersistentVolumeList>>, gentype.namedObjectΔshapeDyn<ж<corev1.PersistentVolumeApplyConfiguration>>>(
            fake.Fake,
            "",
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakePersistentVolumes.func1")] () => Ꮡ(new v1.PersistentVolume()),
            [GoFunc("newFakePersistentVolumes.func2")] () => Ꮡ(new v1.PersistentVolumeList()),
            [GoFunc("newFakePersistentVolumes.func3")] (ж<v1.PersistentVolumeList> dst, ж<v1.PersistentVolumeList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakePersistentVolumes.func4")] (ж<v1.PersistentVolumeList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakePersistentVolumes.func5")] (ж<v1.PersistentVolumeList> list, slice<ж<v1.PersistentVolume>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
