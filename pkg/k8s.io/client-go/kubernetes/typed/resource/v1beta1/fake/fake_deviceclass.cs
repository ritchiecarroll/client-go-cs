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

namespace go.k8s.io.client_go.kubernetes.typed.resource.v1beta1;

using v1beta1 = global::go.k8s.io.api.resource.v1beta1_package;
using resourcev1beta1 = global::go.k8s.io.client_go.applyconfigurations.resource.v1beta1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedresourcev1beta1 = global::go.k8s.io.client_go.kubernetes.typed.resource.v1beta1_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeDeviceClasses {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.resource.v1beta1_package.DeviceClass>, ж<k8s.io.api.resource.v1beta1_package.DeviceClassList>, ж<k8s.io.client_go.applyconfigurations.resource.v1beta1_package.DeviceClassApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.resource.v1beta1_package.DeviceClass>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.resource.v1beta1_package.DeviceClassList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.resource.v1beta1_package.DeviceClassApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeResourceV1beta1> Fake;
}

internal static typedresourcev1beta1.DeviceClassInterface newFakeDeviceClasses(ж<FakeResourceV1beta1> Ꮡfake) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1beta1.SchemeGroupVersion.WithResource("deviceclasses");
    var evalᴛ2 = v1beta1.SchemeGroupVersion.WithKind("DeviceClass");
    return new fakeDeviceClassesжDeviceClassInterface(Ꮡ(new fakeDeviceClasses(
        gentype.NewFakeClientWithListAndApply<ж<v1beta1.DeviceClass>, ж<v1beta1.DeviceClassList>, ж<resourcev1beta1.DeviceClassApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1beta1.DeviceClass>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1beta1.DeviceClassList>>, gentype.namedObjectΔshapeDyn<ж<resourcev1beta1.DeviceClassApplyConfiguration>>>(
            fake.Fake,
            "",
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeDeviceClasses.func1")] () => Ꮡ(new v1beta1.DeviceClass()),
            [GoFunc("newFakeDeviceClasses.func2")] () => Ꮡ(new v1beta1.DeviceClassList()),
            [GoFunc("newFakeDeviceClasses.func3")] (ж<v1beta1.DeviceClassList> dst, ж<v1beta1.DeviceClassList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeDeviceClasses.func4")] (ж<v1beta1.DeviceClassList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeDeviceClasses.func5")] (ж<v1beta1.DeviceClassList> list, slice<ж<v1beta1.DeviceClass>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
