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

namespace go.k8s.io.client_go.kubernetes.typed.resource.v1;

using v1 = global::go.k8s.io.api.resource.v1_package;
using resourcev1 = global::go.k8s.io.client_go.applyconfigurations.resource.v1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedresourcev1 = global::go.k8s.io.client_go.kubernetes.typed.resource.v1_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeResourceSlices {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.resource.v1_package.ResourceSlice>, ж<k8s.io.api.resource.v1_package.ResourceSliceList>, ж<k8s.io.client_go.applyconfigurations.resource.v1_package.ResourceSliceApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.resource.v1_package.ResourceSlice>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.resource.v1_package.ResourceSliceList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.resource.v1_package.ResourceSliceApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeResourceV1> Fake;
}

internal static typedresourcev1.ResourceSliceInterface newFakeResourceSlices(ж<FakeResourceV1> Ꮡfake) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1.SchemeGroupVersion.WithResource("resourceslices");
    var evalᴛ2 = v1.SchemeGroupVersion.WithKind("ResourceSlice");
    return new fakeResourceSlicesжResourceSliceInterface(Ꮡ(new fakeResourceSlices(
        gentype.NewFakeClientWithListAndApply<ж<v1.ResourceSlice>, ж<v1.ResourceSliceList>, ж<resourcev1.ResourceSliceApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1.ResourceSlice>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1.ResourceSliceList>>, gentype.namedObjectΔshapeDyn<ж<resourcev1.ResourceSliceApplyConfiguration>>>(
            fake.Fake,
            "",
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeResourceSlices.func1")] () => Ꮡ(new v1.ResourceSlice()),
            [GoFunc("newFakeResourceSlices.func2")] () => Ꮡ(new v1.ResourceSliceList()),
            [GoFunc("newFakeResourceSlices.func3")] (ж<v1.ResourceSliceList> dst, ж<v1.ResourceSliceList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeResourceSlices.func4")] (ж<v1.ResourceSliceList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeResourceSlices.func5")] (ж<v1.ResourceSliceList> list, slice<ж<v1.ResourceSlice>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
