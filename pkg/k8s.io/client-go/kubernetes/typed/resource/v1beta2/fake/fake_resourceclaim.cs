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

namespace go.k8s.io.client_go.kubernetes.typed.resource.v1beta2;

using v1beta2 = global::go.k8s.io.api.resource.v1beta2_package;
using resourcev1beta2 = global::go.k8s.io.client_go.applyconfigurations.resource.v1beta2_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedresourcev1beta2 = global::go.k8s.io.client_go.kubernetes.typed.resource.v1beta2_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeResourceClaims {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.resource.v1beta2_package.ResourceClaim>, ж<k8s.io.api.resource.v1beta2_package.ResourceClaimList>, ж<k8s.io.client_go.applyconfigurations.resource.v1beta2_package.ResourceClaimApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.resource.v1beta2_package.ResourceClaim>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.resource.v1beta2_package.ResourceClaimList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.resource.v1beta2_package.ResourceClaimApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeResourceV1beta2> Fake;
}

internal static typedresourcev1beta2.ResourceClaimInterface newFakeResourceClaims(ж<FakeResourceV1beta2> Ꮡfake, @string @namespace) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1beta2.SchemeGroupVersion.WithResource("resourceclaims");
    var evalᴛ2 = v1beta2.SchemeGroupVersion.WithKind("ResourceClaim");
    return new fakeResourceClaimsжResourceClaimInterface(Ꮡ(new fakeResourceClaims(
        gentype.NewFakeClientWithListAndApply<ж<v1beta2.ResourceClaim>, ж<v1beta2.ResourceClaimList>, ж<resourcev1beta2.ResourceClaimApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1beta2.ResourceClaim>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1beta2.ResourceClaimList>>, gentype.namedObjectΔshapeDyn<ж<resourcev1beta2.ResourceClaimApplyConfiguration>>>(
            fake.Fake,
            @namespace,
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeResourceClaims.func1")] () => Ꮡ(new v1beta2.ResourceClaim()),
            [GoFunc("newFakeResourceClaims.func2")] () => Ꮡ(new v1beta2.ResourceClaimList()),
            [GoFunc("newFakeResourceClaims.func3")] (ж<v1beta2.ResourceClaimList> dst, ж<v1beta2.ResourceClaimList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeResourceClaims.func4")] (ж<v1beta2.ResourceClaimList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeResourceClaims.func5")] (ж<v1beta2.ResourceClaimList> list, slice<ж<v1beta2.ResourceClaim>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
