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

namespace go.k8s.io.client_go.kubernetes.typed.resource.v1alpha3;

using v1alpha3 = global::go.k8s.io.api.resource.v1alpha3_package;
using resourcev1alpha3 = global::go.k8s.io.client_go.applyconfigurations.resource.v1alpha3_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedresourcev1alpha3 = global::go.k8s.io.client_go.kubernetes.typed.resource.v1alpha3_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeResourcePoolStatusRequests {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.resource.v1alpha3_package.ResourcePoolStatusRequest>, ж<k8s.io.api.resource.v1alpha3_package.ResourcePoolStatusRequestList>, ж<k8s.io.client_go.applyconfigurations.resource.v1alpha3_package.ResourcePoolStatusRequestApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.resource.v1alpha3_package.ResourcePoolStatusRequest>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.resource.v1alpha3_package.ResourcePoolStatusRequestList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.resource.v1alpha3_package.ResourcePoolStatusRequestApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeResourceV1alpha3> Fake;
}

internal static typedresourcev1alpha3.ResourcePoolStatusRequestInterface newFakeResourcePoolStatusRequests(ж<FakeResourceV1alpha3> Ꮡfake) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1alpha3.SchemeGroupVersion.WithResource("resourcepoolstatusrequests");
    var evalᴛ2 = v1alpha3.SchemeGroupVersion.WithKind("ResourcePoolStatusRequest");
    return new fakeResourcePoolStatusRequestsжResourcePoolStatusRequestInterface(Ꮡ(new fakeResourcePoolStatusRequests(
        gentype.NewFakeClientWithListAndApply<ж<v1alpha3.ResourcePoolStatusRequest>, ж<v1alpha3.ResourcePoolStatusRequestList>, ж<resourcev1alpha3.ResourcePoolStatusRequestApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1alpha3.ResourcePoolStatusRequest>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1alpha3.ResourcePoolStatusRequestList>>, gentype.namedObjectΔshapeDyn<ж<resourcev1alpha3.ResourcePoolStatusRequestApplyConfiguration>>>(
            fake.Fake,
            "",
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeResourcePoolStatusRequests.func1")] () => Ꮡ(new v1alpha3.ResourcePoolStatusRequest()),
            [GoFunc("newFakeResourcePoolStatusRequests.func2")] () => Ꮡ(new v1alpha3.ResourcePoolStatusRequestList()),
            [GoFunc("newFakeResourcePoolStatusRequests.func3")] (ж<v1alpha3.ResourcePoolStatusRequestList> dst, ж<v1alpha3.ResourcePoolStatusRequestList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeResourcePoolStatusRequests.func4")] (ж<v1alpha3.ResourcePoolStatusRequestList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeResourcePoolStatusRequests.func5")] (ж<v1alpha3.ResourcePoolStatusRequestList> list, slice<ж<v1alpha3.ResourcePoolStatusRequest>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
