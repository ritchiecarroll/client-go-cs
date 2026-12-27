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

namespace go.k8s.io.client_go.kubernetes.typed.coordination.v1beta1;

using v1beta1 = global::go.k8s.io.api.coordination.v1beta1_package;
using coordinationv1beta1 = global::go.k8s.io.client_go.applyconfigurations.coordination.v1beta1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedcoordinationv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.coordination.v1beta1_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeLeases {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.coordination.v1beta1_package.Lease>, ж<k8s.io.api.coordination.v1beta1_package.LeaseList>, ж<k8s.io.client_go.applyconfigurations.coordination.v1beta1_package.LeaseApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.coordination.v1beta1_package.Lease>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.coordination.v1beta1_package.LeaseList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.coordination.v1beta1_package.LeaseApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeCoordinationV1beta1> Fake;
}

internal static typedcoordinationv1beta1.LeaseInterface newFakeLeases(ж<FakeCoordinationV1beta1> Ꮡfake, @string @namespace) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1beta1.SchemeGroupVersion.WithResource("leases");
    var evalᴛ2 = v1beta1.SchemeGroupVersion.WithKind("Lease");
    return new fakeLeasesжLeaseInterface(Ꮡ(new fakeLeases(
        gentype.NewFakeClientWithListAndApply<ж<v1beta1.Lease>, ж<v1beta1.LeaseList>, ж<coordinationv1beta1.LeaseApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1beta1.Lease>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1beta1.LeaseList>>, gentype.namedObjectΔshapeDyn<ж<coordinationv1beta1.LeaseApplyConfiguration>>>(
            fake.Fake,
            @namespace,
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeLeases.func1")] () => Ꮡ(new v1beta1.Lease()),
            [GoFunc("newFakeLeases.func2")] () => Ꮡ(new v1beta1.LeaseList()),
            [GoFunc("newFakeLeases.func3")] (ж<v1beta1.LeaseList> dst, ж<v1beta1.LeaseList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeLeases.func4")] (ж<v1beta1.LeaseList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeLeases.func5")] (ж<v1beta1.LeaseList> list, slice<ж<v1beta1.Lease>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
