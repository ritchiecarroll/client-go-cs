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

partial struct fakeResourceClaimTemplates {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.resource.v1beta2_package.ResourceClaimTemplate>, ж<k8s.io.api.resource.v1beta2_package.ResourceClaimTemplateList>, ж<k8s.io.client_go.applyconfigurations.resource.v1beta2_package.ResourceClaimTemplateApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.resource.v1beta2_package.ResourceClaimTemplate>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.resource.v1beta2_package.ResourceClaimTemplateList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.resource.v1beta2_package.ResourceClaimTemplateApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeResourceV1beta2> Fake;
}

internal static typedresourcev1beta2.ResourceClaimTemplateInterface newFakeResourceClaimTemplates(ж<FakeResourceV1beta2> Ꮡfake, @string @namespace) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1beta2.SchemeGroupVersion.WithResource("resourceclaimtemplates");
    var evalᴛ2 = v1beta2.SchemeGroupVersion.WithKind("ResourceClaimTemplate");
    return new fakeResourceClaimTemplatesжResourceClaimTemplateInterface(Ꮡ(new fakeResourceClaimTemplates(
        gentype.NewFakeClientWithListAndApply<ж<v1beta2.ResourceClaimTemplate>, ж<v1beta2.ResourceClaimTemplateList>, ж<resourcev1beta2.ResourceClaimTemplateApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1beta2.ResourceClaimTemplate>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1beta2.ResourceClaimTemplateList>>, gentype.namedObjectΔshapeDyn<ж<resourcev1beta2.ResourceClaimTemplateApplyConfiguration>>>(
            fake.Fake,
            @namespace,
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeResourceClaimTemplates.func1")] () => Ꮡ(new v1beta2.ResourceClaimTemplate()),
            [GoFunc("newFakeResourceClaimTemplates.func2")] () => Ꮡ(new v1beta2.ResourceClaimTemplateList()),
            [GoFunc("newFakeResourceClaimTemplates.func3")] (ж<v1beta2.ResourceClaimTemplateList> dst, ж<v1beta2.ResourceClaimTemplateList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeResourceClaimTemplates.func4")] (ж<v1beta2.ResourceClaimTemplateList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeResourceClaimTemplates.func5")] (ж<v1beta2.ResourceClaimTemplateList> list, slice<ж<v1beta2.ResourceClaimTemplate>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
